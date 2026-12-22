using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// All Found Item business rules. The controller only passes the request and returns the result.
public class FoundItemService : IFoundItemService
{
    private readonly IFoundItemRepository _foundItems;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;

    public FoundItemService(
        IFoundItemRepository foundItems,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider clock)
    {
        _foundItems = foundItems;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    // FR-12 / EP-12. The controller allows Officers only. A new item is always Available.
    public async Task<FoundItemResponse> CreateAsync(FoundItemRequest request)
    {
        Validate(request);

        var item = new FoundItem
        {
            ItemName = request.ItemName!.Trim(),
            Description = request.Description!.Trim(),
            Location = request.Location!.Trim(),
            DateFound = request.DateFound!.Value,
            Status = FoundItemStatus.Available,
            CreatedAt = _clock.GetUtcNow().UtcDateTime
        };

        _foundItems.Add(item);
        await _unitOfWork.SaveChangesAsync();

        return ToResponse(item);
    }

    // Mandatory fields, text limits, and a date found that is not in the future (campus date).
    // All problems are returned together: 400 VALIDATION_FAILED with one message per field.
    private void Validate(FoundItemRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        CheckText(errors, "itemName", "Item name", request.ItemName, 100);
        CheckText(errors, "description", "Description", request.Description, 1000);
        CheckText(errors, "location", "Location", request.Location, 100);

        if (request.DateFound == null)
        {
            errors["dateFound"] = new[] { "Date found is required." };
        }
        else if (request.DateFound.Value > CampusDate.Today(_clock))
        {
            errors["dateFound"] = new[] { "Date found cannot be in the future." };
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

    // Students get only the four fields and the status (BR-08); Officers also get createdAt.
    private FoundItemResponse ToResponse(FoundItem item)
    {
        var response = new FoundItemResponse
        {
            Id = item.FoundItemId,
            ItemName = item.ItemName,
            Description = item.Description,
            Location = item.Location,
            DateFound = item.DateFound,
            Status = item.Status
        };

        if (_currentUser.IsOfficer)
        {
            // SQL Server does not store the kind of a DateTime; the value is UTC, so mark it as UTC ("...Z").
            response.CreatedAt = DateTime.SpecifyKind(item.CreatedAt, DateTimeKind.Utc);
        }

        return response;
    }
}
