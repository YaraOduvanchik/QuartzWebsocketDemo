using QuartzWebsocketDemo.Shared.Jobs;
using QuartzWebsocketDemo.Options;
using Quartz;
using Microsoft.Extensions.Options;

namespace QuartzWebsocketDemo.Jobs;

public class SimpleTaskJob(
    IOptions<JobOptions> jobOptions,
    ILogger<SimpleTaskJob> logger)
    : ICustomPersistentJob
{
    public TimeSpan Interval => jobOptions.Value.PriceUpdateInterval;

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("🔄 Выполняю задачу...");
        
        // Простая имитация работы
        await Task.Delay(1000, context.CancellationToken);
        
        logger.LogInformation("✅ Задача выполнена");
    }
}
