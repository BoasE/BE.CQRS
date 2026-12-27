using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Logging;
using FakeItEasy;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionCommandPipelineTests;

public class GivenConventionCommandPipeline
{
    public class Change : ICommand
    {
        public string DomainObjectId => "1";
    }

    public sealed class Rename : Change;


    [Fact]
    public async Task DerivedCommandReachesHandlerForItsBaseType()
    {
        var invoker = A.Fake<IConventionCommandInvoker>();
        var sut = new ConventionCommandPipeline(invoker, new DomainObjectLocator(), new NoopLoggerFactory(),
            [typeof(Customer).Assembly]);
        var command = new Rename();

        await sut.ExecuteAsync(command);

        A.CallTo(() => invoker.InvokeAndSaveAsync(typeof(Customer), command, A<IEnumerable<CommandMethodMapping>>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task AsyncUpdateCompletesBeforeSaveWithoutLoadingHistory()
    {
        var repository = A.Fake<IDomainObjectRepository>();
        var aggregate = new Customer("1");
        A.CallTo(() => repository.New(typeof(Customer), aggregate.Id)).Returns(aggregate);
        var sut = ConventionCommandPipeline.CreateDefault(repository, new NoopLoggerFactory(), typeof(Customer).Assembly);

        await sut.ExecuteAsync(new Rename());

        A.CallTo(() => repository.SaveAsync(A<Customer>.That.Matches(item => item.Applied), true))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => repository.Get(aggregate.Id, typeof(Customer))).MustNotHaveHappened();
    }

    [Fact]
    public void UpdateWithoutHistoryPreservesItsMappingKind()
    {
        var mapping = Assert.Single(new DomainObjectLocator().ResolveConventionalMethods(typeof(Customer)));
        Assert.Equal(CommandMethodMappingKind.UpdateWithoutHistory, mapping.Kind);
    }
}

public sealed class Customer(string id) : DomainObjectBase(id)
{
    public bool Applied { get; private set; }

    [UpdateWithoutHistory]
    public async Task Apply(GivenConventionCommandPipeline.Change command)
    {
        await Task.Yield();
        Applied = true;
    }
}