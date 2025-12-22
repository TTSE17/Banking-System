using App.Accounts;
using App.Data;
using App.Dto;
using App.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace App.Factories;

public class AccountFactory(AppDbContext context)
{
    // Simple Factory
    public async Task<Account> CreateAccount(AccountCreationRequest request)
    {
        var initialBalance = request.InitialBalance;

        var userId = request.UserId;

        if (!await context.Users.AsNoTracking().AnyAsync(u => u.Id == userId))
            throw new BusinessRuleException("User does not exist", 404);

        return request.Type switch
        {
            AccountType.Savings => new SavingAccount
            {
                UserId = userId,
                Balance = initialBalance,
            },

            AccountType.Checking => new CheckingAccount
            {
                UserId = userId,
                Balance = initialBalance,
                OverdraftLimit = request.OverdraftLimit ?? 0,
            },

            AccountType.Loan => new LoanAccount
            {
                UserId = userId,
                Balance = initialBalance,
                MonthlyPayment = request.MonthlyPayment ?? 0,
                LoanAmount = request.LoanAmount ?? 0
            },

            AccountType.Group => new AccountComposite
            {
                UserId = userId,
                Balance = initialBalance,
                GroupName = request.GroupName,
            },

            _ => throw new BusinessRuleException("Invalid account type", 400)
        };
    }
}