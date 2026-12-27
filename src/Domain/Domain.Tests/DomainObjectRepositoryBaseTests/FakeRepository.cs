using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.States;

namespace BE.CQRS.Domain.Tests.DomainObjectRepositoryBaseTests
{
    public sealed class FakeRepository : DomainObjectRepositoryBase
    {
        public FakeRepository(EventSourceConfiguration configuration, EventsourceDIContext diContext,
            IImmediateConventionDenormalizerPipeline pipeline = null) : base(
            configuration, pipeline, diContext, new StateEventMapping(), null)
        {
        }

        public List<IEvent> History { get; } = [];
        public AppendResult Result { get; set; } = new("commit", false, 1, "");

        protected override Task<List<IEvent>> ByAppendResult(AppendResult result)
        {
            return Task.FromResult(History);
        }

        protected override Task RemoveStream(Type domainObjectType, string id)
        {
            throw new NotImplementedException();
        }

        protected override Task<long> GetVersion(string streamNaeme)
        {
            return Task.FromResult(2L);
        }

        protected override Task<bool> ExistsStream(string streamName)
        {
            return Task.FromResult(true);
        }

        protected override string ResolveStreamName(string id, Type aggregateType)
        {
            return aggregateType.Name;
        }

        protected override Task<AppendResult> SaveUncomittedEventsAsync<T>(T domainObject, bool versionCheck)
        {
            if (!Result.HadWrongVersion)
                History.AddRange(domainObject.GetUncommittedEvents());
            return Task.FromResult(Result);
        }

        protected override IAsyncEnumerable<IEvent> ReadEvents(string streamName, CancellationToken token)
        {
            return History.ToAsyncEnumerable();
            //throw new NotEmptyException("NoEvents"); //TODO How to return empty?
        }

        protected override IAsyncEnumerable<IEvent> ReadEvents(string streamName, long maxVersion,
            CancellationToken token)
        {
            throw new NotImplementedException();
        }

        protected override IAsyncEnumerable<IEvent> ReadEvents(string streamName, ISet<Type> eventTypes,
            CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public override IAsyncEnumerable<IEvent> EnumerateAll(CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public override IAsyncEnumerable<IEvent> Enumerate(EnumerateDirection direction, int limit,
            CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}