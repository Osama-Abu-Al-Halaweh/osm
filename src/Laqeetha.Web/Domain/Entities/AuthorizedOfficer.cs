namespace Laqeetha.Web.Domain.Entities;

// An Employee Number that Security allows to register as a Security Officer.
public class AuthorizedOfficer
{
    public int AuthorizedOfficerId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;  // max 20, unique
    public bool IsRegistered { get; set; }                       // default false

    // Navigation property: the user registered with this Employee Number (if any)
    public User? User { get; set; }
}
