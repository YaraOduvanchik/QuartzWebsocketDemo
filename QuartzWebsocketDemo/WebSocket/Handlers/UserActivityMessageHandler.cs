using System.Text.Json;
using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;

namespace QuartzWebsocketDemo.WebSocket.Handlers;

public class UserActivityMessageHandler : IMessageHandler<ResponseMessage>
{
    private readonly ILogger<UserActivityMessageHandler> _logger;

    public UserActivityMessageHandler(ILogger<UserActivityMessageHandler> logger)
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
                typeProperty.GetString() != "user_activity")
                return;

            var userActivityMessage = JsonSerializer.Deserialize<UserActivityMessage>(message.Text);
            if (userActivityMessage == null)
            {
                _logger.LogWarning("Не удалось десериализовать UserActivityMessage: {Text}", message.Text);
                return;
            }

            _logger.LogInformation("👤 Получена активность пользователя: UserId={UserId}, Action={Action}, Time={Timestamp}",
                userActivityMessage.UserId, userActivityMessage.Action, userActivityMessage.Timestamp);

            foreach (var detail in userActivityMessage.Details)
            {
                _logger.LogDebug("  📋 {Key}: {Value}", detail.Key, detail.Value);
            }

            await ProcessUserActivity(userActivityMessage, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки UserActivity сообщения: {Message}", ex.Message);
        }
    }

    private async Task ProcessUserActivity(UserActivityMessage message, CancellationToken ct)
    {
        switch (message.Action.ToLowerInvariant())
        {
            case "login":
                _logger.LogInformation("🔐 Пользователь {UserId} вошел в систему", message.UserId);
                break;
            case "logout":
                _logger.LogInformation("🚪 Пользователь {UserId} вышел из системы", message.UserId);
                break;
            case "purchase":
                _logger.LogInformation("💳 Пользователь {UserId} совершил покупку", message.UserId);
                break;
            case "view_item":
                _logger.LogInformation("👁️ Пользователь {UserId} просматривает товар", message.UserId);
                break;
            case "add_to_cart":
                _logger.LogInformation("🛒 Пользователь {UserId} добавил товар в корзину", message.UserId);
                break;
            default:
                _logger.LogInformation("❓ Неизвестное действие {Action} от пользователя {UserId}",
                    message.Action, message.UserId);
                break;
        }

        await Task.CompletedTask;
    }
}
