using System.Text.Json.Serialization;

namespace QuartzWebsocketDemo.WebSocket.Models;

public class PingMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }
}
