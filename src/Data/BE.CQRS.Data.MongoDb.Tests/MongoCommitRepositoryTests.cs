using System.Threading.Tasks;
using BE.CQRS.Data.MongoDb.Commits;
using BE.CQRS.Data.MongoDb.Repositories;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Serialization;
using FakeItEasy;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using Xunit;

namespace BE.CQRS.Data.MongoDb.Tests;

public class MongoCommitRepositoryTests
{
    private readonly IMongoCollection<EventCommit> commits = A.Fake<IMongoCollection<EventCommit>>();

    [Fact]
    public async Task StaleVersionRejectsAppendBeforeInsert()
    {
        var sut = CreateSut();
        var aggregate = new Customer();
        aggregate.ApplyEvent(new Added());
        aggregate.Add();

        var result = await sut.SaveAsync(aggregate, versionCheck: true);

        Assert.True(result.HadWrongVersion);
        A.CallTo(commits).Where(call => call.Method.Name == nameof(commits.InsertOneAsync)).MustNotHaveHappened();
    }

    [Fact]
    public async Task SubscriberCanReadAnEmptyStreamFromItsCheckpoint()
    {
        var sut = CreateSut();
        await using var cursor = sut.EnumerateStartingAfter(3).GetAsyncEnumerator();

        Assert.False(await cursor.MoveNextAsync());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AppendUsesConfiguredSessionForReadAndWrite(bool transactions)
    {
        var sut = CreateSut(transactions);
        var aggregate = new Customer();
        aggregate.Add();

        var result = await sut.SaveAsync(aggregate, versionCheck: true);

        Assert.Equal(1, result.CurrentVersion);
        A.CallTo(commits).Where(call => call.Method.Name == nameof(commits.InsertOneAsync)
            && (call.Arguments[0] is IClientSessionHandle) == transactions).MustHaveHappenedOnceExactly();
        A.CallTo(commits).Where(call => call.Method.Name == nameof(commits.FindAsync)
            && (call.Arguments[0] is IClientSessionHandle) == transactions).MustHaveHappenedOnceExactly();
    }

    private MongoCommitRepository CreateSut(bool transactions = false)
    {
        var db = A.Fake<IMongoDatabase>();
        var session = A.Fake<IClientSessionHandle>();
        A.CallTo(() => db.Client.StartSessionAsync(null, default)).Returns(session);
        A.CallTo(commits).Where(call => call.Method.Name == nameof(commits.InsertOneAsync))
            .Invokes(call => ((EventCommit)call.Arguments[transactions ? 1 : 0]).Id = MongoDB.Bson.BsonObjectId.Empty);
        A.CallTo(() => db.GetCollection<EventCommit>("es_Commits", null)).Returns(commits);
        var ids = A.Fake<IMongoCollection<IdDto>>();
        A.CallTo(() => db.GetCollection<IdDto>("es_id", null)).Returns(ids);
        A.CallTo(ids).WithReturnType<Task<IdDto>>().Returns(new IdDto { Value = 1 });
        var empty = A.Fake<IAsyncCursor<EventCommit>>();
        A.CallTo(commits).WithReturnType<Task<IAsyncCursor<EventCommit>>>().Returns(empty);
        return new MongoCommitRepository(db, A.Fake<IEventHash>(), A.Fake<IEventSerializer>(),
            NullLogger<MongoCommitRepository>.Instance, transactions, false);
    }

    private sealed class Customer() : DomainObjectBase("1")
    {
        public void Add() => RaiseEvent<Added>();
    }

    private sealed class Added : EventBase;
}
