using System.ComponentModel.DataAnnotations.Schema;
using App.Data;
using App.Notifications;

namespace App.Accounts;

public abstract class Account
{
    public int Id { get; set; }

    public AccountType Type { get; set; }

    public decimal Balance { get; set; }

    public int UserId { get; set; }
    [ForeignKey("UserId")] public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public AccountStatus Status { get; set; } = AccountStatus.Active;

    // Composite pattern properties
    public int? ParentAccountId { get; set; }

    [ForeignKey(nameof(ParentAccountId))] public AccountComposite? ParentAccount { get; set; }

    public NotificationSubject NotificationSubject = new();

    public abstract void Deposit(decimal amount);

    public abstract void Withdraw(decimal amount);

    public abstract decimal GetBalance();
}