using System.Threading.Channels;
using EmployeeEvents.Domain;

namespace EmployeeEvents.Infrastructure;

public static class EventChannel
{
    public static Channel<EmployeeEvent> Create() =>
        Channel.CreateBounded<EmployeeEvent>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait
        });
}
