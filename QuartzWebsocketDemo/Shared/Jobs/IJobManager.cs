namespace QuartzWebsocketDemo.Shared.Jobs;

public interface IJobManager
{
    bool CanEnableJobs { get; }
    Task<bool> EnableGroupJobAsync();
    Task<bool> DisableGroupJobAsync();
}
