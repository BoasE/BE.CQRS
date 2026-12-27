using System.Threading.Tasks;

namespace BE.CQRS.Domain.Events.Handlers
{
    public interface IEventPipeline : IEventHandler
    {
        Task ExecuteAsync(IEvent message) => HandleAsync(message);
    }

    public interface IEventHandlerPipeline : IEventPipeline
    {
    }
}