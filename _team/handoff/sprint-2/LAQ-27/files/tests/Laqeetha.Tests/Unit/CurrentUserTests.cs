using System.Security.Claims;
using Laqeetha.Web.Business.Services;
using Microsoft.AspNetCore.Http;

namespace Laqeetha.Tests.Unit;

// FR-05: ICurrentUser reads the caller only from the cookie claims.
public class CurrentUserTests
{
    private static CurrentUser CreateCurrentUser(ClaimsPrincipal principal)
    {
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = principal } };
        return new CurrentUser(accessor);
    }

    private static ClaimsPrincipal LoggedIn(int userId, string role)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "Test");
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public void Student_ReadsIdAndRole()
    {
        var currentUser = CreateCurrentUser(LoggedIn(12, "Student"));

        Assert.Equal(12, currentUser.UserId);
        Assert.Equal("Student", currentUser.Role);
        Assert.True(currentUser.IsStudent);
        Assert.False(currentUser.IsOfficer);
    }

    [Fact]
    public void Officer_ReadsIdAndRole()
    {
        var currentUser = CreateCurrentUser(LoggedIn(13, "SecurityOfficer"));

        Assert.Equal(13, currentUser.UserId);
        Assert.Equal("SecurityOfficer", currentUser.Role);
        Assert.False(currentUser.IsStudent);
        Assert.True(currentUser.IsOfficer);
    }

    [Fact]
    public void Anonymous_HasNoRole_AndNoUserId()
    {
        var currentUser = CreateCurrentUser(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.Null(currentUser.Role);
        Assert.False(currentUser.IsStudent);
        Assert.False(currentUser.IsOfficer);
        Assert.Throws<InvalidOperationException>(() => currentUser.UserId);
    }
}
