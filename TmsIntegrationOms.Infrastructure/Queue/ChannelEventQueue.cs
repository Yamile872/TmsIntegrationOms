using System.Threading.Channels;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Dtos;

namespace TmsIntegrationOms.Infrastructure.Queue;

public class ChannelEventQueue : IEventQueue
{
    private readonly Channel<TmsEventEnvelope> _channel = 
        Channel.CreateUnbounded<TmsEventEnvelope>(
            new UnboundedChannelOptions 
            { 
                SingleReader = false, 
                SingleWriter = false 
            });
    
    public ValueTask EnqueueAsync(TmsEventEnvelope envelope, CancellationToken ct = default)
        => _channel.Writer.WriteAsync(envelope, ct);

    public IAsyncEnumerable<TmsEventEnvelope> ReadAllAsync(CancellationToken ct)
        => _channel.Reader.ReadAllAsync(ct);
    
}