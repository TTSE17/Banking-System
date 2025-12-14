namespace App.Notifications;

public class EmailNotifier : INotificationObserver
{
    private readonly string _email;

    public EmailNotifier(string email)
    {
        _email = email;
    }

    public void Update(string message)
    {
        Console.WriteLine($"Sending email to {_email}: {message}");
        // Actual email sending logic would go here
    }
}