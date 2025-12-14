using App.Accounts;
using App.Exceptions;
using App.Requests;

namespace App.Services;

public class AccountFactory
{
    public static Account CreateAccount(AccountCreationRequest request)
    {
        var initialBalance = request.InitialBalance;

        var owner = request.Owner;

        return request.Type switch
        {
            AccountType.Savings => new SavingAccount
            {
                Owner = owner,
                Balance = initialBalance,
            },

            AccountType.Checking => new CheckingAccount
            {
                Owner = owner,
                Balance = initialBalance,
                OverdraftLimit = request.OverdraftLimit ?? 0,
            },

            AccountType.Loan => new LoanAccount
            {
                Owner = owner,
                Balance = initialBalance,
                MonthlyPayment = request.MonthlyPayment ?? 0,
                LoanAmount = request.LoanAmount ?? 0
            },

            AccountType.Group => new AccountComposite
            {
                Owner = owner,
                Balance = initialBalance,
                GroupName = request.GroupName,
            },

            _ => throw new BusinessRuleException("Invalid account type", 400)
        };
    }
}