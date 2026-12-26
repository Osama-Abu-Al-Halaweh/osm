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

    // One generic message for a wrong email AND a wrong password (never say which one was wrong).
    public const string InvalidCredentialsMessage = "The email or password is incorrect.";

    // Shown next to the Email field. It lists the characters of Identity's default AllowedUserNameCharacters.
    public const string InvalidEmailCharactersMessage = "The email can only contain English letters, digits and - . _ @ +.";

    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IAuthorizedOfficerRepository _authorizedOfficers;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IAuthorizedOfficerRepository authorizedOfficers,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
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

        // 1. Validation: the email characters and the password policy -> 400 VALIDATION_FAILED.
        await ValidateEmailAndPasswordAsync(user, request.Password);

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

        // 1. Validation: the email characters and the password policy -> 400 VALIDATION_FAILED.
        await ValidateEmailAndPasswordAsync(user, request.Password);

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

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            throw new BusinessRuleException(ErrorCodes.InvalidCredentials, InvalidCredentialsMessage);
        }

        // Checks the password against the stored hash and, if it is correct, sets the cookie.
        // isPersistent: false -> session cookie; lockoutOnFailure: false -> no lockout (not configured).
        var result = await _signInManager.PasswordSignInAsync(user, request.Password, isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            throw new BusinessRuleException(ErrorCodes.InvalidCredentials, InvalidCredentialsMessage);
        }

        // Every user has exactly one role: Student or SecurityOfficer.
        var roles = await _userManager.GetRolesAsync(user);

        return new LoginResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = roles.Single()
        };
    }

    public Task LogoutAsync()
    {
        // Tells the browser to delete the authentication cookie.
        return _signInManager.SignOutAsync();
    }

    // Checks the email and the password together, so the user sees both messages at once.
    private async Task ValidateEmailAndPasswordAsync(User user, string password)
    {
        var errors = new Dictionary<string, string[]>();

        // The email is also the user name, and Identity accepts only some characters in a user name.
        var allowedCharacters = _userManager.Options.User.AllowedUserNameCharacters;
        if (user.Email!.Any(character => !allowedCharacters.Contains(character)))
        {
            errors["email"] = new[] { InvalidEmailCharactersMessage };
        }

        // The password validators configured in Identity (length 8 + a letter and a digit).
        var messages = new List<string>();
        foreach (var validator in _userManager.PasswordValidators)
        {
            var result = await validator.ValidateAsync(_userManager, user, password);
            messages.AddRange(result.Errors.Select(e => e.Description));
        }

        if (messages.Count > 0)
        {
            errors["password"] = messages.ToArray();
        }

        if (errors.Count > 0)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Some fields are not valid. Please check them and try again.", errors);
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
