using App.Accounts;

namespace App.Requests;

public class AccountCreationRequest
{
    public AccountType Type { get; set; }
    public string Owner { get; set; } = null!;
    public decimal InitialBalance { get; set; }
    public string? GroupName { get; set; } = null;
    public decimal? OverdraftLimit { get; set; } = null;
    public decimal? LoanAmount { get; set; } = null;
    public decimal? MonthlyPayment { get; set; } = null;
}