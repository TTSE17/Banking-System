namespace App.Notifications;

public class NotificationSubject
{
    private readonly List<INotificationObserver> _observers = [];

    public void Attach(INotificationObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Detach(INotificationObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int accountId, string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(accountId, message);
        }
    }
}