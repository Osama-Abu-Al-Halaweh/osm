namespace Laqeetha.Web.Business.DTOs;

// EP-13 query string: ?keyword=&location=&dateFrom=&dateTo= (every filter is optional).
// The dates are read as text on purpose: FoundItemService checks them ("YYYY-MM-DD") and returns
// 400 VALIDATION_FAILED with a message next to the field, like every other validation rule.
public class FoundItemSearchRequest
{
    public string? Keyword { get; set; }      // contained in Item Name or Description (case-insensitive)

    public string? Location { get; set; }     // contained in Location (case-insensitive)

    public string? DateFrom { get; set; }     // "YYYY-MM-DD", inclusive

    public string? DateTo { get; set; }       // "YYYY-MM-DD", inclusive
}
