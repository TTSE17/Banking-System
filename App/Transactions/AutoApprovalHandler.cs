using App.Accounts;

namespace App.Transactions;

public class AutoApprovalHandler : ApprovalHandler
{
    private const decimal AutoApprovalLimit = 550000;

    public override bool ProcessTransaction(Transaction transaction)
    {
        if (transaction.Amount > AutoApprovalLimit)
            return NextHandler?.ProcessTransaction(transaction) ?? false;

        transaction.Status = TransactionStatus.Approved;

        transaction.ApprovedBy = "Auto-Approval";

        return true;
    }
}