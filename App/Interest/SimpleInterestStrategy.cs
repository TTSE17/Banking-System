namespace App.Interest;

public class SimpleInterestStrategy : IInterestStrategy
{
    public decimal CalculateInterest(decimal principal, decimal rate, TimeSpan timePeriod)
    {
        var years = timePeriod.TotalDays / 365.0;
        
        return principal * rate * (decimal)years;
    }
}