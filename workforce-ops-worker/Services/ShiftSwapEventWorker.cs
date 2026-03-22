using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using workforce_ops_worker.Configuration;
using workforce_ops_worker.Models;

namespace workforce_ops_worker.Services;

public sealed class ShiftSwapEventWorker(
    IOptions<RabbitMqOptions> options,
    MongoAuditTrailWriter auditTrailWriter,
    ILogger<ShiftSwapEventWorker> logger) : BackgroundService
{
    private readonly RabbitMqOptions settings = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!settings.Enabled)
        {
            logger.LogInformation("RabbitMQ worker is disabled.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = settings.HostName,
                    Port = settings.Port,
                    UserName = settings.UserName,
                    Password = settings.Password,
                    ClientProvidedName = "workforce-ops-worker"
                };

                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await channel.QueueDeclareAsync(
                    queue: settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" },
                    cancellationToken: stoppingToken);

                logger.LogInformation("Listening for shift swap events on queue {QueueName}.", settings.QueueName);

                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = await channel.BasicGetAsync(
                        queue: settings.QueueName,
                        autoAck: false,
                        cancellationToken: stoppingToken);

                    if (result is null)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                        continue;
                    }

                    var payload = Encoding.UTF8.GetString(result.Body.ToArray());
                    var message = JsonSerializer.Deserialize<ShiftSwapEventMessage>(payload);

                    if (message is not null)
                    {
                        await auditTrailWriter.AppendWorkerEntryAsync(message, stoppingToken);
                        logger.LogInformation(
                            "Processed event {EventType} for shift swap {ShiftSwapId}.",
                            message.EventType,
                            message.ShiftSwapId);
                    }

                    await channel.BasicAckAsync(result.DeliveryTag, false, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Worker loop failed. Retrying RabbitMQ connection in 5 seconds.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
