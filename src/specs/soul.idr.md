Agents: when code issues are discovered, record concise findings and log their outcomes.

# Issue Definition Records

An IDR owns one discovered code issue, including pre-existing defects. ADRs own decisions, FDRs feature intent,
and DDRs domain meaning. An IDR records a finding; it does not authorize unrelated repairs.

| Part                | Content                                                                                                                |
|---------------------|------------------------------------------------------------------------------------------------------------------------|
| Issue               | Trigger and affected behavior; expected versus observed result.                                                        |
| Evidence and impact | File/symbol or reproduction/check result, concrete impact and verification limits. Label uncertain findings suspected. |
| Next step / closure | Smallest useful investigation or repair; actual resolution evidence when closed.                                       |

- Keep the body short, usually one screen. Invent no cause, severity, reproduction steps or affected users.
- Use `specs/idr/IDR-<unused ID>-<slug>.md` or the established target path. Search existing IDRs first and reuse
  matching records.
- Put `summary` first in YAML, then title, `type: idr`, status, author, immutable `createdDateTime` and updated UTC
  `timestamp`.
- Use `draft` for suspected findings, `open` for evidenced issues, `resolved` after verification, or `dismissed` with
  contrary evidence. Reopen when warranted; retain the stable ID and history.
- State whether the issue predates the task only with evidence; otherwise say unknown. Link source paths and relevant
  records.
- Create or update today's Daily Log with the IDR link, finding/outcome and actual checks; notify the user. Unchanged
  findings need no duplicate entry.
- Fix only within authorized scope. Keep out-of-scope issues open and continue independent work.
- Link any existing follow-up task in both directions. If none exists, record the next step here.
- Preview-only requests report findings in chat and write nothing, including IDRs and logs.

Link [today’s entry](../DAILYLOG.md) and follow the [Daily Log pattern](daily-logs/dailylog.pattern.md).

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
