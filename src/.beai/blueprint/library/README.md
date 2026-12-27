Authors: when adopting project guidance, select candidates and verify target fit.

# Reusable library

[Common and language-specific ADR candidates](adr/README.md) and [conditional profiles](profiles/README.md) are the portable baseline. They are
neutral syntheses, not accepted target decisions. The wizard selects profiles and renders target identity separately
from these rules.

[Project memory lifecycle](memory/README.md) covers startup learnings, linked topics, derived patterns and forgetting.
Its reusable policy travels with the bundle; BE.AI's own learning entries do not.

[Language pattern](language/language.pattern.md) defines STE80 and how to maintain a project glossary.
The pattern travels with the bundle. Each project owns its terms.

[MCP reference knowledge](mcpContext/README.md) belongs here alongside the ADR candidates. Use
[LLM setup](../llm-setup/README.md) to select and render guidance. Repository-owned specifications remain separate
from these portable candidates.

BE.AI's internal analysis records reusable principles and their local owners. Every repository asset remains neutral:
external project names, paths, domain facts and implementation samples are excluded, including research and work logs.
Record templates live in `llm-setup/templates/records` in the portable bundle. The adopting project's soul routes to its own
records.

[Daily Logs](daily-logs/README.md) define the dated knowledge trail and user notices.
[Dream](../llm-setup/skills/dream/SKILL.md) distills all project memories, with user-selected changes.

[JetBrains Air history and session folders](tooling/jetbrains-air-history.md) covers Rider/Junie history and recovery after a checkout move.

[Bruno authoring](tooling/bruno.md): encoding, environment variables and semantic integration scenarios when Bruno is used.

MCP tool changes also use the conditional [Bruno integration decision](profiles/ADR-030-mcp-bruno-integration.md).
