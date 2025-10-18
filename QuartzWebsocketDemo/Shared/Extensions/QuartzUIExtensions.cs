using CrystalQuartz.Application;
using CrystalQuartz.AspNetCore;
using Quartz;

namespace QuartzWebsocketDemo.Shared.Extensions;

public static class QuartzUiExtensions
{
    public static IApplicationBuilder UseCrystalUi(this IApplicationBuilder app)
    {
        app.UseCrystalQuartz(() =>
        {
            var schedulerFactory = app.ApplicationServices.GetRequiredService<ISchedulerFactory>();
            return schedulerFactory.GetScheduler();
        }, new CrystalQuartzOptions { Path = "/quartzui" });

        return app;
    }
}