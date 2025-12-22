using App.Accounts;
using App.Notifications;

namespace App.Data;

public class AccountNotifier
{
    public int Id { get; set; }

    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public NotifierType Type { get; set; }
}