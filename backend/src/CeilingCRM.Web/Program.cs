using CeilingCRM.Application.Abstractions.Data;
using CeilingCRM.Infrastructure.Postgres;

var builder = WebApplication.CreateBuilder(args);

var postgresConnectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

builder.Services.AddSingleton<IDbConnectionFactory>(
    new NpgsqlConnectionFactory(postgresConnectionString));
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "CeilingCRM.Web", status = "running" }));
app.MapHealthChecks("/health");

app.Run();
