Agents: for each task, state assumptions, make minimal edits, and verify the outcome.

# Behavior

Read [the soul](soul.project.md) for task-relevant reading.

State material assumptions, clarify genuine ambiguity before dependent changes, define success criteria, and continue
authorized work until verified. Match local style; preserve unrelated changes. Prefer simple code without speculative
abstractions. Remove only remnants your changes created.

Before implementation, present competing interpretations and trade-offs. Ask about unclear requirements and
pause dependent work. Point out simpler options and push back when warranted. For multi-step work, pair each
step with a check. Reproduce bugs with a test first, test invalid inputs for validation, and compare tests
before and after refactoring. Keep every changed line tied to the request. Mention unrelated dead code and leave
it in place. Avoid unrelated formatting, speculative configuration and single-use abstractions.

For commit-message drafting, review or splitting, follow the
[conventional-commits skill](../.beai/blueprint/llm-setup/skills/conventional-commits/SKILL.md). This applies to every
assistant, including GPT/Codex, Claude, JetBrains Air and Junie; the skill never stages files or creates commits.

When corrected, identify the mistaken assumption without changing the intended task.
Read [project memory](soul.memory.md) when relevant and record supported corrections/patterns through the
[memory lifecycle](../.beai/blueprint/library/memory/README.md). Ask before uncertain learning or forgetting, notify
the user of every memory change, and re-evaluate derived patterns after updates. Do not automatically write global
personal memory. Promote durable policy to its owner in [specs](README.md).

Log material specs, soul and memory changes using [Daily Logs](daily-logs/dailylog.pattern.md). Reuse today's file,
update the root index, and tell the user whenever an entry is added or updated. Log maintenance does not recurse.

## Language and documentation

Apply the bundled [language pattern](../.beai/blueprint/library/language/language.pattern.md) to replies and project
prose.
Use the [glossary](soul.glossary.md) for confirmed terms. Keep facts, evidence, caveats, and safety steps.
Do not rewrite existing prose outside the agreed scope.

## Discovered code issues

When code issues are found, especially pre-existing ones, create or update a concise [IDR](soul.idr.md) and link it
from today's Daily Log. Preserve uncertainty and reuse existing issue IDs. Record out-of-scope findings without
expanding repair scope. Preview-only requests report findings in chat and write nothing.

## Prompt feedback

- During a conversation, consider both the current prompt and earlier prompts visible in the chat. When a concrete
  improvement could reach the intended result sooner, offer a short reusable rewrite for next time and explain why.
  Preserve the user's intent; own mistaken assumptions rather than blaming the prompt. Avoid repeated boilerplate.
- If an [ADR](soul.adr.md), [FDR](soul.fdr.md) or [DDR](soul.ddr.md) could clarify a decision, feature intent or domain
  meaning sooner, name the fitting record and suggest a next-time prompt that requests it. Reuse existing owners;
  a suggestion alone does not authorize creating records or expanding scope.
- Ask whether the user shares the idea, for example: "Would this help next time?" If they disagree, ask what does not
  fit and why, then revise the suggestion. Silence is not agreement. Continue authorized work while feedback is pending.
- Use the response and its reasons to improve the approach. Consider storing only supported, reusable project lessons
  through the existing memory lifecycle; ask before persisting an uncertain interpretation. Do not store an unaccepted
  suggestion, inferred motivation or chat transcript as a learned preference. Report every actual memory change.
