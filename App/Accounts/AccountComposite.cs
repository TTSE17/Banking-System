using System.ComponentModel.DataAnnotations;
using App.Exceptions;

namespace App.Accounts;

public class AccountComposite : Account
{
    [StringLength(33)] public string? GroupName { get; set; }

    public List<Account> Accounts { get; set; } = [];

    public AccountComposite()
    {
        Type = AccountType.Group;
    }

    public void AddAccount(Account account)
    {
        if (account.Id == Id)
            throw new BusinessRuleException("Cannot add account to itself",400);

        Accounts.Add(account);

        account.ParentAccountId = Id;
    }

    public void RemoveAccount(Account account)
    {
        Accounts.Remove(account);

        account.ParentAccountId = null;
        account.ParentAccount = null;
    }

    public override void Deposit(decimal amount)
    {
        throw new BusinessRuleException("Cannot deposit to account group directly", 400);
    }

    public override void Withdraw(decimal amount)
    {
        throw new BusinessRuleException("Cannot withdraw from account group directly", 400);
    }

    public override decimal GetBalance()
    {
        return Accounts.Sum(account => account.GetBalance());
    }

    public int GetAccountCount() => Accounts.Count;
}