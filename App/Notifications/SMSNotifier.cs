namespace App.Notifications;

public class SmsNotifier : INotificationObserver
{
    private readonly string _phoneNumber;

    public SmsNotifier(string phoneNumber)
    {
        _phoneNumber = phoneNumber;
    }

    public void Update(string message)
    {
        Console.WriteLine($"Sending SMS to {_phoneNumber}: {message}");
        // Actual SMS sending logic would go here
    }
}