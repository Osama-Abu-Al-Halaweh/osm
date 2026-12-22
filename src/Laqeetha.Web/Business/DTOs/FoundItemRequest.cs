namespace Laqeetha.Web.Business.DTOs;

// EP-12 (register) and EP-15 (edit) request body: { itemName, description, location, dateFound }.
// The fields are nullable and have no validation attributes on purpose: FoundItemService checks them,
// so the check order stays 404 -> validation 400 -> business rule 409 (API-D2) on the edit endpoint.
public class FoundItemRequest
{
    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateOnly? DateFound { get; set; }      // "YYYY-MM-DD"
}
