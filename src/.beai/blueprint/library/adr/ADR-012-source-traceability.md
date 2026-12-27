---
summary: "Authors: when citing implementation, link evidence and validate the path base."
title: source traceability
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-012: source traceability

Authors/devs: when citing implementation, link specific evidence and validate its path base.

Candidate. Review target fit before adoption.

## Decision

- **Links.** Link high-value production evidence to its canonical specification and add a reciprocal source documentation link when
  source edits are in scope. For new C# source-file-relative backlinks use
  `<seealso href="relative-path">Meaningful specification title</seealso>`; `cref` is only for compiler-resolvable code
  symbols. Preserve and declare existing target path conventions, including Git-root-relative tooling if used.
- **Evidence.** Check exact path, relevant symbol and whether the behavior supports the claim. Record revision, method, tests and gaps.
  Avoid speculative backlinks on every generated file or trivial implementation. Imports do not authorize production-code
  changes.

## Context

A link to a source file establishes location, not that an architectural statement is enforced.

## Consequences

Navigation improves, but path existence cannot prove semantic compliance. Renames require coordinated evidence/backlink
updates.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
