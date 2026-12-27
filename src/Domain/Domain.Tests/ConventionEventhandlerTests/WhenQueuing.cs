using System;
using System.Threading;
using System.Threading.Tasks;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Events.Handlers;
using FakeItEasy;
using Microsoft.Extensions.Logging.Abstractions;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionEventhandlerTests;

public class WhenQueuing
{
    [Fact]
    public async Task BackgroundProjectionStartsWhenTheWorkerRuns()
    {
        var projection = new BackgroundProjection();
        var activator = A.Fake<IDenormalizerActivator>();
        A.CallTo(() => activator.ResolveDenormalizer(A<Type>._))
            .ReturnsLazily((Type type) => type == typeof(BackgroundProjection) ? projection : Activator.CreateInstance(type));
        var queue = A.Fake<IBackgroundEventQueue>();
        Func<CancellationToken, Task> work = null;
        A.CallTo(() => queue.QueueBackgroundWorkItemAsync(A<Func<CancellationToken, Task>>._))
            .Invokes((Func<CancellationToken, Task> item) => work = item);
        var sut = new ConventionEventHandler(new DenormalizerDiContext(activator),
            NullLogger<ConventionEventHandler>.Instance, queue, typeof(BackgroundProjection).Assembly);

        await sut.HandleAsync(new DenormalizerEvent());

        Assert.Equal(0, projection.Count);
        await work(CancellationToken.None);
        Assert.Equal(1, projection.Count);
    }
}

[Denormalizer(IsBackground = true)]
public sealed class BackgroundProjection
{
    public int Count { get; private set; }
    public void On(IEvent message) => Count++;
}
