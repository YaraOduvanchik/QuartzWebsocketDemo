using Quartz;

namespace QuartzWebsocketDemo.Shared.Jobs;
[DisallowConcurrentExecution]
public interface ICustomJob : IJob
{
    TimeSpan Interval { get; }
}