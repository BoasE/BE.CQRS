Server authors: select an official SDK for the target language and check client support.

# SDK landscape and Anthropic/Claude comparison

The [MCP SDK directory](https://modelcontextprotocol.io/docs/2026-07-28/sdk) lists official, language-specific SDKs for
clients and servers. C# is one of them. Anthropic's Claude products are MCP **hosts/clients** and have product-specific
plugin and connector surfaces; they do not replace the official C# server SDK. OpenAI likewise publishes client, plugin,
and Apps guidance, not a separate C# MCP server SDK. This distinction matters when a Claude or OpenAI example uses
TypeScript: the protocol can still be served by
.NET. [Official C# SDK](https://csharp.sdk.modelcontextprotocol.io/v2/), [Claude Code MCP](https://code.claude.com/specs/guides/en/mcp), [OpenAI plugin server guide](https://developers.openai.com/plugins/build/mcp-server).

| Layer                    | Official MCP SDK directory                                        | Anthropic / Claude                                                                                               | OpenAI                                                                                                    |
|--------------------------|-------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------|
| Protocol ownership       | Open MCP specification; SDKs implement it.                        | Claude Code and Claude Desktop consume MCP; Claude Platform has a remote connector.                              | ChatGPT/Codex plugins and OpenAI API MCP tools consume MCP.                                               |
| C# server implementation | `ModelContextProtocol` and `ModelContextProtocol.AspNetCore`.     | Use the same C# server SDK; add Claude configuration or package separately.                                      | Use the same C# server SDK; add OpenAI configuration or package separately.                               |
| Server transport         | SDK supports stdio and Streamable HTTP; legacy SSE compatibility. | Claude Code supports local stdio and remote HTTP; its client docs also describe legacy SSE and custom WebSocket. | Public ChatGPT plugins require a hosted Streamable HTTP endpoint; local Codex use is a separate surface.  |
| Beyond core MCP          | Official C# extension packages for Apps and Tasks.                | Claude Code has resources, prompts, elicitation, and product-specific channels.                                  | ChatGPT has MCP Apps and plugin-specific MCP Events; neither implies support in every OpenAI API surface. |
| Distribution             | NuGet SDK packages are dependencies, not server artifacts.        | Claude Code plugin, MCPB for supported desktop hosts, or direct server config.                                   | Portable Agent Plugin or compatibility package; ChatGPT public submission connects a hosted endpoint.     |

For a non-.NET server, choose the official SDK for its confirmed language and skip the C# package/API sections below.
The directory was checked on 2026-11-11; SDKs adopt protocol revisions on their own schedules.
The SDK directory's tier table can change;
the [C# SDK versioning page](https://csharp.sdk.modelcontextprotocol.io/v2/versioning.html) is the source for C#
protocol compatibility. Use the dated documentation URL for this baseline and recheck it during refresh.

## C# package selection

| NuGet package                           | Role                                                                                                     |
|-----------------------------------------|----------------------------------------------------------------------------------------------------------|
| `ModelContextProtocol.Core`             | Client or low-level server APIs with fewer dependencies.                                                 |
| `ModelContextProtocol`                  | Hosting, DI, and attribute discovery for tools, prompts, resources; typical stdio server starting point. |
| `ModelContextProtocol.AspNetCore`       | ASP.NET Core Streamable HTTP server; references the main package.                                        |
| `ModelContextProtocol.Extensions.Tasks` | Optional long-running Tasks extension.                                                                   |
| `ModelContextProtocol.Extensions.Apps`  | Optional MCP Apps UI extension.                                                                          |

The first three package roles come from
the [C# getting-started guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/getting-started.html); the
extension packages are listed by the [SDK repository](https://github.com/modelcontextprotocol/csharp-sdk). Pin
compatible package versions in each target solution, inspect any `[Experimental]` API use, and record the actual
negotiated protocol revision. Do not copy an old project's package version as a universal pin.

## Starting a server

For a local process, add `ModelContextProtocol` and `Microsoft.Extensions.Hosting`; configure
`AddMcpServer().WithStdioServerTransport()` and send logs to stderr. For an online ASP.NET Core host, add
`ModelContextProtocol.AspNetCore`, configure `WithHttpTransport()`, and map `/mcp`. Register capability classes
explicitly or by assembly discovery according to the target's conventions.
The [official C# examples](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/getting-started.html) show the current
APIs; [coding guidelines](coding-guidelines.md) show the preferred thin-adapter layout here.

## What to compare at the client

The [Claude Platform Messages API connector](https://platform.claude.com/specs/guides/en/agents-and-tools/mcp-connector)
documents remote **tool calls only**; it does not establish resource or prompt exposure there. Claude Code documents
more MCP features. OpenAI's [API MCP tool guide](https://developers.openai.com/api/specs/guides/guides/tools-connectors-mcp)
and [ChatGPT plugin guide](https://developers.openai.com/plugins/build/mcp-server) are also different surfaces. Use
the [feature matrix](client-feature-comparison.md) for the precise comparison and
the [packaging guide](packaging-and-distribution.md) for host-specific manifests.

Related: [protocol](protocol-and-primitives.md) · [client comparison](client-feature-comparison.md) · [packaging](packaging-and-distribution.md).
