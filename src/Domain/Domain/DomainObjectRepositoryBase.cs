using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.EventDescriptions;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Logging;
using BE.CQRS.Domain.States;
using BE.FluentGuard;
using Microsoft.Extensions.Logging;

namespace BE.CQRS.Domain
{
    public abstract class DomainObjectRepositoryBase : IDomainObjectRepository
    {
        private readonly EventSourceConfiguration configuration;
        private static readonly string TraceCategory = typeof(DomainObjectRepositoryBase).FullName;
        private readonly ILogger logger;

        private readonly EventsourceDIContext diContext;

        private readonly IImmediateConventionDenormalizerPipeline denormalizerPipeline;

        private readonly IStateEventMapping eventMapping;

        protected DomainObjectRepositoryBase(EventSourceConfiguration configuration,
            IImmediateConventionDenormalizerPipeline denormalizerPipeline, EventsourceDIContext diContext,
            IStateEventMapping eventMapping, ILoggerFactory loggerFactory)
        {
            Precondition.For(configuration, nameof(configuration))
                .NotNull("Configuration for domainobject repository must not be null!");
            this.denormalizerPipeline = denormalizerPipeline;
            this.configuration = configuration;
            this.eventMapping = eventMapping;
            this.diContext = diContext;

            if (loggerFactory != null)
            {
                logger = loggerFactory.CreateLogger(GetType());
            }
            else
            {
                logger = new NoopLogger();
            }
        }

        public async Task<AppendResult> SaveAsync<T>(T domainObject) where T : class, IDomainObject
        {
            AppendResult result = await SaveAsync(domainObject, false);
            AssertSave(domainObject, result);
            return result;
        }


        private void AssertSave<T>(T domainObject, AppendResult result) where T : class, IDomainObject
        {
            if (result.HadWrongVersion)
            {
                Type type = domainObject.GetType();
                string id = domainObject.Id;

                logger.LogError("Version conflict when saving a {type} with id {id}. Version {CurrentVersion}", type,
                    id,
                    result.CurrentVersion);

                throw new VersionConflictException(domainObject.GetType().Name, domainObject.Id,
                    result.CurrentVersion);
            }
        }

        public async Task<AppendResult> SaveAsync<T>(T domainObject, bool preventVersionCheck)
            where T : class, IDomainObject
        {
            Precondition.For(domainObject, nameof(domainObject))
                .NotNull("The domainObject to be saved must not be null!");

            string type = typeof(T).FullName;

            if (!domainObject.HasUncommittedEvents)
            {
                string id = domainObject.Id;
                logger.LogDebug("\"{type}\"-{id} had no events to save", type, id);

                return AppendResult.NoUpdate;
            }

            int count = domainObject.GetUncommittedEvents().Count;
            logger.LogTrace("Saving \"{type}\" with {count} events...", type, count);
            var start = Stopwatch.GetTimestamp();

            bool check = domainObject.CheckVersionOnSave && !preventVersionCheck;
            AppendResult result = await SaveUncomittedEventsAsync(domainObject, check);

            if (string.IsNullOrWhiteSpace(result.CommitId) || result.HadWrongVersion)
            {
                string reason = result.Message;
                logger.LogWarning("{count}  events not saved for \"{type}\" reason; {reason}", count, type,
                    reason);
            }
            else
            {
                var ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                logger.LogTrace("Saved {count} events for \"{type}\" in {ms}ms", count, type,
                    ms);

                // Project the stored representation, including provider-assigned headers.
                List<IEvent> persistedEvents = await ByAppendResult(result);

                foreach (var persisted in persistedEvents)
                {
                    configuration.PostSavePipeline?.Invoke(persisted);
                    if (denormalizerPipeline != null)
                        await denormalizerPipeline.HandleAsync(persisted);
                }

                domainObject.CommitChanges(result.CurrentVersion);
            }
            
            return result;
        }

        protected abstract Task<List<IEvent>> ByAppendResult(AppendResult result);

        public Task Remove<T>(string id) where T : class, IDomainObject
        {
            return RemoveStream(typeof(T), id);
        }


        protected abstract Task RemoveStream(Type domainObjectType, string id);

        public Task<long> GetVersion<T>(string id) where T : class, IDomainObject
        {
            string streamName = ResolveStreamName(id, typeof(T));
            return GetVersion(streamName);
        }

        public Task<long> GetVersion(Type domainObjectType, string id)
        {
            string streamName = ResolveStreamName(id, domainObjectType);
            return GetVersion(streamName);
        }

        protected abstract Task<long> GetVersion(string streamNaeme);

        public Task<bool> Exists<T>(T domainobject) where T : class, IDomainObject
        {
            return Exists<T>(domainobject.Id);
        }

        public Task<bool> Exists<T>(string id) where T : class, IDomainObject
        {
            string stream = ResolveStreamName(id, typeof(T));
            return ExistsStream(stream);
        }

        public Task<T> Get<T>(string id) where T : class, IDomainObject
        {
            return Get<T>(id, CancellationToken.None);
        }

        public Task<T> Get<T>(string id, long version) where T : class, IDomainObject
        {
            return Get<T>(id, version, CancellationToken.None);
        }

        public Task<T> Get<T>(string id, ISet<Type> eventTypes, CancellationToken token)
            where T : class, IDomainObject => LoadAsync<T>(id, null, eventTypes, token);

        public Task<T> Get<T>(string id, CancellationToken token) where T : class, IDomainObject =>
            LoadAsync<T>(id, null, null, token);

        public Task<T> Get<T>(string id, long version, CancellationToken token) where T : class, IDomainObject =>
            LoadAsync<T>(id, version, null, token);

        private Task<T> LoadAsync<T>(string id, long? version, ISet<Type> eventTypes, CancellationToken token)
            where T : class, IDomainObject =>
            RehydrateAsync(diContext.DomainObjectActivator.Resolve<T>(id), typeof(T), id, version, eventTypes, token);

        public Task<IDomainObject> Get(string id, Type domainObjectType)
        {
            return Get(id, domainObjectType, CancellationToken.None);
        }

        public Task<IDomainObject> Get(string id, Type domainObjectType, CancellationToken token) =>
            RehydrateAsync(diContext.DomainObjectActivator.Resolve(domainObjectType, id), domainObjectType,
                id, null, null, token);

        private async Task<T> RehydrateAsync<T>(T instance, Type type, string id, long? version,
            ISet<Type> eventTypes, CancellationToken token) where T : class, IDomainObject
        {
            var stream = ResolveStreamName(id, type);
            logger.LogTrace("Reading events for {Type} {Id}", type, id);
            var events = version.HasValue
                ? ReadEvents(stream, version.Value, token)
                : ReadEvents(stream, token);
            await instance.ApplyEvents(events, eventTypes);
            ApplyConfigToDomainObject(instance);
            return instance;
        }

        public async IAsyncEnumerable<DescribedEvent> EnumerateDescribed(EnumerateDirection direction, int limit,
            [EnumeratorCancellation] CancellationToken token)
        {
            await foreach (var entry in Enumerate(direction, limit, token))
            {
                var item = DescribeEvent(entry);
                yield return item;
            }
        }

        public async Task<List<DescribedEvent>> GetDescribedHistory<T>(string id) where T : class, IDomainObject
        {
            var entity = await Get<T>(id);
            var events = entity.GetCommittedEvents();

            var result = new List<DescribedEvent>(events.Count);
            foreach (var entry in events)
            {
                var item = DescribeEvent(entry);
                result.Add(item);
            }

            return result;
        }

        private static DescribedEvent DescribeEvent(IEvent entry)
        {
            DescribedEvent item;
            var described = entry as IDescribeableEvent;

            if (described != null)
            {
                item = new DescribedEvent(described.BuildTitle(), described.BuildDescription(), entry.Headers.Created,
                    entry, true);
            }
            else
            {
                item = new DescribedEvent(entry.GetType().Name, string.Empty, entry.Headers.Created, entry, false);
            }

            return item;
        }

        protected abstract Task<bool> ExistsStream(string streamName);

        protected abstract string ResolveStreamName(string id, Type aggregateType);

        protected abstract Task<AppendResult> SaveUncomittedEventsAsync<T>(T domainObject, bool versionCheck)
            where T : class, IDomainObject;

        protected abstract IAsyncEnumerable<IEvent> ReadEvents(string streamName, CancellationToken token);

        protected abstract IAsyncEnumerable<IEvent> ReadEvents(string streamName, long maxVersion,
            CancellationToken token);

        protected abstract IAsyncEnumerable<IEvent> ReadEvents(string streamName, ISet<Type> eventTypes,
            CancellationToken token);

        public abstract IAsyncEnumerable<IEvent> EnumerateAll(CancellationToken token);

        public abstract IAsyncEnumerable<IEvent> Enumerate(EnumerateDirection direction, int limit,
            CancellationToken token);


        public virtual IDomainObject New(Type domainObjectType, string id)
        {
            var instance = diContext.DomainObjectActivator.Resolve(domainObjectType, id);
            ApplyConfigToDomainObject(instance);
            return instance;
        }

        private void ApplyConfigToDomainObject<T>(T instance) where T : class, IDomainObject
        {
            instance.ApplyConfig(configuration, diContext, eventMapping, this);
        }
    }
}