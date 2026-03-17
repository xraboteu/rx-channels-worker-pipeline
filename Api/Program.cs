using System.Threading.Channels;
using EmployeeEvents.Domain;
using EmployeeEvents.Infrastructure;
using EmployeeEvents.Worker;

var builder = WebApplication.CreateBuilder(args);

var channel = EventChannel.Create();
builder.Services.AddSingleton(channel);
builder.Services.AddSingleton<ChannelReader<EmployeeEvent>>(channel.Reader);
builder.Services.AddSingleton<ChannelWriter<EmployeeEvent>>(channel.Writer);
builder.Services.AddHostedService<EventProcessingWorker>();

var app = builder.Build();

app.MapPost("/employees/events", async (
    EmployeeEvent evt,
    ChannelWriter<EmployeeEvent> writer,
    ILogger<Program> logger,
    CancellationToken ct) =>
{
    logger.LogInformation("Event received: {EmployeeId} - {EventType}", evt.EmployeeId, evt.EventType);
    await writer.WriteAsync(evt, ct);
    logger.LogInformation("Event queued for EmployeeId {EmployeeId}", evt.EmployeeId);
    return Results.Accepted();
});

app.Run();
