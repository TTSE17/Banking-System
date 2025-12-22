using App.Data;
using App.Transactions;
using Microsoft.EntityFrameworkCore;

namespace App.Repositories;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<List<Transaction>> GetByAccountAsync(int accountNumber);
}

public class TransactionRepository(AppDbContext context) : ITransactionRepository
{
    public async Task AddAsync(Transaction transaction)
    {
        context.Transactions.Add(transaction);

        await context.SaveChangesAsync();
    }

    public async Task<List<Transaction>> GetByAccountAsync(int accountNumber)
    {
        var transactions = await context.Transactions.AsNoTracking()
            .Where(t => t.BaseAccountId == accountNumber).ToListAsync();

        return transactions;
    }
}