Server designers: compare named client products before depending on an MCP feature.

# OpenAI and Anthropic client feature comparison

Reviewed 2026-10-09. **Documented** means the linked product documentation describes use of the feature; **not
established** means no support claim is made here. Protocol or SDK support alone is insufficient. Product editions,
account settings, and negotiated protocol versions may narrow availability. See [SDKs](sdk-landscape.md)
and [verification](verification-and-migration.md).

| Capability              | ChatGPT plugins / Work                                                                                                                | OpenAI Responses API MCP tool                    | Claude Code                                               | Claude chat connectors                            | Anthropic Messages API MCP connector                          |
|-------------------------|---------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------|-----------------------------------------------------------|---------------------------------------------------|---------------------------------------------------------------|
| MCP tools               | Documented; plugin connects a hosted server.                                                                                          | Documented; model calls MCP tools.               | Documented; local and remote servers.                     | Documented; connector tools.                      | Documented; **tool calls only**.                              |
| Stdio server            | Not the public plugin path.                                                                                                           | Remote URL or Secure MCP Tunnel path documented. | Documented local child process.                           | Not established here.                             | Direct local stdio unsupported.                               |
| Streamable HTTP         | Required for public plugin endpoint.                                                                                                  | Documented remote server.                        | Documented and recommended for remote.                    | Remote connector path documented.                 | Documented remote HTTP; legacy SSE also accepted.             |
| Ordinary resources      | Server can expose them; ChatGPT documents UI resources and skill-import reads, but general resource browsing is not established here. | Not established; API guide presents tools.       | Documented `@` resource references.                       | Not established here.                             | Not supported by this connector's documented tool-only scope. |
| MCP prompts             | Server primitive documented; ChatGPT presentation not established here.                                                               | Not established.                                 | Documented as commands.                                   | Not established here.                             | Not supported by this connector's documented tool-only scope. |
| MCP Apps UI             | Documented interactive plugin UI.                                                                                                     | Not established.                                 | App rendering not established here.                       | Documented interactive connectors.                | Not established.                                              |
| Elicitation             | Not established here.                                                                                                                 | Not established.                                 | Documented interactive dialogs.                           | Not established here.                             | Not established by tool-only connector docs.                  |
| OAuth for remote server | Documented user authorization flow.                                                                                                   | Developer supplies access token where needed.    | Documented remote OAuth.                                  | Connector-specific login; recheck target product. | OAuth bearer token supplied in API request.                   |
| OpenAI MCP Events       | Documented webhook subscriptions in supported ChatGPT Work surfaces, MCP `2026-07-28`.                                                | Not established.                                 | No equivalent claim; Claude Code channels are separate.   | Not established.                                  | Not established.                                              |
| Push / channels         | Event webhooks above; not a general notification claim.                                                                               | Not established.                                 | `claude/channel` push is documented with explicit opt-in. | Not established.                                  | Not established.                                              |
| MCP Tasks extension     | Not established.                                                                                                                      | Not established.                                 | Not established.                                          | Not established.                                  | Not established.                                              |

**Primary
evidence:** [ChatGPT plugin MCP server](https://developers.openai.com/plugins/build/mcp-server), [ChatGPT MCP Apps](https://developers.openai.com/plugins/build/app-quickstart), [ChatGPT MCP Events](https://developers.openai.com/plugins/build/mcp-events), [OpenAI Responses API MCP](https://developers.openai.com/api/specs/guides/guides/tools-connectors-mcp), [Claude Code MCP](https://code.claude.com/specs/guides/en/mcp), [Claude interactive MCP Apps](https://claude.com/resources/articles/interactive-tools-in-claude), [Anthropic Messages API connector](https://platform.claude.com/specs/guides/en/agents-and-tools/mcp-connector).
The Claude Code guide explicitly covers resources, prompts, elicitation, and channels; its `claude/channel` capability
is a Claude-specific integration, not the OpenAI Events draft.

## Design consequence

Implement the portable tool result first. Add optional resources, prompts, Apps, Events, Tasks, and push behavior only
for a named client workflow that needs them. Negotiate extensions and test on each target host. The C#
SDK's [Apps](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/apps/apps.html)
and [Tasks](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tasks/tasks.html) support does not establish that a
given client exposes them. Package each host's configuration separately as described
in [distribution](packaging-and-distribution.md).

Related: [MCP Events](mcp-events.md) · [protocol](protocol-and-primitives.md) · [packaging](packaging-and-distribution.md).
