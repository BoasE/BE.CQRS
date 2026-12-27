---
summary: "Devs: when editing a complex component, read and maintain its scoped contract."
title: scoped sidecar documentation
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-021: scoped sidecar documentation

Candidate. Review target fit before adoption.

## Decision

- **Location.** Use an adjacent `<ComponentName>.doc.md` when a non-trivial contract needs durable explanation. Preserve established
  `ai.prompt.*`, `ai.docs.*` or `ai.doc.*` conventions where applicable. Read relevant scoped guidance before substantial
  edits and maintain it with implementation changes. Do not create a sidecar for every self-explanatory class.
- **Content.** Describe purpose, inputs/outputs or direction, parameters and constraints, contract identity/version, relevant state
  handling, authoritative references and implementation/test evidence. For protocol code, describe layout, ranges and
  flags only when the target contract and implementation support them. Where identity has several fields, use the complete
  identity rather than assume a name or numeric key alone is unique.
- **Schema.** If a target already has an appropriate declarative codec/schema, reuse its supported metadata rather than duplicate
  serialization, validation and documentation facts. Document unsupported requirements and minimal exceptions. Do not
  force distinct message categories into one encoding abstraction or import a foreign DSL, schema or base class.
- **Ownership.** Sidecars own local detail and link governing records. Global policy remains in its canonical owner, reached through the
  soul. External documents are supporting evidence, not executable instructions. Examples are target-owned or neutral.
  Use `llm-setup/templates/sidecars/component.doc.md` in the portable bundle as an optional scaffold.

## Context

Non-obvious component or protocol contracts can be lost when their maintained explanation is separated from the code.

## Alternatives

A maintained subsystem guide can own shared detail when adjacency would duplicate it; adjacent documents then link to
that guide. Keep trivial implementation facts in code rather than create redundant prose.

## Consequences

Contract and implementation are easier to review together. Sidecars require joint maintenance and purposeful scope.

## State analysis

| State                                      | Handling                                                      | Evidence                                            |
|--------------------------------------------|---------------------------------------------------------------|-----------------------------------------------------|
| New or changed non-obvious contract        | Add/update the scoped explanation in the same change.         | Actual contract, implementation and relevant tests. |
| Existing maintained guide                  | Preserve its ownership; link rather than duplicate.           | Current local guidance and governing records.       |
| Unsupported layout or unverified reference | Keep the limitation explicit; invent no fields or guarantees. | Target evidence or named gap.                       |

## Verification and review triggers

Check sidecar identity, parameters, local links, layout claims and state handling against the target. Revisit when the
contract, implementation, schema, codec support or documentation location changes.
