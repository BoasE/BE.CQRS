using System;
using System.Threading;
using System.Threading.Tasks;
using BE.CQRS.Domain.Events.Handlers;

namespace BE.CQRS.Domain.Denormalization
{
    public sealed class EventDenormalizer
    {
        public int BoundProjectors => handler.HandlerCount;

        private readonly IEventSubscriber subscriber;
        private readonly IEventHandler handler;
        private readonly IStreamPositionGateway gtw;

        public EventDenormalizer(IEventSubscriber subscriber, IEventHandler handler, IStreamPositionGateway gtw)
        {
            this.subscriber = subscriber;
            this.handler = handler;
            this.gtw = gtw;
        }

        public async Task StartAsync(TimeSpan updateInvervall)
        {
            var stream = subscriber.StreamName;
            var position = await gtw.GetAsync(stream);
            OccuredEvent pending = null;
            using var timer = new PeriodicTimer(updateInvervall);
            var checkpoints = SaveCheckpointsAsync();

            try
            {
                await foreach (var item in subscriber.Start(position))
                {
                    if (checkpoints.IsFaulted)
                        await checkpoints;

                    await handler.HandleAsync(item.Event);
                    if (item.CompletesCommit && (!position.HasValue || item.Pos > position.Value))
                    {
                        position = item.Pos;
                        Interlocked.Exchange(ref pending, item);
                    }
                }
            }
            finally
            {
                timer.Dispose();
                await checkpoints;
            }

            async Task SaveCheckpointsAsync()
            {
                try
                {
                    bool tick;
                    do
                    {
                        tick = await timer.WaitForNextTickAsync();
                        var completed = Interlocked.Exchange(ref pending, null);
                        if (completed != null)
                            await gtw.SaveAsync(stream, completed.Pos);
                    } while (tick);
                }
                catch
                {
                    subscriber.Stop();
                    throw;
                }
            }
        }
    }
}