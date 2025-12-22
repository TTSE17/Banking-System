namespace App.Interest;

public class SimpleInterestStrategy : IInterestStrategy
{
    public decimal CalculateInterest(decimal principal, decimal rate, DateTime startDate, DateTime endDate)
    {
        var years = (endDate - startDate).TotalDays / 365.0;

        // P × R × T
        var interest = principal * rate * (decimal)years;

        return Math.Round(interest, 3);
    }
}