using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// All Lost Report business rules. The controller only passes the request and returns the result.
public class LostReportService : ILostReportService
{
    private readonly ILostReportRepository _lostReports;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;

    public LostReportService(
        ILostReportRepository lostReports,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider clock)
    {
        _lostReports = lostReports;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    // FR-06. The controller allows Students only (BR-03); the owner is the caller from the cookie.
    public async Task<LostReportResponse> CreateAsync(LostReportRequest request)
    {
        Validate(request);

        var report = new LostReport
        {
            OwnerId = _currentUser.UserId,
            ItemName = request.ItemName!.Trim(),
            Description = request.Description!.Trim(),
            Location = request.Location!.Trim(),
            DateLost = request.DateLost!.Value,
            Status = LostReportStatus.Open,
            CreatedAt = _clock.GetUtcNow().UtcDateTime
        };

        _lostReports.Add(report);
        await _unitOfWork.SaveChangesAsync();

        return ToResponse(report);
    }

    // FR-07. The controller allows Students only; only the caller's reports are returned, newest first.
    public async Task<ListResponse<LostReportResponse>> GetMyReportsAsync()
    {
        var reports = await _lostReports.GetByOwnerAsync(_currentUser.UserId);
        return new ListResponse<LostReportResponse>(reports.Select(ToResponse).ToList());
    }

    // FR-08 / EP-08. Any logged-in user reaches this; the rules decide:
    // missing -> 404; another Student's report -> 403 (API-D3); Officers see every report with its owner.
    public async Task<LostReportResponse> GetByIdAsync(int lostReportId)
    {
        var report = await FindAsync(lostReportId);

        if (_currentUser.IsOfficer)
        {
            return ToOfficerResponse(report);
        }

        CheckOwner(report);
        return ToResponse(report);
    }

    // FR-08 / EP-09. The controller allows Students only. Check order (API-D2):
    // 404 missing -> 403 not the owner -> 400 invalid -> 409 REPORT_RESOLVED (BR-04: Resolved is final).
    public async Task<LostReportResponse> UpdateAsync(int lostReportId, LostReportRequest request)
    {
        var report = await FindAsync(lostReportId);
        CheckOwner(report);
        Validate(request);
        CheckOpen(report);

        report.ItemName = request.ItemName!.Trim();
        report.Description = request.Description!.Trim();
        report.Location = request.Location!.Trim();
        report.DateLost = request.DateLost!.Value;
        await _unitOfWork.SaveChangesAsync();

        return ToResponse(report);
    }

    // FR-09 / EP-10. The controller allows Students only.
    // 404 missing -> 403 not the owner -> 409 REPORT_RESOLVED (a Resolved report stays).
    public async Task DeleteAsync(int lostReportId)
    {
        var report = await FindAsync(lostReportId);
        CheckOwner(report);
        CheckOpen(report);

        _lostReports.Remove(report);
        await _unitOfWork.SaveChangesAsync();
    }

    // FR-10 / EP-11. The controller allows Students only.
    // 404 missing -> 403 not the owner -> 409 REPORT_RESOLVED if it is already Resolved (Resolved is final).
    public async Task<LostReportResponse> ResolveAsync(int lostReportId)
    {
        var report = await FindAsync(lostReportId);
        CheckOwner(report);
        CheckOpen(report);

        report.Status = LostReportStatus.Resolved;
        await _unitOfWork.SaveChangesAsync();

        return ToResponse(report);
    }

    // FR-11 / EP-07. The controller allows Officers only. Read-only: Officers cannot edit, delete or resolve.
    public async Task<ListResponse<LostReportResponse>> GetAllAsync()
    {
        var reports = await _lostReports.GetAllAsync();
        return new ListResponse<LostReportResponse>(reports.Select(ToOfficerResponse).ToList());
    }

    // 404 NOT_FOUND when the report does not exist.
    private async Task<LostReport> FindAsync(int lostReportId)
    {
        var report = await _lostReports.GetByIdAsync(lostReportId);
        if (report == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The lost report was not found.");
        }

        return report;
    }

    // 403 FORBIDDEN when the caller is not the Student who created the report (BR-04). No report data is returned.
    private void CheckOwner(LostReport report)
    {
        if (report.OwnerId != _currentUser.UserId)
        {
            throw new BusinessRuleException(ErrorCodes.Forbidden, "You do not have permission to do this.");
        }
    }

    // 409 REPORT_RESOLVED: a Resolved report can no longer be changed (BR-04).
    private static void CheckOpen(LostReport report)
    {
        if (report.Status == LostReportStatus.Resolved)
        {
            throw new BusinessRuleException(ErrorCodes.ReportResolved,
                "This lost report is resolved and can no longer be changed.");
        }
    }

    // BR-05: mandatory fields, text limits, and a date lost that is not in the future (campus date).
    // All problems are returned together: 400 VALIDATION_FAILED with one message per field.
    private void Validate(LostReportRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        CheckText(errors, "itemName", "Item name", request.ItemName, 100);
        CheckText(errors, "description", "Description", request.Description, 1000);
        CheckText(errors, "location", "Location", request.Location, 100);

        if (request.DateLost == null)
        {
            errors["dateLost"] = new[] { "Date lost is required." };
        }
        else if (request.DateLost.Value > CampusDate.Today(_clock))
        {
            errors["dateLost"] = new[] { "Date lost cannot be in the future." };
        }

        if (errors.Count > 0)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Some fields are not valid. Please check them and try again.", errors);
        }
    }

    // A text field must not be empty or only spaces, and must fit its maximum length (after trimming).
    private static void CheckText(Dictionary<string, string[]> errors, string field, string label, string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = new[] { $"{label} is required." };
        }
        else if (value.Trim().Length > maxLength)
        {
            errors[field] = new[] { $"{label} must be at most {maxLength} characters." };
        }
    }

    private static LostReportResponse ToResponse(LostReport report)
    {
        return new LostReportResponse
        {
            Id = report.LostReportId,
            ItemName = report.ItemName,
            Description = report.Description,
            Location = report.Location,
            DateLost = report.DateLost,
            Status = report.Status,
            // SQL Server does not store the kind of a DateTime; the value is UTC, so mark it as UTC ("...Z").
            CreatedAt = DateTime.SpecifyKind(report.CreatedAt, DateTimeKind.Utc)
        };
    }

    // The Officer view adds the owner (the repository loads it with the report).
    private static LostReportResponse ToOfficerResponse(LostReport report)
    {
        var response = ToResponse(report);
        response.Owner = new LostReportOwnerResponse
        {
            FirstName = report.Owner!.FirstName,
            LastName = report.Owner.LastName,
            StudentId = report.Owner.StudentId
        };
        return response;
    }
}
