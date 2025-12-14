using App.Accounts;
using App.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Repositories;

public class AccountRepository(AppDbContext context)
{
    public async Task<Account?> GetByIdAsync(int id)
    {
        var accountComposite = await GetCompositeWithChildrenAsync(id);

        if (accountComposite != null)
            return accountComposite;

        return await context.Accounts.AsNoTracking()
            // .Include(a => a.ParentAccount)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Account?> GetByAccountNumberAsync(int accountNumber)
    {
        return await context.Accounts
            // .Include(a => a.ParentAccount)
            .FirstOrDefaultAsync(a => a.Id == accountNumber);
    }

    public async Task<List<Account>> GetAllAsync()
    {
        return await context.Accounts.AsNoTracking()
            // .Include(a => a.ParentAccount)
            .ToListAsync();
    }

    public async Task<List<Account>> GetByHolderNameAsync(string holderName)
    {
        return await context.Accounts
            .Where(a => a.Owner.Contains(holderName))
            .Include(a => a.ParentAccount)
            .ToListAsync();
    }

    public async Task<AccountComposite?> GetCompositeWithChildrenAsync(int compositeId)
    {
        return await context.AccountComposites.AsNoTracking()
            .Where(c => c.Id == compositeId)
            .Include(c => c.Accounts)
            // .ThenInclude(child => child.ParentAccount)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Account>> GetChildAccountsAsync(int parentId)
    {
        return await context.Accounts
            .Where(a => a.ParentAccountId == parentId)
            .ToListAsync();
    }

    public async Task<Account> CreateAsync(Account account)
    {
        context.Accounts.Add(account);
        await context.SaveChangesAsync();
        return account;
    }

    public async Task UpdateAsync(Account account)
    {
        // context.Entry(account).State = EntityState.Modified;

        context.Accounts.Update(account);

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var account = await GetByIdAsync(id);

        if (account != null)
        {
            // If it's a composite, remove children's parent reference first
            if (account is AccountComposite composite)
            {
                foreach (var child in composite.Accounts.ToList())
                {
                    child.ParentAccountId = null;
                }
            }

            context.Accounts.Remove(account);

            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> AccountNumberExistsAsync(int accountNumber)
    {
        return await context.Accounts
            .AnyAsync(a => a.Id == accountNumber);
    }

    public async Task AddChildAccountAsync(int parentId, Account account)
    {
        var parent = await GetCompositeWithChildrenAsync(parentId);

        if (parent == null)
            throw new ArgumentException($"Composite account with ID {parentId} not found");

        parent.AddAccount(account);

        await context.SaveChangesAsync();
    }

    public async Task RemoveChildAccountAsync(int parentId, int childId)
    {
        var parent = await GetCompositeWithChildrenAsync(parentId);
        if (parent == null)
            throw new ArgumentException($"Composite account with ID {parentId} not found");

        var child = parent.Accounts.FirstOrDefault(c => c.Id == childId);
        if (child == null)
            throw new ArgumentException($"Child account with ID {childId} not found in parent");

        parent.RemoveAccount(child);
        await context.SaveChangesAsync();
    }

    public async Task<decimal> GetTotalBalanceForCompositeAsync(int compositeId)
    {
        var composite = await GetCompositeWithChildrenAsync(compositeId);

        if (composite == null)
            throw new ArgumentException($"Composite account with ID {compositeId} not found");

        return composite.GetBalance();
    }

    public async Task<List<Account>> GetAllLeafAccountsAsync()
    {
        return await context.Accounts.AsNoTracking()
            .Where(a => a.Type != AccountType.Group)
            .ToListAsync();
    }

    public async Task<List<AccountComposite>> GetAllCompositesAsync()
    {
        return await context.AccountComposites
            .Include(c => c.Accounts)
            .ToListAsync();
    }
}