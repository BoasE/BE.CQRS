using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace BE.CQRS.Domain.Events.Handlers
{
    public sealed class EventHandlerRegistry : IEventHandlerRegistry
    {
        private readonly Dictionary<TypeInfo, List<EventHandlerMethod>> knownEventMethods = new();
        private readonly ConcurrentDictionary<Type, EventHandlerMethod[]> resolvedMappings = new();

        public int Count => knownEventMethods.Count;
        public int BackgroundMethodCount => knownEventMethods.Values.Sum(group => group.Count(method => method.Background));

        public void Add(IEnumerable<EventHandlerMethod> methods)
        {
            foreach (var method in methods)
            {
                if (!knownEventMethods.TryGetValue(method.EventTypeInfo, out var group))
                    knownEventMethods.Add(method.EventTypeInfo, group = []);

                group.Add(method);
            }
            resolvedMappings.Clear();
        }

        // Public callers own the returned array. Dispatch can reuse the cached bindings.
        public EventHandlerMethod[] Resolve(Type eventType) => ResolveMappings(eventType).ToArray();

        internal EventHandlerMethod[] ResolveMappings(Type eventType) =>
            resolvedMappings.GetOrAdd(eventType, static (type, registry) => registry.FindMatchingEvents(type.GetTypeInfo()), this);

        private EventHandlerMethod[] FindMatchingEvents(TypeInfo eventType) =>
            knownEventMethods.Where(pair => pair.Key.IsAssignableFrom(eventType))
                .SelectMany(pair => pair.Value)
                .ToArray();
    }
}