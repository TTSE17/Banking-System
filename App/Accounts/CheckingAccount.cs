using App.Exceptions;

namespace App.Accounts;

public class CheckingAccount : Account
{
    public decimal OverdraftLimit { get; set; }

    public CheckingAccount()
    {
        Type = AccountType.Checking;
    }
    
    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance - Math.Abs(amount) < -OverdraftLimit)
            throw new BusinessRuleException("Exceeds overdraft limit",400);

        Balance -= Math.Abs(amount);
    }

    public override decimal GetBalance() => Balance;
}