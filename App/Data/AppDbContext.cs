using App.Accounts;
using App.Transactions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, IdentityRole<int>, int>(options)
{
    public new DbSet<User> Users { get; set; }

    public DbSet<Account> Accounts { get; set; }

    public DbSet<AccountComposite> AccountComposites { get; set; }

    public DbSet<SavingAccount> SavingAccounts { get; set; }

    public DbSet<LoanAccount> LoanAccounts { get; set; }

    public DbSet<CheckingAccount> CheckingAccounts { get; set; }

    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<AccountNotifier> AccountNotifiers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Account>(op => op.Navigation(o => o.User).AutoInclude());
    }
}