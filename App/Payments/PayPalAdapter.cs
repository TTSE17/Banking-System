namespace App.Payments;

public class PayPalAdapter(string apiKey) : IPaymentProcessor
{
    private readonly PayPalService _paypal = new();

    public void ProcessPayment(PaymentRequest request)
    {
        _paypal.MakePayment(apiKey, request);
    }

    public string GetProcessorName() => "PayPal";
}

public class PayPalService
{
    public void MakePayment(string apiKey, PaymentRequest request)
    {
        var amount = request.Amount;
        var userName = request.UserName;
        var paymentId = request.PaymentId;
        var timestamp = request.Timestamp;
        var baseAccountId = request.BaseAccountId;
        var toAccountId = request.ToAccountId;

        Console.WriteLine($"Payment Id: {paymentId}");
        Console.WriteLine($"PayPal: Charging {apiKey} , Username: {userName}");
        Console.WriteLine($"PayPal: Account Id: {baseAccountId}");
        if (toAccountId != null)
            Console.WriteLine($"PayPal: To Account Id: {toAccountId}");
        Console.WriteLine($"PayPal: Amount {amount}");
        Console.WriteLine($"PayPal: Timestamp {timestamp}");
    }
}