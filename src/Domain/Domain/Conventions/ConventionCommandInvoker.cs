using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Policies;
using BE.FluentGuard;
using Microsoft.Extensions.Logging;

namespace BE.CQRS.Domain.Conventions
{
    public sealed class ConventionCommandInvoker : IConventionCommandInvoker
    {
        private readonly IDomainObjectRepository repository;
        private readonly int retryCount = 10;
        private readonly RequiresAttributeValidator policyValidator = new RequiresAttributeValidator();
        private readonly ILogger logger;

        public ConventionCommandInvoker(IDomainObjectRepository repository, ILoggerFactory loggerFactory)
        {
            Precondition.For(() => repository).NotNull("Repository has to be set!");
            Precondition.For(() => loggerFactory).NotNull("loggerFactory has to be set!");

            logger = loggerFactory.CreateLogger<ConventionCommandInvoker>();
            this.repository = repository;
        }

        public async Task InvokeAndSaveAsync(Type domainObjectType, ICommand cmd,
            IEnumerable<CommandMethodMapping> commandMapping)
        {
            Precondition.For(domainObjectType, nameof(domainObjectType)).NotNull("Type has to be set!");
            Precondition.For(cmd, nameof(cmd)).IsValidCommand();
            if (commandMapping == null) throw new ArgumentNullException(nameof(commandMapping));

            var methods = commandMapping as IList<CommandMethodMapping> ?? new List<CommandMethodMapping>(commandMapping);
            if (methods.Count == 0)
                return;

            var kind = methods[0].Kind;
            for (var i = 1; i < methods.Count; i++)
            {
                if (methods[i].Kind != kind)
                    throw new NotSupportedException("A command must use one mapping kind per domain object.");
            }

            var preventVersionCheck = kind is CommandMethodMappingKind.Create or CommandMethodMappingKind.UpdateWithoutHistory;
            for (var attempt = 1; ; attempt++)
            {
                var instance = await InvokeAsync(domainObjectType, cmd, kind, methods);
                AppendResult result = await repository.SaveAsync((dynamic)instance, preventVersionCheck);
                if (!result.HadWrongVersion)
                    return;

                if (attempt == retryCount)
                {
                    logger.LogWarning("Version conflict after {Attempts} attempts for {Type} {Id}",
                        attempt, domainObjectType, cmd.DomainObjectId);
                    throw new VersionConflictException(domainObjectType.Name, cmd.DomainObjectId, result.CurrentVersion);
                }
            }
        }

        public async Task<IDomainObject> InvokeAsync(Type domainObjectType, ICommand cmd, CommandMethodMappingKind kind,
            IEnumerable<CommandMethodMapping> methodMappings)
        {
            var domainObject = kind is CommandMethodMappingKind.Create or CommandMethodMappingKind.UpdateWithoutHistory
                ? repository.New(domainObjectType, cmd.DomainObjectId)
                : await repository.Get(cmd.DomainObjectId, domainObjectType);

            var list = methodMappings as IList<CommandMethodMapping> ?? new List<CommandMethodMapping>(methodMappings);

            if (policyValidator.CheckPolicies(domainObject, cmd, list))
            {
                logger.LogTrace("Applying command on \"{domainObjectType}\" with id {domainObjectId}", domainObjectType,
                    cmd.DomainObjectId);
                await ApplyCommands(domainObject, cmd, list);
            }
            else
            {
                logger.LogTrace("Policy prevented command on \"{domainObjectType}\" with id {domainObjectId}",
                    domainObjectType, cmd.DomainObjectId);
            }

            return domainObject;
        }

        private static async Task ApplyCommands(IDomainObject domainObject, ICommand cmd,
            IList<CommandMethodMapping> group)
        {
            for (int i = 0; i < group.Count; i++)
            {
                await group[i].Invoker.InvokeAsync(domainObject, cmd);
            }
        }
    }
}