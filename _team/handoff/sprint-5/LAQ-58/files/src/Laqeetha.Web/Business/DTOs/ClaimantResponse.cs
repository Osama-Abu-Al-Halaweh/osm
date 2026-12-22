namespace Laqeetha.Web.Business.DTOs;

// The Student who made a claim, added to Officer responses only: { firstName, lastName, studentId }.
public class ClaimantResponse
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? StudentId { get; set; }
}
