using System.Security.Claims;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// Reads the caller from the claims of the authentication cookie of the current request.
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public int UserId
    {
        get
        {
            var id = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id == null)
            {
                throw new InvalidOperationException("No user is logged in.");
            }

            return int.Parse(id);
        }
    }

    public string? Role
    {
        get
        {
            if (IsStudent)
            {
                return AppRole.Student;
            }

            if (IsOfficer)
            {
                return AppRole.SecurityOfficer;
            }

            return null;
        }
    }

    public bool IsStudent => Principal?.IsInRole(AppRole.Student) == true;

    public bool IsOfficer => Principal?.IsInRole(AppRole.SecurityOfficer) == true;
}
