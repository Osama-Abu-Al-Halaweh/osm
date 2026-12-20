using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-02 with mocked dependencies: if adding the role fails, nothing is saved.
public class AuthServiceRegisterOfficerTests
{
    private readonly Mock<UserManager<User>> _userManager = new(
        Mock.Of<IUserStore<User>>(), null!, null!, null!, null!, null!, null!, null!, null!);
    private readonly Mock<IAuthorizedOfficerRepository> _authorizedOfficers = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDbContextTransaction> _transaction = new();
    private readonly AuthorizedOfficer _officer = new() { EmployeeNumber = "EMP1001", IsRegistered = false };

    public AuthServiceRegisterOfficerTests()
    {
        _authorizedOfficers.Setup(r => r.GetByEmployeeNumberAsync("EMP1001")).ReturnsAsync(_officer);
        _unitOfWork.Setup(u => u.BeginTransactionAsync()).ReturnsAsync(_transaction.Object);
        _userManager.Setup(m => m.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userManager.Setup(m => m.CreateAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
    }

    private AuthService CreateService()
    {
        // SignInManager is only used by login, so registration tests pass null.
        return new AuthService(_userManager.Object, null!, _authorizedOfficers.Object, _unitOfWork.Object);
    }

    private static RegisterOfficerRequest Request()
    {
        return new RegisterOfficerRequest
        {
            FirstName = "Omar",
            LastName = "Saleh",
            Email = "omar@test.ppu.edu",
            EmployeeNumber = "EMP1001",
            Password = "Pass1234"
        };
    }

    [Fact]
    public async Task RoleAssignmentFails_NothingIsSavedOrCommitted()
    {
        _userManager.Setup(m => m.AddToRoleAsync(It.IsAny<User>(), AppRole.SecurityOfficer))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "RoleFailed" }));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateService().RegisterOfficerAsync(Request()));

        Assert.False(_officer.IsRegistered);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        _transaction.Verify(t => t.DisposeAsync(), Times.Once);   // disposing an uncommitted transaction rolls it back
    }

    [Fact]
    public async Task Success_SetsIsRegistered_SavesAndCommits()
    {
        _userManager.Setup(m => m.AddToRoleAsync(It.IsAny<User>(), AppRole.SecurityOfficer))
            .ReturnsAsync(IdentityResult.Success);

        var response = await CreateService().RegisterOfficerAsync(Request());

        Assert.Equal("SecurityOfficer", response.Role);
        Assert.True(_officer.IsRegistered);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlreadyRegisteredNumber_ThrowsRegistrationRejected_WithoutStartingATransaction()
    {
        _officer.IsRegistered = true;

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterOfficerAsync(Request()));

        Assert.Equal(ErrorCodes.RegistrationRejected, exception.Code);
        Assert.Null(exception.Errors);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(), Times.Never);
    }
}
