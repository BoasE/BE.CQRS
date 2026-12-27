---
name: adr-create
description: Create or amend ADRs with rationale and trade-offs.
---

# Create ADRs

Use when a user asks to write an ADR or capture an architecture decision. Read the target's llms.txt, soul index and task-relevant units,
including its ADR soul, then follow the shared [record creation workflow](../record-create/SKILL.md).

- Find an existing decision owner before allocating an unused ADR ID. Preserve accepted choices and creation time.
- Establish the problem, constraints and decision drivers from target evidence. Ask only about material unknown choices.
- Lead with the choice and decisive reason in the [ADR scaffold](../../templates/records/ADR-template.md).
  Follow with the context, plausible alternatives actually considered, and material consequences.
  Add a compliance check or revisit trigger when it can guide a reader.
- Aim for one screen of body text for a simple decision; expand only for material trade-offs. Omit empty sections,
  repeated rationale, implementation walkthroughs and boilerplate state matrices.
- Use "When [condition], then [required response]" for conditional rules. Add state rows only when they change the decision.
- Name technologies or mechanisms when they ARE the decision; retain enough detail to explain the choice and its cost.
  Link detailed contracts and code evidence instead of reproducing them.
- Keep unresolved choices proposed; do not claim implementation from document acceptance.

Finish with conflict, metadata and link checks; update discovery, solution items and the daily log through the shared
workflow. Report the created/updated path, status and open decisions. This request does not authorize implementing the decision.

For later changes or extensions, follow the shared [record-history workflow](../record-create/SKILL.md#changes-and-extensions): maintain a dated chapter in the record, preserve earlier entries and creation time, and update current content and metadata within the authorized decision scope.
