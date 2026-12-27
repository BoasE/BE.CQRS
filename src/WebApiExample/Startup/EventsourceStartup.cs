using BE.CQRS.Data.MongoDb;
using BE.CQRS.Di.AspCore;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Denormalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace WebApiExample.Bootstrap;

public static class EventSourceSetup
{
    public static IServiceCollection AddCqrs(this IServiceCollection services, IConfiguration config,
        ILoggerFactory logger)
    {
        var source = new EventSourceConfiguration()
            .SetEventSecret(config["events:secret"])
            .SetDomainObjectAssemblies(typeof(SampleDomainObject).Assembly);
        services.AddSingleton(logger)
            .AddServiceProviderDomainObjectAcitvator()
            .AddMongoDomainObjectRepository(() => new MongoClient(config["events:host"]).GetDatabase(config["events:db"]))
            .AddDenormalization(new DenormalizerConfiguration())
            .AddConventionBasedInMemoryCommandBus(source)
            .AddEventSource(source);
        return services;
    }
}