using App.Exceptions;

namespace App.Accounts;

public class LoanAccount : Account
{
    public decimal LoanAmount { get; set; }

    public decimal MonthlyPayment { get; set; }

    public LoanAccount()
    {
        Type = AccountType.Loan;
    }


    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        throw new BusinessRuleException("You cannot withdraw more money than your balance.",400);
    }

    public override decimal GetBalance() => Balance;
}