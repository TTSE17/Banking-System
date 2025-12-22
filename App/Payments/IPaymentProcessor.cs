namespace App.Payments;

// Target Interface - What our system expects
public interface IPaymentProcessor
{
    void ProcessPayment(PaymentRequest request);

    public string GetProcessorName();
}