Agents: before implementation, verify project development and hosting facts.

# Project context

Read [the soul](soul.project.md) for task-relevant reading.

| Boundary                         | Declared project fact                                                                 |
|----------------------------------|---------------------------------------------------------------------------------------|
| Project                          | BE.CQRS                                                                               |
| Owner                            | BoasE (package author, presumed decision owner)                                       |
| Development location / OS        | Local Windows workspace, Europe/Berlin for Daily Logs                                 |
| IDE and tooling                  | JetBrains Rider MCP on BE.CQRS.sln and JetBrains Air                                  |
| .NET / C# targets                | .NET 11 / C# 15                                                                       |
| Application surfaces             | NuGet libraries, ASP.NET Core adapters, sample WebApplication and console Testrunner  |
| Hosting location / provider      | Consumer managed. Production provider and region unknown.                             |
| Runtime / deployment stack       | Managed .NET 11. Package workflow defined under src. Deployment unknown.              |
| Persistence                      | MongoDB adapter. Other supported providers need owner review.                         |
| Event meaning                    | Event sourcing. Repository reads persisted events and applies them to domain objects. |
| MCP transport / auth             | No product MCP server identified / Consumer policy unknown                            |
| Test framework / assertion style | xUnit 2 and built-in Assert                                                           |

Unknown facts are placeholders, not evidence. Confirm them against project files, deployment manifests and runbooks. Do
not infer a production location from a local build or a framework version from a different repository.

## Evidence

- [Build targets](../Directory.Build.props) and [package versions](../Directory.Packages.props)
- [Solution](../BE.CQRS.sln), [Domain package](../Domain/Domain/Domain.csproj)
  and [tests](../Domain/Domain.Tests/Domain.Tests.csproj)
- [Repository rehydration](../Domain/Domain/DomainObjectRepositoryBase.cs#L203-L206)
  and [MongoDB adapter](../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj)
- [Packaging definition](../.github/workflows/nuget-pack.yml)
  and [runtime bootstrap](../WebApplication/Bootstrap/EventsourceStartup.cs)
