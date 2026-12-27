Authors: for DDRs, define domain terms and boundaries with authoritative evidence.

# Domain Definition Records

A DDR owns a domain concept's meaning, terminology and validity rules. DDR means Domain Definition Record.

| Part                     | Content                                                               |
|--------------------------|-----------------------------------------------------------------------|
| Definition               | Preferred term, concise meaning and aliases.                          |
| Identity / relationships | Identifiers, units, boundaries and related concepts when relevant.    |
| Sources                  | Authoritative reference, version/date and the claim it supports.      |
| Mapping                  | How the project encounters the concept, distinct from external facts. |
| Uncertainty              | Conflicting definitions, unknown facts and review triggers.           |

- Label externally defined facts, verified project observations and open questions separately.
- Record version, population or time-window limits when they affect meaning.
- Examples must be neutral or target-owned and add explanatory value.
- A source Design Decision Record needs semantic reclassification; the acronym alone is insufficient.

Architecture choices belong in [ADRs](soul.adr.md); product intent belongs in [FDRs](soul.fdr.md).

## Authoring standard

- Use professional, short, precise language. Prefer tables for comparisons and bullets for rules.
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
