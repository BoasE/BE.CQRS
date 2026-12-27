Devs: when applying this blueprint, use the Markdown wizard and preserve local decisions.

# Apply to a new or existing project

Give the LLM the [wizard](../../llm-setup/wizard/README.md) and a target path. It is a Markdown-only workflow using
ordinary file/IDE tools, with no PowerShell, script runtime, JSON manifest or answers file prerequisite.

> Follow the BE.AI Markdown wizard for `<target path>`. Inspect the target, ask only missing facts, show the file
> plan, then apply and verify within this request's scope.

Say “preview only” to stop after a conversational plan with no target writes. Otherwise the wizard continues within
existing authorization for new-project setup after required choices. Existing-project migration waits for the
user's choice about the presented plan's scope/execution; a request for more detail does not authorize migration.

## New project

Use [blueprint-project](../../llm-setup/skills/blueprint-project/SKILL.md). The
skill owns naming, missing questions and ADR recommendations; the [wizard](../../llm-setup/wizard/README.md) owns
output paths, direct template rendering and checks.
[Questions](../../llm-setup/wizard/questions.md) define missing context and the two exact EventSource/MongoDB prompts.
Unknown facts stay explicit; unknown technology choices do not select profiles. New ADRs remain proposed and FDR/DDR/IDR
navigation stays scaffold-only until actual target requirements exist.

The skill asks for the soul index filename inside `specs/`, suggesting `soul.project.md`, and proposes fitting ADRs
with rationale/evidence. The LLM writes that chosen index, four routing units and `soul.memory.md` together in specs.
The consuming project's root `llms.txt` routes to the actual index; keep both links aligned and avoid rereading the
linked graph. Root/hidden agent adapters and discovery indexes route there; no duplicate root graph is created. It also writes
selected proposals and the portable Markdown bundle directly.
It records answers, source-to-target mappings, file outcomes and verification in the target's `.beai/setup.md`.

For product goals and priorities, follow the wizard's [optional PRD adoption](../../llm-setup/wizard/README.md#optional-product-requirements).
On merge or update, the agent reuses a product brief or offers a draft. It reviews FDRs and recent changesets or
release notes, shares a source-linked outline and asks for missing product decisions before drafting in the agreed scope.
No scripts or JSON are copied by this workflow. Project skill adapters route to bundled canonical Markdown skills.

## Existing project and semantic merge

Use [blueprint-merge](../../llm-setup/skills/blueprint-merge/SKILL.md) with the same wizard. Read existing soul/agent files,
records, local README guidance, changes and prior setup mappings first. Preserve target decisions and every unique
instruction. Reuse known answers and existing canonical owners. Ask for the locations of souls, memories and record
families only when discovery cannot find them easily. Present a short high-level plan first, then ask whether to
explain more, adjust/adopt it or save only and which phases to execute. Save the agreed plan before executing that
scope; preview-only stays in the conversation. Record mappings, pending decisions and evidence as the migration proceeds.

| Existing destination | LLM action |
| --- | --- |
| Absent | Create the selected candidate after the plan. |
| Same content | Leave unchanged, including timestamps. |
| Compatible overlap | Merge authorized additions at the existing owner; retain unique local rules. |
| Contradictory policy | Preserve the original, save a separate incoming Markdown candidate, record the unresolved decision. |
| Published ADR ID occupied | Reuse a semantically matching owner or allocate an unused ID for a new proposal. |
| Profile deselected | Retain the existing record and report it for review. |
| Earlier incoming candidate exists | Reuse identical content or choose a new unused path; never overwrite earlier evidence. |

Inspect legacy `.beai/state.json`, `.beai/answers.json` and `.beai/merge-report.md` if present as prior evidence,
not as required inputs. Reconcile former `knowledge/` and `baseline/` source mappings with `library/` without changing
target IDs or original creation time. Leave legacy JSON state untouched. Conflicting mappings need review.
The old script workflow does not read the new Markdown ledger; reconcile mappings before changing workflows.

If an existing target has a root soul, compare it with any graph already in `specs/`, preserve unique content, move
the authorized graph into `specs/`, and rebase Markdown links, native imports and solution items. Remove obsolete root
copies after verification; conflicting graphs require a recorded decision rather than silent loss.

Keep the portable tree intact under `.beai/blueprint/`: `library/`, `llm-setup/` Markdown (including Markdown-format
`llms*.txt` indexes/templates) and this guide at
`specs/guides/apply-and-merge.md`. Do not import BE.AI internal specs or its own soul graph as target policy.
Host discovery of project skills is a separate check; an explicit canonical SKILL.md path also works.

## Language and glossary

After root `llms.txt` and the soul index, read the target glossary once per chat. Use the bundled
[STE80 language pattern](../../library/language/language.pattern.md) for replies and project prose.
Start new projects with an empty glossary. On merge or update, preserve local entries and raise conflicts.
Before rewriting existing prose, offer [core and proposed, none, all, or custom](../../llm-setup/wizard/questions.md#documentation-scope).

## Project memory

Read `specs/soul.memory.md` when prior lessons matter or before memory work. It stores scoped lessons, derived patterns and
relevant topic links. Follow the [memory lifecycle](../../library/memory/README.md),
[soul-memory-update](../../llm-setup/skills/soul-memory-update/SKILL.md) and
[soul-memory-review](../../llm-setup/skills/soul-memory-review/SKILL.md). Every memory change is disclosed; uncertain
learning or forgetting is asked first. Derive patterns from supporting entries after updates, and retire wrong/outdated
active guidance with evidence. Bootstrap empty memory; migrate reviewed project lessons without copying BE.AI's entries.

## Verification and solution visibility

Use the [wizard checklist](../../llm-setup/wizard/README.md#5-verify-and-report) and
[record-validate](../../llm-setup/skills/record-validate/SKILL.md) through file/IDE tools. Check local links and actual
anchors, complete soul routes, unique IDs, metadata/status/history, token replacement, preserved content and repeat
planning without writes. Keep unresolved facts visible and report unavailable checks.

When a solution is selected, add specs recursively through IDE or additive file edits. Preserve its projects,
configurations and unrelated solution items; inspect the resulting paths and confirm IDE visibility when possible.
Do not replace an application solution with BE.AI.sln. For BE.AI maintenance, attach all repository assets in their
physical folder structure, excluding generated artifacts and Git/IDE state.

The retained PowerShell scripts and JSON files are optional legacy utilities, outside the Markdown wizard.
Their historical automation results do not validate an LLM run. Guidance setup does not install clients, edit
application code, connect databases, send messages or deploy services.

## Import, create and validate records

Use [record-import](../../llm-setup/skills/record-import/SKILL.md),
[record-create](../../llm-setup/skills/record-create/SKILL.md) and
[record-validate](../../llm-setup/skills/record-validate/SKILL.md) for target-authorized record work.
Keep architecture decisions, feature definitions, domain definitions and discovered code issues distinct; source records
are evidence, not automatically accepted target policy. Use the [visual record guide](../../llm-setup/templates/guides/records.html)
to choose a type; consuming projects render it under `specs/guides/` and rebase its links to their record owners.

Setup also asks which [skills](../../llm-setup/skills/README.md#setup-selection) and agent hosts to enable: recommended, custom or none. Preserve existing adapters and record the selection in the setup ledger.

## Update previous adoption

Choose **Update previous adoption** in START.html or ask blueprint-merge to update an already merged structure.
Use the [wizard update procedure](../../llm-setup/wizard/README.md#update-previous-adoption): compare the installed
bundle and prior mappings with current source and local edits; preserve adaptations and add missing concepts such as IDRs.
Only missing facts or changed choices need questions. Preview writes nothing; unchanged repeats leave files untouched.
