using Quartz;

namespace QuartzWebsocketDemo.Shared.Jobs;
public class RetryMisfireTriggerListener(ISchedulerFactory schedulerFactory) : ITriggerListener
{
    public string Name => nameof(RetryMisfireTriggerListener);

    public async Task TriggerMisfired(ITrigger trigger, CancellationToken cancellationToken = default)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);

        var newTrigger = trigger.GetTriggerBuilder()
            .WithPriority(trigger.Priority + 1)
            .StartAt(DateTimeOffset.UtcNow.AddSeconds(1))
            .Build();

        await scheduler.RescheduleJob(trigger.Key, newTrigger, cancellationToken);
    }

    public Task TriggerComplete(ITrigger trigger, IJobExecutionContext context, SchedulerInstruction triggerInstructionCode, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task TriggerFired(ITrigger trigger, IJobExecutionContext context, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<bool> VetoJobExecution(ITrigger trigger, IJobExecutionContext context, CancellationToken cancellationToken = default) => Task.FromResult(false);
}