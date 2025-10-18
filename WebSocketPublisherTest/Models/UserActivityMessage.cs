using System.Text.Json.Serialization;

namespace WebSocketPublisherTest.Models;

public class UserActivityMessage : BaseMessage
{
    [JsonPropertyName("type")]
    public override string Type => "user_activity";

    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("action")]
    public string Action { get; set; } = string.Empty;

    [JsonPropertyName("details")]
    public Dictionary<string, object> Details { get; set; } = new();
}
