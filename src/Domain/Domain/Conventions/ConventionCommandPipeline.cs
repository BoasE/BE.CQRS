using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.DomainObjects;
using BE.FluentGuard;
using Microsoft.Extensions.Logging;

namespace BE.CQRS.Domain.Conventions
{
    public sealed class ConventionCommandPipeline : ICommandPipeline
    {
        private readonly CommandMethodMapping[] mappings;
        private readonly ConcurrentDictionary<Type, HandlerGroup[]> resolvedMappings = new();
        private readonly IConventionCommandInvoker invoker;
        private readonly ILogger logger;

        private sealed record HandlerGroup(Type DomainObjectType, IReadOnlyList<CommandMethodMapping> Methods);

        public static ConventionCommandPipeline CreateDefault(IDomainObjectRepository repo,
            ILoggerFactory loggerFactory, params Assembly[] asm)
        {
            return new ConventionCommandPipeline(new ConventionCommandInvoker(repo, loggerFactory),
                new DomainObjectLocator(),
                loggerFactory, asm);
        }

        public ConventionCommandPipeline(IConventionCommandInvoker invoker, IDomainObjectLocator locator,
            ILoggerFactory loggerFactory,
            IEnumerable<Assembly> domainObjectAssemblies)
        {
            this.invoker = invoker;
            logger = loggerFactory.CreateLogger<ConventionCommandPipeline>();
            var assemblies = domainObjectAssemblies.ToHashSet();
            var types = locator.ResolveDomainObjects(assemblies).ToArray();
            mappings = types.SelectMany(locator.ResolveConventionalMethods).ToArray();
            logger.LogInformation("Found {Count} domain objects in {AssemblyCount} assemblies",
                types.Length, assemblies.Count);
        }

        public Task ExecuteAsync(ICommand cmd)
        {
            Precondition.For(cmd, nameof(cmd)).IsValidCommand();
            var groups = resolvedMappings.GetOrAdd(cmd.GetType(), static (type, pipeline) =>
                pipeline.ResolveMappings(type), this);

            if (groups.Length == 0)
                return Task.CompletedTask;
            if (groups.Length == 1)
                return Invoke(groups[0], cmd);

            var tasks = new Task[groups.Length];
            for (var i = 0; i < groups.Length; i++)
                tasks[i] = Invoke(groups[i], cmd);

            return Task.WhenAll(tasks);
        }

        private Task Invoke(HandlerGroup group, ICommand command) =>
            invoker.InvokeAndSaveAsync(group.DomainObjectType, command, group.Methods);

        private HandlerGroup[] ResolveMappings(Type commandType) =>
            mappings.Where(method => method.CommandType.IsAssignableFrom(commandType))
                .GroupBy(method => method.DomainObjectType)
                .Select(group => new HandlerGroup(group.Key, Array.AsReadOnly(group.ToArray())))
                .ToArray();
    }
}