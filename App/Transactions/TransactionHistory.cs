namespace App.Transactions;

public class TransactionHistory
{
    public int Id { get; set; }
    public int AccountNumber { get; set; }
    public string TransactionType { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string Description { get; set; } = null!;
    public DateTime Timestamp { get; set; }
}
//
// private void LogTransaction(int accountNumber, string transactionType,
//     decimal amount, decimal newBalance, string description = "")
// {
//     // var transaction = new TransactionHistory
//     // {
//     //     Id = int.Newint(),
//     //     AccountNumber = accountNumber,
//     //     TransactionType = transactionType,
//     //     Amount = amount,
//     //     PreviousBalance = newBalance - amount,
//     //     NewBalance = newBalance,
//     //     Description = description,
//     //     Timestamp = DateTime.UtcNow
//     // };
//     //
//     // _transactionHistory.Add(transaction);
// }