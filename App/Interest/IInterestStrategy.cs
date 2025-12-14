namespace App.Interest;

public interface IInterestStrategy
{
    decimal CalculateInterest(decimal principal, decimal rate, TimeSpan timePeriod);
}