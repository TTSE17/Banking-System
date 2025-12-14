namespace App.Transactions;

public class AutoApprovalHandler(decimal autoApprovalLimit) : ApprovalHandler
{
    public override bool ProcessTransaction(Transaction transaction)
    {
        if (transaction.Amount > autoApprovalLimit) return NextHandler?.ProcessTransaction(transaction) ?? false;
        
        transaction.Status = TransactionStatus.Approved;
        
        transaction.ApprovedBy = "System";
        
        Console.WriteLine($"Transaction auto-approved: {transaction.Id}");
        
        return true;

    }
}