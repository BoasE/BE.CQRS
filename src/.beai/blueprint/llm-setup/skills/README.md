Agents: when adopting or reviewing guidance, select the skill for the requested operation.

# Portable skills

| Skill                                             | Use                                                                                     |
|---------------------------------------------------|-----------------------------------------------------------------------------------------|
| [blueprint-project](blueprint-project/SKILL.md)   | Bootstrap new AI guidance; ask for the soul filename and propose fitting ADRs.          |
| [blueprint-merge](blueprint-merge/SKILL.md)       | Analyze existing AI structures, agree/save a short plan, then migrate selected scope.   |
| [soul-memory-update](soul-memory-update/SKILL.md) | Learn from corrections and supported observations; evolve linked higher-level patterns. |
| [soul-memory-review](soul-memory-review/SKILL.md) | Review, consolidate and forget outdated knowledge with evidence and user notification.  |
| [improve-junie](improve-junie/SKILL.md)               | Review a chosen conversation/log period and current memory; propose records, guidance and forgetting. |
| [organize-air-chats](organize-air-chats/SKILL.md)     | Preview and organize unassigned Air/Junie chats into existing or new folders, with a two-level depth limit. |
| [record-import](record-import/SKILL.md)           | Import/adapt ADR, FDR, domain DDR or issue IDR with provenance and ID/link mapping.                |
| [adr-create](adr-create/SKILL.md)                 | Create concise architecture decisions with alternatives and consequences.               |
| [fdr-create](fdr-create/SKILL.md)                 | Define feature intent and observable acceptance without current-code detail.            |
| [record-create](record-create/SKILL.md)           | Author records after checking scope, requirements and existing conflicts.               |
| [record-validate](record-validate/SKILL.md)       | Validate structure, meaning, linked sources and code evidence separately.               |
| [record-revise](record-revise/SKILL.md)           | Shorten or review existing FDRs and ADRs with a before-and-after meaning check.          |
| [mcp-server-review](mcp-server-review/SKILL.md)   | Assess a C# MCP server's improvements, optional features and updates.                   |
| [update-mcp-guidance](update-mcp-guidance/SKILL.md) | Refresh scoped MCP guidance from official docs; preserve source evidence and conditional loading. |
| [conventional-commits](conventional-commits/SKILL.md) | Draft outcome-focused commit messages; never stage files or create commits.             |

Repository `.agents/skills/` adapters make these discoverable without duplicating workflow policy. Generated projects
receive the portable reference bundle plus adapters for selected skills, and the required Air/Junie organizer adapter
when either JetBrains host is selected. Invoke by skill name in a host that discovers project skills, or explicitly
provide the canonical SKILL.md path. Host loading is a separate verification boundary; these files do not install global
skills or change client credentials.

For bootstrap, migration, memory and MCP skills, Junie, JetBrains Air and Codex discover the shared `.agents/skills/` adapter.
Claude Code discovers the
.claude/skills/ adapter. Both load the canonical skill above.

[Dream](dream/SKILL.md): project-wide memory distillation → evidence and record comparison → proposed changes →
user choice → scoped application. Reviews and decisions are logged, including no-change outcomes. Included in the
portable reference bundle; project adapters are created only when selected, as for the other memory skills.

## Setup selection

When JetBrains Air or Junie is selected, always register `organize-air-chats` in the target project's
`.agents/skills/organize-air-chats/SKILL.md` and expose it as `/organize-air-chats`, independent of the optional
recommended/custom/none skill selection. Air and Junie expose enabled shared skills as slash commands; verify discovery
in the installed host rather than inferring it from file presence ([Air skills](https://www.jetbrains.com/help/air/skills.html),
[Junie skills](https://junie.jetbrains.com/docs/agent-skills.html)). Keep its canonical skill in the portable bundle.

When JetBrains Air or Junie is used, propose registering `improve-junie` as an optional project skill command during
setup, merge and update. Explain that invocation first asks how far back to review; it does not start a review during setup.
Reuse an existing explicit selection or exclusion. On a new choice ask whether to register it; silence creates no
adapter. Keep the canonical skill in the portable bundle even when unselected. Use `.agents/skills/improve-junie/`
for the shared Junie/Air/Codex adapter and `.claude/skills/` when selected for Claude. Suggest `/improve-junie` only
where the installed host exposes slash skills; otherwise provide the canonical SKILL.md path (Codex: `$improve-junie`).
Verify host discovery separately from file presence; do not claim registration succeeded merely because files exist.

Ask: “Which project skills should be imported: recommended, a custom selection, or none?” Reuse an explicit prior
answer.
Show skill names and their purpose before asking. Recommend `adr-create`, `fdr-create`, `record-validate`,
`soul-memory-update`, `soul-memory-review`, `dream` and `conventional-commits`; offer `mcp-server-review` and
`update-mcp-guidance` only where MCP applies. The refresh skill is optional, not part of the default selection.
The catalogue above also offers setup, migration, record creation, import and editorial revision for custom selection.
Offer `record-revise` as an optional adapter. Its bundled path works independently of adapter selection.

The distribution and target reference bundle carry the complete catalogue so relative references remain usable.
Import means creating project discovery adapters for selected names plus the required Air/Junie organizer when
applicable, not installing global skills. Referenced shared workflows can remain reference material without separate
adapters. “None” creates no optional skill adapters; the required organizer is still added for Air/Junie. The wizard
can still be invoked by its explicit bundled path. Do not treat silence as a selection.

For LLM Awareness, use the [assistant mapping](../wizard/llm-awareness.md) for additional hosts and workspace skill directories.

Record selected, excluded and retained existing skills plus applicable hosts in `.beai/setup.md`, including the
automatic organizer adapter. Create selected adapters in `.agents/skills/` for Codex/Junie/Air and `.claude/skills/`
for Claude when applicable. Preserve existing skills
when deselected; report them as retained rather than deleting them. Inspect naming/content collisions before merging.
Check adapter targets and relative dependencies; file discovery does not prove host loading.

The shared behavior soul also routes commit-message requests directly to `conventional-commits`, so GPT/Codex,
Claude, JetBrains Air and Junie can follow it even without native skill discovery. The canonical skill is always
bundled; optional adapter selection still honors custom/none. On create, merge and update, reuse an equivalent existing skill;
preserve differing skills and surface conflicts rather than overwriting them or installing a duplicate policy owner.

The optional unattended `Invoke-Blueprint.ps1` utility accepts `-SkillNames adr-create,fdr-create`
and `-SkillHosts agents,claude,air,junie` from PowerShell, or `-SkillNames none`. Selecting `air` or `junie`
automatically adds the organizer adapter. The utility defaults to the six recommended skills plus
`conventional-commits` and the agents host; it does not conduct the wizard conversation. The canonical Markdown setup asks first.

## Optional agentic team setup

Offer the optional `/create-agentic-team-member` command on blueprint creation, merge, or update. Ask whether the project wants agentic team members and which hosts to enable. Reuse an existing selection. Create the selected project adapter and retain the canonical skill in the bundle. The command asks about the team and creates its guidance on invocation. [Create an agentic team member](create-agentic-team-member/SKILL.md).
