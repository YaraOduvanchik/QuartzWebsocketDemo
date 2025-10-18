using QuartzWebsocketDemo.Shared.Jobs;
using QuartzWebsocketDemo.Options;
using Quartz;
using Microsoft.Extensions.Options;

namespace QuartzWebsocketDemo.Jobs;

/// <summary>
/// такая реализация нужна для модульного монолита, по факту можно просто использовать JobManager
/// </summary>
public class QuartzJobManager : JobManager
{
    public QuartzJobManager(
        ISchedulerFactory schedulerFactory,
        IOptions<JobOptions> options)
        : base(typeof(QuartzJobManager).Assembly, schedulerFactory, options)
    {
    }
}
