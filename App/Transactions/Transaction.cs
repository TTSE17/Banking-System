using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App.Accounts;
using App.Data;

namespace App.Transactions;

public class Transaction
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int BaseAccountId { get; set; }
    [ForeignKey(nameof(BaseAccountId))] public Account BaseAccount { get; set; } = null!;

    public int? ToAccountId { get; set; }
    [ForeignKey(nameof(ToAccountId))] public Account ToAccount { get; set; } = null!;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

    [StringLength(33)] public string? ApprovedBy { get; set; }

    public DateTime Timestamp { get; } = DateTime.UtcNow;
}