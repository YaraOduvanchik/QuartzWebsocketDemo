namespace QuartzWebsocketDemo.Shared.WebSocket;

public interface IMessageHandler<TMessage>
{
    Task HandleAsync(TMessage message, CancellationToken ct);
}
