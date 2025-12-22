namespace App.Interest;

public interface IInterestStrategy
{
    // P is the Principal (initial amount)
    decimal CalculateInterest(decimal principal, decimal rate,  DateTime startDate, DateTime endDate);
}