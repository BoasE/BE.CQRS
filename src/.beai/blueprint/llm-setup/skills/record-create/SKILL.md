---
name: record-create
description: Create or materially amend ADR, FDR, domain DDR and issue IDR.
---

# Create specification records

Read the target's llms.txt, soul index and task-relevant units and existing relevant records first. Use Rider MCP on the exact .NET solution for
code facts. Inspect target indexes/numbering before assigning a new unique stable family ID.

Choose by ownership: ADR for architecture/project policy; FDR for observable capability and acceptance; DDR for domain
definition and authoritative evidence; IDR for discovered code issues, evidence and resolution state. Update an existing owner when the topic already belongs there. Surface material
contradictions with accepted decisions before dependent implementation; do not create an accepted competing rule.

Use [ADR](../../templates/records/ADR-template.md), [FDR](../../templates/records/FDR-template.md),
[DDR](../../templates/records/DDR-template.md), or [IDR](../../templates/records/IDR-template.md). Supply a short audience/subject/action opening, actual author, ISO
UTC creation/update times and accurate status. Preserve creation time during later edits. Missing facts remain open; a
draft with placeholders is not accepted or implemented.

ADRs compare plausible alternatives and consequences. FDRs describe intent and observable acceptance from target requirements, never current code.
Keep FDR implementation choices in their owning ADR or contract; ADRs retain technical detail needed to explain the choice.
DDRs separate externally defined facts, repository observations and unresolved definitions. Use compact tables or bullets;
include states only when they materially affect the record. An FDR's observable When/Then table can also be its acceptance
criteria. Do not duplicate that content or invent requirements to fill a template.

## Draft and check meaning

1. List the material claims and their sources before drafting. For an update, identify the requested change and compare against the existing owner. Keep disputed or missing facts explicit.
2. Apply the [language pattern](../../../library/language/language.pattern.md#choose-the-markdown-structure). Lead with the outcome or decision. Keep the actor, condition and outcome together. Use a precise link for detail owned elsewhere after checking that the destination covers the claim.
3. Check both versions against the baseline. Every material claim outside the requested change must survive. Every addition must have support. Check obligations, quantities, units, defaults, exceptions, uncertainty and ADR trade-offs. Use the [editorial comparison](../record-validate/SKILL.md#editorial-comparison) for revisions.

For clarity edits to existing records use [record-revise](../record-revise/SKILL.md).

Examples use this target's code or clearly labelled neutral generated examples, never another project's implementation.
Link precise sources and record evidence limits. Keep code/test verification in linked reports for FDRs. Update nearest type index, README, scoped llms
indexes and relevant soul routes; refresh recursive solution items. Validate links, taxonomy, conflicts, metadata and
evidence. Report what was authored versus actually implemented/verified. User authorization to author records is
sufficient for routine document changes; only genuine unresolved decisions need clarification.

For material specs, soul or memory writes, follow the [Daily Logs lifecycle](../../../library/daily-logs/README.md):
reuse the current date's file, maintain the root index and report every entry addition/update. Preview-only writes
nothing. For deliberate project-wide distillation use [Dream](../dream/SKILL.md); its proposals wait for user selection.

For a specific request, prefer [adr-create](../adr-create/SKILL.md) or [fdr-create](../fdr-create/SKILL.md). This skill owns their shared checks and remains the entry point for DDRs or mixed record work.

For discovered code issues follow the target IDR soul: deduplicate, label uncertainty, preserve evidence, log the finding and verify closure. Use the IDR scaffold; discovery grants no unrelated repair scope.

## Changes and extensions

For later material changes to any ADR/FDR/DDR/IDR, follow the target record soul's history guidance. Add or reuse a
`Changes and extensions` chapter in that record, with dated subsections and concise delta/reason/effect/link bullets.
Keep the current body accurate, preserve prior entries and immutable creation time, and update the metadata timestamp.
Respect accepted-decision amendment/supersession rules and mark proposals explicitly. FDR history stays intent-focused;
IDR status changes require their evidence. Link the changed record from today's Daily Log without duplicating its history.
Do not add empty chapters on initial creation, log formatting-only edits, or invent past dates. Evidence-based retrospective
entries identify their source. See the four [record scaffolds](../../templates/README.md).

Associate each new work-related spec with its originating or delivery task. Follow the [task relationship rules](../../../library/agentic-team/task-relations.md) for reverse links, deduplication, and pending writes.
