using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationService.API.Hubs;
using System.Threading;
using System.Threading.Tasks;

namespace NotificationService.API
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly ILogger<KafkaConsumer> _logger;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IConfiguration _configuration;

        public KafkaConsumer(
            ILogger<KafkaConsumer> logger,
            IHubContext<NotificationHub> hubContext,
            IConfiguration configuration)
        {
            _logger = logger;
            _hubContext = hubContext;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _configuration["Kafka:BootstrapServers"],
                GroupId = _configuration["Kafka:GroupId"] ?? "notification-service",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            consumer.Subscribe(_configuration["Kafka:Topic"] ?? "notifications");

            _logger.LogInformation("KafkaConsumer started. Listening for messages...");

            try
            {
                // Получает сообщения и отправляет их всем клиентам
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = consumer.Consume(stoppingToken);
                        if (result?.Message != null)
                        {
                            _logger.LogInformation("Message received: {Message}", result.Message.Value);
                            await _hubContext.Clients.All.SendAsync("ReceiveMessage", result.Message.Value, stoppingToken);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("KafkaConsumer stopping...");
            }
            finally
            {
                consumer.Close();
            }
        }
    }
}