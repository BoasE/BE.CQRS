Developers can find storage-specific repository implementations here.

# Data

The [MongoDB repository](BE.CQRS.Data.MongoDb/MongoDomainObjectRepository.cs) implements
the [Domain](../Domain/README.md) contract. See [MongoDB registration](BE.CQRS.Data.MongoDb/MongoEventSourceStartup.cs)
to connect it to dependency injection.
