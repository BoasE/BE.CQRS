Product owners can review the proposed BE.CQRS goals and decide release priorities here.

# BE.CQRS product requirements

**Draft for review** · .NET libraries and their integration examples · Proposed owner BoasE

## Users and problem

The likely users are .NET developers who need to process commands, rebuild domain state from stored events
and maintain read models. They need a predictable way to connect these operations to their own application
and persistence provider. The [repository overview](../../README.md#key-concepts) describes this workflow.

## Proposed goals and measures

| Outcome for a developer                                             | How to evaluate it                                                                  | Evidence for the proposal                                                                                                         |
|---------------------------------------------------------------------|-------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|
| Register a domain assembly twice without duplicate command handling | Observe one invocation and one binding in the repeated-registration scenario        | [Assembly registration](../Domain/Domain/Conventions/ConventionCommandPipeline.cs#L33-L42)                                 |
| Restore a domain object from committed history                      | Compare state before a restart and after replay over the same stream                | [Repository](../Domain/Domain/DomainObjectRepositoryBase.cs#L203-L206)                                                            |
| Rebuild a read model after a projection change                      | Compare projected values from a fresh rebuild and incremental updates               | [Projection rebuild](../Domain/Domain/Denormalization/ProjectionRebuilder.cs#L30-L35)                                             |
| Integrate a compatible package set in a .NET 10 application         | Restore in a clean consumer and resolve the repository through the sample bootstrap | [Package notes](../Domain/Domain/Domain.csproj#L5-L18) and [bootstrap](../WebApplication/Bootstrap/EventsourceStartup.cs#L27-L32) |

These are proposed checks. Baselines, release thresholds and priority order remain open.
The [feature index](fdr/README.md) has no approved FDRs yet. Link future feature acceptance to its own record.

## Scope and evidence

Commit `c8c9319` addresses duplicate registration. A separate local regression test (`cd556ed`) covers repeated assembly registration.
The [Domain release notes](../Domain/Domain/Domain.csproj#L7) mention .NET 10. The
[MongoDB package](../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj#L7-L18) mentions event header fixes.
These changes motivate compatibility checks. They do not establish release priorities.

## Decisions for the owner

- Is the primary audience internal projects, external NuGet consumers or both?
- Which matters most for the next release — compatibility, ease of integration, performance, documentation or provider
  coverage?
- Which replay and concurrency guarantees and release checks should consumers be able to rely on?
- The [repository overview](../../README.md#persistance) describes EventStore and experimental MongoDB.
  The [solution](../BE.CQRS.sln) includes the MongoDB adapter. Which providers and versions are supported today?
