using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using workforce_ops_api.Configuration;
using workforce_ops_api.Data;
using workforce_ops_api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection(MongoOptions.SectionName));
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));

var databaseProvider = builder.Configuration["DatabaseProvider"] ?? "InMemory";
var postgresConnection = builder.Configuration.GetConnectionString("Postgres");

builder.Services.AddDbContext<WorkforceOpsDbContext>(options =>
{
    if (string.Equals(databaseProvider, "Postgres", StringComparison.OrdinalIgnoreCase)
        && !string.IsNullOrWhiteSpace(postgresConnection))
    {
        options.UseNpgsql(postgresConnection);
        return;
    }

    options.UseInMemoryDatabase("workforce-ops-mvp");
});

builder.Services.AddSingleton<IAuditTrailRepository, AuditTrailRepository>();
builder.Services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();
builder.Services.AddHealthChecks()
    .AddCheck<ConfigurationHealthCheck>("mvp_configuration");

builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseCors("web");
app.UseHttpMetrics();

app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions());
app.MapMetrics("/metrics");

using (var scope = app.Services.CreateScope())
{
    await DemoDataSeeder.SeedAsync(scope.ServiceProvider);
}

app.Run();
