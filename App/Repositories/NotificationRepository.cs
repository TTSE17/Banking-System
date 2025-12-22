using App.Data;
using App.Exceptions;
using App.Notifications;
using Microsoft.EntityFrameworkCore;

namespace App.Repositories;

public interface INotificationRepository
{
    Task Add(int accountId, NotifierType notifierType);

    Task Remove(int accountId, NotifierType notifierType);

    Task<List<NotifierType>> GetNotifierTypes(int accountId);
}

public class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task Add(int accountId, NotifierType notifierType)
    {
        var isAccountExists = await context.Accounts.AsNoTracking().AnyAsync(a => a.Id == accountId);

        if (!isAccountExists)
            throw new BusinessRuleException("Account does not exist", 404);

        var isExists = await context.AccountNotifiers
            .AnyAsync(a => a.AccountId == accountId && a.Type == notifierType);

        if (isExists)
            throw new BusinessRuleException("Account Notifier does exist", 400);

        var accountNotifier = new AccountNotifier
        {
            AccountId = accountId,
            Type = notifierType
        };

        await context.AccountNotifiers.AddAsync(accountNotifier);
        await context.SaveChangesAsync();
    }

    public async Task Remove(int accountId, NotifierType notifierType)
    {
        var accountNotifier = await context.AccountNotifiers
            .FirstOrDefaultAsync(a => a.AccountId == accountId && a.Type == notifierType);

        if (accountNotifier == null)
            throw new BusinessRuleException("Account Notifier does not exist", 404);

        context.AccountNotifiers.Remove(accountNotifier);
        await context.SaveChangesAsync();
    }

    public async Task<List<NotifierType>> GetNotifierTypes(int accountId)
    {
        var notifierTypes = await context.AccountNotifiers.AsNoTracking()
            .Where(n => n.AccountId == accountId)
            .Select(n => n.Type)
            .ToListAsync();

        return notifierTypes;
    }
}