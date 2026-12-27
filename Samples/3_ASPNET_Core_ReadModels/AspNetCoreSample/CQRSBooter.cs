using System;
using System.Threading.Tasks;
using AspNetCoreSample.Denormalizer;
using AspNetCoreSample.Domain;
using BE.CQRS.Data.MongoDb;
using BE.CQRS.Di.AspCore;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.Denormalization;
using BE.CQRS.Domain.Events.Handlers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace AspNetCoreSample;

public static class CQRSBooter
{
    public static IServiceCollection AddCqrs(this IServiceCollection services, IConfiguration config)
    {
        var database = new MongoClient(config["CustomerDatabase:MongoDb:Host"])
            .GetDatabase(config["CustomerDatabase:MongoDb:Name"]);
        var source = new EventSourceConfiguration()
            .SetEventSecret(config["Events:Secret"])
            .SetDomainObjectAssemblies(typeof(Customer).Assembly);

        services.AddSingleton(database)
            .AddServiceProviderDomainObjectAcitvator()
            .AddMongoDomainObjectRepository(database)
            .AddConventionBasedInMemoryCommandBus(source)
            .AddEventSource(source);

        var projections = new DenormalizerConfiguration()
            .SetDenormalizerAssemblies(typeof(CustomerDenormalizer).Assembly);
        return services.AddSingleton<IDenormalizerContext>(new DenormalizerContext(database))
            .AddServiceProviderDenormalizerActivator()
            .AddDenormalization(projections)
            .AddMongoEventPositionGateway(database)
            .AddMongoDbEventSubscriber(database)
            .AddSingleton<IEventHandler>(provider => new ConventionEventHandler(
                provider.GetRequiredService<DenormalizerDiContext>(),
                provider.GetRequiredService<ILogger<ConventionEventHandler>>(), null, projections.DenormalizerAssemblies))
            .AddSingleton<EventDenormalizer>()
            .AddHostedService<CustomerProjectionWorker>();
    }

    private sealed class CustomerProjectionWorker(EventDenormalizer projection, IEventSubscriber subscriber)
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var registration = stoppingToken.Register(subscriber.Stop);
            await projection.StartAsync(TimeSpan.FromMilliseconds(250));
        }
    }
}
