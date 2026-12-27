Agents: when learning or forgetting project knowledge, follow this memory lifecycle.

# Project memory lifecycle

The startup memory is `specs/soul.memory.md`, linked from the chosen soul index and read when prior lessons matter or before memory work. It contains project-scoped learnings, not a second set of accepted decisions. Current user instructions and
verified project evidence take precedence; a memory entry never authorizes unrelated actions or overrides an ADR.
Do not copy BE.AI's own learnings into another project's memory or write global personal memory through this pattern.

## Learn and adapt

When corrected, or when repeated observations reveal a useful pattern, identify the concrete lesson and the behavior
that should change. Read the relevant existing entries first. Persist supported, in-scope lessons under the project's
standing memory authorization; do not require a new request for every clear correction. Avoid storing transcripts,
secrets, one-off task progress or unverified guesses. Use the setup/work ledger for pending implementation work.

Each learning has a stable local ID, date, scope, concise lesson/action, evidence or correction source, confidence,
and a review trigger. Distinguish direct user corrections, observed facts and derived interpretations. Deduplicate
and narrow existing entries instead of accumulating contradictory variants. Evidence links must resolve relative to
the memory file; name a user correction and its date when no repository evidence exists.

If the lesson, scope, interpretation or proposed forgetting is uncertain, ask the user a concise, specific question
before changing active memory. Leave the disputed change pending in the conversation; do not quietly teach a guess
as fact. Continue unrelated work. A suspected stale entry is not reliable evidence while its review is pending.

## Evolve patterns after a change

After every content update, re-read the affected memory and its related entries. Look for a useful higher-level
pattern supported across those entries. Add or refine it in the main memory's Patterns section, linking its supporting
entry IDs and marking it derived. State scope, counterexamples and a review trigger; one isolated observation does
not prove a universal rule. If the generalization is doubtful, ask before adding it. If no supported broader pattern
exists, say so in the change notice rather than invent one. Stop when the entries are consistent; avoid recursive
generalizations created only from other generalizations.

Topic-specific memories may be linked from the main memory with a subject and reading trigger. Read the main memory when relevant to the task or before memory work and follow matching topic links; do not load every unrelated topic by default. Keep cross-topic
patterns and the topic index in the main file. Link to the canonical entry instead of duplicating its text. When a
derived pattern loses supporting evidence, re-evaluate or retire it too.

## Forget and correct

Actively review entries when code, requirements or owner corrections contradict them, their scope no longer applies,
or their review trigger fires. Clearly disproven/superseded information may be corrected or retired within standing
authorization; uncertain obsolescence requires the user's judgment. Age alone is a review signal, not proof of error.
Remove the obsolete assertion from active guidance and update dependent patterns/topic links. Keep a short retired-ID,
date and reason in the change log when useful, without repeating the obsolete claim as active knowledge. Respect an
explicit request to erase content; do not preserve the erased text in a retirement entry.

Durable architecture or feature policy belongs to its canonical ADR/FDR/guide. Promote it only within authorized
decision scope, replacing the memory entry with a link and review trigger rather than accepting policy by repetition.

## Inform the user and verify

Every write to the main or a linked topic memory must be disclosed in the same turn, including bootstrap, migration,
additions, edits, retirement and removal. Name the file, the lesson or retired ID, why it changed and any derived
pattern added/changed, or say none was warranted. Batch related changes into one concise notice. Do not silently
modify memory during unrelated work. If a write fails, report it as unapplied.

Re-read the result, check IDs, evidence links, scopes, topic routes and contradictions, and ensure startup still reaches
the main memory. Record material changes briefly in its change log. For guided operations use
[soul-memory-update](../../llm-setup/skills/soul-memory-update/SKILL.md) or
[soul-memory-review](../../llm-setup/skills/soul-memory-review/SKILL.md).

## Dream and Daily Logs

Use [Dream](../../llm-setup/skills/dream/SKILL.md) for a deliberate review of all project memories against current
evidence and ADR/FDR/DDR, followed by proposed consolidation and derived knowledge. In Dream, wait for the user's
choice before applying any proposal, including clear corrections. Ordinary learning/review retains its existing
authorization rules. Log every memory write and Dream review through the [Daily Logs lifecycle](../daily-logs/README.md),
including pending/declined/no-change outcomes; preview-only writes nothing. Notify the user of log updates.
