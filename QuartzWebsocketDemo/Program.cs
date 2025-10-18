using System.Reflection;
using QuartzWebsocketDemo.WebSocket;
using QuartzWebsocketDemo.WebSocket.Handlers;
using QuartzWebsocketDemo.WebSocket.Models;
using QuartzWebsocketDemo.Shared.WebSocket;
using QuartzWebsocketDemo.Jobs;
using QuartzWebsocketDemo.Options;
using Quartz;
using Quartz.AspNetCore;
using QuartzWebsocketDemo.Shared.Extensions;
using QuartzWebsocketDemo.Shared.Jobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<IWebSocketConnector<string, ResponseMessage>, WebSocketConnector>();
builder.Services.AddHostedService<WebSocketClientService>();

builder.Services.AddSingleton<IMessageHandler<ResponseMessage>, SimpleMessageHandler>();
builder.Services.AddSingleton<IMessageHandler<ResponseMessage>, PingMessageHandler>();
builder.Services.AddSingleton<IMessageHandler<ResponseMessage>, UserActivityMessageHandler>();
builder.Services.AddSingleton<IMessageHandler<ResponseMessage>, SystemStatusMessageHandler>();



builder.Services.Configure<JobOptions>(builder.Configuration.GetSection(JobOptions.NAME));

builder.Services.AddCustomQuartz();

var jobOptions = builder.Configuration.GetSection(JobOptions.NAME).Get<JobOptions>();
if (jobOptions?.Enabled == true)
{
    builder.Services.AddModuleQuartzJobs(Assembly.GetExecutingAssembly());
    Console.WriteLine("✅ Джобы включены в настройках");
}
else
{
    Console.WriteLine("⚠️ Джобы отключены в настройках");
}

builder.Services.AddSingleton<IJobManager, QuartzJobManager>();



var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

if (jobOptions?.Enabled == true)
{
    app.UseCrystalUi();
}

app.Run();
