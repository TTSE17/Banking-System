namespace App.Interest;

public class InterestContext(IInterestStrategy strategy)
{
    private IInterestStrategy _strategy = strategy;

    public void SetStrategy(IInterestStrategy strategy)
    {
        _strategy = strategy;
    }

    public decimal CalculateInterest(decimal principal, decimal rate, DateTime startDate, DateTime endDate)
    {
        return _strategy.CalculateInterest(principal, rate, startDate, endDate);
    }
}