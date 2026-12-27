---
name: fdr-create
description: Create or amend FDRs with observable acceptance.
---

# Create FDRs

Use when a user asks to write an FDR, define a feature or document feature intent. Read the target's llms.txt, soul index and task-relevant units,
including its FDR soul, then follow the shared [record creation workflow](../record-create/SKILL.md).

- Find the existing feature owner before allocating an unused FDR ID. Preserve creation time and established intent.
- Establish actor, need, intended value, scope and meaningful exclusions from the request and product evidence.
- Use the [FDR scaffold](../../templates/records/FDR-template.md). Lead with the actor, outcome and reason. Use one
  acceptance section with a When/Then table or short bullets. Keep conditions with their outcomes. Aim for one screen
  for a simple feature. Include meaningful constraints, exclusions and open choices.
- Write what should exist and why in the requester's terms. Describe desired behavior, never reconstruct current code.
  The acceptance table also defines expected behavior; do not repeat it under another heading.
- Keep libraries, classes, storage, algorithms and arbitrary timing values out of the intent. Retain a technical or
  numeric constraint only when required by the product or a governing decision; link its owner.
- Source links or a tiny, labelled non-normative code excerpt may clarify a reference. They must not prescribe the
  solution or become acceptance criteria. Keep implementation progress and test results in linked reports.
- Include empty, unavailable or failure outcomes only when they matter to this feature. Preserve uncertainty as a
  product question; do not invent details to make a table look complete.

Neutral example:

| When | Then |
| --- | --- |
| The user continues typing in the text box | Do not trigger a change for every letter. |
| The user pauses or finishes typing | Apply the latest text. |

Keep the pause threshold open unless specified. "Use Rx with two-second throttling" chooses a mechanism and an
unsupported duration; it is not feature intent.

An FDR can serve as the durable feature-level intent document: what, why, for whom, boundaries and observable success.
If an existing `intent.md` covers the same feature, preserve its provenance and link or refine that owner under local
conventions; do not create two competing specifications. A broader intent may link several FDRs. Architecture belongs
in ADRs. Creating a second `intent.md` or renaming established records is not required.

Finish with conflict, metadata and link checks; update discovery, solution items and the daily log through the shared
workflow. Report the created/updated path, status and unresolved product questions. This request does not authorize feature implementation.

For later changes or extensions, follow the shared [record-history workflow](../record-create/SKILL.md#changes-and-extensions): maintain a dated chapter in the record, preserve earlier entries and creation time, and update current content and metadata within the authorized decision scope.

Identify the enduring desired state before writing the FDR. Link all tasks that motivated, implement, or verify it. Use the shared record workflow for the task-side links.
