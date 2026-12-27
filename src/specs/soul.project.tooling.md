Developers should use Rider MCP first for BE.CQRS code work and report what they verified.

# Tooling

Start with the [soul](soul.project.md). For C# and .NET tasks, bind Rider MCP to this exact solution.
Use Rider for project discovery, navigation, symbol lookups, usages and file, class or member renames.
Prefer its refactoring tools, inspections and builds. Use shell tools only when Rider is unavailable
or lacks the required operation. Explain the limitation. Keep Brave Mode off.

Check [project context](soul.project.context.md) for framework targets and tests.
Use the [ADR index](adr/README.md) to check which proposals have been accepted.
Follow the nearest component README. Report checks, scope, revision and exclusions.
Documentation checks cannot establish runtime behavior.

## Conditional routes

- For Rider or Junie session recovery, read the [Air history guide](../.beai/blueprint/library/tooling/jetbrains-air-history.md).
- For MCP or Bruno work, check the [setup ledger](../.beai/setup.md) for applicability first.
  Resolve the collection, environments and adopted owners before writing requests.
  Use the [Bruno guide](../.beai/blueprint/library/tooling/bruno.md) for collection changes.
- For future MCP contracts or integration, review the [profile candidates](../.beai/blueprint/library/profiles/README.md)
  for ADR-016 and ADR-030. Follow the [security index](../.beai/blueprint/library/mcpContext/security/README.md)
  only for security-related tasks.
