using System.Text.Json;
using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;

namespace QuartzWebsocketDemo.WebSocket.Handlers;

public class SystemStatusMessageHandler : IMessageHandler<ResponseMessage>
{
    private readonly ILogger<SystemStatusMessageHandler> _logger;

    public SystemStatusMessageHandler(ILogger<SystemStatusMessageHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(ResponseMessage message, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(message.Text) || !message.Text.StartsWith("{"))
            return;

        try
        {
            var jsonDocument = JsonDocument.Parse(message.Text);
            if (!jsonDocument.RootElement.TryGetProperty("type", out var typeProperty) ||
                typeProperty.GetString() != "system_status")
                return;

            var systemStatusMessage = JsonSerializer.Deserialize<SystemStatusMessage>(message.Text);
            if (systemStatusMessage == null)
            {
                _logger.LogWarning("Не удалось десериализовать SystemStatusMessage: {Text}", message.Text);
                return;
            }

            _logger.LogInformation("🖥️ Получен статус системы: Status={Status}, CPU={CpuUsage}%, Memory={MemoryUsage}MB, Connections={Connections}, Time={Timestamp}",
                systemStatusMessage.Status,
                systemStatusMessage.CpuUsage,
                systemStatusMessage.MemoryUsage / (1024 * 1024),
                systemStatusMessage.ActiveConnections,
                systemStatusMessage.Timestamp);

            await ProcessSystemStatus(systemStatusMessage, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки SystemStatus сообщения: {Message}", ex.Message);
        }
    }

    private async Task ProcessSystemStatus(SystemStatusMessage message, CancellationToken ct)
    {
        if (message.Status == "warning")
        {
            _logger.LogWarning("⚠️ Система в состоянии предупреждения!");
        }

        if (message.CpuUsage > 80)
        {
            _logger.LogWarning("🔥 Высокая загрузка CPU: {CpuUsage}%", message.CpuUsage);
        }

        if (message.MemoryUsage > (6 * 1024 * 1024))
        {
            _logger.LogWarning("💾 Высокое потребление памяти: {MemoryUsage}MB", message.MemoryUsage / (1024 * 1024));
        }

        if (message.ActiveConnections > 100)
        {
            _logger.LogWarning("🌐 Много активных подключений: {Connections}", message.ActiveConnections);
        }

        if (message.Status == "healthy" && message.CpuUsage < 50 && message.MemoryUsage < 4 * 1024 * 1024)
        {
            _logger.LogInformation("✅ Система работает нормально");
        }

        await Task.CompletedTask;
    }
}
