Authors: when a technology applies, review its conditional ADR candidate.

# Conditional profiles

- [mongodb](ADR-015-mongodb-boundary.md)
- [mcp](ADR-016-mcp-boundary.md) — result envelopes, LLM instructions and protocol boundaries.
- [http-api](ADR-017-http-contracts.md)
- [wpf](../adr/dotnet/ADR-018-semantic-wpf-components.md) — requires .NET=yes and WPF=yes
- [event-sourcing](ADR-019-event-sourcing-review.md)

Event sourcing remains a target-confirmed architecture choice; diagnostic EventSource and message publication do not
select it.

- [bruno API parity](ADR-028-bruno-api-parity.md) — requires confirmed Bruno use.
- [bruno integration scenarios](ADR-029-bruno-integration-scenarios.md) — maintain when straightforward; ask otherwise.

- [MCP Bruno integration coverage](ADR-030-mcp-bruno-integration.md) — requires MCP=yes; proposes Bruno coverage even if not already used.
