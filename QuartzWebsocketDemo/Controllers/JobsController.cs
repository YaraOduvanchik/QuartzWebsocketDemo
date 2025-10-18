using Microsoft.AspNetCore.Mvc;
using QuartzWebsocketDemo.Shared.Jobs;

namespace QuartzWebsocketDemo.Controllers;

[ApiController]
[Route("api/settings/jobs")]
public class JobsController : ControllerBase
{
    private readonly IJobManager _jobManager;
    private readonly ILogger<JobsController> _logger;

    public JobsController(IJobManager jobManager, ILogger<JobsController> logger)
    {
        _jobManager = jobManager;
        _logger = logger;
    }

    // Простая реализация для демонстрации
    
    [HttpPost("enable")]
    public async Task<IActionResult> EnableJobs()
    {
        if (!_jobManager.CanEnableJobs)
        {
            _logger.LogWarning("⚠️ Джобы не могут быть включены (отключены в настройках)");
            return BadRequest(new { error = "Jobs cannot be enabled (disabled in options)" });
        }

        var result = await _jobManager.EnableGroupJobAsync();
        if (!result)
        {
            _logger.LogError("❌ Не удалось включить джобы");
            return BadRequest(new { error = "Failed to enable jobs" });
        }

        _logger.LogInformation("✅ Джобы включены");
        return Ok(new { message = "Jobs enabled successfully" });
    }

    [HttpPost("disable")]
    public async Task<IActionResult> DisableJobs()
    {
        if (!_jobManager.CanEnableJobs)
        {
            _logger.LogWarning("⚠️ Джобы не могут быть отключены (отключены в настройках)");
            return BadRequest(new { error = "Jobs cannot be disabled (disabled in options)" });
        }

        var result = await _jobManager.DisableGroupJobAsync();
        if (!result)
        {
            _logger.LogError("❌ Не удалось отключить джобы");
            return BadRequest(new { error = "Failed to disable jobs" });
        }

        _logger.LogInformation("⏹️ Джобы отключены");
        return Ok(new { message = "Jobs disabled successfully" });
    }
    
    // Вот примерная реализация для модульного монолита
    // private static async Task<IResult> EnableJobAsync(
    //     [FromRoute] string module,
    //     [FromServices] IServiceProvider sp)
    // {
    //     var manager = GetManager(sp, module);
    //     if (manager == null)
    //         return ResultResponse.NotFound(Errors.General.NotFound($"module '{module}'").ToErrorList());
    //
    //     if (!manager.CanEnableJobs)
    //         return ResultResponse.BadRequest(Errors.General
    //             .ValueIsInvalid($"Jobs for this module cannot be enabled (disabled in options)").ToErrorList());
    //
    //     var result = await manager.EnableGroupJobAsync();
    //     if (!result)
    //         return ResultResponse.BadRequest(Errors.General.UnExpected($"Failed to enable job").ToErrorList());
    //
    //     return ResultResponse.Ok();
    // }
    //
    // private static async Task<IResult> DisableJobAsync(
    //     [FromRoute] string module,
    //     [FromServices] IServiceProvider sp)
    // {
    //     var manager = GetManager(sp, module);
    //     if (manager == null)
    //         return ResultResponse.NotFound(Errors.General.NotFound($"module '{module}'").ToErrorList());
    //
    //     if (!manager.CanEnableJobs)
    //         return ResultResponse.BadRequest(Errors.General
    //             .ValueIsInvalid($"Jobs for this module cannot be disabled (disabled in options)").ToErrorList());
    //
    //     var result = await manager.DisableGroupJobAsync();
    //     if (!result)
    //         return ResultResponse.BadRequest(Errors.General.UnExpected($"Failed to disable job").ToErrorList());
    //
    //     return ResultResponse.Ok();
    // }
    // private static IJobManager? GetManager(IServiceProvider sp, string module)
    // {
    //     if (!JobKeys.TryGetValue(module, out var manager))
    //         return null;
    //
    //     return sp.GetKeyedService<IJobManager>(manager);
    // }
    //
    // private static Task<IResult> GetJobsAsync([FromServices] IServiceProvider sp)
    // {
    //     var result = new List<string>();
    //     foreach (var key in JobKeys)
    //     {
    //         var manager = sp.GetKeyedService<IJobManager>(key.Value);
    //         if (manager == null)
    //             continue;
    //         result.Add(key.Key);
    //     }
    //
    //     return Task.FromResult(ResultResponse.Ok(result));
    // }
}