using App.Accounts;
using App.Exceptions;
using App.Repositories;
using App.Requests;

namespace App.Services;

public class AccountService(AccountRepository accountRepository)
{
    public async Task<Account> CreateAccountAsync(AccountCreationRequest request)
    {
        var account = AccountFactory.CreateAccount(request);

        return await accountRepository.CreateAsync(account);

        // LogTransaction(accountNumber, "ACCOUNT_CREATED", initialBalance, initialBalance);
    }

    public async Task<Account?> GetAccountAsync(int accountNumber)
    {
        var account = await accountRepository.GetByIdAsync(accountNumber);

        return account;
    }

    public async Task<AccountComposite?> GetCompositeWithChildrenAsync(int id)
    {
        var composite = await accountRepository.GetCompositeWithChildrenAsync(id);

        return composite;
    }

    public async Task UpdateAccountAsync(int id, UpdateAccountRequest request)
    {
        var owner = request.Owner;
        var groupName = request.GroupName;

        var account = await GetAccountAsync(id);

        if (account == null)
            throw new BusinessRuleException("Account not found", StatusCodes.Status404NotFound);

        if (!string.IsNullOrEmpty(owner))
            account.Owner = owner;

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

    public async Task DepositAsync(int accountId, decimal amount)
    {
        var account = await GetAccountAsync(accountId);

        if (account == null)
            throw new BusinessRuleException("Account not found", StatusCodes.Status404NotFound);

        account.Deposit(amount);

        await accountRepository.UpdateAsync(account);
    }

    public async Task WithdrawAsync(int accountId, decimal amount)
    {
        var account = await GetAccountAsync(accountId);

        if (account != null)
        {
            account.Withdraw(amount);

            await accountRepository.UpdateAsync(account);
        }
    }

    public async Task TransferAsync(int fromAccountId, int toAccountId, decimal amount)
    {
        if (amount <= 0)
            throw new BusinessRuleException("Transfer amount must be positive", StatusCodes.Status400BadRequest);

        var fromAccount = await GetAccountAsync(fromAccountId);

        var toAccount = await GetAccountAsync(toAccountId);

        if (fromAccount == null)
            throw new BusinessRuleException($"Account {fromAccountId} does not exist", StatusCodes.Status404NotFound);

        if (toAccount == null)
            throw new BusinessRuleException($"Account {toAccountId} does not exist", StatusCodes.Status404NotFound);

        fromAccount.Withdraw(amount);

        toAccount.Deposit(amount);

        await accountRepository.UpdateAsync(fromAccount);

        await accountRepository.UpdateAsync(toAccount);
    }

    public async Task<List<Account>> GetAllAccountsAsync()
    {
        return await accountRepository.GetAllAsync();
    }

    public async Task<List<Account>> GetAccountsByHolderAsync(string holderName)
    {
        return await accountRepository.GetByHolderNameAsync(holderName);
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
}