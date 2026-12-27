Agents: use llms.txt and this index to select task-relevant guidance.

# BE.CQRS soul

Start with [root llms.txt](../llms.txt) and this index. Then read the [glossary](soul.glossary.md) once per chat.
Write concise, precise replies and project prose with confirmed project terms.
Read the [language pattern](../.beai/blueprint/library/language/language.pattern.md) before writing project prose,
editing the glossary, or when a reply needs the detailed rules.
Select other documents for a concrete need. Follow the nearest scoped index to the relevant owner.
Read more only to resolve a dependency or uncertainty.
Do not load every link or reread cycles. Skip coding rules for non-coding tasks. When useful, explain briefly why each
selected source matters.

| Need                                                         | Read                                                                                                            |
|--------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------|
| Task execution and communication                             | [Behavior](soul.project.behavior.md)                                                                            |
| Policy or repository/adoption boundaries                     | [Governance](soul.project.governance.md), [context](soul.project.context.md)                                    |
| Coding, builds, tests or tool operations                     | [Tooling](soul.project.tooling.md) and applicable scoped rules                                                  |
| MCP server creation, updates, review or troubleshooting only | [MCP context](../.beai/blueprint/library/mcpContext/README.md); select the matching topic, not the whole folder |
| Goals, scope, priorities or dependent FDRs                   | [Specs index](README.md) → product requirements                                                                 |
| Record authoring/review                                      | Relevant [ADR](soul.adr.md), [FDR](soul.fdr.md), [DDR](soul.ddr.md) or [IDR](soul.idr.md) soul                  |
| Prior lessons or memory work                                 | [Memory](soul.memory.md), then matching topics; Dream reviews all memories                                      |
| Knowledge writes or Dream                                    | [Daily Log pattern](daily-logs/dailylog.pattern.md)                                                             |
| Organizing unassigned Air/Junie chats                        | [Organize Air chats](../.beai/blueprint/llm-setup/skills/organize-air-chats/SKILL.md)                           |
| Learning from Air/Junie conversations, logs and memory       | [Improve Junie](../.beai/blueprint/llm-setup/skills/improve-junie/SKILL.md)                                     |

User/platform instructions and applicable project constraints still govern. Re-select when the task changes or context
is lost. Missing indexes require targeted discovery, not a repository-wide reading sweep.
