namespace App.Notifications;

public class SmsNotifier : INotificationObserver
{
    private readonly string _phoneNumber;

    public SmsNotifier(string phoneNumber)
    {
        _phoneNumber = phoneNumber;
    }

    public void Update(int accountId, string message)
    {
        Console.WriteLine($"Sending SMS ({_phoneNumber}) to account {accountId}: {message}");
    }
}