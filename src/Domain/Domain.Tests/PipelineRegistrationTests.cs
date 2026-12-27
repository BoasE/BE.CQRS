using System.Threading.Tasks;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.Events.Handlers;
using BE.CQRS.Domain.Logging;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests;

public class PipelineRegistrationTests
{
    [Fact]
    public async Task BusUsesTheRegisteredCommandPipeline()
    {
        var pipeline = A.Fake<ICommandPipeline>();
        using var services = new ServiceCollection()
            .AddSingleton<ILoggerFactory>(new NoopLoggerFactory())
            .AddSingleton(pipeline)
            .AddConventionBasedInMemoryCommandBus(new EventSourceConfiguration())
            .BuildServiceProvider();
        var command = new CreateCommandSecond();

        await services.GetRequiredService<ICommandBus>().EnqueueAsync(command);

        A.CallTo(() => pipeline.ExecuteAsync(command)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task ImmediateProjectionSharesTheEventPipelineWithRebuilds()
    {
        var projection = new ConventionEventhandlerTests.RecordingProjection();
        var activator = A.Fake<IDenormalizerActivator>();
        A.CallTo(() => activator.ResolveDenormalizer(A<System.Type>._))
            .ReturnsLazily((System.Type type) => type == projection.GetType() ? projection : System.Activator.CreateInstance(type));
        using var services = new ServiceCollection()
            .AddSingleton(new DenormalizerDiContext(activator))
            .AddSingleton<ILogger<ConventionEventHandler>>(Microsoft.Extensions.Logging.Abstractions.NullLogger<ConventionEventHandler>.Instance)
            .AddDenormalization(new DenormalizerConfiguration().SetDenormalizerAssemblies(projection.GetType().Assembly))
            .AddImmediateDenormalization()
            .BuildServiceProvider();

        var pipeline = services.GetRequiredService<IEventPipeline>();
        await pipeline.ExecuteAsync(new DenormalizerEvent());

        Assert.Same(pipeline, services.GetRequiredService<IEventHandler>());
        Assert.Single(projection.Received);
    }
}
