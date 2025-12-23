using App.Exceptions;
using App.Payments;

namespace App.Services;

public interface IPaymentService
{
    void ProcessPayment(PaymentRequest request);
}

public class PaymentService : IPaymentService
{
    private readonly List<IPaymentProcessor> _processors = [];

    public PaymentService()
    {
        _processors.Add(new PayPalAdapter("222-33-111-123"));
        _processors.Add(new StripeAdapter("312-321-3212-456"));
        _processors.Add(new LegacyBankAdapter());
    }

    public void ProcessPayment(PaymentRequest request)
    {
        var method = request.PaymentMethod.ToString();
        
        var processor = _processors.FirstOrDefault(p =>
            p.GetProcessorName().Equals(method, StringComparison.OrdinalIgnoreCase));

        if (processor == null)
        {
            throw new BusinessRuleException($"Processor '{method}' not found!", 404);
        }

        processor.ProcessPayment(request);
    }
}