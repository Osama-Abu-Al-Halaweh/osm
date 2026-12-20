using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Laqeetha.Web.Business.Services;

// Password policy (NFR-02): at least 8 characters, at least one letter AND at least one digit.
// Identity checks the length (ConfigureOptions); this validator checks the letter and the digit.
// Passwords are only hashed by Identity's password hasher (NFR-01); they are never logged or returned.
public class PasswordPolicyValidator : IPasswordValidator<User>
{
    public const int MinimumLength = 8;

    public const string LetterAndDigitMessage = "The password must contain at least one letter and at least one digit.";

    // Identity password options: only the minimum length; the default rules the SRS does not require are turned off.
    public static void ConfigureOptions(PasswordOptions options)
    {
        options.RequiredLength = MinimumLength;
        options.RequireDigit = false;            // checked by this validator together with the letter
        options.RequireLowercase = false;
        options.RequireUppercase = false;
        options.RequireNonAlphanumeric = false;
        options.RequiredUniqueChars = 1;
    }

    public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user, string? password)
    {
        password ??= string.Empty;

        var hasLetter = password.Any(char.IsLetter);
        var hasDigit = password.Any(char.IsDigit);

        if (hasLetter && hasDigit)
        {
            return Task.FromResult(IdentityResult.Success);
        }

        return Task.FromResult(IdentityResult.Failed(new IdentityError
        {
            Code = "PasswordLetterAndDigit",
            Description = LetterAndDigitMessage
        }));
    }
}
