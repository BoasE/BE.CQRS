using System;
using System.Threading.Tasks;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Conventions;
using BE.FluentGuard;
using Microsoft.Extensions.Logging;

namespace BE.CQRS.Domain.Commands
{
    public sealed class InMemoryCommandBus : CommandBusBase
    {
        private readonly ICommandPipeline handler;
        private readonly ILogger logger;

        public InMemoryCommandBus(ICommandPipeline handler, ILoggerFactory loggerFactory) : base(loggerFactory)
        {
            Precondition.For(() => handler).NotNull();
            logger = loggerFactory.CreateLogger<InMemoryCommandBus>();
            this.handler = handler;
        }

        private async Task<CommandBusResult> HandleCommand(ICommand cmd)
        {
            var type = cmd.GetType();

            CommandBusResult result;
            try
            {
                logger.LogTrace("Handling command \"{type}\" \"{id}\"", type, cmd.DomainObjectId);
                await handler.ExecuteAsync(cmd);
                result = CommandBusResult.Succeeded();
            }
            catch (Exception err)
            {
                LogError(err, type);

                result = CommandBusResult.Failed(err);
            }

            return result;
        }
        private void LogError(Exception err, Type type)
        {
            var msg = err.Message;
            logger.LogError(err, "Error handling command \"{type}\" - {msg}", type, msg);
        }

        protected override async Task<CommandBusResult> EnqueueInternalAsync(ICommand cmd)
        {
            Precondition.For(cmd, nameof(cmd)).IsValidCommand();
            CommandBusResult result = await HandleCommand(cmd);
            return result;
        }

        public static InMemoryCommandBus CreateConventionCommandBus(IDomainObjectRepository repository,
            ILoggerFactory loggerFactory,
            EventSourceConfiguration configuration)
        {
            Precondition.For(repository, nameof(repository)).NotNull();
            Precondition.For(loggerFactory, nameof(loggerFactory)).NotNull();
            Precondition.For(configuration, nameof(configuration)).NotNull();

            var logger = loggerFactory.CreateLogger<InMemoryCommandBus>();
            logger.LogInformation("Building InMemory CommandBus with convention based pipeline");

            var pipeline = ConventionCommandPipeline.CreateDefault(repository, loggerFactory,
                configuration.DomainObjectAssemblies.ToArray());
            return new InMemoryCommandBus(pipeline, loggerFactory);
        }
    }
}