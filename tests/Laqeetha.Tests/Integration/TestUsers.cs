using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Creates users directly in the test database through Identity's UserManager (password stored as a hash).
public static class TestUsers
{
    public const string Password = "Pass1234!";

    public static async Task<User> CreateStudentAsync(
        LaqeethaWebApplicationFactory factory,
        string email = "student@test.ppu.edu",
        string studentId = "S1001")
    {
        var user = new User
        {
            UserName = email,
            Email = email,
            FirstName = "Sara",
            LastName = "Haddad",
            StudentId = studentId
        };

        await CreateAsync(factory, user, "Student");
        return user;
    }

    // An officer with one of the sample authorized Employee Numbers (EMP1001..EMP1004).
    public static async Task<User> CreateOfficerAsync(
        LaqeethaWebApplicationFactory factory,
        string email = "officer@test.ppu.edu",
        string employeeNumber = "EMP1004")
    {
        var user = new User
        {
            UserName = email,
            Email = email,
            FirstName = "Khaled",
            LastName = "Nasser",
            EmployeeNumber = employeeNumber
        };

        await CreateAsync(factory, user, "SecurityOfficer");
        return user;
    }

    private static async Task CreateAsync(LaqeethaWebApplicationFactory factory, User user, string role)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        var created = await userManager.CreateAsync(user, Password);
        if (!created.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", created.Errors.Select(e => e.Description)));
        }

        await userManager.AddToRoleAsync(user, role);
    }
}
