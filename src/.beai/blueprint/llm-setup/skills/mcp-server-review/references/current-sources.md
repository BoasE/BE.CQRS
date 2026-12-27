# Current sources for a C# MCP server review

Reviewers: open the relevant official pages during each assessment and record the access date; these URLs are pointers, not pinned version claims.

| Question | Primary source |
| --- | --- |
| Current protocol and authorization | [MCP specification](https://modelcontextprotocol.io/specification) and [release notes](https://blog.modelcontextprotocol.io/) |
| C# SDK behavior and migration | [C# SDK documentation](https://csharp.sdk.modelcontextprotocol.io/), [versioning](https://csharp.sdk.modelcontextprotocol.io/v2/versioning.html), and [releases](https://github.com/modelcontextprotocol/csharp-sdk/releases) |
| Published package versions | The exact package's [NuGet Gallery](https://www.nuget.org/packages/ModelContextProtocol/) page; check `ModelContextProtocol.Core`, `ModelContextProtocol`, `ModelContextProtocol.AspNetCore`, and installed extensions individually |
| .NET target support | [.NET releases and support](https://learn.microsoft.com/en-us/dotnet/core/releases-and-support) and [package-list options](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-package-list) |
| OpenAI client and packaging features | [ChatGPT MCP server](https://developers.openai.com/plugins/build/mcp-server), [plugins](https://developers.openai.com/plugins/build/plugins), [MCP Events](https://developers.openai.com/plugins/build/mcp-events), and [Responses API MCP](https://developers.openai.com/api/specs/guides/guides/tools-connectors-mcp) |
| Anthropic client and packaging features | [Claude Code MCP](https://code.claude.com/specs/guides/en/mcp), [Claude plugin reference](https://code.claude.com/specs/guides/en/plugins-reference), and [Messages API MCP connector](https://platform.claude.com/specs/guides/en/agents-and-tools/mcp-connector) |
| MCPB bundle | [MCPB manifest](https://github.com/modelcontextprotocol/mcpb/blob/main/MANIFEST.md) and [CLI](https://github.com/modelcontextprotocol/mcpb/blob/main/CLI.md) |
| Auth0, only when used online | [Auth0 API setup](https://auth0.com/specs/guides/get-started/auth0-overview/set-up-apis), [third-party applications](https://auth0.com/specs/guides/get-started/applications/third-party-applications/configure-third-party-applications), and [DCR](https://auth0.com/specs/guides/get-started/applications/dynamic-client-registration) |

Prefer a target project's configured NuGet feed when assessing what it can actually install. Compare stable releases with stable releases; label preview recommendations. A protocol revision, SDK release, or client documentation change is a candidate until the target's compatibility and intended client are checked.
