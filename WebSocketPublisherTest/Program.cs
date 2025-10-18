using Fleck;
using WebSocketPublisherTest.Models;

namespace WebSocketPublisherTest;

/// <summary>
/// Просто тестовый веб сокет сервер, за место каких то внешних сервисов
/// </summary>
class Program
{
    private static readonly List<IWebSocketConnection> _sockets = new();
    private static readonly Random _random = new();
    private static int _pingSequence = 0;

    static async Task Main(string[] args)
    {
        Console.WriteLine("Запуск WebSocket Publisher Server...");

        var server = new WebSocketServer("ws://0.0.0.0:5027");

        server.Start(socket =>
        {
            socket.OnOpen = () =>
            {
                _sockets.Add(socket);
                Console.WriteLine($"WebSocket подключен: {socket.ConnectionInfo.Id}");
            };

            socket.OnClose = () =>
            {
                _sockets.Remove(socket);
                Console.WriteLine($"WebSocket отключен: {socket.ConnectionInfo.Id}");
            };

            socket.OnMessage = message =>
            {
                Console.WriteLine($"Получено сообщение: {message}");
            };
        });

        Console.WriteLine("WebSocket сервер запущен на ws://0.0.0.0:5027");
        Console.WriteLine("Нажмите Ctrl+C для остановки...");

        _ = Task.Run(PublishMessages);

        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            Console.WriteLine("\nОстановка сервера...");
            server.Dispose();
            Environment.Exit(0);
        };

        while (true)
        {
            await Task.Delay(1000);
        }
    }

    private static async Task PublishMessages()
    {
        while (true)
        {
            try
            {
                if (_sockets.Count > 0)
                {
                    await SendPingMessage();
                    await Task.Delay(TimeSpan.FromSeconds(2));

                    await SendUserActivityMessage();
                    await Task.Delay(TimeSpan.FromSeconds(2));

                    await SendSystemStatusMessage();
                    await Task.Delay(TimeSpan.FromSeconds(2));
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(1));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при публикации сообщений: {ex.Message}");
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        }
    }

    private static async Task SendPingMessage()
    {
        var pingMessage = new PingMessage
        {
            Sequence = ++_pingSequence,
            Message = $"Ping #{_pingSequence} from server"
        };

        var jsonMessage = System.Text.Json.JsonSerializer.Serialize(pingMessage, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });

        await BroadcastMessage(jsonMessage);
        Console.WriteLine($"Отправлено Ping сообщение #{_pingSequence} для {_sockets.Count} подключений");
    }

    private static async Task SendUserActivityMessage()
    {
        var actions = new[] { "login", "logout", "purchase", "view_item", "add_to_cart" };
        var action = actions[_random.Next(actions.Length)];

        var userActivityMessage = new UserActivityMessage
        {
            UserId = $"user_{_random.Next(1000, 9999)}",
            Action = action,
            Details = new Dictionary<string, object>
            {
                ["sessionId"] = Guid.NewGuid().ToString(),
                ["ipAddress"] = $"192.168.1.{_random.Next(1, 255)}",
                ["userAgent"] = "WebSocketClient/1.0",
                ["timestamp"] = DateTime.UtcNow
            }
        };

        var jsonMessage = System.Text.Json.JsonSerializer.Serialize(userActivityMessage, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });

        await BroadcastMessage(jsonMessage);
        Console.WriteLine($"Отправлено UserActivity сообщение: {action} для пользователя {userActivityMessage.UserId}");
    }

    private static async Task SendSystemStatusMessage()
    {
        var systemStatusMessage = new SystemStatusMessage
        {
            Status = _random.NextDouble() > 0.1 ? "healthy" : "warning",
            CpuUsage = Math.Round(_random.NextDouble() * 100, 2),
            MemoryUsage = _random.Next(1024, 8192) * 1024 * 1024,
            ActiveConnections = _sockets.Count
        };

        var jsonMessage = System.Text.Json.JsonSerializer.Serialize(systemStatusMessage, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });

        await BroadcastMessage(jsonMessage);
        Console.WriteLine($"Отправлено SystemStatus сообщение: {systemStatusMessage.Status}, CPU: {systemStatusMessage.CpuUsage}%, Connections: {systemStatusMessage.ActiveConnections}");
    }

    private static async Task BroadcastMessage(string message)
    {
        var tasks = _sockets.Select(socket => Task.Run(() =>
        {
            try
            {
                socket.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отправки сообщения: {ex.Message}");
            }
        }));

        await Task.WhenAll(tasks);
    }
}
