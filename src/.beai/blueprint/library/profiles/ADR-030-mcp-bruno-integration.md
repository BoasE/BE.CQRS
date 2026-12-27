---
summary: "Devs: maintain Bruno requests and ordered scenarios for MCP tool changes."
title: MCP Bruno integration coverage
type: adr
status: template
profile: mcp
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-030: MCP Bruno integration coverage

Candidate. Review target fit before adoption.

## Decision

- **Request coverage.** When an MCP tool is created or updated, then create or maintain its Bruno collection in the same change.
  Cover the actual tool name, argument schema, auth requirements, results and error behavior. Adapt affected scenarios
  for renamed or removed tools. This MCP-specific requirement applies once adopted even where Bruno was not previously
  used; setup must resolve the collection path and environments.
- **Scenario order.** Maintain an explicitly ordered integration scenario or scenario collection: protocol/session setup as required by
  the selected transport, tool discovery, calls in their dependency order, assertions on returned data and observable
  outcomes, then cleanup. Include every changed tool in an appropriate scenario; do not call unrelated or destructive
  tools merely to enumerate the catalogue. Reuse the [Bruno guide](../tooling/bruno.md#mcp-tool-changes-and-ordered-scenarios)
  for runner ordering, variables, failure handling and evidence.
- **Execution gaps.** When the selected transport or deterministic fixtures cannot be exercised with available Bruno/runner support, then
  explain the obstacle and ask the user for the supported bridge, harness or implementation scope. Keep coverage pending
  until resolved; do not claim that HTTP request files verify a stdio server. This requirement is stronger than the
  general feasibility default in [ADR-029](ADR-029-bruno-integration-scenarios.md): difficulty requires a visible decision,
  not silent omission.

## Context

Tool declarations and isolated calls do not prove a usable MCP workflow. Tool changes need repeatable request
coverage and an ordered scenario that verifies the server through its actual MCP boundary.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Bruno requests plus ordered scenarios (chosen) | Reviewable examples and workflow regression evidence; transport and fixture setup costs. |
| Isolated tool smoke calls | Simple, but misses dependencies and end-to-end outcomes. |
| Tool catalogue checks alone | Detects discovery regressions but cannot prove tool behavior. |

## Consequences

MCP changes carry collection maintenance work. Test environments, credentials, side effects and transport support must
be agreed explicitly. Authored scenarios, discovery and successful business workflows remain separate evidence levels.

## Verification and review

Review changed tools against requests and ordered scenarios. Verify protocol/tool errors and meaningful results,
report the runner command, environment and per-step outcomes, and require all mandatory steps and assertions to pass.
Unavailable execution is pending coverage, not a passing integration test. Revisit when transport or runner support changes.

For adopted [ADR-016 contracts](ADR-016-mcp-boundary.md#results-and-llm-guidance), assert empty/single/multiple `Items`,
`Guidance`, error distinction, output-schema agreement and text/structured consistency. Check server instructions through
the supported discovery/initialization path; host delivery is separate evidence.

## Changes and extensions

### 2026-11-10 — Result and instruction checks

- Linked ADR-016 contract assertions into existing scenarios, without creating another contract owner; remains a template.
