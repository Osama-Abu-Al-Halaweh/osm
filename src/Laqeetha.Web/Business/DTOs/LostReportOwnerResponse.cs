namespace Laqeetha.Web.Business.DTOs;

// The owner of a Lost Report, added to Officer responses only: { firstName, lastName, studentId }.
public class LostReportOwnerResponse
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? StudentId { get; set; }
}
