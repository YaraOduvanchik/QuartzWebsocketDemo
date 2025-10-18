using Microsoft.Extensions.Options;
using Quartz;
using QuartzWebsocketDemo.Shared.Jobs;
using QuartzWebsocketDemo.Options;

namespace QuartzWebsocketDemo.Jobs;

public class DataSyncJob(
    IOptions<JobOptions> jobOptions,
    ILogger<DataSyncJob> logger)
    : ICustomPersistentJob
{
    private readonly Random _random = new();

    public TimeSpan Interval => jobOptions.Value.DataSyncInterval;

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("🔄 Начинаем синхронизацию данных...");

        try
        {
            // Имитация проверки подключения
            await CheckConnection(context.CancellationToken);

            // Имитация получения данных
            var dataSize = _random.Next(100, 1000);
            logger.LogInformation("📥 Получено {DataSize}KB данных", dataSize);

            // Имитация валидации данных
            await ValidateData(dataSize, context.CancellationToken);

            // Имитация синхронизации
            await SyncData(dataSize, context.CancellationToken);

            // Имитация очистки кэша
            await ClearCache(context.CancellationToken);

            logger.LogInformation("✅ Синхронизация данных завершена успешно");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Ошибка при синхронизации данных: {Message}", ex.Message);
        }
    }

    private async Task CheckConnection(CancellationToken ct)
    {
        logger.LogInformation("🔍 Проверка подключения к внешним сервисам...");

        var services = new[] { "API Gateway", "Database", "Cache", "Message Queue" };

        foreach (var service in services)
        {
            var isHealthy = _random.NextDouble() > 0.1; // 90% успешных проверок

            if (isHealthy)
            {
                logger.LogInformation("✅ {Service}: OK", service);
            }
            else
            {
                logger.LogWarning("⚠️ {Service}: Проблемы с подключением", service);
            }

            await Task.Delay(_random.Next(100, 300), ct);
        }
    }

    private async Task ValidateData(int dataSize, CancellationToken ct)
    {
        logger.LogInformation("🔍 Валидация {DataSize}KB данных...", dataSize);

        // Имитация валидации
        var validationSteps = _random.Next(3, 8);
        for (int i = 0; i < validationSteps; i++)
        {
            var stepName = $"Шаг {i + 1}";
            logger.LogDebug("🔎 {StepName}: Проверка целостности данных", stepName);

            await Task.Delay(_random.Next(200, 600), ct);
        }

        logger.LogInformation("✅ Валидация завершена");
    }

    private async Task SyncData(int dataSize, CancellationToken ct)
    {
        logger.LogInformation("🔄 Синхронизация {DataSize}KB данных...", dataSize);

        // Имитация синхронизации по частям
        var chunkSize = _random.Next(50, 200);
        var chunks = (int)Math.Ceiling((double)dataSize / chunkSize);

        for (int i = 0; i < chunks; i++)
        {
            var currentChunk = Math.Min(chunkSize, dataSize - i * chunkSize);
            logger.LogDebug("📦 Синхронизация чанка {Chunk}/{Chunks}, размер: {Size}KB",
                i + 1, chunks, currentChunk);

            await Task.Delay(_random.Next(300, 800), ct);
        }

        logger.LogInformation("✅ Синхронизация завершена");
    }

    private async Task ClearCache(CancellationToken ct)
    {
        logger.LogInformation("🧹 Очистка кэша...");

        var cacheItems = _random.Next(100, 500);
        logger.LogInformation("🗑️ Удаление {CacheItems} элементов кэша", cacheItems);

        await Task.Delay(_random.Next(200, 500), ct);

        logger.LogInformation("✅ Кэш очищен");
    }
}
