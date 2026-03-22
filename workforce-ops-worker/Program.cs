using workforce_ops_worker.Configuration;
using workforce_ops_worker.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection(MongoOptions.SectionName));
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
builder.Services.AddSingleton<MongoAuditTrailWriter>();
builder.Services.AddHostedService<ShiftSwapEventWorker>();

var host = builder.Build();
host.Run();
