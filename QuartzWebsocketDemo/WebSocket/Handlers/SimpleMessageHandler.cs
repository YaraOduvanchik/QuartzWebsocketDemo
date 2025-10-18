using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;

namespace QuartzWebsocketDemo.WebSocket.Handlers;

public class SimpleMessageHandler : IMessageHandler<ResponseMessage>
{
    private readonly ILogger<SimpleMessageHandler> _logger;

    public SimpleMessageHandler(ILogger<SimpleMessageHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(ResponseMessage message, CancellationToken ct)
    {
        _logger.LogInformation("Получено сообщение: {Text}", message.Text);
        await Task.CompletedTask;
    }
}
