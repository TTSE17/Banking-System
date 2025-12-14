using System.ComponentModel.DataAnnotations;

namespace App.Requests;

public class TransferRequest
{
    [Required] public int ToAccountId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
}