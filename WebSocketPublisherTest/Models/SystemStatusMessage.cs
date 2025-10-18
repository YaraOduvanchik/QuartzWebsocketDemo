using System.Text.Json.Serialization;

namespace WebSocketPublisherTest.Models;

public class SystemStatusMessage : BaseMessage
{
    [JsonPropertyName("type")]
    public override string Type => "system_status";

    [JsonPropertyName("status")]
    public string Status { get; set; } = "healthy";

    [JsonPropertyName("cpuUsage")]
    public double CpuUsage { get; set; }

    [JsonPropertyName("memoryUsage")]
    public long MemoryUsage { get; set; }

    [JsonPropertyName("activeConnections")]
    public int ActiveConnections { get; set; }
}
