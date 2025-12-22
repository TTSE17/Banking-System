using App.Accounts;

namespace App.Transactions;

public class ManagerApprovalHandler : ApprovalHandler
{
    private const decimal ManagerApprovalLimit = 5000000;

    public override bool ProcessTransaction(Transaction transaction)
    {
        if (transaction.Amount > ManagerApprovalLimit)
            return NextHandler?.ProcessTransaction(transaction) ?? false;

        transaction.Status = TransactionStatus.Approved;

        transaction.ApprovedBy = "Manager handler";

        return true;
    }
}