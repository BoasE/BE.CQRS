Agents: use tools appropriate to the project stack and verify affected behavior.

# Tooling

Read [the soul]({{SOUL_FILE}}) for task-relevant reading. For .NET work, prefer Rider MCP when available. Bind its calls to the exact project/worktree: use project
inventory, symbols/usages, semantic refactoring, inspections and builds as applicable. Use only currently exposed
capabilities. Explain fallback if unavailable; Git snapshots and unsupported operations may use shell tools. Do not
enable Brave Mode.

Run checks appropriate to the change and report command, scope, revision and results. Documentation validation does not
prove code compliance, authentication, deployment or live connectivity.

For Rider/Junie history, session folders or a moved checkout, read the [JetBrains Air guide](../.beai/blueprint/library/tooling/jetbrains-air-history.md) before recovery work.

For MCP tool creation/updates, or Bruno file creation/API changes using Bruno, follow the [Bruno guide](../.beai/blueprint/library/tooling/bruno.md)
and the target's confirmed collection path, environments and adopted ADRs. Unknown Bruno choices require clarification
before dependent writes; preserve existing accepted policy.

For MCP contract/instruction work, read the target's adopted ADR-016 equivalent; integration work uses its ADR-030
equivalent. Resolve owners through the setup ledger; if absent, review the [MCP candidates](../.beai/blueprint/library/profiles/README.md)
before adoption. Load further MCP references only for the task.

For TypeScript UI work, read only the matching adopted owner through the setup ledger: ADR-031 for semantic
components, MVVM-style state ownership and delegated data retrieval; ADR-032 for API-backed transitions; ADR-033 for
stable anchors; ADR-035/036 for type boundaries and module/abstraction quality; ADR-037 for behavior-focused tests;
ADR-038 for browser accessibility; ADR-039 for build/deployment; ADR-040 for browser trust boundaries. If no owner is
adopted, review the [TypeScript UI candidates](../.beai/blueprint/library/adr/typescript/README.md) before adoption.
ADR-034 additionally requires confirmed generator use, including partial LLM-generated UI without API access; route
those tasks to its typed handoff and application-owned integration boundaries. Do not load these candidates for
backend-only TypeScript work or impose them on unrelated components.
