Maintainers: verify protocol behavior and every release boundary before claiming client support.

# Verification and migration

## Evidence levels

| Level         | Check                                                                                               | What it establishes                            |
|---------------|-----------------------------------------------------------------------------------------------------|------------------------------------------------|
| Documentation | Links resolve; version/source claims match primary docs.                                            | Guidance is navigable and date-bounded.        |
| Code/build    | Target solution compiles and application-service behavior is checked.                               | SDK API use and local behavior.                |
| Protocol      | A real MCP client lists/calls tools and reads applicable resources/prompts on the chosen transport. | Wire behavior for a negotiated revision.       |
| Package       | Manifest/archive validation, clean install, correct RID/runtime.                                    | Distribution artifact loads in a named client. |
| Authorization | Remote metadata, challenge, client registration, grant, PKCE login, token, protected call.          | Each OAuth stage separately.                   |
| Deployment    | Exact deployed revision and endpoint are checked.                                                   | Live service behavior at that time.            |

The [MCP Inspector](https://modelcontextprotocol.io/docs/2026-07-28/tools/inspector) can inspect stdio and HTTP
connections and exercise methods. A passing SDK unit test does not prove a client imported a plugin; a valid manifest
does not prove OAuth; public discovery does not prove a protected tool call. Record target host/version, SDK/protocol
revision, artifact version, and date with each result.

## Minimum server checks

1. Inspect `tools/list`, `resources/list`, `resources/templates/list`, and `prompts/list` where implemented. Review
   stable names, descriptions, schemas, annotation hints, MIME types, deterministic order, and accidental
   exposure. [Tools spec](https://modelcontextprotocol.io/specification/2026-07-28/server/tools).
2. Call a representative read tool and, if present, a write tool with authorized and unauthorized identities. Check
   structured result shape, cancellation, error behavior, and least-privilege authorization.
3. Read a direct and a templated resource; run a prompt if the target client exposes it. Check large/binary content with
   the actual host rather than inferring rendering from the SDK.
4. Verify stdio stdout contains only protocol messages, or HTTP uses the intended `/mcp` route, host validation, TLS,
   and auth middleware. [Transports](transports-and-hosting.md).
5. If using Tasks, Apps, Events, or custom push, verify the exact extension/client capability and lifecycle; do not
   infer from package installation. [Comparison](client-feature-comparison.md).

## Debugging and Inspector

Official [debugging](https://modelcontextprotocol.io/docs/2026-07-28/tools/debugging) and
[Inspector](https://modelcontextprotocol.io/docs/2026-07-28/tools/inspector) docs checked 2026-11-11.

1. Reproduce without a model: inspect launch path, arguments, working directory, explicit environment and transport.
   For stdio, check stdout purity and stderr diagnostics; for HTTP, inspect route, proxy, TLS and sanitized logs.
   Fully restart the intended host after config/server changes when that product requires it.
2. For `2026-07-28`, inspect `server/discover`, per-request protocol version and client capabilities in `_meta`.
   Missing required metadata can cause `-32602`; unsupported version is `-32022`, missing required client capability
   is `-32021`. Inspect error data and the negotiated revision rather than diagnosing from a code alone. Older
   clients may use a handshake; test only the compatibility versions actually claimed by the server.
3. Use Inspector's web, CLI or TUI mode with the current documented runtime requirements. Check discovery/listing,
   a valid tool call, an execution error (`isError`), invalid input, and resources/prompts where exposed. For CI use
   its documented CLI options and exit behavior, not a copied command from another release.
4. Check cancellation, EOF/shutdown, timeouts, result bounds and optional notification/cache invalidation behavior.
   For security-relevant changes run negative cases from the selected [security topic](security/README.md).
5. Re-run representative scenarios in every named supported host. Inspector success is protocol evidence, not proof
   of product UI, packaging, authentication or model tool selection.

Use sanitized fixtures. Inspector handles credentials and can fall back to file-based secret storage without an OS
keychain; check its current storage/security options before supplying secrets, especially in CI or containers.
Do not expose its proxy/UI to untrusted networks or publish its per-launch access token. Protocol logging
notifications are deprecated in the current revision; prefer stderr or server-side logging/OpenTelemetry.

## SDK 1.x / older protocol to v2

1. Inventory the current SDK packages, host transport, negotiated protocol revision, public tool names/schemas, and any
   session-dependent behavior before changing them.
2. Update compatible `ModelContextProtocol*` packages together.
   The [v2 versioning guide](https://csharp.sdk.modelcontextprotocol.io/v2/versioning.html) says v2 implements
   `2026-07-28` while retaining earlier peer compatibility. Do not change a public tool name merely because its C# class
   is renamed.
3. Revisit `initialize`/session assumptions. The new wire format is stateless, uses per-request metadata and optional
   `server/discover`, and does not use `Mcp-Session-Id`. Choose
   the [SDK's stateless, stateful legacy, or hybrid mode](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/stateless/stateless.html)
   from real client needs.
4. Replace deprecated roots/sampling/logging dependencies with target-approved behavior. Move long-running calls to the
   current Tasks extension only when both sides negotiate it; v2 Tasks is not wire-compatible with the earlier
   experimental Tasks
   implementation. [2026 release](https://blog.modelcontextprotocol.io/posts/2026-07-28/), [C# Tasks](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tasks/tasks.html).
5. Recheck required input schemas, structured output schemas, result types, cache fields, HTTP headers, and error codes
   against the negotiated revision. The SDK should build the protocol
   envelope. [C# tools](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tools/tools.html), [protocol](protocol-and-primitives.md).
6. Recheck OAuth client registration and discovery. CIMD is preferred by the current protocol; DCR can remain necessary
   for a real client/Auth0 combination. Never silently switch a deployed registration
   flow. [Authorization](security/authorization.md); [Auth0](remote-auth-auth0.md) only if used.
7. Run client acceptance independently for every claimed host and released artifact. Maintain any older-client
   compatibility only where an actual consumer needs it.

## Documentation change gate

When updating this library, refresh the [source register](sources-and-maintenance.md), the owning topic page, this
verification page if behavior changes, and the [index](README.md). When changing a target project, also update its own
canonical decisions, runbooks, release notes, and client instructions. This library is reusable guidance; it does not
silently supersede accepted target records.

Related: [SDKs](sdk-landscape.md) · [Auth0](remote-auth-auth0.md) · [packaging](packaging-and-distribution.md).
