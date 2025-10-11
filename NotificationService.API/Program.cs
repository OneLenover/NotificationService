using NotificationService.API.Hubs;
using NotificationService.API;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Регистрация SignalR
        builder.Services.AddSignalR();

        builder.Services.AddHostedService<KafkaConsumer>();

        var app = builder.Build();

        app.MapHub<NotificationHub>("/ws/notifications");

        app.Run();
    }
}
