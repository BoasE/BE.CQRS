---
summary: "Authors: when adding knowledge, use scoped Markdown and clear applicability."
title: knowledge authoring
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-001: knowledge authoring

Authors: when adding knowledge, use scoped Markdown and a clear applicability opening.

Candidate. Review target fit before adoption.

## Decision

- **Ownership.** Use Open Knowledge Format (OKF) ideas: focused versioned Markdown, normal relative links, metadata when useful, and one
  canonical owner. This is a local principle, not conformance to an external schema.
- **Opening.** The first 100 raw Unicode characters must convey audience, scope/trigger and action. Normalize line endings to LF and
  remove a leading BOM before counting; include syntax, spaces and the terminating newline. For records place a short
  quoted `summary` first in YAML. For plain Markdown start with a short applicability sentence. For `llms.txt` and
  `llms-full.txt`, keep a compact project H1 followed by an applicability blockquote within the budget. This is an
  authoring convention, not an attention threshold.
- **Discovery.** Keep `README.md` as human navigation; preserve relevant existing `README.txt` component guidance. New local knowledge
  may use Markdown without deleting established readmes. `llms.txt` is a short scoped route; `llms-full.txt` is explicitly
  an expanded index in this blueprint. Update nearest indexes on material additions/moves and link only existing files.
  Avoid secrets, generated output and duplicated exhaustive inventories.
- **Reuse.** Reusable baselines contain general principles and neutral generated examples. Exclude foreign project identities,
  paths, domain facts and implementation examples from guidance and its research/work reports. A consuming project fills
  its own identity and domain requirements from verified target evidence.

## Context

Document discovery fails when durable rules are duplicated or begin with unrelated metadata.

## Consequences

Knowledge is portable, but links and scoped indexes require maintenance. Migration applies to new/materially changed
documents; do not bulk rewrite unrelated legacy files.

## State analysis

| Target state | Action | Evidence |
| --- | --- | --- |
| New project | Review applicability and unresolved context before acceptance. | Target files and owner decisions |
| Existing project | Preserve accepted policy and surface conflicts. | Existing records and relevant implementation |
| Missing facts or unsupported guarantees | Keep the question open and defer automatic adoption. | Named follow-up with observable acceptance |

Preserve suitable local conventions and document differences and rationale. Use the project's decision process to supersede accepted records.

Check relevant target files, links and acceptance evidence. Verify runtime compliance separately. Revisit when the governed boundaries, tooling or requirements change.

## Record evolution

For later material updates to ADR/FDR/DDR/IDR, follow the target record soul's change-history guidance. Keep the current
body accurate and preserve dated change/extension entries in the record, immutable creation time and decision provenance.
Mark proposals explicitly and link the record from the Daily Log. Do not invent timelines or add empty initial histories.
