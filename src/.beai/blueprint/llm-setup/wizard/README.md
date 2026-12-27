Agents: to set up project guidance, follow this Markdown wizard with file tools.

# Project wizard

This document owns shared output mechanics and checks. Use [blueprint-project](../skills/blueprint-project/SKILL.md)
for new-project bootstrap and [blueprint-merge](../skills/blueprint-merge/SKILL.md) for existing-project analysis,
planning and migration decisions. Both use ordinary file-reading/editing or IDE tools. No PowerShell, shell command, executable script, JSON manifest or JSON answers file is required. The older
scripts and JSON files remain optional legacy utilities and do not define this workflow.

Start by telling the LLM:

> Use `blueprint-project` from BE.AI to bootstrap `<target path>` with the AI pattern. Ask for the soul index filename
> and missing facts, propose applicable ADRs, show the plan, then write and verify within scope.

For an existing structure, use `blueprint-merge`: it first analyzes and presents a short high-level migration plan,
then asks whether to explain more, adjust/adopt it, or save only. Migration writes wait for that execution choice.

For a read-only run, say “preview only”. Preview produces the plan in the conversation and writes nothing, including
no target directory, answer snapshot or report. If file access is unavailable, provide proposed content and label it
unapplied. Do not claim to have inspected or created files without tool evidence.

## 1. Inspect the target

Establish the exact source and target roots, authorized scope and selected solution. Do not initialize into the BE.AI
source or its ancestor. Check destination paths and existing parent directories before writing; do not follow links
outside the target. A file occupying a needed directory is a conflict.

Discover the target's actual soul index from agent adapters and indexes; `specs/soul.project.md` is only the suggested
new-project name. Read its complete graph, glossary, project memory, local README guidance, record indexes and relevant
accepted ADR/FDR/DDR/IDR. Inspect current changes before editing and preserve them. For .NET discovery prefer Rider MCP
bound to the exact target; if unavailable, explain the file-tool fallback. Inspect project/build and deployment files
for versions, surfaces and hosting evidence. An empty target has no established policy; use the
[shared-soul candidate](../../library/adr/ADR-002-shared-soul.md) as prospective guidance.

## 2. Gather missing facts and select candidates

Follow [questions](questions.md), recording answers and evidence in the conversation. Resolve material contradictions
before dependent work. Keep unavailable facts explicit. Review all [common candidates](../../library/adr/README.md)
against the target; propose a useful shortlist with rationale/evidence and target ownership, rather than copying every
core candidate by default. They remain proposals, not accepted architecture. Ask “Does this project use .NET?” unless already answered.
Only .NET=yes permits the [.NET candidates](../../library/adr/dotnet/README.md); no or unknown excludes them.
Also ask which other languages/frameworks are used and whether there is a TypeScript UI component. Ruby and Python
folders remain prepared for future candidates. Scope language-specific decisions to matching components in mixed
projects. TypeScript backend/tooling alone does not select UI guidance. Select conditional candidates only from
confirmed answers:

| Confirmed fact | Candidate |
| --- | --- |
| TypeScript UI=yes | [TypeScript UI candidates](../../library/adr/typescript/README.md), including code quality, test, accessibility, delivery and browser-boundary guidance; apply only matching topics |
| TypeScript UI=yes and generated UI=yes, including partial LLM-generated UI without API access | [Generated-UI boundaries](../../library/adr/typescript/ADR-034-generated-ui-boundaries.md) |
| MongoDB=yes | [MongoDB boundary](../../library/profiles/ADR-015-mongodb-boundary.md) |
| MCP=yes | [MCP boundary](../../library/profiles/ADR-016-mcp-boundary.md) and [Bruno integration](../../library/profiles/ADR-030-mcp-bruno-integration.md) |
| Bruno=yes | [API parity](../../library/profiles/ADR-028-bruno-api-parity.md) and [integration scenarios](../../library/profiles/ADR-029-bruno-integration-scenarios.md) |
| HTTP API=yes | [HTTP contracts](../../library/profiles/ADR-017-http-contracts.md) |
| .NET=yes and WPF=yes | [WPF components](../../library/adr/dotnet/ADR-018-semantic-wpf-components.md) |
| Event meaning=event-sourcing | [Event sourcing](../../library/profiles/ADR-019-event-sourcing-review.md) |

No or unknown excludes that profile from new proposals; list unknown applicability as unresolved. Never remove an
existing record because a profile is deselected. Reference material in the portable library does not adopt a profile.
Missing TypeScript UI or generator answers stay unknown, including updates from older ledgers. Generator use is
not implied by React, TypeScript or a design file. Record the relevant UI component, adopted owners and exclusions
in `.beai/setup.md`; do not apply UI candidates to unrelated components.

### MCP results and instructions

For MCP=yes, review existing read-result contracts and the dedicated runtime instruction source against
[ADR-016](../../library/profiles/ADR-016-mcp-boundary.md). If adopted, render the
[instruction template](../templates/mcp/instructions.md) to the agreed source path, normally `mcp/instructions.md`;
reuse equivalent local content and record the path, owner mapping and delivery gap in `.beai/setup.md`.
Setup authors guidance only; wiring runtime instructions or migrating tool responses needs separate implementation scope.
Route contract tasks to ADR-016 and integration tasks to ADR-030; do not load the whole MCP reference folder.

Preserve the project soul template's conditional [MCP context route](../../library/mcpContext/README.md), rebased to
the target's `.beai/blueprint/library/mcpContext/README.md`. The reference bundle includes server authoring and scoped
security topics, but agents read them only for a matching MCP task, not at every startup. Route to the security index
only for security-relevant changes (including exposure, credentials, local installation and untrusted I/O).
Offer `update-mcp-guidance` alongside MCP review when MCP applies; create host adapters only if selected.

Before dependent skill-adapter writes, follow [skill selection](../skills/README.md#setup-selection): present the
catalogue and ask recommended/custom/none plus applicable hosts unless already answered. For JetBrains Air or Junie,
always include the `organize-air-chats` adapter as a required host-specific exception, regardless of optional skill
selection; keep unanswered optional selection pending. This need not block independent inspection or ADR proposals.
Do not import every other skill by default.

Honor the selected features in new setup, merge and update. If LLM Awareness is selected, follow the [assistant mapping](llm-awareness.md). Apply it alone or alongside blueprint and team setup. Team setup installs the selected host adapter, canonical team skill and shared task rules. Preview covers the complete selection.

Offer the optional `/create-agentic-team-member` command on blueprint creation, merge, or update. Ask whether the project wants agentic team members and which hosts to enable. Reuse an existing selection. Create the selected project adapter and retain the canonical skill in the bundle. The command asks about the team and creates its guidance on invocation.

Always include the [conventional-commits reference skill](../skills/conventional-commits/SKILL.md) and its behavior-soul
trigger for commit-message work by GPT/Codex, Claude, JetBrains Air and Junie. Inspect existing skills and instructions
first: reuse an equivalent canonical owner and rebase the trigger to it; preserve differing guidance and expose a
review candidate. Except for the required Air/Junie organizer adapter above, native discovery adapters for optional
skills follow the selected names/hosts, including custom/none. Use `.agents/skills/` for Codex/JetBrains Air/Junie and `.claude/skills/` for Claude Code; use the explicit shared-soul route for
other surfaces or where native discovery is unavailable. Do not claim that a file route proves host invocation.

## 3. Show the plan before writes

Show selected/excluded candidates, evidence, placeholders, source-to-target record mappings and per-file actions:
`create`, `unchanged`, `merge`, `conflict`, or `retain`. Inspect semantic overlap as well as text differences. Reuse
the target's existing canonical owner where one exists. Allocate unused IDs only for new records; never renumber
published records. Read prior `.beai/setup.md` and any legacy `.beai/state.json` mappings if present, including former
`knowledge/` or `baseline/` source paths. Preserve IDs and creation time; conflicting mappings require review. Reconcile former flat paths for
ADR-008/009/010/011 under `library/adr/` and ADR-018 under `library/profiles/` to `library/adr/dotnet/`,
including older `baseline/` and `knowledge/` equivalents. Moving a candidate never allocates a new target ID.

Preview ends here. For new-project setup, proceed within existing authorization once required choices such as the
soul filename are answered. For existing-project migration, follow blueprint-merge's user choice about plan detail,
adoption and execution scope before saving/executing the agreed plan. Never treat a request for detail as approval.
Once that concrete scope is authorized, do not ask again. Keep real unresolved decisions pending.

### Existing documentation scope

Use the [language pattern](../../library/language/language.pattern.md) for concise, scannable new guidance.
Bring in the pattern, glossary and startup routes within the agreed adoption scope. Reuse compatible local guidance.
Before rewriting existing prose in setup, merge or update, reuse the user's scope or show the proposed paths and ask the
[documentation scope question](questions.md#documentation-scope). Record the selected paths in `.beai/setup.md`.
If the user leaves this choice open, preserve existing prose.

## 4. Write guidance directly

Use file tools to render these outputs. Preserve target conventions and existing content; the paths below are the
default for an empty target. The soul index and all units belong in `specs/`, with no duplicate root soul graph.
Record any adapted paths and rewrite all links accordingly.

| Output | Instructions |
| --- | --- |
| Project files | Render [project templates](../templates/project/README.md), mapping the index to `specs/<chosen SOUL_FILE>`, its four conventional routing units, `soul.memory.md`, `soul.adr.md`, `soul.fdr.md`, `soul.ddr.md` and `soul.idr.md` to `specs/`, and other files to the root. Create root `llms.txt` if absent; otherwise preserve its content and merge a route to the actual soul index within approved scope. Rebase links from their actual destinations (the default soul-to-root link is `../llms.txt`). Replace `{{TOKEN}}` using the questions table, including `PROJECT_INDEX`; leave unknown facts as `[FILL: subject]`, never as raw template tokens. |
| Agent entry files | With LLM Awareness selected, render only the [chosen assistant entries](llm-awareness.md). For ordinary blueprint setup, keep the existing entry set (`AGENTS.md`, `CLAUDE.md`, `.junie/guidelines.md`, `.github/copilot-instructions.md`). Route to root `llms.txt` and the actual soul index. Rebase nested links and Claude native imports. Preserve unique existing instructions. |
| Architecture records | Adapt selected library candidates into `specs/adr/ADR-<unused ID>-<slug>.md`. Set status to `proposed`, use the actual owner or an explicit placeholder, set real UTC creation/update times when available, and retain existing creation times. Rewrite heading IDs and relative links for their destinations. If time is unavailable, leave a named placeholder and report it. |
| Record navigation | Create or merge `specs/README.md` and `specs/{adr,fdr,ddr,idr}/README.md`. List actual target ADR paths/statuses; FDR/DDR/IDR navigation links to the neutral record templates but creates no invented domain records. Preserve existing navigation entries. |
| Product requirements | Apply [optional PRD adoption](#optional-product-requirements). Render the neutral template only within the selected scope. |
| Record guide | Render [the visual record guide](../templates/guides/records.html) to `specs/guides/records.html`. Rebase links to the actual target family indexes, authoring souls and portable template/candidate locations. Link only real family indexes or existing records; do not guess IDs. Preserve a differing local guide and place the candidate under an unused `.beai/incoming/` path. |
| Scoped discovery | Create or merge `llms.txt` and `llms-full.txt` in `specs/` and each record family. These are separate from the project-root `llms.txt`. Use a compact H1 plus audience/action blockquote and relative links to the target soul and local README. Preserve established indexes. |
| Portable reference bundle | Copy `.md` files and Markdown-format `llms*.txt` indexes/templates from `library/` and `llm-setup/` under `.beai/blueprint/`, preserving their relative tree. Include the [Kiro walkthrough](../templates/guides/kiro.html) at the same relative path inside the bundle. Include [the HTML record guide source](../templates/guides/records.html) at `.beai/blueprint/llm-setup/templates/guides/records.html`, rebasing its target-index links to the actual target; include this workflow's [application guide](../../specs/guides/apply-and-merge.md) at `.beai/blueprint/specs/guides/apply-and-merge.md`. Include skill reference subfolders. Do not copy scripts, JSON, BE.AI internal records, work reports or BE.AI's own soul graph into the target. |
| Project skill adapters | For each explicitly selected optional skill, use its selected host directory from the [assistant mapping](llm-awareness.md). For the shared adapter, create `.agents/skills/<name>/SKILL.md` with its name/description frontmatter and a route to `../../../.beai/blueprint/llm-setup/skills/<name>/SKILL.md`, after requiring the target soul. For JetBrains Air or Junie, always also create `.agents/skills/organize-air-chats/SKILL.md`; its enabled skill is invokable as `/organize-air-chats`. Use `.claude/skills/` too when required by the selected host. These are project files, not global installation. |
| Startup memory | Bootstrap `specs/soul.memory.md` from the empty template, link it in the chosen index, and apply the [memory lifecycle](../../library/memory/README.md). Migrate existing supported lessons with provenance; ask about uncertain claims. Never import BE.AI's own lessons. Notify the user of every memory write. |
| Language and glossary | Include `library/language/language.pattern.md` in the portable bundle. Render the [empty glossary](../templates/project/soul.glossary.md) to `specs/soul.glossary.md` for a new project. For confirmed .NET projects, copy the [technical glossary](../../library/adr/dotnet/technical-glossary.md) to `specs/dotnet-technical-glossary.md` and link it from the project glossary. Preserve existing definitions and review conflicts on update. Reuse an existing canonical glossary on merge or update. Preserve terms, status, sources, and history. Route root `llms.txt`, the chosen soul index, and behavior to the actual owners. If meanings or rules conflict, preserve the local content and record the conflict. Never import BE.AI terms. |
| Setup ledger | Write `.beai/setup.md` with the chosen soul filename, non-secret answers/sources, confirmed languages/frameworks, .NET yes/no/unknown, selected/excluded candidates, profiles and skills, skill hosts and retained existing adapters, source-to-target ID/path mappings, original creation times, per-file outcomes, deliberate adaptations, unresolved questions and verification results. Use pending/started/completed states for remaining work so another LLM can resume. |

For a differing existing file, preserve the original while comparing. Merge compatible additions only within the
authorized scope using [blueprint-merge](../skills/blueprint-merge/SKILL.md). Keep unresolved candidate text in a new,
unused `.beai/incoming/<destination path>` file, preserving its format and recording it in the ledger; never replace an earlier candidate.
Retain accepted status, author, history and target constraints. Do not edit legacy JSON state or manufacture a script
state file for this workflow. Legacy scripts do not consume the Markdown ledger; do not alternate workflows without
reconciling their mappings first.

### Optional product requirements

During inspection, look for a PRD or equivalent product brief in the target indexes. Use the
[product questions](questions.md#product-requirements) and reuse an existing owner for the same scope.
For merge or update, actively offer a draft when no equivalent exists and no earlier choice resolves it.

- Use the target's relevant FDRs for documented feature intent, acceptance and status. Group related FDRs into
  candidate product goals and link the supporting records.
- Read relevant recent changesets, changelogs or release notes where available. Use them as evidence of change or
  release history. Confirm inferred goals, current priorities and any conflicts with the user.
- Present a short outline with source links and explicit gaps, then ask for missing product decisions. If sources
  are sparse, use the conversation to fill gaps. Keep unresolved goals, priorities and measures open in the draft.

If the selected scope includes a new draft, render the [PRD template](../templates/product/PRD.md) to
`specs/PRD.md` or the agreed path. Include the AI section only for a confirmed product capability. Use relative
links for local documents. Preview and unanswered PRD offers stay conversational.

Once a product brief and its path are confirmed, link it from `specs/README.md` and add a product-planning row in the
chosen soul index that leads to the specs index. Load the brief for goal, scope and priority work or for an FDR that
depends on it. Link relevant FDRs from the PRD and allow links back to their product goal. Preserve existing feature
acceptance, architecture decisions and evaluation evidence at their owners. Surface conflicts for review.

Record the reused path, draft choice or declined/pending outcome and evidence in `.beai/setup.md`. On merge/update,
compare the portable template with the earlier bundle and preserve the target product brief. Apply changes within
the existing approved scope. Include a local PRD in solution items if the selected solution covers that path.

### Existing FDRs and ADRs

Use the [documentation scope](questions.md#documentation-scope) in merge and update. If it covers records, name the files
and show a short before-and-after example in the existing plan. Apply only the agreed editorial scope using
[record-revise](../skills/record-revise/SKILL.md). Keep accepted choices, status, IDs, timestamps and history.
Report a suggested change in meaning as a separate amendment. Record outcomes in the existing setup ledger.

New projects receive the current record scaffolds and the bundled revision skill. On update, compare with installed
guidance and preserve local adaptations. Offer the adapter through the existing optional skill selection.

## 5. Verify and report

Re-read the written files through file tools. No script execution is part of this acceptance checklist:

- Follow every local Markdown link and anchor in changed/generated guidance, relative to its owning file. Confirm the
  portable skills resolve entirely inside the copied tree, and target adapters route to the target soul first.
- For product requirements in merge/update, check that a missing brief prompts an offer with source evidence,
  even when the target has no changesets. Verify the draft's real FDR links, explicit unknowns and conditional
  route after approval. Verify reuse of an existing owner, no PRD writes on decline or silence, and a stable repeat.
- For record revisions, check the selected paths, preserved meaning and links, and a stable repeat. Check that preview
  and declined record scope leave existing records as found. Verify any selected adapter in its actual host.
- Follow every HTML guide link and anchor in the source, portable bundle and deployed `specs/guides/records.html`.
  Confirm its record-family routes reach actual target indexes, authoring links use the target's real soul paths, and
  bundle/template/candidate links resolve. Preserve and report a differing target guide; a repeat with no source or
  target changes must not rewrite either copy.
- Verify both directions between the project-root `llms.txt` and the actual soul index, computing relative links from
  their actual locations. If either file links back to one already read, do not restart or recursively repeat the read;
  preserve existing index content and report conflicts or out-of-scope changes as unresolved.
- Check the complete soul graph, root/scoped indexes and record navigation; no raw `{{TOKEN}}` remains in rendered
  project files. Raw templates inside the bundle intentionally retain their tokens.
- Confirm the chosen index, four routing units, `soul.memory.md` and all four record souls live directly in `specs/`; startup selects documents by task relevance; memory loads when needed or for memory work.
  Verify every template SOUL_FILE link/native import resolves to the actual chosen filename. Root and host adapters
  must point there. For an existing
  root soul, first read and compare all units, then move unique content within the authorized migration scope, rebase
  relative links/native imports, update discovery and solution items, and remove obsolete root copies only after
  verification. Preserve competing content as a conflict rather than leaving two authoritative graphs.
- Compare selected names/hosts with actual skill adapters. None creates no optional adapters, except the required Air/Junie `organize-air-chats` adapter when applicable; deselection preserves existing ones. Verify catalogue and dependency links inside the reference bundle.
- Check memory evidence, scope, topic routes, supported derived patterns and user change notifications. Uncertain
  learning/forgetting must be raised with the user, not silently persisted.
- Follow the startup route from root `llms.txt` and the chosen soul index to one target glossary. Check the STE80 link
  in the soul and behavior. Verify that a new glossary is empty and that a merged glossary preserves local entries.
  Check that existing prose changes match the chosen paths and preserve facts, caveats, and verbatim material.
- Check unique family IDs, accurate headings, `summary`-first record metadata, status, author and creation/update times.
  Materially changed Markdown needs a complete audience/scope/action opening within 100 normalized Unicode characters.
  LLM indexes use their H1/blockquote convention. Accepted decisions need real facts or explicit open questions.
- Compare the result with the plan: no unintended edits, deleted records, lost unique instructions, accepted imported
  proposals, guessed domain facts or generated FDR/DDR. Unknown profile choices must remain excluded and visible.
- Re-plan against the resulting target without writing: unchanged inputs must reuse mappings and leave content and
  timestamps unchanged. Resolve deliberate adaptations by meaning rather than forcing equality with the source.
- If a target solution is selected, mirror physical specs directories with nested solution folders. Enumerate
  directories recursively, but list only each directory's direct files in its SolutionItems section. Every normalized,
  solution-relative specs file path must occur exactly once across all folders; a parent must not also list descendants.
  Compare folder GUID nesting with each physical parent, preserve existing projects/configurations/unrelated items,
  and remove redundant references only after confirming the canonical file and its owning entry. Do not delete files
  merely because the IDE displays them twice. If files really move, rebase Markdown links, imports and indexes together.
  Re-read the saved solution after IDE edits: check coverage, unique ownership and matching folder placement, then
  repeat the check without writing to confirm stability. A filesystem tree alone does not verify solution membership.
  Confirm IDE visibility when available; otherwise report visibility unverified. Never replace an application solution
  with BE.AI's documentation solution.

Report created/merged/unchanged/conflicting paths, profiles, placeholders and actual checks in the ledger and a concise
final response. Structure/link review does not prove code compliance, host skill discovery, authentication or runtime
behavior. Application code, database connections, messages, client installation and deployments are outside setup.

## Daily Logs and Dream output

Render the [daily log pattern](../templates/daily-logs/dailylog.pattern.md) at
`specs/daily-logs/dailylog.pattern.md`, agree the project timezone, and render the root `DAILYLOG.md` index.
Require the pattern from the chosen soul index and include its actual path in Claude native imports. Adapt all
relative links if paths differ. Bootstrap and migration knowledge writes create/update the actual local date's
`YYYY-MM-DD.md` file. Preserve existing entries, add each index link once, and group related writes into one entry.
Update that entry with final checks. Entry/index bookkeeping does not recursively log itself; unchanged repeat
runs and preview-only runs create no log writes. See the [lifecycle](../../library/daily-logs/README.md).

Bundle [Dream](../skills/dream/SKILL.md) as reference material; generate its project adapters only when selected. Do not run it as an implicit bootstrap
cleanup: Dream presents proposals and waits for the user's chosen IDs/revisions before applying memory changes.
A Dream review itself logs its coverage, proposals and pending/declined/approved outcome.

Verify date/timezone, preserved history, one index link per date, pattern/startup routes and generated Dream adapter
links. Explicitly notify the user whenever a daily entry is added or updated, including initial bootstrap.

## Update previous adoption

For JetBrains Air/Junie targets, add the [organize-air-chats skill](../skills/organize-air-chats/SKILL.md) and its
`.agents/skills/organize-air-chats/SKILL.md` adapter during create, merge and update; it is available as
`/organize-air-chats`. Bundle the canonical workflow and retain its soul route. Separately propose the
[improve-junie command](../skills/README.md#setup-selection); create that adapter only if selected. Record host
discovery evidence in the setup ledger. Preserve existing choices and differing local skills; do not organize chats
or read conversations during setup.

Choose `update` for a project already merged from BE.AI; use blueprint-merge with the current source and existing target.
Read prior `.beai/setup.md`, installed `.beai/blueprint/` and legacy mappings as baseline evidence. Compare source changes
against current target owners and adaptations. A missing baseline is explicit, never proof of an empty target.

1. Reuse soul filename, paths, answers, mappings and selected skills/hosts. Ask only for missing facts or changed choices.
2. Present a short delta plan: additions, compatible merges, unchanged/retained items and conflicts. Use the existing
   merge scope/execution choice; do not repeat approval already given for that concrete plan.
3. Add missing concepts within scope. Keep the project-root `llms.txt` and soul index routes aligned without replacing
   target index content. For IDRs include `soul.idr.md`, the behavior trigger, empty `specs/idr/README.md` and both LLM
   indexes, scaffold reference, soul route, native imports and solution items. Deploy or update
   `specs/guides/records.html` with links rebased to actual target paths; preserve local edits and expose differences
   as incoming candidates. Copy no source issue records.
   Add the language pattern and glossary routes when missing. Reuse an existing target glossary. If none exists, start
   it empty. Ask about rewriting existing prose only if the scope has not already been agreed.
   Include the Conventional Commits skill and shared behavior trigger when absent. Reuse an equivalent existing
   owner; preserve conflicting/local skill edits. Add the required Air/Junie organizer adapter when missing without
   resetting optional selections; offer other new native adapters without resetting prior selections.
4. Refresh bundled reference files by comparison, retaining unique target edits and earlier incoming candidates; keep
   the bundled HTML record guide in step with its source without overwriting local adaptations.
   Record source snapshot (revision when available), baseline, per-file mappings/outcomes, adaptations and pending
   steps in the setup ledger. Preserve existing dates, IDs, statuses and history.
5. Verify routes and retained content, then re-plan without writes. An unchanged repeat writes nothing.

Preview overrides every step and writes no plans, IDRs, logs or ledgers. Updating guidance does not authorize
production-code repairs or reset skill selections.

Verify selective startup with two walkthroughs: a prose-only task should not load coding/tooling profiles; a coding task should follow the relevant tooling and scoped coding rules. Relevant constraints must remain reachable. Keep the entry prompt and soul index small; do not equate complete file coverage with reading every file.

## Bruno adoption and updates

During inspection, discover Bruno collection markers, request files and environments; follow the
[Bruno questions](questions.md#bruno-collections-and-environments) in new setup, merge and update modes.
Present discovered paths and environment roles as assumptions for user confirmation. If no collection exists, ask
whether and where one should be maintained. Reuse prior confirmed answers; resolve new conflicts before dependent writes.

When Bruno use is confirmed, include [API parity](../../library/profiles/ADR-028-bruno-api-parity.md) and
[integration scenarios](../../library/profiles/ADR-029-bruno-integration-scenarios.md) in the conditional shortlist.
Adapt them as proposed target ADRs using the existing mapping and merge rules. No or unknown excludes new proposals.
The portable Markdown bundle includes the [Bruno guide](../../library/tooling/bruno.md); render its tooling-soul route
relative to the target specs location. Confirm the chosen collection path, environment-variable scheme and integration
feasibility in the setup ledger. Do not create application collections as a side effect of AI-guidance setup.

Verification: walk through discovery with one/multiple/no collections, existing/missing environments, prior confirmed
answers, and straightforward/blocked integration setup. Check that unanswered choices remain pending, secrets stay
out of guidance, new requests require no-BOM UTF-8 from the first save, and API tasks reach the guide through tooling.


For MCP=yes, also propose [MCP Bruno integration](../../library/profiles/ADR-030-mcp-bruno-integration.md), independently
of prior Bruno use. If adopted, confirm the collection path, environments and executable ordered scenario approach.
Resolve a Bruno=no conflict and unsupported transport/runner/fixture needs with the user. Record pending work and
transport evidence in the ledger. Generated tooling must route MCP tool changes to the portable Bruno guide.
