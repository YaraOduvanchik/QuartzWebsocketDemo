using System.Reactive.Subjects;
using System.Reactive.Linq;
using Websocket.Client;
using QuartzWebsocketDemo.Shared.WebSocket;
using ResponseMessage = QuartzWebsocketDemo.WebSocket.Models.ResponseMessage;
using System.Net.WebSockets;

namespace QuartzWebsocketDemo.WebSocket;

public class WebSocketConnector : IWebSocketConnector<string, ResponseMessage>
{
    private IDisposable? _disconnectionSubscription;
    private IWebsocketClient? _client;
    private TaskCompletionSource _finishedTcs = new();
    private readonly ILogger<WebSocketConnector> _logger;
    private readonly Subject<ResponseMessage> _customMessages = new();

    public IObservable<ResponseMessage> MessageStream =>
        Observable.Merge(
            _client != null
                ? _client.MessageReceived.Select(msg => new ResponseMessage(msg.Text, msg.Binary))
                : Observable.Empty<ResponseMessage>(),
            _customMessages.AsObservable()
        );

    public Task Finished => _finishedTcs.Task;

    public WebSocketConnector(ILogger<WebSocketConnector> logger)
    {
        _logger = logger;
    }

    public void ResetFinished()
    {
        _finishedTcs = new TaskCompletionSource();
        Dispose();
    }

    public async Task ConnectAsync(CancellationToken ct)
    {
        try
        {
            var url = new Uri("ws://localhost:5027/ws");

            _client = new WebsocketClient(url, () => new ClientWebSocket());

            _disconnectionSubscription = _client.DisconnectionHappened.Subscribe(info =>
            {
                _logger.LogWarning("WebSocket отключен: {Type}", info.Type);
                _finishedTcs.TrySetResult();
            });

            await _client.Start();
            _logger.LogInformation("WebSocket подключен к {Url}", url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка подключения к WebSocket");
            _finishedTcs.TrySetResult();
        }
    }

    public Task SendAsync(string message, CancellationToken ct)
    {
        if (_client?.IsRunning == true)
            return _client.SendInstant(message);

        return Task.CompletedTask;
    }

    public Task DisconnectAsync(string reason, CancellationToken ct)
    {
        return _client?.Stop(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, reason) ?? Task.CompletedTask;
    }

    public void Dispose()
    {
        _disconnectionSubscription?.Dispose();
        _client?.Dispose();
        _customMessages?.Dispose();
    }
}
