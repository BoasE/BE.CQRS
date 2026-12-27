Agents: read this index only for MCP server creation, changes, review or troubleshooting.

# MCP server context

Official documentation reviewed: 2026-11-11. Protocol baseline: MCP `2026-07-28`.
This is reusable guidance, not accepted target architecture. Confirm the target's language, SDK version, client,
transport and existing decisions. Skip this folder for unrelated tasks, even in a project that happens to use MCP.
Read only the matching topic below; links are conditional routes, not an instruction to preload their targets.

| Task | Read |
| --- | --- |
| Create a server or materially change its capabilities | [Server authoring](server-authoring.md) |
| Choose primitives, protocol revision or optional client capabilities | [Protocol and primitives](protocol-and-primitives.md) |
| Select an SDK; implement in C# only if .NET is confirmed | [SDK landscape](sdk-landscape.md); [C# coding](coding-guidelines.md) only for C# |
| Change transport, hosting or deployment | [Transports and hosting](transports-and-hosting.md) |
| Review security, change access/exposure, install local executables, or add untrusted I/O | [Security index](security/README.md), then only the applicable security topic |
| Debug, test or migrate protocol behavior | [Verification and migration](verification-and-migration.md) |
| Integrate a host/client or support optional client features | [Client interoperability](client-interoperability.md) |
| Package, install or publish | [Packaging and distribution](packaging-and-distribution.md) |
| Refresh this guidance from upstream documentation | [Update MCP guidance skill](../../llm-setup/skills/update-mcp-guidance/SKILL.md) and [source register](sources-and-maintenance.md) |

Use the narrower references below only when their stated condition applies.

| Document                                                    | Use it for                                                                                              |
|-------------------------------------------------------------|---------------------------------------------------------------------------------------------------------|
| [Result and instruction contract](../profiles/ADR-016-mcp-boundary.md) | Read envelopes, result guidance and dedicated LLM instructions. |
| [Integration verification](../profiles/ADR-030-mcp-bruno-integration.md) | Changed-tool assertions and ordered scenarios. |
| [Remote authorization with Auth0](remote-auth-auth0.md)     | Auth0-specific configuration only when that provider is used; start with provider-neutral [authorization](security/authorization.md). |
| [Client feature comparison](client-feature-comparison.md)   | Evidence-bounded OpenAI and Anthropic product support by client surface.                                |
| [MCP Events](mcp-events.md)                                 | OpenAI's draft webhook integration and its distinction from MCP notifications and Claude Code channels. |

## Repository defaults, not protocol requirements

- Use an official SDK for the confirmed language; use the official C# SDK for C#. Keep domain behavior independent of MCP.
- Prefer a local stdio host for a local server and a stateless Streamable HTTP host for an online server. Give each
  transport its own hosting/composition class or project.
- This library defaults to OAuth for online private/user-specific capabilities. MCP authorization itself is optional;
  document any intentionally public service. Stdio does not use HTTP OAuth. Loopback HTTP still needs its own threat
  assessment; locality is not proof of authorization. Load the relevant security topic when changing those boundaries.
- Package the server executable separately from host-specific plugins and skills. A manifest or ZIP does not deploy a
  remote server or prove that a client can call it.
- Treat client support as product- and version-specific. An SDK capability alone does not prove that ChatGPT, Codex,
  Claude Code, Claude Desktop, or an API connector uses it.

The supplied local documentation informed the reusable rules. Its project identities, endpoints, tokens, package
versions, and historical rollout status have not been carried into this library.
See [sources and maintenance](sources-and-maintenance.md) for revalidated points and open compatibility checks.

To assess an existing C# server against this context, use the read-only
[mcp-server-review skill](../../llm-setup/skills/mcp-server-review/SKILL.md).
