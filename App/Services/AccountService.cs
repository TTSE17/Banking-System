using App.Accounts;
using App.Data;
using App.Dto;
using App.Exceptions;
using App.Factories;
using App.Notifications;
using App.Repositories;
using App.Transactions;

namespace App.Services;

public interface IAccountService
{
    Task<bool> IsAccountForUserAsync(int userId, int accountId);

    Task<Account> CreateAccountAsync(AccountCreationRequest request);

    Task<Account?> GetAccountAsync(int accountNumber);

    Task<AccountComposite?> GetCompositeWithChildrenAsync(int id);

    Task UpdateAccountAsync(int id, UpdateAccountRequest request);

    Task DeleteAccountAsync(int id);

    Task AddChildToCompositeAsync(int compositeId, int childAccountId);

    Task RemoveChildFromCompositeAsync(int compositeId, int childAccountId);

    Task<decimal> GetAccountBalance(int accountNumber);

    Task DepositAsync(int accountId, DepositWithdrawRequest request);

    Task WithdrawAsync(int accountId, DepositWithdrawRequest request);

    Task TransferAsync(int fromAccountId, int toAccountId, TransferRequest request);

    Task<List<Account>> GetAllAccountsAsync();

    Task<decimal> GetInterest(int accountNumber);

    Task<List<Account>> GetLeafAccountsAsync();
}

public class AccountService(
    IAccountRepository accountRepository,
    AccountFactory accountFactory,
    ITransactionService transactionService,
    IInterestService interestService,
    INotificationService notificationService,
    AppDbContext context) : IAccountService
{
    private static void ValidateAccountStatusTransition(AccountStatus currentStatus, AccountStatus newStatus)
    {
        var validTransitions = new Dictionary<AccountStatus, List<AccountStatus>>
        {
            { AccountStatus.Active, [AccountStatus.Frozen, AccountStatus.Suspended, AccountStatus.Closed] },
            { AccountStatus.Frozen, [AccountStatus.Active, AccountStatus.Closed] },
            { AccountStatus.Suspended, [AccountStatus.Active, AccountStatus.Closed] },
            { AccountStatus.Closed, [] }
        };

        if (!validTransitions[currentStatus].Contains(newStatus))
            throw new BusinessRuleException($"Invalid status transition from {currentStatus} to {newStatus}",
                StatusCodes.Status409Conflict);
    }

    public async Task<bool> IsAccountForUserAsync(int userId, int accountId)
    {
        return await accountRepository.IsAccountForUser(accountId, userId);
    }

    public async Task<Account> CreateAccountAsync(AccountCreationRequest request)
    {
        var account = await accountFactory.CreateAccount(request);

        return await accountRepository.CreateAsync(account);

        // LogTransaction(accountNumber, "ACCOUNT_CREATED", initialBalance, initialBalance);
    }

    public async Task<Account?> GetAccountAsync(int accountNumber)
    {
        var account = await accountRepository.GetByIdAsync(accountNumber);

        if (account != null)
        {
            var notifierTypes = await notificationService.GetNotifierTypes(accountNumber);

            account.NotificationSubject = new NotificationSubject();

            foreach (var notifierType in notifierTypes)
            {
                var observer = notificationService.GetObserver(account, notifierType);

                account.NotificationSubject.Attach(observer);
            }
        }

        return account;
    }

    public async Task<AccountComposite?> GetCompositeWithChildrenAsync(int id)
    {
        var composite = await accountRepository.GetCompositeWithChildrenAsync(id);

        return composite;
    }

    public async Task UpdateAccountAsync(int id, UpdateAccountRequest request)
    {
        var groupName = request.GroupName;

        var account = await GetAccountAsync(id);

        if (account == null)
            throw new BusinessRuleException("Account not found", StatusCodes.Status404NotFound);

        // if (!string.IsNullOrEmpty(owner))
        //     account.Owner = owner;

        if (!string.IsNullOrEmpty(groupName))
        {
            if (account is AccountComposite accountComposite)
                accountComposite.GroupName = groupName;
        }

        await accountRepository.UpdateAsync(account);
    }

    public async Task DeleteAccountAsync(int id)
    {
        await accountRepository.DeleteAsync(id);
    }

    public async Task AddChildToCompositeAsync(int compositeId, int childAccountId)
    {
        var childAccount = await GetAccountAsync(childAccountId);

        var composite = await GetCompositeWithChildrenAsync(compositeId);

        if (composite is null)
            throw new BusinessRuleException($"Account with id {compositeId} not found", StatusCodes.Status404NotFound);

        if (childAccount is AccountComposite)
        {
            // Check for circular reference
            // if (childComposite.GetAllAccountsFlat().Any(a => a.Id == compositeId))
            throw new BusinessRuleException("Circular reference detected", StatusCodes.Status409Conflict);
        }

        if (childAccount == null)
            throw new BusinessRuleException($"Account {childAccountId} not found", StatusCodes.Status404NotFound);

        composite.AddAccount(childAccount);

        await accountRepository.UpdateAsync(composite);
    }

    public async Task RemoveChildFromCompositeAsync(int compositeId, int childAccountId)
    {
        var composite = await GetCompositeWithChildrenAsync(compositeId);

        if (composite is null)
            throw new BusinessRuleException($"Composite {compositeId} not found", StatusCodes.Status404NotFound);

        var childAccount = composite.Accounts.FirstOrDefault(c => c.Id == childAccountId);

        if (childAccount == null)
            throw new BusinessRuleException($"Account {childAccountId} not found", StatusCodes.Status404NotFound);

        composite.RemoveAccount(childAccount);

        await accountRepository.UpdateAsync(childAccount);
    }

    public async Task<decimal> GetAccountBalance(int accountNumber)
    {
        var account = await accountRepository.GetByIdAsync(accountNumber);

        if (account is null)
            throw new BusinessRuleException($"Account {accountNumber} not found", StatusCodes.Status404NotFound);

        return account.GetBalance();
    }

    public async Task DepositAsync(int accountId, DepositWithdrawRequest request)
    {
        await using var tran = await context.Database.BeginTransactionAsync();

        var amount = request.Amount;

        try
        {
            var account = await GetAccountAsync(accountId);

            if (account == null)
                throw new BusinessRuleException("Account not found", StatusCodes.Status404NotFound);

            var transaction = new Transaction
            {
                BaseAccountId = accountId,
                Type = TransactionType.Deposit,
                Amount = request.Amount,
                UserId = account.UserId
            };

            var isSuccess = await transactionService.ProcessTransaction(transaction, request.PaymentMethod);

            if (!isSuccess)
                throw new BusinessRuleException("Transaction Exceed Limit", StatusCodes.Status400BadRequest);

            account.Deposit(amount);

            await accountRepository.UpdateAsync(account);

            account.NotificationSubject.Notify(accountId, $"Deposit: {amount:C}. New balance: {account.Balance:C}");

            await tran.CommitAsync();
        }
        catch (Exception ex)
        {
            await tran.RollbackAsync();

            // _logger.LogError(ex, $"Failed to deposit {amount} to account {accountNumber}");

            throw;
        }
    }

    public async Task WithdrawAsync(int accountId, DepositWithdrawRequest request)
    {
        await using var tran = await context.Database.BeginTransactionAsync();

        var amount = request.Amount;

        try
        {
            var account = await GetAccountAsync(accountId);

            if (account == null)
                throw new BusinessRuleException("Account not found", StatusCodes.Status404NotFound);

            var transaction = new Transaction
            {
                BaseAccountId = accountId,
                Type = TransactionType.Withdrawal,
                Amount = amount,
                UserId = account.UserId
            };

            var isSuccess = await transactionService.ProcessTransaction(transaction, request.PaymentMethod);

            if (!isSuccess)
                throw new BusinessRuleException("Transaction Exceed Limit", StatusCodes.Status400BadRequest);

            account.Withdraw(amount);

            await accountRepository.UpdateAsync(account);

            account.NotificationSubject.Notify(accountId, $"Withdrawal: {amount:C}. Remaining: {account.Balance:C}");

            await tran.CommitAsync();
        }
        catch (Exception ex)
        {
            await tran.RollbackAsync();

            // _logger.LogError(ex, $"Failed to deposit {amount} to account {accountNumber}");

            throw;
        }
    }

    public async Task TransferAsync(int fromAccountId, int toAccountId, TransferRequest request)
    {
        await using var tran = await context.Database.BeginTransactionAsync();

        var amount = request.Amount;

        try
        {
            if (amount <= 0)
                throw new BusinessRuleException("Transfer amount must be positive", StatusCodes.Status400BadRequest);

            var fromAccount = await GetAccountAsync(fromAccountId);

            var toAccount = await GetAccountAsync(toAccountId);

            if (fromAccount == null)
                throw new BusinessRuleException($"Account {fromAccountId} does not exist",
                    StatusCodes.Status404NotFound);

            if (toAccount == null)
                throw new BusinessRuleException($"Account {toAccountId} does not exist", StatusCodes.Status404NotFound);

            var transaction = new Transaction
            {
                BaseAccountId = fromAccountId,
                ToAccountId = toAccountId,
                Type = TransactionType.Transfer,
                Amount = amount,
                UserId = fromAccount.UserId
            };

            var isSuccess = await transactionService.ProcessTransaction(transaction, request.PaymentMethod);

            if (!isSuccess)
                throw new BusinessRuleException("Transaction Exceed Limit", StatusCodes.Status400BadRequest);

            fromAccount.Withdraw(amount);

            toAccount.Deposit(amount);

            await accountRepository.UpdateAsync(fromAccount);

            await accountRepository.UpdateAsync(toAccount);

            await tran.CommitAsync();
        }
        catch (Exception e)
        {
            await tran.RollbackAsync();

            throw;
        }
    }

    public async Task<List<Account>> GetAllAccountsAsync()
    {
        return await accountRepository.GetAllAsync();
    }

    public async Task<decimal> GetInterest(int accountNumber)
    {
        var account = await GetAccountAsync(accountNumber);

        if (account is null)
            throw new BusinessRuleException($"Account with ID {accountNumber} not found", 404);

        return interestService.CalculateAccountInterest(account);
    }

    public async Task<List<Account>> GetLeafAccountsAsync()
    {
        return await accountRepository.GetAllLeafAccountsAsync();
    }

    public async Task<List<AccountComposite>> GetCompositesAsync()
    {
        return await accountRepository.GetAllCompositesAsync();
    }

    public async Task UpdateAccountStatus(int accountNumber, AccountStatus status)
    {
        var account = await GetAccountAsync(accountNumber);

        if (account is null)
            throw new BusinessRuleException($"Account with ID {accountNumber} not found",
                StatusCodes.Status404NotFound);

        ValidateAccountStatusTransition(account.Status, status);

        account.Status = status;

        // LogTransaction(accountNumber, "STATUS_CHANGED", 0, account.Balance, $"{oldStatus} -> {status}");
    }

    public async Task<AccountStatus> GetAccountStatus(int accountNumber)
    {
        var account = await GetAccountAsync(accountNumber);

        if (account is null)
            throw new BusinessRuleException($"Account with ID {accountNumber} not found",
                StatusCodes.Status404NotFound);

        return account.Status;
    }
}