using System.Globalization;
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

    // FR-15 / EP-13. Any logged-in user. Keyword, location and the date range combine (API-D9: "contains",
    // case-insensitive; both dates inclusive). Students only ever see Available items; Officers see every status.
    public async Task<ListResponse<FoundItemResponse>> SearchAsync(FoundItemSearchRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var dateFrom = ParseDate(errors, "dateFrom", "Date from", request.DateFrom);
        var dateTo = ParseDate(errors, "dateTo", "Date to", request.DateTo);

        if (dateFrom != null && dateTo != null && dateFrom > dateTo)
        {
            errors["dateTo"] = new[] { "Date to must be the same as or after Date from." };
        }

        if (errors.Count > 0)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Some filters are not valid. Please check them and try again.", errors);
        }

        // null status = every status (Officers).
        var status = _currentUser.IsOfficer ? null : FoundItemStatus.Available;

        var items = await _foundItems.SearchAsync(
            status, request.Keyword?.Trim(), request.Location?.Trim(), dateFrom, dateTo);

        return new ListResponse<FoundItemResponse>(items.Select(ToResponse).ToList());
    }

    // FR-15 / EP-14. Any logged-in user. Missing -> 404; a Student asking for an item that is not
    // Available also gets 404 (API-D3), so Students cannot learn anything about Reserved or Returned items.
    public async Task<FoundItemResponse> GetByIdAsync(int foundItemId)
    {
        var item = await FindAsync(foundItemId);

        if (!_currentUser.IsOfficer && item.Status != FoundItemStatus.Available)
        {
            throw NotFound();
        }

        return ToResponse(item);
    }

    // FR-13 / EP-15. The controller allows Officers only. Check order (API-D2):
    // 404 missing -> 400 invalid -> 409 ITEM_NOT_AVAILABLE when Reserved or Returned (the item stays unchanged).
    public async Task<FoundItemResponse> UpdateAsync(int foundItemId, FoundItemRequest request)
    {
        var item = await FindAsync(foundItemId);
        Validate(request);
        CheckAvailable(item);

        var itemName = request.ItemName!.Trim();
        var description = request.Description!.Trim();
        var location = request.Location!.Trim();
        var dateFound = request.DateFound!.Value;

        // The update itself is conditional on status Available, so an item that became Reserved
        // a moment ago (after the check above) is still never changed.
        var updated = await _foundItems.UpdateIfAvailableAsync(foundItemId, itemName, description, location, dateFound);
        if (!updated)
        {
            throw NotAvailable();
        }

        // The response shows the saved values.
        item.ItemName = itemName;
        item.Description = description;
        item.Location = location;
        item.DateFound = dateFound;
        return ToResponse(item);
    }

    // FR-14 / EP-16. The controller allows Officers only.
    // 404 missing -> 409 ITEM_NOT_AVAILABLE (checked first) -> 409 ITEM_HAS_CLAIMS when it has a claim in any status.
    // In both 409 cases the item and its claims stay (no cascade delete).
    public async Task DeleteAsync(int foundItemId)
    {
        var item = await FindAsync(foundItemId);
        CheckAvailable(item);

        if (await _foundItems.HasClaimsAsync(foundItemId))
        {
            throw new BusinessRuleException(ErrorCodes.ItemHasClaims,
                "This found item has claims and cannot be deleted.");
        }

        _foundItems.Remove(item);
        await _unitOfWork.SaveChangesAsync();
    }

    // 409 ITEM_NOT_AVAILABLE: only an Available item can be changed.
    private static void CheckAvailable(FoundItem item)
    {
        if (item.Status != FoundItemStatus.Available)
        {
            throw NotAvailable();
        }
    }

    private static BusinessRuleException NotAvailable()
    {
        return new BusinessRuleException(ErrorCodes.ItemNotAvailable,
            "This found item is no longer available and cannot be changed.");
    }

    // 404 NOT_FOUND when the item does not exist.
    private async Task<FoundItem> FindAsync(int foundItemId)
    {
        var item = await _foundItems.GetByIdAsync(foundItemId);
        if (item == null)
        {
            throw NotFound();
        }

        return item;
    }

    private static BusinessRuleException NotFound()
    {
        return new BusinessRuleException(ErrorCodes.NotFound, "The found item was not found.");
    }

    // An optional filter date: empty = no filter; otherwise it must be a real date written as YYYY-MM-DD.
    private static DateOnly? ParseDate(Dictionary<string, string[]> errors, string field, string label, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (DateOnly.TryParseExact(value.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        errors[field] = new[] { $"{label} must be a valid date (YYYY-MM-DD)." };
        return null;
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
