using System.IO.Compression;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using App.Data;
using App.Exceptions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;

namespace App.DependencyInjections;

public static class GeneralRegistrationDependencyInjection
{
    public static IServiceCollection AddGeneralDependencyInjection(this IServiceCollection services)
    {
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter() // Converts enumeration values to and from strings.
            );
        });

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
        });

        services.AddProblemDetails(
            options =>
            {
                options.CustomizeProblemDetails = context =>
                {
                    context.ProblemDetails.Instance =
                        $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";

                    context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
                };
            }
        );

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite("Data Source=app.db",
                b => b.MigrationsAssembly(nameof(App)));
        });

        #region Ccompression Data

        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.MimeTypes =
            [
                "application/json",
                "text/plain",
                "text/html",
                "application/xml"
            ];
        });

        services.Configure<BrotliCompressionProviderOptions>(options => { options.Level = CompressionLevel.Fastest; });

        #endregion

        #region Caching

        services.AddMemoryCache(options => options.SizeLimit = 100);

        services.AddOutputCache(options =>
        {
            options.DefaultExpirationTimeSpan = TimeSpan.FromMinutes(2);

            options.MaximumBodySize = 64 * 1024;

            options.SizeLimit = 100 * 1024 * 1024; // 100 mb

            options.AddBasePolicy(cachePolicyBuilder => cachePolicyBuilder.Cache());

            options.AddPolicy("AuthCache", OutputCacheWithAuthPolicy.Instance);
        });

        #endregion

        #region Rate Limiting

        services.AddRateLimiter(options =>
        {
            options.AddPolicy("IpPolicy", context =>
            {
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                return RateLimitPartition.GetSlidingWindowLimiter(ip, _ => new SlidingWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = 4,
                    SegmentsPerWindow = 4,
                    QueueLimit = 0
                });
            });

            options.AddSlidingWindowLimiter("LowLimiting", limiterOptions =>
            {
                limiterOptions.Window = TimeSpan.FromMinutes(1);
                limiterOptions.PermitLimit = 100;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 10;
                limiterOptions.SegmentsPerWindow = 6;
                limiterOptions.AutoReplenishment = true;
            });

            options.AddSlidingWindowLimiter("HighLimiting", limiterOptions =>
            {
                limiterOptions.Window = TimeSpan.FromMinutes(1);
                limiterOptions.PermitLimit = 50;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 5;
                limiterOptions.SegmentsPerWindow = 6;
                limiterOptions.AutoReplenishment = true;
            });

            options.AddTokenBucketLimiter("TokenBucket", limiterOptions =>
            {
                limiterOptions.TokenLimit = 5;
                limiterOptions.TokensPerPeriod = 1;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 1;
                limiterOptions.ReplenishmentPeriod = TimeSpan.FromSeconds(15);
            });
        });

        #endregion


        return services;
    }
}