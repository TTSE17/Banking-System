using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using App.Accounts;
using App.Payments;

namespace App.Dto;

public class AccountCreationRequest
{
    [EnumDataType(typeof(AccountType), ErrorMessage = "Invalid Account Type")]

    public AccountType Type { get; set; }

    [JsonIgnore] public int UserId { get; set; }
    public decimal InitialBalance { get; set; }
    public string? GroupName { get; set; } = null;
    public decimal? OverdraftLimit { get; set; } = null;
    public decimal? LoanAmount { get; set; } = null;
    public decimal? MonthlyPayment { get; set; } = null;
}