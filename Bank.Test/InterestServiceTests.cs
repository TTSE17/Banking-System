using App.Accounts;
using App.Services;

namespace Bank.Test;

public class InterestServiceTests
{
    private readonly InterestService _service = new();

    [Fact]
    public void CalculateAccountInterest_SavingsAccount_UsesSimpleInterest()
    {
        // Arrange
        var account = new SavingAccount
        {
            Type = AccountType.Savings,
            Balance = 10_000m,
            CreatedAt = new DateTime(2021, 1, 1)
        };

        var expectedYears = (DateTime.Now - account.CreatedAt).TotalDays / 365.0;

        // interest = balance * rate * years
        var expectedInterest = account.Balance * 0.02m * (decimal)expectedYears;

        // Act
        var result = _service.CalculateAccountInterest(account);

        // Assert
        Assert.Equal(Math.Round(expectedInterest, 3), Math.Round(result, 3));
    }

    [Fact]
    public void CalculateAccountInterest_CheckingAccount_UsesCompoundInterest()
    {
        // Arrange
        var account = new CheckingAccount
        {
            Type = AccountType.Checking,
            Balance = 5000m,
            CreatedAt = new DateTime(2021, 1, 1),
            OverdraftLimit = 50000
        };

        // A = P(1 + r)^t → interest = A - P
        var years = (DateTime.Now - account.CreatedAt).TotalDays / 365.0;

        // P(1 + r/n)^(nt)
        var expectedInterest = account.Balance * (decimal)Math.Pow(1 + 0.01 / 12, 12 * years);

        // Act
        var result = _service.CalculateAccountInterest(account);

        // Assert
        // result.Should().BeApproximately(expectedInterest, 0.01m);
        Assert.Equal(Math.Round(expectedInterest, 3), Math.Round(result, 3));
    }

    [Fact]
    public void CalculateAccountInterest_LoanAccount_UsesCompoundInterest_WithHigherRate()
    {
        // Arrange
        var account = new LoanAccount()
        {
            Type = AccountType.Loan,
            Balance = 20_000m,
            CreatedAt = new DateTime(2025, 1, 1),
            LoanAmount = 50000,
            MonthlyPayment = 100m
        };

        // A = P(1 + r)^t → interest = A - P
        var years = (DateTime.Now - account.CreatedAt).TotalDays / 365.0;

        // P(1 + r/n)^(nt)
        var expectedInterest = account.Balance * (decimal)Math.Pow(1 + 0.05 / 12, 12 * years);

        // Act
        var result = _service.CalculateAccountInterest(account);

        // Assert
        // result.Should().BeApproximately(expectedInterest, 0.01m);
        Assert.Equal(Math.Round(expectedInterest, 3), Math.Round(result, 3));
    }

    [Fact]
    public void CalculateAccountInterest_GroupAccount_UsesDefaultRate()
    {
        // Arrange
        var account = new AccountComposite
        {
            Type = AccountType.Group,
            Balance = 8_000m,
            CreatedAt = new DateTime(2024, 1, 1)
        };

        var expectedYears = (DateTime.Now - account.CreatedAt).TotalDays / 365.0;

        decimal expectedInterest = account.Balance * 0.025m * (decimal)expectedYears;

        // Act
        var result = _service.CalculateAccountInterest(account);

        // Assert
        Assert.Equal(Math.Round(expectedInterest, 3), Math.Round(result, 3));
    }
}