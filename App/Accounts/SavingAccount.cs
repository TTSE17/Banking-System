using App.Exceptions;

namespace App.Accounts;

public class SavingAccount : Account
{
    public SavingAccount()
    {
        Type = AccountType.Savings;
    }

    public override void Deposit(decimal amount)
    {
        if (Status != AccountStatus.Active)
            throw new BusinessRuleException("Accounts is not active", 400);

        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        if (Status != AccountStatus.Active)
            throw new BusinessRuleException("Accounts is not active", 400);

        if (Balance < Math.Abs(amount))
            throw new BusinessRuleException("Insufficient funds", 400);

        Balance -= Math.Abs(amount);
    }

    public override decimal GetBalance() => Balance;
}