using App.Accounts;
using App.Interest;

namespace App.Services;

public interface IInterestService
{
    decimal CalculateAccountInterest(Account account);

    // decimal GetInterestRateForAccount(AccountType type);
}

public class InterestService : IInterestService
{
    private readonly InterestContext _interestContext = new(new SimpleInterestStrategy());

    public decimal CalculateAccountInterest(Account account)
    {
        var rate = GetInterestRateForAccount(account.Type);

        var interest = _interestContext.CalculateInterest(account.Balance, rate, account.CreatedAt, DateTime.Now);

        return interest;
    }

    private decimal GetInterestRateForAccount(AccountType type)
    {
        switch (type)
        {
            case AccountType.Savings:
                _interestContext.SetStrategy(new SimpleInterestStrategy());
                return 0.02m; // 2%

            case AccountType.Checking:
                _interestContext.SetStrategy(new CompoundInterestStrategy());
                return 0.01m; // 1%

            case AccountType.Loan:
                _interestContext.SetStrategy(new CompoundInterestStrategy());
                return 0.05m; // 5%

            case AccountType.Group:
            default:
                _interestContext.SetStrategy(new SimpleInterestStrategy());
                return 0.025m; // 2.5% default
        }
    }
}