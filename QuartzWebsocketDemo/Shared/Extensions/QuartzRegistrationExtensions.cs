using System.Reflection;
using Quartz;
using QuartzWebsocketDemo.Shared.Jobs;

namespace QuartzWebsocketDemo.Shared.Extensions;

public static class QuartzRegistrationExtensions
{
    public static IServiceCollection AddCustomQuartz(this IServiceCollection services)
    {
        services.AddQuartz(p =>
        {
            p.UseDefaultThreadPool(tp =>
            {
                tp.MaxConcurrency = 4;
            });

            p.AddTriggerListener<RetryMisfireTriggerListener>();
        });

        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });

        return services;
    }
    
    /// <summary>
    /// Для модульного монолита, просто кидаем Assembly модуля и джобы определяются в группу этого модуля
    /// </summary>
    public static IServiceCollection AddModuleQuartzJobs(
        this IServiceCollection services,
        Assembly jobsAssembly)
    {
        var groupName = jobsAssembly.GetName().Name;

        services.Configure<QuartzOptions>(options =>
        {
            var jobTypes = jobsAssembly.GetTypes()
                .Where(t => typeof(ICustomJob).IsAssignableFrom(t) && !t.IsAbstract);

            foreach (var jobType in jobTypes)
            {
                var jobName = $"{jobType.Name}-{jobType.GUID}";
                var jobKey = new JobKey(jobName, groupName);
                options.AddJob(jobType, opts => opts.WithIdentity(jobKey));

                var instance = (IJob)ActivatorUtilities.CreateInstance(services.BuildServiceProvider(), jobType);
                var intervalProp = jobType.GetProperty("Interval", BindingFlags.Public | BindingFlags.Instance);
                if (intervalProp == null || intervalProp.PropertyType != typeof(TimeSpan))
                    throw new InvalidOperationException($"Job {jobType.Name} must have public TimeSpan Interval property.");

                var interval = (TimeSpan)intervalProp.GetValue(instance)!;

                options.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity($"{jobName}.trigger")
                    .WithSimpleSchedule(x => x
                        .WithInterval(interval)
                        .RepeatForever()));
            }
        });

        return services;
    }
}