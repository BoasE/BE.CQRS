Maintainers can use this ledger to repeat or update the BE.CQRS guidance adoption.

# BE.CQRS setup ledger

2026-12-27 · Europe/Berlin · [Migration plan](../specs/work/ai-migration-plan.md)

## Scope and evidence

The owner asked to execute the proposed Markdown migration after a read-only review. Both directories were accessible and distinct.
Source reference only — `C:\dev\Boas\BE.AI\artifacts\BE.AI-Setup\payload`.
Target — `C:\dev\Boas\BE.CQRS\src`. Rider reported a clean repository at discovery on master, revision `cd556ed`.
The solution directory is the assistant workspace. Open this directory to use its project files.

- Existing .NET solution, first guidance adoption. No prior soul graph, project memory, glossary, records, adapters, local roles or ledger found. No earlier IDs or creation times to migrate.
- Retained the supplied planning, ambiguity, simplicity, scope, cleanup, testing and Rider rules in [behavior](../specs/soul.project.behavior.md) and [tooling](../specs/soul.project.tooling.md). Preserved all projects and existing solution relationships.
- Used the suggested execution choices. BoasE is the presumed decision owner from package metadata. Europe/Berlin comes from the workspace. See [context](../specs/soul.project.context.md) for project and technology evidence.
- .NET 10, C# 14, xUnit, ASP.NET Core, DI, AutoMapper and MongoDB. Event sourcing is supported by stored event replay. The proposal leaves product guarantees open. Hosting and authorization belong to consumers unless confirmed otherwise.
- No new HTTP contract policy for sample controllers. No Bruno collection found or selected. MCP server, WPF, TypeScript UI, generated UI and further languages remain unconfirmed. Exclude these profiles. Keep all other unlisted candidates as references.
- Core and proposed editorial scope covered [Data](../Data/README.md), [Di](../Di/README.md) and [Domain](../Domain/README.md) only. Retained their topics and added local evidence. Leave the repository README and all unrelated files alone.

## Created paths and owners

| Source in the [portable bundle](blueprint/llm-setup/README.md) | Destination and treatment |
| --- | --- |
| library and llm-setup Markdown, discovery text, two HTML guides and application guide | 127 files under `.beai/blueprint/` with relative structure retained. Rebased the record walkthrough. Raw templates use their intended rendering paths. No source project memory, internal records, scripts or JSON. |
| [Project templates](blueprint/llm-setup/templates/project/README.md) | [Root guide](../README.md), [discovery](../llms.txt), [expanded routes](../llms-full.txt) and [compatibility pointer](../agents.memory.md) |
| Project index and four units | [soul.project.md](../specs/soul.project.md) routes context, governance, behavior and tooling under specs |
| [Language](blueprint/library/language/language.pattern.md) and technical glossary | [Empty project glossary](../specs/soul.glossary.md) links [copied .NET definitions](../specs/dotnet-technical-glossary.md). No term conflicts. |
| Memory and Daily Logs | [Empty memory](../specs/soul.memory.md), [log index](../DAILYLOG.md), [pattern](../specs/daily-logs/dailylog.pattern.md) and [entry](../specs/daily-logs/2026-12-27.md) |
| Record templates and authoring souls | [Specs](../specs/README.md) and adr, fdr, ddr and idr each have README.md, llms.txt and llms-full.txt. Four record souls are direct children of specs. No speculative FDRs or DDRs. |
| Product template and walkthroughs | [Draft PRD](../specs/PRD.md), [record guide](../specs/guides/records.html) and [Kiro walkthrough](../specs/guides/kiro.html) |
| Local evidence only | [IDR-001](../specs/idr/IDR-001-domain-dependency.md) open and [IDR-002](../specs/idr/IDR-002-sample-event-secret.md) draft. No source findings imported. |
| Wizard | This ledger, the migration plan and additive solution items in [BE.CQRS.sln](../BE.CQRS.sln) |

## Record map

All twelve new ADRs remain proposed. Each new record, including both IDRs, has original UTC creation time `2026-12-27T11:47:48Z`.
Reuse these IDs, paths and creation times on update. These choices do not authorize project moves or public API changes.

| Candidate | Project proposal |
| --- | --- |
| [ADR-001-knowledge-authoring.md](blueprint/library/adr/ADR-001-knowledge-authoring.md) | [ADR-001](../specs/adr/ADR-001-knowledge-authoring.md) |
| [ADR-002-shared-soul.md](blueprint/library/adr/ADR-002-shared-soul.md) | [ADR-002](../specs/adr/ADR-002-shared-soul.md) |
| [ADR-003-records-and-constraints.md](blueprint/library/adr/ADR-003-records-and-constraints.md) | [ADR-003](../specs/adr/ADR-003-records-and-constraints.md) |
| [ADR-005-dependency-boundaries.md](blueprint/library/adr/ADR-005-dependency-boundaries.md) | [ADR-005](../specs/adr/ADR-005-dependency-boundaries.md) |
| [ADR-006-boundary-models.md](blueprint/library/adr/ADR-006-boundary-models.md) | [ADR-006](../specs/adr/ADR-006-boundary-models.md) |
| [ADR-009-csharp-conventions.md](blueprint/library/adr/dotnet/ADR-009-csharp-conventions.md) | [ADR-009](../specs/adr/ADR-009-csharp-conventions.md) |
| [ADR-010-testing-and-evidence.md](blueprint/library/adr/dotnet/ADR-010-testing-and-evidence.md) | [ADR-010](../specs/adr/ADR-010-testing-and-evidence.md) |
| [ADR-011-solution-organization.md](blueprint/library/adr/dotnet/ADR-011-solution-organization.md) | [ADR-011](../specs/adr/ADR-011-solution-organization.md) |
| [ADR-015-mongodb-boundary.md](blueprint/library/profiles/ADR-015-mongodb-boundary.md) | [ADR-015](../specs/adr/ADR-015-mongodb-boundary.md) |
| [ADR-019-event-sourcing-review.md](blueprint/library/profiles/ADR-019-event-sourcing-review.md) | [ADR-019](../specs/adr/ADR-019-event-sourcing-review.md) |
| [ADR-041-domain-and-gateway-projects.md](blueprint/library/adr/dotnet/ADR-041-domain-and-gateway-projects.md) | [ADR-041](../specs/adr/ADR-041-domain-and-gateway-projects.md) |
| [ADR-042-runtime-bootstrap.md](blueprint/library/adr/dotnet/ADR-042-runtime-bootstrap.md) | [ADR-042](../specs/adr/ADR-042-runtime-bootstrap.md) |

## LLM Awareness and skills

Each selected assistant starts at [llms.txt](../llms.txt) and the [soul](../specs/soul.project.md).
The approved plan includes the recommended six, conventional-commits, improve-junie and the Air/Junie organizer.
Each skill path below ends in `<name>/SKILL.md`. The shared organizer has one adapter. Air follows the active agent entry.

| Host | Entry | Skill folder |
| --- | --- | --- |
| Kiro | [AGENTS.md](../AGENTS.md) | `.kiro/skills/` |
| OpenAI Codex | [AGENTS.md](../AGENTS.md) | `.agents/skills/` |
| Claude Code | [CLAUDE.md](../CLAUDE.md) with relative imports | `.claude/skills/` |
| GitHub Copilot | [copilot-instructions.md](../.github/copilot-instructions.md) | `.github/skills/` where supported |
| JetBrains Air | [Codex entry](../AGENTS.md) or [Claude entry](../CLAUDE.md) | `.agents/skills/` for shared workflows |
| Junie | [AGENTS.md](../AGENTS.md) | `.agents/skills/` |

| Canonical workflow | Shared | Claude | Kiro | Copilot |
| --- | --- | --- | --- | --- |
| [adr-create](blueprint/llm-setup/skills/adr-create/SKILL.md) | [Adapter](../.agents/skills/adr-create/SKILL.md) | [Adapter](../.claude/skills/adr-create/SKILL.md) | [Adapter](../.kiro/skills/adr-create/SKILL.md) | [Adapter](../.github/skills/adr-create/SKILL.md) |
| [fdr-create](blueprint/llm-setup/skills/fdr-create/SKILL.md) | [Adapter](../.agents/skills/fdr-create/SKILL.md) | [Adapter](../.claude/skills/fdr-create/SKILL.md) | [Adapter](../.kiro/skills/fdr-create/SKILL.md) | [Adapter](../.github/skills/fdr-create/SKILL.md) |
| [record-validate](blueprint/llm-setup/skills/record-validate/SKILL.md) | [Adapter](../.agents/skills/record-validate/SKILL.md) | [Adapter](../.claude/skills/record-validate/SKILL.md) | [Adapter](../.kiro/skills/record-validate/SKILL.md) | [Adapter](../.github/skills/record-validate/SKILL.md) |
| [soul-memory-update](blueprint/llm-setup/skills/soul-memory-update/SKILL.md) | [Adapter](../.agents/skills/soul-memory-update/SKILL.md) | [Adapter](../.claude/skills/soul-memory-update/SKILL.md) | [Adapter](../.kiro/skills/soul-memory-update/SKILL.md) | [Adapter](../.github/skills/soul-memory-update/SKILL.md) |
| [soul-memory-review](blueprint/llm-setup/skills/soul-memory-review/SKILL.md) | [Adapter](../.agents/skills/soul-memory-review/SKILL.md) | [Adapter](../.claude/skills/soul-memory-review/SKILL.md) | [Adapter](../.kiro/skills/soul-memory-review/SKILL.md) | [Adapter](../.github/skills/soul-memory-review/SKILL.md) |
| [dream](blueprint/llm-setup/skills/dream/SKILL.md) | [Adapter](../.agents/skills/dream/SKILL.md) | [Adapter](../.claude/skills/dream/SKILL.md) | [Adapter](../.kiro/skills/dream/SKILL.md) | [Adapter](../.github/skills/dream/SKILL.md) |
| [conventional-commits](blueprint/llm-setup/skills/conventional-commits/SKILL.md) | [Adapter](../.agents/skills/conventional-commits/SKILL.md) | [Adapter](../.claude/skills/conventional-commits/SKILL.md) | [Adapter](../.kiro/skills/conventional-commits/SKILL.md) | [Adapter](../.github/skills/conventional-commits/SKILL.md) |
| [improve-junie](blueprint/llm-setup/skills/improve-junie/SKILL.md) | [Adapter](../.agents/skills/improve-junie/SKILL.md) | [Adapter](../.claude/skills/improve-junie/SKILL.md) | [Adapter](../.kiro/skills/improve-junie/SKILL.md) | [Adapter](../.github/skills/improve-junie/SKILL.md) |
| [organize-air-chats](blueprint/llm-setup/skills/organize-air-chats/SKILL.md) | [Adapter](../.agents/skills/organize-air-chats/SKILL.md) | — | — | — |

All remaining [catalogue](blueprint/llm-setup/skills/README.md) skills stay reference-only. Team setup is excluded.
No global install, skill invocation, retrospective, team adapter or role creation. No existing skills to retire.
If a host lacks discovery, provide its local canonical workflow path.

## Checks and pending work

- Completed the [plan](../specs/work/ai-migration-plan.md). Re-read the 220 changed paths through Rider. Compared 126 unchanged reference texts with the payload and checked rebased guide links separately. Verified the .NET glossary copy, STE80, empty memory, empty project terms and unique dated index entry.
- Followed relative Markdown and HTML links, anchors, five Claude imports and all 33 project skill adapters. Checked raw project templates at their intended output locations. Verified all 14 record IDs, titles, summary-first metadata, status and UTC times.
- Prose walkthrough followed the index, soul, glossary, behavior and language pattern. C# walkthrough added tooling, project context and the relevant ADR index. Memory stays conditional.
- Verified 47 specs files across eight solution folders, each listed once under its physical parent. Compared the saved solution with the original plus those additions. Rider file tools see the tree. Rider's project inventory did not show the new folders, so live solution explorer visibility remains unverified.
- Read-only repeat matched the approved paths, mappings, record times, content, log and solution entries. Reuse these files on unchanged inputs. No application build, script, live external check or host session was run.
- Pending owner review of [product decisions](../specs/PRD.md#decisions-for-the-owner), provider support and ADRs. The repository README mentions EventStore and labels MongoDB experimental. The solution contains the MongoDB adapter.
- Review both [local findings](../specs/idr/README.md) separately. Neither finding proves a runtime failure.
- Native host loading, command discovery, runtime behavior and production readiness remain unverified.
