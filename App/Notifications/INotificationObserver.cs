namespace App.Notifications;

public interface INotificationObserver
{
    void Update(int accountId, string message);
}