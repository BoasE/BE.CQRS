using System;
using System.Threading.Tasks;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Logging;
using FakeItEasy;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionCommandInvokerTests;

public class GivenConventionCommandInvoker
{
    private readonly IDomainObjectRepository repository = A.Fake<IDomainObjectRepository>();
    private readonly CreateCommandSecond command = new() { DomainObjectId = "customer-1" };

    [Fact]
    public void MissingRepositoryIsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new ConventionCommandInvoker(null, new NoopLoggerFactory()));
    }

    [Fact]
    public async Task ConflictRetriesWithAFreshObjectAndStopsAfterSuccess()
    {
        A.CallTo(() => repository.SaveAsync(A<SampleDomainObject>._, true))
            .ReturnsNextFromSequence(AppendResult.WrongVersion(2), new AppendResult("ok", false, 3, ""));

        await InvokeCreate();

        A.CallTo(() => repository.New(typeof(SampleDomainObject), command.DomainObjectId))
            .MustHaveHappenedTwiceExactly();
    }

    [Fact]
    public async Task PersistentConflictReportsTheDatabaseVersionAfterTenAttempts()
    {
        A.CallTo(() => repository.SaveAsync(A<SampleDomainObject>._, true)).Returns(AppendResult.WrongVersion(42));

        var conflict = await Assert.ThrowsAsync<VersionConflictException>(InvokeCreate);

        A.CallTo(() => repository.SaveAsync(A<SampleDomainObject>._, true)).MustHaveHappened(10, Times.Exactly);
        Assert.Equal(42, conflict.DbVersion);
    }

    private Task InvokeCreate()
    {
        var type = typeof(SampleDomainObject);
        A.CallTo(() => repository.New(type, command.DomainObjectId))
            .ReturnsLazily(() => new SampleDomainObject(command.DomainObjectId));
        var sut = new ConventionCommandInvoker(repository, new NoopLoggerFactory());
        return sut.InvokeAndSaveAsync(type, command, new DomainObjectLocator().ResolveConventionalMethods(type));
    }
}