namespace App.Payments;

public class PaymentRequest
{
    public Guid PaymentId { get; set; } = Guid.NewGuid();

    public int BaseAccountId { get; set; }

    public int? ToAccountId { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string UserName { get; set; } = string.Empty;

    public DateTime Timestamp { get; } = DateTime.Now;
}