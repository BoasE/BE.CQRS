ChatGPT plugin authors: use this page for event-triggered work from online MCP servers.

# MCP Events

OpenAI documents **MCP Events** for supported ChatGPT Work chats as a webhook subscription integration against the draft
Events design. It requires MCP protocol `2026-07-28`, an authenticated server connection, persistent subscription
storage, and outbound HTTPS delivery. ChatGPT documents webhook delivery and callback verification; polling, streaming,
and the draft `gap`/`terminated` controls are outside that integration. This is not a core tool, a C# SDK feature
guarantee, or a generic Claude
feature. [OpenAI MCP Events guide](https://developers.openai.com/plugins/build/mcp-events).

## Protocol shape for this client

| Step         | Server responsibility                                                                                                                                                          |
|--------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Discover     | Advertise `events` with server capabilities and implement `events/list`. Return authorized names, filters, input schema, and payload schema.                                   |
| Subscribe    | Implement `events/subscribe`; authorize the user/filter, validate callback and secret, make repeat requests idempotent, and store owner, expiry, filter, URL, and signing key. |
| Verify       | Send a signed challenge to the callback and require the correct echoed challenge before activation.                                                                            |
| Deliver      | Send one matching event per HTTPS POST, signed with Standard Webhooks headers; preserve event ID across retries and sign the exact body bytes.                                 |
| Refresh/stop | Refresh with `events/subscribe`; implement idempotent `events/unsubscribe`; stop when access is revoked or the grant expires.                                                  |

ChatGPT limits a delivery body to 256 KiB, acknowledges via `2xx`, and may receive duplicates or out-of-order events.
Design resulting write tools to be idempotent and avoid feedback loops. Apply filters on the server before delivery.
Validate public callback addresses at connection time, prevent SSRF and redirects, and never put instructions into
user-authored event data. These are requirements in
the [OpenAI implementation guide](https://developers.openai.com/plugins/build/mcp-events), which should be reread before
implementation because the Events specification is still draft.

## Distinguish three event mechanisms

| Mechanism               | Purpose                                                                                        | Connection model                                                              |
|-------------------------|------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------|
| MCP change notification | Tell an opted-in client that a tool/resource/prompt list changed.                              | MCP `subscriptions/listen` in the current protocol.                           |
| OpenAI MCP Events       | Let ChatGPT subscribe to application events and initiate user-configured work after a webhook. | Persistent subscription plus outbound signed HTTPS callback.                  |
| Claude Code channel     | Push external messages into an opted-in Claude Code session.                                   | Claude-specific `claude/channel` capability and client channel configuration. |

The [MCP release summary](https://blog.modelcontextprotocol.io/posts/2026-07-28/) describes `subscriptions/listen`;
the [Claude Code MCP guide](https://code.claude.com/specs/guides/en/mcp) describes channels. They have different wire contracts
and lifecycle. Do not claim cross-client Events support from the existence of either one.

## C# implementation boundary

Put the application event producer and durable subscription store outside the MCP project. Keep the Events handlers,
webhook signing adapter, and capability declaration in a dedicated MCP integration. The
official [C# SDK conceptual index](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/index.html) documents Tools,
Resources, Apps, and Tasks; it does not currently provide an Events guide in that index. Before writing low-level
`events/*` handlers, inspect the installed SDK for a supported extension API and use the draft contract tested against
the intended ChatGPT client. See [coding guidelines](coding-guidelines.md)
and [verification](verification-and-migration.md).

Related: [client comparison](client-feature-comparison.md) · [Auth0](remote-auth-auth0.md) · [protocol](protocol-and-primitives.md).
