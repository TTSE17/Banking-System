using App.Accounts;
using Microsoft.EntityFrameworkCore;

namespace App.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts { get; set; }

    public DbSet<AccountComposite> AccountComposites { get; set; }

    public DbSet<SavingAccount> SavingAccounts { get; set; }

    public DbSet<LoanAccount> LoanAccounts { get; set; }

    public DbSet<CheckingAccount> CheckingAccounts { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}