---
summary: "Devs: define MCP result envelopes, LLM instructions and explicit boundaries."
title: mcp boundary
type: adr
status: template
profile: mcp
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-016: mcp boundary

Devs: define MCP result envelopes, LLM instructions and explicit boundaries.

Candidate only: review target fit; preserve accepted local policy.

## Decision

Keep stable names/schemas, clear descriptions, validation, cancellation, actionable errors and explicit side effects.
Delegate business behavior to services. If an API owns persistence/auth, call it through typed clients; otherwise own
local composition explicitly. Tool availability does not authorize database access.

Choose stdio or authenticated HTTP and local/hosted boundaries from requirements. Keep stdout protocol-only.
Document discovery, endpoint, auth, audience/resource and refresh; separate secrets and label auth proposals.
Verify browser CORS/preflight/headers where applicable. Listing, login, protected calls, refresh and packaging are distinct evidence.

### Results and LLM guidance

- Successful reads return an object with required `Items` array for zero, one or many elements; never null, a bare array or singular entity.
  Singular lookups retain their semantics until batching is explicitly added.
- Application tool results require `Guidance` string: brief result-specific interpretation/next steps, or `""` when unnecessary.
  Failures use MCP `isError` with model-visible explanation/guidance, never a successful empty read.
- Declare `outputSchema`; return matching `structuredContent` and serialized JSON in text `content` for compatibility.
  Keep wire names stable; standard MCP, resource and prompt envelopes remain unchanged.

### Instruction ownership

Maintain one versioned source, normally `mcp/instructions.md`, using the
[template](../../llm-setup/templates/mcp/instructions.md). Expose it through MCP `instructions`: `server/discover` for
2026-07-28 or `initialize` for older supported revisions. Repository files alone do not reach remote models.
Keep server scope/cross-tool workflows there, call details in descriptions, result advice in `Guidance`.
Use resources for longer references and prompts for optional workflows; verify actual host loading separately.

## Context

MCP authors need extensible results and clear instruction ownership. Applies only to confirmed MCP servers.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Object with `Items`/`Guidance` (chosen) | Extensible shape; small overhead. |
| Singular object / bare array | Shorter; later collections or sibling fields reshape it. |
| Repository-only instructions | No automatic remote delivery. |

## Consequences

`Items`/`Guidance` are BE.AI conventions; MCP also permits bare arrays. Future batch inputs, paging, added fields and
existing contracts still require compatibility review. Transport/auth remain target decisions.

## Verification and sources

Verify instructions, schema and text/structured agreement plus empty/single/multiple/error outcomes through
[ADR-030](ADR-030-mcp-bruno-integration.md). Revisit when contracts, protocol or host support change.

- [MCP results and schemas](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#structured-content),
  [server instructions](https://modelcontextprotocol.io/specification/2026-07-28/server/discover).
- [Microsoft collection envelopes](https://github.com/microsoft/api-guidelines/blob/vNext/azure/Guidelines.md#collections);
  [Google singular Get](https://google.aip.dev/131) illustrates the alternative, not an always-list rule.

## Changes and extensions

### 2026-11-10 — Extensible results and instruction ownership

- Added result/instruction conventions for contract evolution; retained boundaries, replaced generic boilerplate. Remains a template.
