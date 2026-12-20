using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.Business.Services;

public class AuthService : IAuthService
{
    // BR-01: the same message for an unknown and an already registered Employee Number (never say which).
    public const string RegistrationRejectedMessage = "Registration could not be completed. Please check your details.";

    private readonly UserManager<User> _userManager;
    private readonly IAuthorizedOfficerRepository _authorizedOfficers;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        UserManager<User> userManager,
        IAuthorizedOfficerRepository authorizedOfficers,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _authorizedOfficers = authorizedOfficers;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterResponse> RegisterStudentAsync(RegisterStudentRequest request)
    {
        var user = new User
        {
            UserName = request.Email,    // the user logs in with the email
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            StudentId = request.StudentId,
            EmployeeNumber = null
        };

        // 1. Validation: the password policy -> 400 VALIDATION_FAILED.
        await ValidatePasswordAsync(user, request.Password);

        // 2. Business rule: Student ID and email must be unique -> 409 DUPLICATE_VALUE on each duplicate field.
        var duplicates = new Dictionary<string, string[]>();
        if (await _userManager.Users.AnyAsync(u => u.StudentId == request.StudentId))
        {
            duplicates["studentId"] = new[] { "This Student ID is already registered." };
        }

        if (await _userManager.FindByEmailAsync(request.Email) != null)
        {
            duplicates["email"] = new[] { "This email is already registered." };
        }

        if (duplicates.Count > 0)
        {
            throw new BusinessRuleException(ErrorCodes.DuplicateValue,
                "Some values are already registered.", duplicates);
        }

        // 3. Create the user (password stored only as a hash) and give the Student role, together.
        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        await CreateUserWithRoleAsync(user, request.Password, AppRole.Student);
        await transaction.CommitAsync();

        return new RegisterResponse { UserId = user.Id, Role = AppRole.Student };
    }

    public async Task<RegisterResponse> RegisterOfficerAsync(RegisterOfficerRequest request)
    {
        var user = new User
        {
            UserName = request.Email,    // the user logs in with the email
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            StudentId = null,
            EmployeeNumber = request.EmployeeNumber
        };

        // 1. Validation: the password policy -> 400 VALIDATION_FAILED.
        await ValidatePasswordAsync(user, request.Password);

        // 2. BR-01: the Employee Number must exist in AuthorizedOfficer AND not be registered yet.
        //    Both failures give the SAME response, so nobody can find out which numbers exist.
        var authorizedOfficer = await _authorizedOfficers.GetByEmployeeNumberAsync(request.EmployeeNumber);
        if (authorizedOfficer == null || authorizedOfficer.IsRegistered)
        {
            throw new BusinessRuleException(ErrorCodes.RegistrationRejected, RegistrationRejectedMessage);
        }

        // 3. BR-02: the email must be unique -> 409 DUPLICATE_VALUE on email.
        if (await _userManager.FindByEmailAsync(request.Email) != null)
        {
            throw new BusinessRuleException(ErrorCodes.DuplicateValue, "This email is already registered.", "email");
        }

        // 4. Create the user, give the SecurityOfficer role and mark the Employee Number as registered:
        //    all three succeed or fail together (one transaction).
        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        await CreateUserWithRoleAsync(user, request.Password, AppRole.SecurityOfficer);
        authorizedOfficer.IsRegistered = true;
        await _unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync();

        return new RegisterResponse { UserId = user.Id, Role = AppRole.SecurityOfficer };
    }

    // Runs the password validators configured in Identity (length 8 + a letter and a digit).
    private async Task ValidatePasswordAsync(User user, string password)
    {
        var messages = new List<string>();
        foreach (var validator in _userManager.PasswordValidators)
        {
            var result = await validator.ValidateAsync(_userManager, user, password);
            messages.AddRange(result.Errors.Select(e => e.Description));
        }

        if (messages.Count > 0)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Some fields are not valid. Please check them and try again.",
                new Dictionary<string, string[]> { ["password"] = messages.ToArray() });
        }
    }

    // Creates the user and adds the role. If one step fails, the exception stops the method
    // before the caller commits, so the transaction is rolled back and nothing is saved.
    private async Task CreateUserWithRoleAsync(User user, string password, string role)
    {
        var created = await _userManager.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            throw new InvalidOperationException("Creating the user failed: "
                + string.Join(" ", created.Errors.Select(e => e.Code)));
        }

        var roleAdded = await _userManager.AddToRoleAsync(user, role);
        if (!roleAdded.Succeeded)
        {
            throw new InvalidOperationException("Adding the role failed: "
                + string.Join(" ", roleAdded.Errors.Select(e => e.Code)));
        }
    }
}
