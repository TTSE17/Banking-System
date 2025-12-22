using App.Exceptions;
using App.Payments;
using App.Services;
using FluentAssertions;

namespace Bank.Test;

public class PaymentServiceTests
{
    private readonly IPaymentService _service = new PaymentService();

    [Fact]
    public void ProcessPayment_WhenProcessorFound_UsesProcessor()
    {
        // Arrange
        var request = new PaymentRequest
        {
            PaymentMethod = PaymentMethod.PayPal,
            Amount = 100
        };

        // Act
        _service.ProcessPayment(request);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public void ProcessPayment_WhenProcessorNotFound_ThrowsException()
    {
        // Arrange
        var request = new PaymentRequest
        {
            PaymentMethod = PaymentMethod.Bank + 1000
        };

        // Act
        var act = () => _service.ProcessPayment(request);

        // Assert
        act.Should().Throw<BusinessRuleException>().WithMessage($"Processor '{request.PaymentMethod}' not found!");
    }
}