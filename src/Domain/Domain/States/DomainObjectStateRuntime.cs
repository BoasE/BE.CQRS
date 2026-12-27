using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Policies;

namespace BE.CQRS.Domain.States
{
    public sealed class DomainObjectStateRuntime
    {
        private readonly IStateEventMapping stateToEventMapper;
        private readonly EventsourceDIContext diContext;
        private readonly IDomainObject domainObject;

        public DomainObjectStateRuntime(IDomainObject domainObject, EventsourceDIContext diContext,
            IStateEventMapping mapper, EventSourceConfiguration config)
        {
            this.domainObject = domainObject;
            this.diContext = diContext;
            stateToEventMapper = mapper;
        }

        public bool Policy<T>(bool includeUncommitted) where T : PolicyBase, new()
        {
            var state = new T();

            ExecuteState(includeUncommitted, state);

            return state.IsValid();
        }

        public bool Policy<T>(ICommand command, bool includeUncommitted) where T : PolicyBase
        {
            return Policy(typeof(T), command, includeUncommitted);
        }

        private static bool IsCommandPolicy(Type policy)
        {
            for (var type = policy; type != null; type = type.BaseType)
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(CommandPolicyBase<>))
                    return true;
            }
            return false;
        }

        public bool Policy(Type policy, ICommand command, bool includeUncommitted)
        {
            PolicyBase state;
            if (IsCommandPolicy(policy))
                state = Activator.CreateInstance(policy, command) as PolicyBase;
            else
                state = Activator.CreateInstance(policy) as PolicyBase;

            if (state == null)
                throw new InvalidOperationException();

            ExecuteState(includeUncommitted, state);

            return state.IsValid();
        }

        public T State<T>(bool excludeUncommitted) where T : class, IState
        {
            var state = diContext.StateActivator.ResolveState<T>();

            ExecuteState(excludeUncommitted, state);

            return state;
        }

        private void ExecuteState(bool excludeUncommitted, IState state)
        {
            var committed = domainObject.GetCommittedEvents();
            var pending = excludeUncommitted ? null : domainObject.GetUncommittedEvents();
            var snapshot = new List<IEvent>(committed.Count + (pending?.Count ?? 0));
            snapshot.AddRange(committed);
            if (pending != null)
                snapshot.AddRange(pending);

            var required = stateToEventMapper.ResolveRequiredEvents(state);
            if (required is { Count: > 0 })
                FilterForRequiredEvents(snapshot, required.ToArray());

            state.Execute(snapshot);
        }

        // Compact the private snapshot before any state callback can observe it.
        private static void FilterForRequiredEvents(List<IEvent> snapshot, ReadOnlySpan<Type> required)
        {
            var events = CollectionsMarshal.AsSpan(snapshot);
            var kept = 0;
            foreach (var entry in events)
            {
                foreach (var type in required)
                {
                    if (!type.IsInstanceOfType(entry))
                        continue;

                    events[kept++] = entry;
                    break;
                }
            }

            snapshot.RemoveRange(kept, snapshot.Count - kept);
        }
    }
}