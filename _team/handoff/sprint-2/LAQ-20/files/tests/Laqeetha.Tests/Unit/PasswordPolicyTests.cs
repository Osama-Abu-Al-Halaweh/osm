using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;

namespace Laqeetha.Tests.Unit;

// TT-08: the password policy = Identity's length rule (8) + PasswordPolicyValidator (a letter and a digit).
public class PasswordPolicyTests
{
    [Fact]
    public async Task Pass1234_IsAccepted()
    {
        var errors = await ValidateAsync("Pass1234");

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("Pass123")]    // 7 characters
    [InlineData("password")]   // no digit
    [InlineData("12345678")]   // no letter
    [InlineData("")]           // empty
    public async Task InvalidPassword_IsRejected(string password)
    {
        var errors = await ValidateAsync(password);

        Assert.NotEmpty(errors);
    }

    [Fact]
    public async Task PasswordWithoutDigit_GetsPlainLanguageMessage()
    {
        var errors = await ValidateAsync("password");

        Assert.Contains(PasswordPolicyValidator.LetterAndDigitMessage, errors);
    }

    // Runs the same two validators that Identity runs when a user is created.
    private static async Task<List<string>> ValidateAsync(string password)
    {
        var identityOptions = new IdentityOptions();
        PasswordPolicyValidator.ConfigureOptions(identityOptions.Password);

        var userManager = new Mock<UserManager<User>>(
            Mock.Of<IUserStore<User>>(), Options.Create(identityOptions),
            null!, null!, null!, null!, null!, null!, null!).Object;

        var validators = new IPasswordValidator<User>[]
        {
            new PasswordValidator<User>(),
            new PasswordPolicyValidator()
        };

        var errors = new List<string>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(userManager, new User(), password);
            errors.AddRange(result.Errors.Select(e => e.Description));
        }

        return errors;
    }
}
