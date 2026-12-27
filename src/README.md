Developers can use this guide to find BE.CQRS components and project decisions.

# BE.CQRS

BE.CQRS provides .NET 11 libraries for commands, domain objects and event streams.

Open the [interactive framework guide](specs/guides/cqrs.html) in a browser. Select a step to see its implementation.
Use the write lab to compare pending, committed and projected events. The final chapter lists proposed improvements.

## Build and run

Use the .NET 11 SDK. Run `dotnet test BE.CQRS.sln -c Release` from this folder.
[Build targets](Directory.Build.props) and [package versions](Directory.Packages.props) apply to the projects in src.
The [samples](../Samples) use project references. Build their solutions separately, along with
[UnityDi](Di/UnityDi/UnityDi.csproj) and [WebApiExample](WebApiExample/WebApiExample.csproj).

Before running a sample, supply `Events__Secret` and configure its MongoDB connection.
Use the original value for existing event histories. Never commit the secret.

## Code navigation

Open [BE.CQRS.sln](BE.CQRS.sln) in Rider. Start with [Domain](Domain/README.md), [Data](Data/README.md)
or [dependency injection](Di/README.md). See the [product draft](specs/PRD.md) for open scope questions.

## Project guidance

Start at [llms.txt](llms.txt) and the [soul index](specs/soul.project.md).
See [specifications](specs/README.md) for decisions and issues, [Daily Logs](DAILYLOG.md) for changes,
and the [setup ledger](.beai/setup.md) for host and skill routes.
