Authors: for ADRs, record the choice, rationale, alternatives and consequences.

# Architecture Decision Records

An ADR owns a significant architecture, technical or project policy decision.

| Part                  | Content                                           |
|-----------------------|---------------------------------------------------|
| Context               | Problem, scope, constraints and decision drivers. |
| Decision              | Chosen approach and concise rationale.            |
| Alternatives          | Plausible options and reasons for rejection.      |
| Consequences          | Benefits, costs, risks and compatibility impact.  |
| Verification / review | How to assess compliance and when to reconsider.  |

Technical detail belongs here only when needed to understand the decision. Link detailed contracts and implementation
evidence.
For a simple decision, aim for one screen. Lead with the choice and decisive reason, then give context and material
trade-offs.
Compare plausible alternatives in a small table when they share decision criteria. Use bullets for distinct trade-offs.
Keep rejected options and downsides that explain the choice.
For a clarity edit, compare the choice, rationale, constraints and consequences against the original.
Use "When [condition], then [rule]" for conditional decisions. Add state analysis only when it affects the choice;
omit boilerplate matrices, implementation walkthroughs and repeated rationale.
Feature intent belongs in [FDRs](soul.fdr.md); domain meaning belongs in [DDRs](soul.ddr.md).

## Authoring standard

- Apply the [language pattern](../.beai/blueprint/library/language/language.pattern.md). Use a checklist for
  verification steps whose completion needs tracking.
- Apply local OKF: focused versioned Markdown, relative links, one canonical owner; no external schema claim.
- Make audience, scope and action clear within the first 100 normalized Unicode characters.
- Records put `summary` first in YAML; include type, status, author, immutable `createdDateTime` and updated `timestamp`
  in UTC.
- Keep IDs unique and stable. Link related owners; retain superseded rationale and replacement links.
- Omit empty or irrelevant sections, repeated explanations and speculative requirements.
- Use a diagram only when it clarifies a relationship or flow. Never copy foreign code, paths or domain assumptions.
- Templates remain templates; imported candidates are proposed. Acceptance does not prove implementation.

Discovered code issues belong in [IDRs](soul.idr.md); link related findings rather than redefining them here.

## Changes and extensions

- When an existing record later receives a material change or extension, add this chapter in the same record.
  Reuse an equivalent existing history chapter rather than creating a second one.
- Append a dated subsection with a short title. Use the actual change date; include time and named timezone when
  available. In a few bullets, state what changed, why, the effect on the record's meaning or status, and relevant
  links.
- Keep the main body current and preserve earlier entries, stable IDs, creation time and decision provenance.
  Do not silently reverse an accepted decision; follow the project's amendment or supersession rules.
- Distinguish proposed changes from accepted ones and verified outcomes. FDR entries describe changes to intent or
  acceptance; IDR entries may record verified resolution or reopening. Link detailed implementation evidence separately.
- Update the metadata timestamp for the material change and link the record from the Daily Log. The chapter explains
  this record's evolution; the Daily Log records the task outcome. Formatting-only edits need no history entry.
- Omit empty history chapters in newly created records. Do not invent earlier changes or dates; reconstruct history
  only from reliable evidence and label retrospective entries with their source.
