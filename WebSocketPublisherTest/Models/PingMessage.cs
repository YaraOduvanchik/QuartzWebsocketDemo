using System.Text.Json.Serialization;

namespace WebSocketPublisherTest.Models;

public class PingMessage : BaseMessage
{
    [JsonPropertyName("type")]
    public override string Type => "ping";

    [JsonPropertyName("message")]
    public string Message { get; set; } = "Ping from server";

    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }
}
