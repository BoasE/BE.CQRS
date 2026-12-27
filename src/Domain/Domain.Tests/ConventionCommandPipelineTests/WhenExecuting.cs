using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Logging;
using FakeItEasy;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionCommandPipelineTests;

public sealed class WhenExecuting
{
    [Fact]
    public async Task CreateSavesTheObjectWithItsPendingEvent()
    {
        var repository = A.Fake<IDomainObjectRepository>();
        var aggregate = new SampleDomainObject("sample");
        A.CallTo(() => repository.New(typeof(SampleDomainObject), aggregate.Id)).Returns(aggregate);
        var sut = ConventionCommandPipeline.CreateDefault(repository, new NoopLoggerFactory(), aggregate.GetType().Assembly);

        await sut.ExecuteAsync(new CreateCommandSecond { DomainObjectId = aggregate.Id });

        A.CallTo(() => repository.SaveAsync(aggregate, true)).MustHaveHappenedOnceExactly();
        Assert.IsType<SampleCreateEvent>(Assert.Single(aggregate.GetUncommittedEvents()));
    }

    [Fact]
    public async Task DuplicateAssembliesBindEachMethodOnce()
    {
        var invoker = A.Fake<IConventionCommandInvoker>();
        var assembly = typeof(SampleDomainObject).Assembly;
        var sut = new ConventionCommandPipeline(invoker, new DomainObjectLocator(), new NoopLoggerFactory(),
            [assembly, assembly]);
        var command = new CreateCommandSecond();

        await sut.ExecuteAsync(command);

        A.CallTo(() => invoker.InvokeAndSaveAsync(typeof(SampleDomainObject), command,
            A<IEnumerable<CommandMethodMapping>>.That.Matches(methods => methods.Single().CommandType == command.GetType())))
            .MustHaveHappenedOnceExactly();
    }
}