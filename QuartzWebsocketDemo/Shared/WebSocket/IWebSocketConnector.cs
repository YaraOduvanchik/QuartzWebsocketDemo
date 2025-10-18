namespace QuartzWebsocketDemo.Shared.WebSocket;

public interface IWebSocketConnector<TSend, TReceive> : IDisposable
{
    Task Finished { get; }
    void ResetFinished();
    Task ConnectAsync(CancellationToken ct);
    Task DisconnectAsync(string reason, CancellationToken ct);
    Task SendAsync(TSend message, CancellationToken ct);
    IObservable<TReceive> MessageStream { get; }
}
