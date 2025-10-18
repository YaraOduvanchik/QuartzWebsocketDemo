using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;

namespace QuartzWebsocketDemo.WebSocket;

public class WebSocketClientService : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(10);
    private readonly IWebSocketConnector<string, ResponseMessage> _connector;
    private readonly IEnumerable<IMessageHandler<ResponseMessage>> _handlers;
    private readonly ILogger<WebSocketClientService> _logger;

    public WebSocketClientService(
        IWebSocketConnector<string, ResponseMessage> connector,
        IEnumerable<IMessageHandler<ResponseMessage>> handlers,
        ILogger<WebSocketClientService> logger)
    {
        _connector = connector;
        _handlers = handlers;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(RetryDelay);

        do
        {
            try
            {
                await _connector.ConnectAsync(stoppingToken);
                _logger.LogInformation("WebSocket подключен");

                using var subscription = _connector.MessageStream
                    .Subscribe(async msg => await ProcessMessage(msg, stoppingToken));

                await _connector.Finished;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WebSocketClientService: Ошибка подключения, повторная попытка... {Message}", ex.Message);
                await Task.Delay(WebSocketConstants.ReconnectInterval, stoppingToken);
            }
            finally
            {
                _connector.ResetFinished();
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ProcessMessage(ResponseMessage msg, CancellationToken ct)
    {
        foreach (var handler in _handlers)
        {
            try
            {
                await handler.HandleAsync(msg, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка обработки сообщения в {HandlerType}", handler.GetType().Name);
            }
        }
    }
}
