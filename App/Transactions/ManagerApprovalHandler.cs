namespace App.Transactions;

public class ManagerApprovalHandler(string managerId) : ApprovalHandler
{
    public override bool ProcessTransaction(Transaction transaction)
    {
        // In real implementation, this would involve manager UI/notification

        Console.WriteLine($"Transaction {transaction.Id} requires manager approval");

        transaction.Status = TransactionStatus.Approved;

        transaction.ApprovedBy = managerId;

        return true;
    }
}