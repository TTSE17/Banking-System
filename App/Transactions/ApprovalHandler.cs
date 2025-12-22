using App.Accounts;

namespace App.Transactions;

public abstract class ApprovalHandler
{
    protected ApprovalHandler? NextHandler;

    public void SetNextHandler(ApprovalHandler handler)
    {
        NextHandler = handler;
    }

    public abstract bool ProcessTransaction(Transaction transaction);
}