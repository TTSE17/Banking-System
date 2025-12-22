using App.Data;
using Microsoft.AspNetCore.Identity;

namespace App.DependencyInjections;

public static class IdentityDependencyInjection
{
    public static IServiceCollection AddIdentityDependencyInjection(this IServiceCollection services)
    {
        services
            .AddIdentity<User, IdentityRole<int>>
            (
                opt =>
                {
                    opt.Password.RequireDigit = false;
                    opt.Password.RequireLowercase = false;
                    opt.Password.RequireUppercase = false;
                    opt.Password.RequireNonAlphanumeric = false;
                    // opt.Password.RequiredUniqueChars = 5;
                    opt.Password.RequiredLength = 7;

                    opt.User.AllowedUserNameCharacters =
                        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ ";

                    opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(15);
                    opt.Lockout.MaxFailedAccessAttempts = 3;
                    opt.Lockout.AllowedForNewUsers = true;

                    opt.User.RequireUniqueEmail = true;

                    opt.SignIn.RequireConfirmedEmail = false;
                }
            )
            // This method registers UserStore and RoleStore, allowing Identity to interact with the database for user authentication.
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();


        return services;
    }
}