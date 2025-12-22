using App.Payments;
using App.Repositories;
using App.Transactions;

namespace App.Services;

public interface ITransactionService
{
    Task<bool> ProcessTransaction(Transaction transaction, PaymentMethod paymentMethod);

    Task<List<Transaction>> GetAllTransactions(int accountId);
}

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly AutoApprovalHandler _autoApprovalHandler;
    private readonly IPaymentService _paymentService;
    private readonly IUserService _userService;

    public TransactionService(ITransactionRepository transactionRepository, IPaymentService paymentService,
        IUserService userService)
    {
        _transactionRepository = transactionRepository;

        _paymentService = paymentService;
        _userService = userService;

        _autoApprovalHandler = new AutoApprovalHandler();

        _autoApprovalHandler.SetNextHandler(new ManagerApprovalHandler());
    }

    public async Task<bool> ProcessTransaction(Transaction transaction, PaymentMethod paymentMethod)
    {
        // _logger.LogInformation($"Processing transaction {transaction.Id} for amount {transaction.Amount:C}");

        var isSuccess = _autoApprovalHandler.ProcessTransaction(transaction);

        if (!isSuccess)
            return false;

        await _transactionRepository.AddAsync(transaction);

        var userName = _userService.GetUserName(transaction.UserId);

        var paymentRequest = new PaymentRequest
        {
            Amount = transaction.Amount,
            PaymentMethod = paymentMethod,
            ToAccountId = transaction.ToAccountId,
            BaseAccountId = transaction.BaseAccountId,
            UserName = userName
        };

        _paymentService.ProcessPayment(paymentRequest);

        // _logger.LogInformation($"Transaction {transaction.Id} processed: {(result.IsApproved ? "APPROVED" : "REJECTED")}");


        return isSuccess;
    }

    public async Task<List<Transaction>> GetAllTransactions(int accountId)
    {
        var transactions = await _transactionRepository.GetByAccountAsync(accountId);

        return transactions;
    }
}