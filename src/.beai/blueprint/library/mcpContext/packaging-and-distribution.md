Release maintainers: choose a server artifact and a client package as separate deliverables.

# Packaging and distribution

An SDK dependency, runnable server, hosted endpoint, MCPB bundle, client configuration, and agent plugin solve different
installation problems. Decide the target host and transport before choosing a package. A plugin can carry skills and a
connection declaration, but it does not deploy an online MCP server or create a user's OAuth
grant. [OpenAI packaging](https://developers.openai.com/plugins/build/plugins), [MCPB overview](https://github.com/modelcontextprotocol/mcpb), [Claude plugin reference](https://code.claude.com/specs/guides/en/plugins-reference).

| Artifact                                    | Intended use                                              | Contents / requirement                                                                   | Acceptance evidence                                         |
|---------------------------------------------|-----------------------------------------------------------|------------------------------------------------------------------------------------------|-------------------------------------------------------------|
| Published ASP.NET Core service or container | Online Streamable HTTP                                    | Server binaries, configuration, HTTPS `/mcp`, OAuth resource metadata.                   | Deployed route, discovery, authenticated tool call.         |
| `dotnet publish` output                     | Direct local stdio install or server deployment           | Runtime-dependent or self-contained files for chosen RID.                                | Launch on clean target machine, discover and call tool.     |
| NuGet .NET tool / `dnx`                     | Local stdio distribution through a feed                   | Versioned tool package; compatible .NET SDK/client launch command.                       | Feed restore, launch, tool call.                            |
| `.mcpb`                                     | One-click local bundle in a supporting desktop host       | ZIP with `manifest.json`, executable, and required assets.                               | Manifest validation, clean install, runtime call.           |
| Claude Code plugin                          | Skills/configuration plus local or remote MCP declaration | `.claude-plugin/plugin.json`, optional `.mcp.json`, skills and assets.                   | `claude plugin validate`, install, MCP connection and call. |
| OpenAI Agent Plugin                         | Skills/configuration plus MCP declaration                 | Portable root `plugin.json`, optional `mcp.json`, OpenAI extension metadata as needed.   | Import/install on selected surface, connection and call.    |
| ChatGPT public plugin                       | Discoverable product around a hosted server               | ZIP manifest/skills and an eligible public HTTPS MCP endpoint or registered app mapping. | Submission review, user auth, live tool call.               |
| MCP Registry entry                          | Public discovery metadata                                 | `server.json` pointing to a public endpoint or package.                                  | Namespace verification and listing; runtime checked apart.  |

## .NET binary and NuGet paths

For a local process, select the target runtime identifier, then choose framework-dependent or self-contained publish.
Record whether the target machine needs the .NET runtime; inspect the publish directory for appsettings, PDBs, test
artifacts, and secrets before distribution. Native AOT and single-file publish are optional deployment choices that need
target compatibility checks.
Microsoft's [MCP server quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-server) documents
the preview `Microsoft.McpServer.ProjectTemplates`, `dotnet new mcpserver`, `dotnet pack`, NuGet publishing, and `dnx`
for local stdio servers. Its template and command prerequisites are version-sensitive; verify them on the chosen .NET
SDK. The [RID-specific tool guide](https://learn.microsoft.com/dotnet/core/tools/rid-specific-tools) covers platform
packages.

For online HTTP, deploy the ASP.NET Core host as a normal service/container and publish a stable HTTPS `/mcp` URL.
The [C# SDK Docker guide](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/deployment/docker.html) is an
implementation reference. A public ChatGPT plugin has additional endpoint requirements and review steps; a private
tunnel is a development or supported private-connection path, not evidence that a public submission requirement is
met. [OpenAI server guide](https://developers.openai.com/plugins/build/mcp-server).

## MCPB local bundle

The [MCPB project](https://github.com/modelcontextprotocol/mcpb) defines `.mcpb` as a ZIP containing a local server and
`manifest.json`; the [manifest specification](https://github.com/modelcontextprotocol/mcpb/blob/main/MANIFEST.md)
defines fields such as `server.type`, `entry_point`, compatibility, and user configuration. For a C# binary, set the
binary entry point and include all required files. A self-contained publish gives the cleanest install expectation; a
framework-dependent binary requires an explicit runtime prerequisite and a clean-machine launch check. Build a separate
artifact per operating system and architecture when the binary is RID-specific.

Typical flow: publish into a clean staging directory → generate the manifest from versioned source → inspect included
files → `mcpb validate manifest.json` → `mcpb pack` → install the produced archive in each claimed desktop host.
The [CLI reference](https://github.com/modelcontextprotocol/mcpb/blob/main/CLI.md) documents `init`, `validate`, `pack`,
`sign`, and `verify`. Validation checks the bundle structure, not whether the server starts or the host supports every
optional capability. Do not bundle user tokens or server secrets.

## Agent plugins

**Claude Code:** The current [manifest reference](https://code.claude.com/specs/guides/en/plugins-reference) uses
`.claude-plugin/plugin.json` and can load `.mcp.json`, inline server configs, or MCPB paths. Validate the actual plugin
and marketplace, then install it on a supported client. A remote declaration is typically a URL; a local declaration
needs a launch command and its bundled executable or runtime prerequisite. Claude Code plugins and MCPB can be related
but are distinct packages.

**OpenAI:** The [portable plugin guide](https://developers.openai.com/plugins/build/plugins) places `plugin.json`,
`mcp.json`, `llm-setup/skills/`, and assets at the plugin root; `extensions.com.openai` carries OpenAI-specific mappings. A
`.codex-plugin/plugin.json` layout remains a compatibility path. ChatGPT may use a registered MCP app mapping in
`.app.json`; do not assume a raw desktop `mcp.json` is the right Cloud artifact. Public submission requires a stable,
reachable HTTPS MCP endpoint. [Submission guide](https://developers.openai.com/plugins/deploy/submission).

**MCP Registry:** The [official registry](https://modelcontextprotocol.io/registry/about) is a preview
metadata/discovery
service, not a binary host or a substitute for a client plugin directory. Its `server.json` points to a publicly
available
package or remote endpoint; private servers are outside its public registry scope. Publish there after the actual
artifact
or endpoint exists and its namespace can be verified.

## Release checklist

1. Version the executable, MCPB, and plugin independently; record source revision and compatible protocol/SDK/client
   versions.
2. Build from clean inputs and refuse accidental archive overwrite. Inspect the archive root, manifest paths, runtime
   prerequisites, architecture, and secret exclusion.
3. Validate each manifest with its target tooling. Package only reviewed llm-setup/skills/resources and verify their relative
   links.
4. Install on each claimed target host. Verify capability discovery, OAuth where online, and one representative tool
   call. Track these as separate evidence levels in [verification](verification-and-migration.md).
5. For a new client, recheck its current package schema and product availability; host support may differ even when the
   same server endpoint is used. [Feature comparison](client-feature-comparison.md).

Related: [transports](transports-and-hosting.md) · [Auth0](remote-auth-auth0.md) · [SDKs](sdk-landscape.md).
