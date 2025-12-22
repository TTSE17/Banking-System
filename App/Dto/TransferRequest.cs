using System.ComponentModel.DataAnnotations;
using App.Payments;

namespace App.Dto;

public class TransferRequest
{
    [Required] public int ToAccountId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Invalid Payment Method")]

    public PaymentMethod PaymentMethod { get; set; }
}