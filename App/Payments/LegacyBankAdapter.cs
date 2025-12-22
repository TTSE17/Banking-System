namespace App.Payments;

public class LegacyBankAdapter : IPaymentProcessor
{
    private readonly LegacyBankSystem _legacyBank = new();

    public void ProcessPayment(PaymentRequest request)
    {
        const string currency = "USD";

        _legacyBank.InitiateWireTransfer(currency, request);
    }

    public string GetProcessorName() => "Bank";
}

public class LegacyBankSystem
{
    public void InitiateWireTransfer(string currency, PaymentRequest request)
    {
        var amount = request.Amount.ToString("F2");
        var userName = request.UserName;
        var paymentId = request.PaymentId;
        var timestamp = request.Timestamp;
        var baseAccountId = request.BaseAccountId;
        var toAccountId = request.ToAccountId;

        Console.WriteLine($"Payment Id: {paymentId}");
        Console.WriteLine($"Bank System: Username: {userName}");
        Console.WriteLine($"Bank System: Account Id: {baseAccountId}");
        if (toAccountId != null)
            Console.WriteLine($"Bank System: To Account Id: {toAccountId}");
        Console.WriteLine($"Bank System: Amount {amount}{currency}");
        Console.WriteLine($"Bank System: Timestamp {timestamp}");
    }
}