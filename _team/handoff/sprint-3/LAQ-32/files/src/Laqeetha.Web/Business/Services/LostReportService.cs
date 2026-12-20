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
}
