using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Events.Handlers;
using FakeItEasy;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.DenormalizationTests;

public class WhenProjecting
{
    private readonly IEventHandler handler = A.Fake<IEventHandler>();
    private readonly IStreamPositionGateway checkpoints = A.Fake<IStreamPositionGateway>();
    private readonly List<IEvent> delivered = [];

    public WhenProjecting()
    {
        A.CallTo(() => handler.HandleAsync(A<IEvent>._)).Invokes((IEvent message) => delivered.Add(message));
    }

    [Fact]
    public async Task RebuildPreservesRepositoryOrder()
    {
        var repository = A.Fake<IDomainObjectRepository>();
        IEvent[] history = [new DenormalizerEvent(), new SampleCreateEvent()];
        A.CallTo(() => repository.EnumerateAll(default)).Returns(history.ToAsyncEnumerable());
        var sut = new ProjectionRebuilder(repository, handler);

        await sut.Execute(CancellationToken.None);

        Assert.Equal(history, delivered);
    }

    [Fact]
    public async Task SubscriberResumesAtLastCheckpointAndFlushesTheFinalPosition()
    {
        var first = new OccuredEvent(8, new DenormalizerEvent());
        var last = new OccuredEvent(9, new DenormalizerEvent());
        var sut = CreateSut(first, last);

        await sut.StartAsync(TimeSpan.FromMinutes(1));

        Assert.Equal([first.Event, last.Event], delivered);
        A.CallTo(() => checkpoints.SaveAsync("all", 9)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task EmptySubscriptionLeavesCheckpointAlone()
    {
        await CreateSut().StartAsync(TimeSpan.FromMinutes(1));

        A.CallTo(() => checkpoints.SaveAsync("all", A<long>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task PartialCommitDoesNotAdvanceTheCheckpoint()
    {
        var sut = CreateSut(new OccuredEvent(8, new DenormalizerEvent()) { CompletesCommit = false });

        await sut.StartAsync(TimeSpan.FromMinutes(1));

        A.CallTo(() => checkpoints.SaveAsync("all", A<long>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task FailedDeliveryOnlyFlushesPreviouslyCompletedCommits()
    {
        var failed = new SampleCreateEvent();
        A.CallTo(() => handler.HandleAsync(failed)).ThrowsAsync(new InvalidOperationException());
        var sut = CreateSut(new OccuredEvent(8, new DenormalizerEvent()), new OccuredEvent(9, failed));

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.StartAsync(TimeSpan.FromMinutes(1)));

        A.CallTo(() => checkpoints.SaveAsync("all", 8)).MustHaveHappenedOnceExactly();
        A.CallTo(() => checkpoints.SaveAsync("all", 9)).MustNotHaveHappened();
    }

    private EventDenormalizer CreateSut(params OccuredEvent[] history)
    {
        var subscriber = A.Fake<IEventSubscriber>();
        A.CallTo(() => subscriber.StreamName).Returns("all");
        A.CallTo(() => checkpoints.GetAsync("all")).Returns(7L);
        A.CallTo(() => subscriber.Start(7)).Returns(history.ToAsyncEnumerable());
        return new EventDenormalizer(subscriber, handler, checkpoints);
    }
}
