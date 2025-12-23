using App.Exceptions;
using App.Notifications;
using App.Services;

namespace App.Facades;

public class NotificationFacade(INotificationService notificationService, IAccountService accountService)
{
    public async Task AddNotifier(int userId, int accountId, NotifierType notifierType)
    {
        await EnsureAccountOwnership(userId, accountId);

        await notificationService.Add(accountId, notifierType);
    }

    public async Task RemoveNotifier(int userId, int accountId, NotifierType notifierType)
    {
        await EnsureAccountOwnership(userId, accountId);

        await notificationService.Remove(accountId, notifierType);
    }

    private async Task EnsureAccountOwnership(int userId, int accountId)
    {
        if (!await accountService.IsAccountForUserAsync(userId, accountId))
            throw new BusinessRuleException("Access Denied", 403);
    }
}