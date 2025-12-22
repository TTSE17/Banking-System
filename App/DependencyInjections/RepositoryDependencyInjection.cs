using App.Factories;
using App.Repositories;
using App.Services;

namespace App.DependencyInjections
{
    public static class RepositoryDependencyInjection
    {
        public static IServiceCollection AddRepositoryDependencyInjection(this IServiceCollection services)
        {
            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IAccountRepository, AccountRepository>();

            services.AddScoped<AccountFactory>();

            services.AddScoped<IAccountService, AccountService>();

            services.AddScoped<ITokenService, TokenService>();

            services.AddScoped<ITransactionRepository, TransactionRepository>();

            services.AddScoped<ITransactionService, TransactionService>();

            services.AddScoped<IInterestService, InterestService>();

            services.AddScoped<INotificationRepository, NotificationRepository>();

            services.AddScoped<INotificationService, NotificationService>();

            services.AddScoped<IPaymentService, PaymentService>();

            return services;
        }
    }
}