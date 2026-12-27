Maintainers: refresh dated MCP claims from primary sources and keep one owner per topic.

# Sources, consolidation, and maintenance

Official documentation refresh: 2026-11-11. Protocol baseline: `2026-07-28`, confirmed by the official versioning page.
The requested pages below returned HTTP 200 through their canonical HTML and/or official `.md` equivalents.
Review covered relevant explanatory/security sections and representative tutorial text, not every repeated language
example. No SDK examples were compiled and no live MCP host, OAuth deployment or Inspector session was exercised.
Existing product/provider-specific claims outside this refresh retain their prior evidence date; do not infer that
the whole client matrix, C# SDK API surface or Auth0 runbook was revalidated.

## Official documentation coverage — 2026-11-11

Use this map for maintenance, not as a startup reading list. The [MCP index](README.md) owns task selection.

| Official source | Owning guidance / extracted concern |
| --- | --- |
| [Introduction](https://modelcontextprotocol.io/docs/2026-07-28/getting-started/intro) | [Server authoring](server-authoring.md): MCP connects hosts to external capabilities, not model orchestration. |
| [Build server](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-server) | [Server authoring](server-authoring.md): SDK-first implementation, schemas, stdio and connection checks. |
| [Client best practices](https://modelcontextprotocol.io/docs/2026-07-28/develop/clients/client-best-practices) | [Interoperability](client-interoperability.md): progressive discovery, output schemas, bounded results and caching. |
| [Debugging](https://modelcontextprotocol.io/docs/2026-07-28/tools/debugging) | [Verification](verification-and-migration.md#debugging-and-inspector): metadata/version failures, launch/config/log diagnosis. |
| [Examples](https://modelcontextprotocol.io/examples) | [Interoperability](client-interoperability.md): reference vs archived examples; no production guarantee. |
| [Inspector](https://modelcontextprotocol.io/docs/2026-07-28/tools/inspector) | [Verification](verification-and-migration.md#debugging-and-inspector): protocol checks, CLI/UI modes and secret-storage caution. |
| [Architecture](https://modelcontextprotocol.io/docs/2026-07-28/learn/architecture) | [Protocol](protocol-and-primitives.md): host/client/server roles, data/transport layers and capability discovery. |
| [Server concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/server-concepts) | [Protocol](protocol-and-primitives.md): tools, resources and prompts. |
| [Client concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/client-concepts) | [Interoperability](client-interoperability.md): optional elicitation; deprecated roots/sampling, advisory roots. |
| [Versioning](https://modelcontextprotocol.io/docs/2026-07-28/learn/versioning) | [Protocol](protocol-and-primitives.md): per-request negotiation and revision-scoped compatibility. |
| [Connect local](https://modelcontextprotocol.io/docs/2026-07-28/develop/connect-local-servers) | [Interoperability](client-interoperability.md): explicit launch command, paths, environment and client configuration. |
| [Connect remote](https://modelcontextprotocol.io/docs/2026-07-28/develop/connect-remote-servers) | [Interoperability](client-interoperability.md): endpoint/connector setup and independent authentication checks. |
| [Build with Agent Skills](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-with-agent-skills) | [Interoperability](client-interoperability.md): development skills vs runtime tools, deployment/package choices. |
| [SDK directory](https://modelcontextprotocol.io/docs/2026-07-28/sdk) | [SDK selection](sdk-landscape.md): choose by target language and supported revision, not tutorial language. |
| [Build client](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-client) | [Interoperability](client-interoperability.md): scoped lifecycle, error handling and server shutdown; representative prose, not every language tab. |
| [Authorization](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/authorization) | [HTTP authorization](security/authorization.md): discovery, challenges, resource audience, scopes and validation. |
| [Security best practices](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/security_best_practices) | [Threat controls](security/threat-controls.md): confused deputy, passthrough, SSRF, state handles and proxy boundaries. |
| [Local server security](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/local-server-security) | [Local controls](security/local-server-security.md): provenance, isolation, credentials, filesystem and egress. |

The [authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization)
was additionally checked for normative token, audience, challenge and client/provider boundaries. Tutorials explain
recommended practice; they do not override the specification. Recheck a precise MUST/SHOULD in its normative owner.

## Earlier consolidation — 2026-10-09

Read the supplied local architecture decision, development guide,
Auth0 runbook, authentication report, distribution guide, reimplementation guide, and ADR discovery indexes. They
provided architecture, packaging, and verification practices. This reusable library intentionally omits their
application identities, endpoint values, client IDs, code symbols, dated deployment claims, and runtime credentials.

## Primary source map

| Topic owner here                                            | Primary sources                                                                                                                                                                                                                                                                                                                                           |
|-------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| [Protocol](protocol-and-primitives.md)                      | [MCP specification](https://modelcontextprotocol.io/specification/2026-07-28), [2026 release notes](https://blog.modelcontextprotocol.io/posts/2026-07-28/)                                                                                                                                                                                               |
| [SDKs](sdk-landscape.md) and [coding](coding-guidelines.md) | [Official SDK directory](https://modelcontextprotocol.io/docs/2026-07-28/sdk), [C# SDK](https://csharp.sdk.modelcontextprotocol.io/v2/), [C# tools](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tools/tools.html), [C# resources](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/resources/resources.html)                             |
| [Transports](transports-and-hosting.md)                     | [Transport specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports), [C# transport guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/transports/transports.html)                                                                                                                                             |
| [Auth0](remote-auth-auth0.md)                               | [MCP authorization](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization), [Auth0 C# MCP](https://auth0.com/blog/secure-csharp-mcp-server-with-auth0/), [Auth0 DCR](https://auth0.com/specs/guides/get-started/applications/dynamic-client-registration)                                                                                  |
| [Client comparison](client-feature-comparison.md)           | [OpenAI plugins](https://developers.openai.com/plugins/build/mcp-server), [OpenAI API MCP](https://developers.openai.com/api/specs/guides/guides/tools-connectors-mcp), [Claude Code MCP](https://code.claude.com/specs/guides/en/mcp), [Anthropic API connector](https://platform.claude.com/specs/guides/en/agents-and-tools/mcp-connector)                                     |
| [Events](mcp-events.md)                                     | [OpenAI MCP Events](https://developers.openai.com/plugins/build/mcp-events), [Claude Code channels](https://code.claude.com/specs/guides/en/mcp)                                                                                                                                                                                                                  |
| [Packaging](packaging-and-distribution.md)                  | [MCPB specification](https://github.com/modelcontextprotocol/mcpb/blob/main/MANIFEST.md), [Claude plugin reference](https://code.claude.com/specs/guides/en/plugins-reference), [OpenAI plugin packaging](https://developers.openai.com/plugins/build/plugins), [.NET NuGet quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-server) |

## Consolidation decisions

The [MCP Registry overview](https://modelcontextprotocol.io/registry/about) is the primary source for the public
discovery-metadata entry in [packaging](packaging-and-distribution.md).

| Earlier local guidance                                                                                           | Current reusable treatment                                                                                                                                                                               |
|------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Thin MCP adapters, DI, distinct tools/resources/prompts, stderr logging for stdio.                               | Retained in [coding guidelines](coding-guidelines.md). The requested five-line threshold is a review heuristic; domain logic always belongs outside MCP.                                                 |
| Local compatibility login and online OAuth were documented together.                                             | The requested default is [OAuth for online MCP only](remote-auth-auth0.md). A local process's downstream API credential is a separate concern.                                                           |
| A dated C# SDK package version was treated as a general starting point.                                          | [SDK selection](sdk-landscape.md) names package roles and uses current official docs; the target pins a compatible version.                                                                              |
| Old notes characterized all stateful HTTP as obsolete.                                                           | The [current SDK guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/stateless/stateless.html) documents stateless, stateful legacy, and hybrid modes. Select from negotiated client behavior. |
| Build, archive validation, plugin import, login, and tool use were sometimes discussed in one release narrative. | [Distribution](packaging-and-distribution.md) and [verification](verification-and-migration.md) give each a separate evidence level.                                                                     |
| Prior plugin archive layouts reflected a particular release and client.                                          | [Packaging](packaging-and-distribution.md) follows current product docs and requires per-client validation rather than a universal ZIP layout.                                                           |

No copied code examples or templates from the supplied files appear here; illustrative C# code is newly written and
labelled. Preserve an original example's wording if moving one into a target project's own documentation, and revalidate
its SDK/client version first.

## Refresh triggers

- New MCP protocol revision or extension status, C# SDK major/minor release, or a client capability announcement.
- Auth0 changes to CIMD, DCR, resource parameter handling, grants, or third-party login.
- Plugin schema, MCPB manifest, .NET template, NuGet/dnx, or public submission changes.
- An observed client behavior contradicts this matrix or a documented code example fails against the target SDK.

Use [update-mcp-guidance](../../llm-setup/skills/update-mcp-guidance/SKILL.md) for a requested refresh. Preserve
conditional loading in the BE.AI soul and project soul template; update only affected topic dates and evidence.

During refresh, compare the
new [specification changelog](https://modelcontextprotocol.io/specification/2026-07-28/changelog), [C# SDK releases](https://github.com/modelcontextprotocol/csharp-sdk/releases),
and the named client docs. Update the owning page and cross-links, stamp the review date, and record verified behavior
separately from documentation claims. See [verification](verification-and-migration.md).
