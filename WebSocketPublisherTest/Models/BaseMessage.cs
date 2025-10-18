using System.Text.Json.Serialization;

namespace WebSocketPublisherTest.Models;

public abstract class BaseMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("type")]
    public abstract string Type { get; }
}
