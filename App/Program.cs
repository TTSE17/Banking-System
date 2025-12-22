using App.DependencyInjections;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddGeneralDependencyInjection()
    .AddRepositoryDependencyInjection()
    .AddIdentityDependencyInjection()
    .AddAuthenticationDependencyInjection(builder.Configuration)
    ;

var app = builder.Build();

app.UseExceptionHandler();

// app.UseHsts();

app.UseHttpsRedirection();

app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();

app.UseOutputCache();

app.MapControllers();

app.UseResponseCompression();

app.UseSwaggerUI(opt => opt.SwaggerEndpoint("/openapi/v1.json", "Complaint Management System 1.0"));


app.Run();