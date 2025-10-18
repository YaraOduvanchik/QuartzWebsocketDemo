using System.Reflection;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl.Matchers;
using QuartzWebsocketDemo.Options;

namespace QuartzWebsocketDemo.Shared.Jobs;

public abstract class JobManager : IJobManager
{
    private readonly JobOptions _options;
    private readonly IScheduler _scheduler;
    private readonly string _groupName;

    public bool CanEnableJobs => _options.Enabled;

    /// <summary>
    /// Для модульного монолита кидаем assembly, чтобы получить группу
    /// </summary>
    public JobManager(
        Assembly assembly,
        ISchedulerFactory schedulerFactory,
        IOptions<JobOptions> options)
    {
        _options = options.Value;
        _scheduler = GetScheduler(schedulerFactory);
        _groupName = assembly.GetName().Name ?? "Job";
    }

    public async Task<bool> EnableGroupJobAsync()
    {
        if (!CanEnableJobs)
            return false;

        var jobNames = await GetFloatJobsNamesAsync();

        foreach (var jobName in jobNames)
        {
            var jobKey = new JobKey(jobName, _groupName);

            await _scheduler.ResumeJob(jobKey);
        }

        return true;
    }

    public async Task<bool> DisableGroupJobAsync()
    {
        if (!CanEnableJobs)
            return false;

        var jobNames = await GetFloatJobsNamesAsync();

        foreach (var jobName in jobNames)
        {
            var jobKey = new JobKey(jobName, _groupName);

            await _scheduler.PauseJob(jobKey);
        }

        return true;
    }
    
    // Тут можно сделать логику фильтрации джоб
    // К примеру
    //
    // var filteredKeys = new List<string>();
    // foreach (var jobKey in jobKeys)
    // {
    //     var jobDetail = await _scheduler.GetJobDetail(jobKey);
    // 
    //     if (jobDetail?.JobType is not null && typeof(ICustomFloatJob).IsAssignableFrom(jobDetail.JobType))
    //     {
    //         filteredKeys.Add(jobKey.Name);
    //     }
    // }
    private async Task<IEnumerable<string>> GetFloatJobsNamesAsync()
    {
        var jobKeys = await _scheduler.GetJobKeys(GroupMatcher<JobKey>.GroupEquals(_groupName));
        return jobKeys.Select(jobKey => jobKey.Name);
    }

    private IScheduler GetScheduler(ISchedulerFactory schedulerFactory)
    {
        return schedulerFactory.GetScheduler().Result;
    }
}
