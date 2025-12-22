namespace App.Interest;

public class CompoundInterestStrategy(CompoundingFrequency frequency = CompoundingFrequency.Monthly) : IInterestStrategy
{
    public decimal CalculateInterest(decimal principal, decimal rate, DateTime startDate, DateTime endDate)
    {
        var years = (endDate - startDate).TotalDays / 365.0;

        var n = (int)frequency;

        // Compound interest formula: A = P(1 + r/n)^(nt)
        // var interest = principal * (decimal)Math.Pow(1 + (double)rate / n, n * years) - principal;
        var interest = principal * (decimal)Math.Pow(1 + (double)rate / n, n * years);

        return Math.Round(interest, 3);
    }
}

public enum CompoundingFrequency
{
    Daily = 365,
    Monthly = 12,
    Quarterly = 4,
    SemiAnnually = 2,
    Annually = 1
}