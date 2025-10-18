using System.Text.Json;
using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;

namespace QuartzWebsocketDemo.WebSocket.Handlers;

public class PingMessageHandler : IMessageHandler<ResponseMessage>
{
    private readonly ILogger<PingMessageHandler> _logger;

    public PingMessageHandler(ILogger<PingMessageHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleAsync(ResponseMessage message, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(message.Text) || !message.Text.StartsWith("{"))
            return Task.CompletedTask;

        try
        {
            var jsonDocument = JsonDocument.Parse(message.Text);
            if (!jsonDocument.RootElement.TryGetProperty("type", out var typeProperty) ||
                typeProperty.GetString() != "ping")
                return Task.CompletedTask;

            var pingMessage = JsonSerializer.Deserialize<PingMessage>(message.Text);
            if (pingMessage == null)
            {
                _logger.LogWarning("Не удалось десериализовать PingMessage: {Text}", message.Text);
                return Task.CompletedTask;
            }

            _logger.LogInformation("🔔 Получено Ping сообщение: ID={Id}, Sequence={Sequence}, Message='{Message}', Time={Timestamp}",
                pingMessage.Id, pingMessage.Sequence, pingMessage.Message, pingMessage.Timestamp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки Ping сообщения: {Message}", ex.Message);
        }

        return Task.CompletedTask;
    }
}
