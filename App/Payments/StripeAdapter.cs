namespace App.Payments;

public class StripeAdapter(string secretKey) : IPaymentProcessor
{
    private readonly StripeService _stripe = new();

    public void ProcessPayment(PaymentRequest request)
    {
        request.Amount *= 100; // Cents

        var cardToken = $"card_{request.UserName}";

        _stripe.ChargeCard(secretKey, cardToken, request);
    }

    public string GetProcessorName() => "Stripe";
}

public class StripeService
{
    public void ChargeCard(string secretKey, string cardToken, PaymentRequest request)
    {
        var amount = request.Amount;
        var userName = request.UserName;
        var paymentId = request.PaymentId;
        var timestamp = request.Timestamp;
        var baseAccountId = request.BaseAccountId;
        var toAccountId = request.ToAccountId;

        Console.WriteLine($"Payment Id: {paymentId}");
        Console.WriteLine($"Stripe: Charging {secretKey} , Card Token {cardToken} , Username: {userName}");
        Console.WriteLine($"Stripe: Account Id: {baseAccountId}");
        if (toAccountId != null)
            Console.WriteLine($"Stripe: To Account Id: {toAccountId}");
        Console.WriteLine($"Stripe: Amount {amount}");
        Console.WriteLine($"Stripe: Timestamp {timestamp}");
    }
}