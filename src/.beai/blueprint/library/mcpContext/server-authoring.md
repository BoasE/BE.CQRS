Server authors: use this workflow when creating MCP servers or changing their capabilities.

# LLM-assisted MCP server authoring

Reviewed: 2026-11-11 against the `2026-07-28` documentation. Apply target decisions before these reusable defaults.

## Establish the contract

1. Identify the user outcome, existing application services, language/runtime, exact SDK version, intended host/client
   products, transport and deployment. Inspect the repository; do not infer client support from a vendor name.
2. Read [protocol and primitives](protocol-and-primitives.md) when selecting capabilities. Use tools for bounded
   operations, resources for URI-addressable context, and prompts for reusable user-selected workflows. Expose only
   what the task needs; a server does not need all three.
3. Use an official SDK for the chosen language. Check its supported protocol revisions rather than assuming every SDK
   implements the latest docs. Let the SDK implement framing, metadata, discovery and version compatibility.
4. Choose local stdio for access that must run on the user's machine, or Streamable HTTP for a hosted service.
   A tutorial's stdio example is not a production hosting decision. Read [transports](transports-and-hosting.md) only
   when selecting/changing that boundary; its ASP.NET/C# examples apply to .NET, not other SDKs.
5. Before introducing local process/file access, remote exposure, credentials or untrusted URLs, select the matching
   [security topic](security/README.md). Do not defer access controls until after tools become callable.

## Implement a small, discoverable surface

- Keep application behavior outside MCP adapters. Reuse existing validation, authorization and business services;
  adapters own protocol mapping. Apply [C# conventions](coding-guidelines.md) only in C# projects.
- Give tools stable, distinctive names and concise descriptions: when to use them, required inputs, units/formats,
  limits, side effects and result meaning. Descriptions must work independently of catalog order or sibling tools.
- Publish accurate input schemas and output schemas where appropriate; validate inputs at runtime. Return bounded,
  structured results with useful text fallback where the SDK/protocol supports it. Avoid raw unbounded API payloads.
- Distinguish tool execution failures from malformed protocol requests. Return actionable, sanitized errors through
  the SDK's error model, not success-shaped failure text. Propagate cancellation and bound I/O/time/result sizes.
- Treat read-only, destructive, idempotent and open-world annotations as accurate hints, never authorization.
- Keep runtime server instructions separate from coding-agent guidance. Use the target's adopted
  [result/instruction contract](../profiles/ADR-016-mcp-boundary.md); do not copy this authoring guide into runtime
  instructions or silently impose its repository-specific envelope as a protocol requirement.
- For stdio, keep stdout exclusively for protocol messages and send diagnostics to stderr. Resolve content/config
  paths independently of the caller's working directory.

## Prove the result

- Test application behavior, schemas, invalid arguments, upstream failure and cancellation before involving an LLM.
- Use the [verification checklist](verification-and-migration.md) to discover and invoke the implemented primitives
  with Inspector or an SDK client, then repeat representative scenarios in each intended host.
- Test optional elicitation, notifications, Apps or Tasks only when needed and supported by the actual client.
  Supply a useful basic path when optional features are unavailable; read [interoperability](client-interoperability.md)
  for those tasks.
- Report build, protocol, package, auth and live-client evidence separately. Include versions, transport, date and
  remaining gaps. Never label an example server, successful login or valid manifest as production acceptance.

Sources: [intro](https://modelcontextprotocol.io/docs/2026-07-28/getting-started/intro),
[build server](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-server),
[server concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/server-concepts),
[SDK directory](https://modelcontextprotocol.io/docs/2026-07-28/sdk).
The [source register](sources-and-maintenance.md) owns refresh evidence; read it only for source/version maintenance.