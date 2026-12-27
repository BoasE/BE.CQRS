using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Events.Handlers;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionEventhandlerTests;

public class WhenEventIsRaised
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task EachMatchingMethodRunsOncePerDelivery(int registrations)
    {
        var projection = new RecordingProjection();
        var assembly = typeof(RecordingProjection).Assembly;
        var sut = new ConventionEventHandler(type => type == typeof(RecordingProjection)
            ? projection : Activator.CreateInstance(type), registrations == 1 ? [assembly] : [assembly, assembly]);
        var message = new DenormalizerEvent();

        await sut.HandleAsync(message);
        await sut.HandleAsync(message);

        Assert.Equal(2, projection.AllEvents);
        Assert.Equal([message, message], projection.Received);
    }
}

[Denormalizer]
public sealed class RecordingProjection
{
    public int AllEvents { get; private set; }
    public List<DenormalizerEvent> Received { get; } = [];

    public void On(IEvent message) => AllEvents++;

    public async Task On(DenormalizerEvent message)
    {
        await Task.Yield();
        Received.Add(message);
    }
}