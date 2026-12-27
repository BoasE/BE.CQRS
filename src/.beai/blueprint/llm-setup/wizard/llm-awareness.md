Agents: use this guide when the setup selection includes LLM Awareness.

# LLM Awareness

Ask “Which coding assistants should follow this project’s guidance?” Offer the assistants below and accept another host by name. A model name alone can be ambiguous. For example, ask which application runs GPT. Reuse an explicit HTML selection first, then prior setup answers. Ask once for missing choices. On update, propose only changes to the saved mappings. Retain existing adapters, local edits and skills when selections change.

## Apply the selected scope

1. Inspect the target's instruction files, scoped rules, skills and setup ledger. Identify who owns each behavior. In a blueprint setup, use the actual root index and chosen soul. In awareness-only setup, route to existing guidance such as CONTRIBUTING.md or a handbook. If the project has no guidance, ask what the first entry should contain.
2. Show the proposed host, entry file, guidance owner and selected skills. Agree on conflicting instructions before merging. With preview selected, report the plan in chat and stop before writing.
3. Create or extend one thin entry per distinct path. Preserve hand-written instructions and share a single file across hosts that recognize it. Keep awareness-only changes to selected entries, skill routes, required skill dependencies the selected host’s user guide and the selection ledger. Only apply project scaffolding or team setup when separately selected.
4. Ask which workflows to expose, including none. Reuse the blueprint or team's selection when supplied. For each selected skill, point its native SKILL.md adapter to the installed canonical skill. Copy missing dependencies into the target and calculate links relative to the adapter. If the surface cannot discover a skill, give the user its actual path.
5. Record hosts, entry files, skill paths, retained local files and pending host checks in `.beai/setup.md`. Resolve links from the saved files. Check one task against its behavior owner. When a host is available, start a fresh session and check its loaded instructions and skill list. Report file checks and observed host results separately. An unchanged repeat writes nothing.

### Hand off the project to a Kiro user

When Kiro is selected, copy the [visual Kiro walkthrough](../templates/guides/kiro.html) to `specs/guides/kiro.html`, or reuse the target’s existing guide location. In preview, show the proposed path. On merge or update, keep local edits and reconcile differences before replacing the guide. Link the saved walkthrough from the setup ledger and final handoff. Verify that it opens from the target without the source checkout. Record any skills or roles the user can try by their actual names.

## Assistant entry files

| Assistant | Project instructions and skill discovery |
| --- | --- |
| Kiro | Reuse root `AGENTS.md`. Use `.kiro/skills/` for selected workspace skills. On CLI 3.7.1 or later, reuse an existing `.agents/skills/` adapter. Add a steering file under `.kiro/steering/` only for an agreed Kiro-specific inclusion rule. [Steering](https://kiro.dev/docs/steering/) · [Skills](https://kiro.dev/docs/skills/) |
| OpenAI Codex (GPT) | Use root `AGENTS.md` and `.agents/skills/`. Preserve scoped instructions in subdirectories. [Project instructions](https://developers.openai.com/codex/guides/agents-md/) · [Skills](https://developers.openai.com/codex/skills/) |
| Claude Code | Use `CLAUDE.md` with relative native imports of the actual project entry points. Use `.claude/skills/` for selected workflows. [Project instructions](https://code.claude.com/docs/en/memory) · [Skills](https://code.claude.com/docs/en/skills) |
| GitHub Copilot | Use `.github/copilot-instructions.md`. For surfaces with project skill support, use `.github/skills/`. Check the user's IDE or CLI. [Custom instructions](https://docs.github.com/en/copilot/concepts/prompting-and-context/custom-instructions) · [CLI skills](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-skills) |
| Gemini CLI | Use root `GEMINI.md` and the workspace skill directory for the installed CLI, including supported `.agents/skills/` adapters. [Project context](https://geminicli.com/docs/cli/gemini-md/) · [Skills](https://geminicli.com/docs/cli/skills/) |
| Cursor | Use root `AGENTS.md`. Preserve existing scoped rules. Use the installed project's skill discovery path or provide the canonical skill path. [Rules](https://cursor.com/docs/context/rules) |
| JetBrains Air | Match the entry file to the agent running in Air. Reuse the existing Air skill selection and organizer rules when the blueprint or team feature applies. [Project instructions](https://www.jetbrains.com/help/air/define-tasks.html) · [Skills](https://www.jetbrains.com/help/air/skills.html) |
| Junie | Inspect the configured guidelines path first. Reuse root `AGENTS.md` or the active Junie-specific entry, including existing legacy guidelines. Use the blueprint's Junie skill adapters. [Project settings](https://junie.jetbrains.com/docs/junie-plugin-project-settings.html) |

## Named Kiro agents

Project-wide behavior belongs in the shared guidance. A repeatable workflow belongs in a skill. Offer a named Kiro agent when the user selects a specific team role. If team setup is also selected, the member-creation interview can supply that role later. For an existing role, resolve its actual profile, behavior, task source and handoff before creating the agent. Follow the [member-creation skill](../skills/create-agentic-team-member/SKILL.md) for role mapping. Keep example roles as examples.
