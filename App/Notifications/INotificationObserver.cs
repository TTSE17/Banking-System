namespace App.Notifications;

public interface INotificationObserver
{
    void Update(string message);
}