C# server authors: keep every MCP class a small, explicit adapter over application services.

# Coding guidelines

## Ownership rules

1. Put domain decisions, persistence, external API calls, validation, authorization policy, and orchestration in
   application/domain services that do not reference MCP packages. The MCP layer owns names, schemas, descriptions,
   annotation hints, URI/MIME mapping, and protocol result mapping.
2. Give **each tool, resource, and prompt its own class**. A class may have the one method needed for its capability.
   Use a separate host/composition class or project for each transport. Shared services and capability classes may be
   registered by both hosts.
3. Use `IServiceCollection` and constructor injection to register and resolve services. Match lifetimes to dependencies
   and request state. Do not create a second service provider or store a mutable current-user context in static fields.
4. Keep a tool/resource method to a delegation and small MCP mapping. About five simple statements is a review signal,
   not a license for domain logic. Move any branch, policy decision, query, retry, or multi-step work into a service
   even if it fits in five lines. Pure MCP metadata or framing logic can stay in the adapter when longer.
5. Choose stable explicit tool names; write descriptions explaining when to call the tool, argument formats and limits,
   and the shape of its result. Prefer typed results and `UseStructuredContent = true` when a tool returns structured
   data. Apply the adopted [result/instruction contract](../profiles/ADR-016-mcp-boundary.md#results-and-llm-guidance)
   and include `CancellationToken` for I/O work.
6. Set accurate `ReadOnly`, `Destructive`, `Idempotent`, and `OpenWorld` hints. A hint does not grant access or replace
   validation. The [specification](https://modelcontextprotocol.io/specification/2026-07-28/server/tools)
   and [SDK attribute reference](https://csharp.sdk.modelcontextprotocol.io/v2/api/ModelContextProtocol.Server.McpServerToolAttribute.html)
   define these fields.
7. Consider a resource for stable, addressable read-only context and a prompt for a reusable user-selected workflow.
   Register and describe each explicitly.
   The [C# SDK](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/resources/resources.html) supports direct and
   templated resource URIs.
8. For stdio, reserve stdout for MCP messages; send diagnostics to stderr. For HTTP, protect the endpoint and bind
   request identity in the host. See [transports](transports-and-hosting.md) and [HTTP authorization](security/authorization.md).

## Neutral example

These examples are newly written illustrations. Replace contracts, descriptions, routes, and policy with target facts.
Package APIs correspond to
the [official C# getting-started](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/getting-started.html), [tools](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/tools/tools.html),
and [resources](https://csharp.sdk.modelcontextprotocol.io/v2/concepts/resources/resources.html) guides; compile them in
the target solution before use.

Application layer, with no MCP dependency:

```csharp
public interface IDocumentCatalog
{
    Task<DocumentSummary> GetSummaryAsync(string id, CancellationToken cancellationToken);
    Task<string> GetGuideAsync(CancellationToken cancellationToken);
}

public sealed record DocumentSummary(string Id, string Title);

public sealed class InMemoryDocumentCatalog : IDocumentCatalog
{
    public Task<DocumentSummary> GetSummaryAsync(string id, CancellationToken cancellationToken)
        => Task.FromResult(new DocumentSummary(id, "Example document"));

    public Task<string> GetGuideAsync(CancellationToken cancellationToken)
        => Task.FromResult("# Writing guide\n\nUse clear titles.");
}
```

One MCP tool per class:

```csharp
using System.ComponentModel;
using System.Text.Json.Serialization;
using ModelContextProtocol.Server;

public sealed record DocumentSummaryResult(
    [property: JsonPropertyName("Items")] IReadOnlyList<DocumentSummary> Items,
    [property: JsonPropertyName("Guidance")] string Guidance);

[McpServerToolType]
public sealed class GetDocumentSummaryTool(IDocumentCatalog catalog)
{
    [McpServerTool(Name = "get_document_summary", Title = "Get document summary",
        ReadOnly = true, Destructive = false, Idempotent = true,
        OpenWorld = false, UseStructuredContent = true)]
    [Description("Get a summary when the document ID is already known.")]
    public async Task<DocumentSummaryResult> GetAsync(
        [Description("Stable document ID.")] string id,
        CancellationToken cancellationToken)
    {
        var summary = await catalog.GetSummaryAsync(id, cancellationToken);
        return new([summary], "Use the returned identifier for follow-up reads.");
    }
}
```

One MCP resource per class:

```csharp
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerResourceType]
public sealed class WritingGuideResource(IDocumentCatalog catalog)
{
    [McpServerResource(UriTemplate = "guide://writing", Name = "writing_guide",
        MimeType = "text/markdown")]
    [Description("Current writing guide for this service.")]
    public Task<string> ReadAsync(CancellationToken cancellationToken)
        => catalog.GetGuideAsync(cancellationToken);
}
```

Register the application service once in the host's `IServiceCollection`, then register the MCP capabilities through the
SDK builder. This stdio host uses `ModelContextProtocol` and `Microsoft.Extensions.Hosting`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services.AddSingleton<IDocumentCatalog, InMemoryDocumentCatalog>();
builder.Services.AddMcpServer(options =>
    options.ServerInstructions = File.ReadAllText("mcp/instructions.md"))
    .WithStdioServerTransport()
    .WithTools<GetDocumentSummaryTool>()
    .WithResources<WritingGuideResource>();
await builder.Build().RunAsync();
```

The example assumes the instruction source is deployed at that working-directory path; resolve it explicitly in the
target host. Preserve one canonical source and confirm its content reaches the client.

Use `WithHttpTransport()` in a **separate HTTP host class/project**, with its own endpoint and auth composition. If
using assembly discovery, review the exposed list as a public contract when adding or renaming a class. Prompt classes
follow the same one-capability rule. Tool inputs remain untrusted:
the [SDK attribute reference](https://csharp.sdk.modelcontextprotocol.io/v2/api/ModelContextProtocol.Server.McpServerToolAttribute.html)
says schema data annotations influence the advertised schema but do not enforce runtime business validation.

## Review before release

- Inspect `tools/list`, `resources/list`, `resources/templates/list`, and `prompts/list` for names, schemas,
  descriptions, annotation values, and unintended exposure.
- Verify the domain project has no MCP package dependency and that each capability delegates to the same service used by
  other application entry points.
- Verify protected calls with a real client on the chosen transport.
  The [verification guide](verification-and-migration.md) separates this from build and manifest checks.

Related: [protocol](protocol-and-primitives.md) · [SDKs](sdk-landscape.md) · [transports](transports-and-hosting.md).
