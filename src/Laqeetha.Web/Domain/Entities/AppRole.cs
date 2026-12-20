using Microsoft.AspNetCore.Identity;

namespace Laqeetha.Web.Domain.Entities;

// Identity role with an int key (roles: Student, SecurityOfficer).
public class AppRole : IdentityRole<int>
{
}
