namespace QuartzWebsocketDemo.Options;

public class JobOptions
{
    public const string NAME = "JobOptions";

    public bool Enabled { get; set; } = true;
    public TimeSpan PriceUpdateInterval { get; set; } = TimeSpan.FromMinutes(5);
    public TimeSpan DataSyncInterval { get; set; } = TimeSpan.FromMinutes(10);
}
