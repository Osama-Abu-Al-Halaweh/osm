using Microsoft.AspNetCore.Identity;

namespace Laqeetha.Web.Domain.Entities;

// Identity role with an int key (roles: Student, SecurityOfficer).
public class AppRole : IdentityRole<int>
{
    // The exact role names (the same as the seeded roles in ReferenceData).
    public const string Student = "Student";
    public const string SecurityOfficer = "SecurityOfficer";
}
