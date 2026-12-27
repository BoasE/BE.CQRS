---
name: mcp-server-review
description: Review C# MCP servers for fixes, features and updates.
---

# Review a C# MCP server

C# MCP maintainers: inspect an existing server and return an evidence-backed improvement plan without changing it.

## Establish the target

- Use the [MCP context index](../../../library/mcpContext/README.md) to select relevant topic guidance, not the
  entire library. Load security details only for the boundaries being assessed.
- Identify the exact solution/project and repository revision. Read its complete agent instructions, relevant accepted
  decisions, and current changes before evaluating it. Ask for a missing target path or a client requirement that
  materially changes the conclusion; continue independent inspection meanwhile.
- Determine which hosts actually use the server (for example Claude Code, ChatGPT plugin, Codex, an API connector),
  whether it is local or online, its transport, deployment, and distribution artifacts. A client product name is more
  useful than a vendor name. Mark unknowns rather than inventing them.
- Use Rider MCP for project, dependency, symbol, and usage inspection when the exact .NET project is open. Use shell
  inspection when Rider cannot access it, and state the limitation. Inspect source and configuration; do not infer
  runtime behavior from documentation alone.
- This is a read-only assessment. Do not edit files, install packages, restore, build, run tests, log in, or call a live
  endpoint unless the user separately requests that work. A package-list command is acceptable only with `--no-restore`
  and existing assets; otherwise inspect the manifests and official package pages.

## Inspect implementation and contracts

1. Map the host entry points, standard or custom transports, SDK packages, negotiated protocol assumptions, DI
   registrations, MCP capability classes, application services, authorization boundary, and release artifacts. Inspect
   `.csproj`, `Directory.Packages.props`, `Directory.Build.props`, `global.json`, lock files, NuGet configuration,
   containers, manifests, and client configuration when present.
2. Trace representative tools, resources, and prompts from registration through their application services. Identify
   domain logic inside MCP adapters, multiple unrelated capabilities in one class, transport branching in capabilities,
   service-locator patterns, inappropriate lifetimes, missing cancellation for I/O, stdout logging on stdio, unclear
   schemas/descriptions, inaccurate `ReadOnly`/`Destructive`/`Idempotent`/`OpenWorld` annotations, and public
   name/schema changes. Treat about five simple adapter statements as a review signal, not a rule that permits short
   domain logic.
3. Check whether each transport has its own host/composition class or project, shares application services through
   `IServiceCollection`, and uses the transport appropriate to the actual client. Distinguish standard stdio/Streamable
   HTTP, legacy SSE compatibility, and custom client-specific transport. Do not recommend a transport migration without
   a client and deployment reason.
4. For an online MCP endpoint, examine OAuth protected-resource discovery/challenge, exact resource/audience, token
   validation, authorization per operation, proxy/TLS behavior, and the actual provider/client registration path.
   Include Auth0-specific grant, resource-parameter, and connection checks only if Auth0 is used. Stdio does not use
   HTTP OAuth; loopback HTTP needs explicit caller-access assessment. A downstream API credential is a separate boundary.
5. Inspect capability and packaging fit: tools versus stable addressable resources versus user-selected prompts;
   structured results; optional Apps, Tasks, change notifications, OpenAI MCP Events, or Claude Code channels; server
   binary/container/NuGet tool/MCPB/plugin/registry. Only recommend a feature for a named use case and a client that
   documents or demonstrably supports it. Keep protocol, C# SDK, client support, packaging, installation, OAuth, and
   live use as separate evidence levels.

## Check what is newer

- On every run, use [current primary sources](references/current-sources.md) to compare the installed SDK and .NET
  target with currently released versions and support policy. Inspect the project's actual version source and resolved
  version; report latest stable and preview separately. Check C# SDK release notes and migration guidance before
  recommending a major update. Check other directly relevant package versions, deprecation or vulnerability notices, and
  target framework support when evidence is available.
- Recheck the current MCP specification and the documentation for **each intended client product** before claiming new
  protocol or client features. A published protocol extension or SDK API does not prove the client exposes it. Verify
  plugin and MCPB schema changes only for package types the project uses or plans to use.
- Record the check date, exact current and candidate versions, official source URL, compatibility or migration impact,
  and whether the claim was observed in code, documented by a vendor, or verified live. If a feed or page is
  unavailable, say `not verified`; never fill in a latest version from memory or a stale repository guide.

## Report

Lead with a short project snapshot and the highest-value actions. Then present three compact sections: **Improve now**,
**Consider as features**, and **Update candidates**. For every recommendation include:

| Field    | Required content                                                                                                                  |
|----------|-----------------------------------------------------------------------------------------------------------------------------------|
| Evidence | Clickable project file and line/symbol, current behavior, and an authoritative link for external claims.                          |
| Change   | Concrete action and affected layer/artifact; preserve public MCP names and accepted project decisions unless change is justified. |
| Why now  | User-visible benefit or specific correctness, security, compatibility, or maintenance risk.                                       |
| Decision | Priority, rough effort, client/transport prerequisite, and a way to verify after implementation.                                  |

For version updates, add `current → latest stable` (and preview only if relevant), target framework constraints,
breaking changes, and whether the update can be independent or needs migration. Rank by actual risk and value, not
version number alone. Include a brief **Unverified / questions** section for missing client, runtime, feed, or live
evidence. Do not turn absence of optional MCP features into a defect.

Use this skill to analyze and recommend. If the user later asks to implement recommendations, follow the target
project's normal change and verification workflow.
