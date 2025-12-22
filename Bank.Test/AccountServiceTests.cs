using System.Reflection;
using App.Accounts;
using App.Exceptions;
using App.Services;
using FluentAssertions;

namespace Bank.Test;

public class AccountServiceTests
{
    [Theory]
    [InlineData(AccountStatus.Active, AccountStatus.Frozen)]
    [InlineData(AccountStatus.Frozen, AccountStatus.Active)]
    public void ValidateStatusTransition_Valid_DoesNotThrow(AccountStatus from, AccountStatus to)
    {
        Action act = () => typeof(IAccountService)
            .GetMethod("ValidateAccountStatusTransition", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [from, to]);

        act.Should().NotThrow();
    }

    [Fact]
    public void ValidateStatusTransition_Invalid_Throws()
    {
        Action act = () => typeof(IAccountService)
            .GetMethod("ValidateAccountStatusTransition", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [AccountStatus.Closed, AccountStatus.Active]);

        act.Should()
            .Throw<BusinessRuleException>()
            .WithMessage($"Invalid status transition from {AccountStatus.Closed} to {AccountStatus.Active}")
            ;
    }
}