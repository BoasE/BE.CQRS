using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Events.Handlers;
using BE.FluentGuard;

namespace BE.CQRS.Domain.States
{
    public abstract class StateBase : IFreezeableState
    {
        public TimeSpan Duration { get; private set; }
        public int AppliedEvents { get; private set; }
        public int InvokedMethods { get; private set; }

        private static readonly IEventMethodConvetion MethodConvetion = new OnPrefixEventMethodConvetion();

        private bool breakRequested;

        private static readonly ConditionalWeakTable<Type, EventHandlerRegistry> Registries = new();
        private readonly EventHandlerRegistry registry;

        public bool IsFrozen { get; private set; }

        protected StateBase()
        {
            registry = Registries.GetValue(GetType(), static type =>
            {
                var handlers = new EventHandlerRegistry();
                handlers.Add(MethodConvetion.ResolveEventMethods(type));
                return handlers;
            });
        }

        public void Execute(IEnumerable<IEvent> source)
        {
            Precondition.For(source, nameof(source)).NotNull();

            if (IsFrozen)
            {
                throw new InvalidOperationException("State is frozen and can't be executed again!");
            }

            var stamp = Stopwatch.GetTimestamp();
            foreach (IEvent entry in source)
            {
                On(entry);

                if (breakRequested)
                {
                    break;
                }
            }

            Duration = Stopwatch.GetElapsedTime(stamp);
            Freeze();
        }

        protected void Break()
        {
            breakRequested = true;
        }

        protected virtual void On(IEvent @event)
        {
            InvokeMethods(@event).Wait();
        }

        private async Task InvokeMethods(IEvent @event)
        {
            var methods = registry.ResolveMappings(@event.GetType());
            foreach (var method in methods)
            {
                await method.Invoker.InvokeAsync(this, @event).ConfigureAwait(false);
                InvokedMethods++;
            }

            if (methods.Length > 0)
            {
                AppliedEvents++;
            }
        }

        public void Freeze()
        {
            IsFrozen = true;
        }
    }
}