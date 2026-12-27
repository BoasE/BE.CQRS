Authors: for baseline decisions, review these candidates before adopting them.

# Common ADR candidates

- [ADR-001: knowledge authoring](ADR-001-knowledge-authoring.md)
- [ADR-002: shared soul](ADR-002-shared-soul.md)
- [ADR-003: records and constraints](ADR-003-records-and-constraints.md)
- [ADR-004: development and hosting](ADR-004-development-and-hosting.md)
- [ADR-005: dependency boundaries](ADR-005-dependency-boundaries.md)
- [ADR-006: boundary models](ADR-006-boundary-models.md)
- [ADR-007: components and lifetimes](ADR-007-components-and-lifetimes.md)
- [ADR-012: source traceability](ADR-012-source-traceability.md)
- [ADR-013: operations and claims](ADR-013-operations-and-claims.md)
- [ADR-014: state analysis](ADR-014-state-analysis.md)

- [ADR-020: branch conventions](ADR-020-branch-conventions.md)
- [ADR-021: scoped sidecar documentation](ADR-021-scoped-sidecar-documentation.md)
- [ADR-022: analysis report conventions](ADR-022-analysis-report-conventions.md)

- [ADR-023: agent distribution boundaries](ADR-023-agent-distribution-boundaries.md) — candidate; review target fit.

- [ADR-024: bounded external reads and caching](ADR-024-bounded-external-reads-and-caching.md) — candidate; review target fit.

- [ADR-025: prepared results and latency](ADR-025-prepared-results-and-latency.md) — candidate; review target fit.

- [ADR-026: telemetry and investigation](ADR-026-telemetry-and-investigation.md) — candidate; review target fit.

- [ADR-027: secret management](ADR-027-secret-management.md) — candidate; review target fit.

## Language-specific candidates

Ask which languages/frameworks the project uses before selecting these candidates.

- [.NET](dotnet/README.md): only when .NET use is confirmed; WPF also requires WPF=yes.
- [TypeScript UI](typescript/README.md): only for confirmed TypeScript UI components; generated-UI guidance also requires confirmed generator use.
- [Ruby](ruby/README.md): prepared for future candidates.
- [Python](python/README.md): prepared for future candidates.

No or unknown excludes new candidates for that language. Mixed projects scope each candidate to the relevant
component. Common candidates above and [technology profiles](../profiles/README.md) still require target-fit review.

Bruno-specific decisions are conditional: [API parity](../profiles/ADR-028-bruno-api-parity.md) and
[semantic integration scenarios](../profiles/ADR-029-bruno-integration-scenarios.md). Confirm use through the wizard.
For MCP projects, review [Bruno tool coverage and ordered scenarios](../profiles/ADR-030-mcp-bruno-integration.md).
