using App.Accounts;
using App.Exceptions;
using App.Notifications;
using App.Repositories;

namespace App.Services;

public interface INotificationService
{
    Task Add(int accountId, NotifierType notifierType);

    Task Remove(int accountId, NotifierType notifierType);

    INotificationObserver GetObserver(Account account, NotifierType notifierType);

    Task<List<NotifierType>> GetNotifierTypes(int accountId);
}

public class NotificationService(INotificationRepository notificationRepository, IAccountRepository accountRepository)
    : INotificationService
{
    public async Task Add(int accountId, NotifierType notifierType)
    {
        var account = await accountRepository.GetByIdAsync(accountId);

        if (account == null)
            throw new BusinessRuleException("Account not found", 404);

        var observer = GetObserver(account, notifierType);

        account.NotificationSubject.Attach(observer);

        await notificationRepository.Add(account.Id, notifierType);
    }

    public async Task Remove(int accountId, NotifierType notifierType)
    {
        var account = await accountRepository.GetByIdAsync(accountId);

        if (account == null)
            throw new BusinessRuleException("Account not found", 404);

        var observer = GetObserver(account, notifierType);

        account.NotificationSubject.Detach(observer);

        await notificationRepository.Remove(account.Id, notifierType);
    }

    public INotificationObserver GetObserver(Account account, NotifierType notifierType)
    {
        var email = account.User.Email!;

        var phone = account.User.PhoneNumber!;

        return notifierType switch
        {
            NotifierType.Email => new EmailNotifier(email),

            NotifierType.Sms => new SmsNotifier(phone),

            _ => throw new BusinessRuleException("Unknown NotifierType", 400)
        };
    }

    public async Task<List<NotifierType>> GetNotifierTypes(int accountId)
    {
        return await notificationRepository.GetNotifierTypes(accountId);
    }
}