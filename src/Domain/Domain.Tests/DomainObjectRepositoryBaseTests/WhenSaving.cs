using System.Threading.Tasks;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Tests.DomainObjectStateRuntimeTests;
using FakeItEasy;
using Xunit;
using Aggregate = BE.CQRS.Domain.Tests.DomainObjectTests.TestDomainObject;

namespace BE.CQRS.Domain.Tests.DomainObjectRepositoryBaseTests;

public class WhenSaving
{
    private readonly Aggregate aggregate = new("sample");
    private readonly IImmediateConventionDenormalizerPipeline pipeline = A.Fake<IImmediateConventionDenormalizerPipeline>();

    private FakeRepository CreateSut()
    {
        var activator = new ActivatorDomainObjectActivator();
        return new FakeRepository(new EventSourceConfiguration(), new EventsourceDIContext(activator, activator), pipeline);
    }

    [Fact]
    public void NewObjectCanEvaluateStateBeforeItsFirstSave()
    {
        var instance = CreateSut().New(typeof(Aggregate), "new");
        Assert.Equal(0, instance.State<TestState>().AppliedEvents);
    }

    [Fact]
    public async Task RejectedAppendLeavesEventsPendingAndSkipsProjection()
    {
        var sut = CreateSut();
        sut.Result = AppendResult.WrongVersion(7);
        aggregate.RaiseEvent();

        await Assert.ThrowsAsync<VersionConflictException>(() => sut.SaveAsync(aggregate));

        Assert.Single(aggregate.GetUncommittedEvents());
        A.CallTo(() => pipeline.HandleAsync(A<IEvent>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task SavingTwiceProjectsOnlyTheFirstAppend()
    {
        var sut = CreateSut();
        aggregate.RaiseEvent();

        await sut.SaveAsync(aggregate);
        await sut.SaveAsync(aggregate);

        A.CallTo(() => pipeline.HandleAsync(A<IEvent>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task ReloadRestoresOnlyCommittedHistory()
    {
        var sut = CreateSut();
        aggregate.RaiseEvent();
        await sut.SaveAsync(aggregate);
        aggregate.RaiseEvent();

        var restored = await sut.Get<Aggregate>(aggregate.Id);

        Assert.Equal(aggregate.GetCommittedEvents(), restored.GetCommittedEvents());
        Assert.False(restored.HasUncommittedEvents);
    }
}
