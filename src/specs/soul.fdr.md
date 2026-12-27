Authors: for FDRs, define desired outcomes and success without prescribing implementation.

# Feature Definition Records

An FDR records what a feature should do, for whom, and why. Link each task to every FDR whose intent it reveals or
delivers, and link back from the FDR. Update the intent when the desired outcome changes.

| Part                          | Content                                                               |
|-------------------------------|-----------------------------------------------------------------------|
| Intent                        | Actor, need and intended value.                                       |
| Scope                         | Included outcomes and meaningful exclusions.                          |
| Behavior / acceptance         | When a relevant situation occurs, then an observable outcome follows. |
| Dependencies / open questions | Links to governing records and unresolved product choices.            |

- Describe desired behavior, never the current code or a reconstruction of the implementation.
- Aim for one screen for a simple feature. Lead with the outcome, then give observable acceptance and essential
  boundaries or open questions.
- Use a small When/Then table for comparable scenarios or bullets for simple rules. State each criterion once and keep
  each condition with its outcome.
- Usually omit classes, methods, storage schemas, DI, algorithms and transport internals.
- Include a technical constraint only when essential to feature intent; link its owning ADR or focused contract.
- Do not invent timing thresholds or mechanisms. Keep unspecified product choices open.
- Source links or a tiny illustrative code excerpt may point to evidence; label excerpts non-normative.
  Code must not define the desired behavior or prescribe the implementation.
- For a clarity edit, check that each requirement, exception, boundary and open choice still has the same meaning.
- Link implementation and verification reports separately; their progress must not redefine intent.

Architecture choices belong in [ADRs](soul.adr.md); terminology belongs in [DDRs](soul.ddr.md).

An FDR can be the durable feature-level intent document. Reuse or link an existing `intent.md` for the same scope;
avoid competing definitions. A broader intent may link several FDRs; no extra file or rename is required.

## Authoring standard

- Apply the [language pattern](../.beai/blueprint/library/language/language.pattern.md). Track delivery checks in the
  linked task or verification report.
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
