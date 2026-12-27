---
summary: "Reviewers: when writing analyses, record scope, revisions and evidence limits."
title: analysis report conventions
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-022: analysis report conventions

Candidate. Review target fit before adoption.

## Decision

- **Location and naming.** Keep task-specific analyses in a dedicated maintained location, preferably `specs/research/` for this blueprint layout.
  Preserve an established target location when justified. Use `YYYY-MM-DD-HHmm-<short-kebab-description>.md` for new dated
  reports, with a unique description when preparation times coincide. Record timezone and full preparation time in
  metadata;
  the filename date is not the age of the reviewed code. Durable principle guides may retain stable descriptive names.
- **Content.** Start with a short applicability summary. Include title, type, preparation date/time, status, analysis kind, goal/scope,
  reviewed revision and comparison bases where applicable, evidence method, findings, verification state and limitations.
  Use `llm-setup/templates/reports/analysis-template.md` in the portable bundle. Keep unresolved facts explicit.
- **Navigation.** Register the report in its maintained README/record route and short/expanded LLM indexes. Update links with moves.
  Findings
  may recommend decisions but do not adopt them; promote durable rules to their actual ADR/FDR/DDR owner after review.
- **Portable research.** For a reusable guidance repository, report only general principles, input ordinals and local owner references. Exclude
  foreign identities, raw paths, branch names, domain facts and implementation details from reports as well as templates.
  A consuming project's own authorized analysis may record its actual revisions and source references. If external
  provenance is intentionally excluded, say so rather than claim a reproducible external audit.

## Context

Task analyses need discoverable preparation dates and verification boundaries without becoming accepted decisions.

## Alternatives

Use an established report layout when it retains discoverability and evidence boundaries. Accepted decisions and
temporary findings remain separate even when their storage convention differs.

## Consequences

Reports are easier to find and revalidate. Metadata and navigation need maintenance; neutrality limits external
attribution.

## State analysis

| State                                   | Handling                                                                  | Evidence                                       |
|-----------------------------------------|---------------------------------------------------------------------------|------------------------------------------------|
| New analysis                            | Save a dated report with actual scope and verification state.             | Reviewed material and executed checks.         |
| Existing report                         | Preserve history and repair routes when moving or materially updating it. | Current report and maintained indexes.         |
| Missing evidence or excluded provenance | Label the gap; do not infer implementation or acceptance.                 | Explicit limitation and responsible follow-up. |

## Verification and review triggers

Check preparation time, reviewed revision, report status and local links independently. Revisit when evidence changes,
claims are contradicted, a report moves or a finding becomes a formal decision.
