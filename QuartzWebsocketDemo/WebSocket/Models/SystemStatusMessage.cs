using System.Text.Json.Serialization;

namespace QuartzWebsocketDemo.WebSocket.Models;

public class SystemStatusMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("cpuUsage")]
    public double CpuUsage { get; set; }

    [JsonPropertyName("memoryUsage")]
    public long MemoryUsage { get; set; }

    [JsonPropertyName("activeConnections")]
    public int ActiveConnections { get; set; }
}
