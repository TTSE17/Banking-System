namespace App.Interest;

public class CompoundInterestStrategy : IInterestStrategy
{
    public decimal CalculateInterest(decimal principal, decimal rate, TimeSpan timePeriod)
    {
        double years = timePeriod.TotalDays / 365.0;
        
        int n = 12; // Compounded monthly
        
        return principal * (decimal)Math.Pow(1 + (double)rate / n, n * years) - principal;
    }
}