using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using BE.CQRS.Domain.Denormalization;
using BE.FluentGuard;
using Microsoft.Extensions.Logging;

namespace BE.CQRS.Domain.Events.Handlers
{
    public sealed class ConventionEventHandler : IEventHandlerPipeline
    {
        private static readonly DenormalizerLocator Locator = new();
        private static readonly OnPrefixEventMethodConvetion Convention = new();
        private readonly EventHandlerRegistry registry = new();
        private readonly Dictionary<TypeInfo, object> instances = new();
        private readonly ConcurrentDictionary<Type, Binding[]> resolvedMappings = new();
        private readonly ILogger logger;
        private readonly IBackgroundEventQueue backgroundEventQueue;

        private readonly record struct Binding(object Instance, EventHandlerMethod Method);

        public int HandlerCount => instances.Count;

        public ConventionEventHandler(DenormalizerDiContext diContext, ILogger<ConventionEventHandler> logger,
            IBackgroundEventQueue backgroundEventQueue = null, params Assembly[] projectors)
            : this(diContext.DenormalizerActivator.ResolveDenormalizer, projectors)
        {
            this.backgroundEventQueue = backgroundEventQueue;
            this.logger = logger;
            logger?.LogInformation("Bound {Count} denormalizers with {BackgroundCount} background methods",
                HandlerCount, registry.BackgroundMethodCount);
        }

        public ConventionEventHandler(Func<Type, object> factory, params Assembly[] projectors)
        {
            Precondition.For(projectors, nameof(projectors)).NotNull().True(x => x.Length > 0);
            foreach (var projector in projectors.Distinct().SelectMany(Locator.DenormalizerFromAsm))
            {
                var methods = Convention.ResolveEventMethods(projector.Type).ToArray();
                if (methods.Length == 0)
                    continue;

                instances.Add(projector.Type.GetTypeInfo(), factory(projector.Type));
                registry.Add(methods);
            }
        }

        public async Task HandleAsync(IEvent @event)
        {
            var type = @event.GetType();
            var bindings = resolvedMappings.GetOrAdd(type, static (key, handler) => handler.ResolveMappings(key), this);
            var start = Stopwatch.GetTimestamp();
            foreach (var binding in bindings)
            {
                if (binding.Method.Background && backgroundEventQueue != null)
                    await QueueAsync(@event, binding);
                else
                    await SafeInvoke(@event, binding.Method, binding.Instance);
            }

            if (logger?.IsEnabled(LogLevel.Trace) == true)
                logger.LogTrace("Handled {Type} in {ElapsedMs} ms", type, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }

        private Binding[] ResolveMappings(Type type) =>
            registry.ResolveMappings(type)
                .GroupBy(method => method.ParentType)
                .SelectMany(group => group.Select(method => new Binding(instances[group.Key], method)))
                .ToArray();

        private Task QueueAsync(IEvent @event, Binding binding) =>
            backgroundEventQueue.QueueBackgroundWorkItemAsync(_ => SafeInvoke(@event, binding.Method, binding.Instance));

        private async Task SafeInvoke(IEvent @event, EventHandlerMethod method, object instance)
        {
            try
            {
                await method.Invoker.InvokeAsync(instance, @event);
            }
            catch (Exception error) when (logger != null)
            {
                logger.LogError(error, "Error handling {EventType} in {Handler}", @event.GetType(), method.ParentType);
            }
        }
    }
}