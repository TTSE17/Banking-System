namespace App.Notifications;

public class EmailNotifier : INotificationObserver
{
    private readonly string _email;

    public EmailNotifier(string email)
    {
        _email = email;
    }

    public void Update(int accountId, string message)
    {
        Console.WriteLine($"Sending EMAIL ({_email}) to account {accountId}: {message}");
    }
}