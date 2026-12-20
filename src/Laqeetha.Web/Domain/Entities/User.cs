using Microsoft.AspNetCore.Identity;

namespace Laqeetha.Web.Domain.Entities;

// Application user (Student or Security Officer), extends the int-keyed Identity user.
// Exactly one of StudentId / EmployeeNumber is set (CHECK constraint in the database).
public class User : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;   // max 50, required
    public string LastName { get; set; } = string.Empty;    // max 50, required
    public string? StudentId { get; set; }                  // max 20, students only
    public string? EmployeeNumber { get; set; }             // max 20, officers only

    // Navigation properties
    public AuthorizedOfficer? AuthorizedOfficer { get; set; }
    public ICollection<LostReport> LostReports { get; set; } = new List<LostReport>();
    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    public ICollection<Claim> ReviewedClaims { get; set; } = new List<Claim>();
    public ICollection<Handover> Handovers { get; set; } = new List<Handover>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
