namespace Laqeetha.Web.Business.DTOs;

// EP-05 (create) and EP-09 (edit) request body: { itemName, description, location, dateLost }.
// The fields are nullable and have no validation attributes on purpose: LostReportService checks them,
// so the check order stays 404 -> ownership 403 -> validation 400 (API-D2) on the edit endpoint.
// There is no owner field: the owner is always the caller from the cookie.
public class LostReportRequest
{
    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateOnly? DateLost { get; set; }       // "YYYY-MM-DD"
}
