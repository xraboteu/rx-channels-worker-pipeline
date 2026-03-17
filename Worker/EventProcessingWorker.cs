using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading.Channels;
using EmployeeEvents.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EmployeeEvents.Worker;

public class EventProcessingWorker : BackgroundService
{
    private readonly ChannelReader<EmployeeEvent> _reader;
    private readonly ILogger<EventProcessingWorker> _logger;

    public EventProcessingWorker(
        ChannelReader<EmployeeEvent> reader,
        ILogger<EventProcessingWorker> logger)
    {
        _reader = reader;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var subject = new Subject<EmployeeEvent>();

        var pipeline = subject
            .GroupBy(e => e.EmployeeId)
            .SelectMany(g => g.Throttle(TimeSpan.FromSeconds(1)))
            .Do(evt => _logger.LogInformation("Event processed: {EmployeeId} - {EventType}", evt.EmployeeId, evt.EventType))
            .Buffer(TimeSpan.FromSeconds(5))
            .Where(batch => batch.Count > 0)
            .Subscribe(
                batch => _ = ProcessBatchAsync(batch, stoppingToken),
                ex => _logger.LogError(ex, "Pipeline error"),
                () => _logger.LogInformation("Pipeline completed"));

        try
        {
            await foreach (var evt in _reader.ReadAllAsync(stoppingToken))
            {
                subject.OnNext(evt);
            }
        }
        finally
        {
            subject.OnCompleted();
            pipeline.Dispose();
        }
    }

    private async Task ProcessBatchAsync(IList<EmployeeEvent> batch, CancellationToken ct)
    {
        await Task.Delay(50, ct);
        _logger.LogInformation("Batch processed: {Count} events", batch.Count);
    }
}
