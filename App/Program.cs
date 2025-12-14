using System.Text.Json.Serialization;
using App.Data;
using App.Exceptions;
using App.Repositories;
using App.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter() // Converts enumeration values to and from strings.
    );
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite("Data Source = app.db", b => b.MigrationsAssembly("App"));
});

builder.Services.AddOpenApi();


builder.Services.AddProblemDetails(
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

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<AccountRepository>();

builder.Services.AddScoped<AccountService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Project API V1");

        options.EnableDeepLinking();

        options.DisplayRequestDuration();

        options.EnableFilter();
    });
}

app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();

app.Run();