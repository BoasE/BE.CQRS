Server authors: use this page to choose MCP capabilities before writing an adapter.

# Protocol and primitives

## Version boundary

The [MCP `2026-07-28` specification](https://modelcontextprotocol.io/specification/2026-07-28) defines a stateless JSON-RPC core with self-contained requests and per-request capability metadata. A client can use `server/discover`; the old `initialize`/`initialized` handshake and `Mcp-Session-Id` belong to earlier revisions. A current SDK may negotiate down for older peers, so inspect the version actually negotiated before relying on a new feature. The [C# SDK v2 compatibility guide](https://csharp.sdk.modelcontextprotocol.io/v2/versioning.html) describes that fallback and the incompatible older experimental Tasks API.

## Choose the primitive

| Primitive | Discovery/read or call | Intended owner | Design test |
| --- | --- | --- | --- |
| Tool | `tools/list`, `tools/call` | Model or host invokes an operation | Is a bounded action or query needed? |
| Resource | `resources/list`, `resources/templates/list`, `resources/read` | Host chooses addressable context | Can the content be named by a stable URI and read deterministically? |
| Prompt | `prompts/list`, `prompts/get` | User or host selects a reusable workflow | Is this guidance for how to use capabilities? |

Resources may be static or templated, text or binary. A tool may return text, media, embedded resources, or structured content. Define clear names, descriptions, schemas, MIME types, and stable resource URIs. Advertise only capabilities the server implements. Tool annotations are **hints**, never authorization; the defaults are conservative. See the [tool specification](https://modelcontextprotocol.io/specification/2026-07-28/server/tools), [C# resources guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/resources/resources.html), and [coding rules](coding-guidelines.md).

## Current protocol behavior

- HTTP requests mirror method and target name into `Mcp-Method` and `Mcp-Name` headers; the JSON-RPC body remains authoritative. List/read responses can expose `ttlMs` and `cacheScope`. Use the SDK rather than hand-building those envelopes. [Release summary](https://blog.modelcontextprotocol.io/posts/2026-07-28/).
- A server needing more user input can return an input-required result for a multi round-trip request (MRTR). Use a normal tool argument when it expresses the requirement more simply. [Specification](https://modelcontextprotocol.io/specification/2026-07-28/server/tools).
- Change notifications are delivered through an opted-in `subscriptions/listen` stream in the new protocol. This is separate from [OpenAI MCP Events](mcp-events.md), which subscribes to application events and delivers webhooks. [Release summary](https://blog.modelcontextprotocol.io/posts/2026-07-28/).
- Tasks and MCP Apps are optional extensions. Tasks let a client poll a durable long-running tool result; Apps render an interactive UI resource in a capable host. Check extension negotiation and host support. [Tasks in C#](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tasks/tasks.html), [Apps in C#](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/apps/apps.html).
- Roots, sampling, and MCP logging are deprecated in the 2026 revision; the old two-endpoint HTTP+SSE transport is legacy. Existing clients may still require older behavior. Follow the [migration guide](verification-and-migration.md) instead of removing compatibility by assumption. [Release summary](https://blog.modelcontextprotocol.io/posts/2026-07-28/).

## Capability exposure

The server can implement all three primitives while an individual host may expose only some to the model or user. Preserve a useful tool response even when optional resources, prompts, Apps, Tasks, or Events are absent. Consult the [client comparison](client-feature-comparison.md) before treating a protocol feature as a product requirement.

Related: [SDKs](sdk-landscape.md) · [transports](transports-and-hosting.md) · [coding guidelines](coding-guidelines.md).

Official learning docs checked 2026-11-11: [architecture](https://modelcontextprotocol.io/docs/2026-07-28/learn/architecture),
[server concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/server-concepts),
[client concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/client-concepts),
[versioning](https://modelcontextprotocol.io/docs/2026-07-28/learn/versioning).
For `2026-07-28`, each request declares its protocol version and client capabilities in `_meta`; Streamable HTTP also
carries the protocol version header. Keep any earlier-revision handshake/session behavior scoped to compatibility.
Roots are advisory, not a filesystem sandbox; roots and sampling are deprecated in this revision. Elicitation is
optional client functionality, not a promise of every host. Consult [interoperability](client-interoperability.md)
when depending on it.
