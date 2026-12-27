Server authors: choose a transport from the actual host and deployment boundary.

# Transports and hosting

The current [MCP transport specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports) standardizes stdio and Streamable HTTP. The C# SDK also documents legacy SSE interoperability and in-memory streams. Transport framing does not change tool behavior. Keep the shared application services and MCP capability classes independent of host startup. [C# transport guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/transports/transports.html).

Host API examples below apply only to C#/.NET. Other languages use their official SDK equivalents; the transport
and trust-boundary choices still apply. The generic authorization owner is [HTTP authorization](security/authorization.md).

| Transport | Choose it when | Host shape | Authentication default here |
| --- | --- | --- | --- |
| Stdio | A desktop/CLI client launches a local process. | Dedicated console host; JSON-RPC on stdin/stdout, logs on stderr. | No MCP OAuth/login. Restrict local access and supplied environment. |
| Streamable HTTP | A server is online or independently hosted. | Dedicated HTTP host; ASP.NET Core for .NET, with a stable MCP route. | OAuth protected resource for user/private capabilities; Auth0 only if selected. |
| Loopback Streamable HTTP | A local UI needs to call a locally hosted process. | Dedicated local HTTP host bound to loopback and restricted hostnames. | Assess caller authorization; loopback alone is not trust. Validate Host/Origin and local access. |
| In-memory stream | Tests or embedded client/server exchange. | SDK stream transports. | No network authentication. |
| HTTP+SSE | Existing client compatibility only. | Explicit legacy route if required. | Follow the online boundary if reachable online. |
| Custom transport, such as WebSocket | A documented host requirement justifies it. | Separate adapter with documented framing, lifecycle, and compatibility. | Assess the actual exposure and host auth support. |

## Stdio host

Use `ModelContextProtocol`, `Host.CreateApplicationBuilder`, `AddMcpServer().WithStdioServerTransport()`, and normal DI. The host must not write ordinary logging, banners, or debug text to stdout. Record a launch command and runtime requirements with the package. The C# [getting-started example](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/getting-started.html) routes console logging to stderr. A local process may call a separately authenticated remote application API, but that downstream API credential is a separate boundary and does not imply an MCP OAuth flow for the local stdio connection.

## HTTP host

Use `ModelContextProtocol.AspNetCore`, `WithHttpTransport()`, and `app.MapMcp("/mcp")`. The v2 SDK defaults to stateless HTTP. A `2026-07-28` request has no protocol session; for older clients the SDK can use compatibility behavior. Choose stateful or hybrid mode only when required by actual legacy clients or unsolicited notifications, and document the client/version evidence. [Stateless/stateful guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/stateless/stateless.html).

Set accepted hostnames to loopback names locally or exact deployed names online. Limit CORS to intended browser origins when a browser calls MCP; CORS is unrelated to server-to-server clients. Terminate TLS and preserve `Authorization`, `WWW-Authenticate`, and protocol headers through the proxy. Place OAuth middleware and endpoint authorization in this host. For these exposure changes, select [security guidance](security/README.md); use [Auth0](remote-auth-auth0.md) only for that provider.

## Legacy and extension boundaries

The old two-endpoint SSE transport is deprecated; Streamable HTTP can itself return an SSE stream for a request, which is a different mechanism. Claude Code documents HTTP, legacy SSE fallback, stdio, and a product-specific WebSocket configuration; WebSocket is not one of the two standard `2026-07-28` bindings. A server should advertise a custom transport only for a client that implements it. [Claude Code connection guide](https://code.claude.com/specs/guides/en/mcp), [MCP transport specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports).

For a shared capability set, use one stdio host class/project and one HTTP host class/project. Both call the same `IServiceCollection` registration for domain services and expose the same applicable tools/resources/prompts; only the transport/auth/lifetime composition differs. Avoid a transport switch spread through individual tool classes. See [coding guidelines](coding-guidelines.md) and [packaging](packaging-and-distribution.md).

Related: [protocol](protocol-and-primitives.md) · [Auth0](remote-auth-auth0.md) · [verification](verification-and-migration.md).
