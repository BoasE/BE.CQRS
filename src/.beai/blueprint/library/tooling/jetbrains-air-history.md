Rider/Junie users: find history and recover Agent Sessions folders after a project move.

# JetBrains Air: History and Session Folders

Rider paths and JSON fields below are observations from Windows Rider 2026.2, not a stable or
documented storage contract. Check your installed version.

## Stores

| Data | Location and behavior |
| --- | --- |
| Junie CLI | `%USERPROFILE%\.junie\sessions\index.jsonl`; session data is under `sessions\<sessionId>\`. `JUNIE_HOME` or `junie.home` can change the home. `/history` lists sessions across projects; `Tab` filters by stored `projectDir`; `/history <sessionId>` opens a session. |
| Rider folders | `%APPDATA%\JetBrains\<Rider-version>\air\session-folders\session-folders.json`. Observed fields include folder IDs/names, project or solution `paths`, and members with `projectDirectory` and `localSessionId`. |
| Rider identities | `%APPDATA%\JetBrains\<Rider-version>\air\session-identities\<project-key>\session-identities.json`. Observed registrations map local IDs to `namespaceId` and `sessionId`. |

Rider folder metadata is separate from chat transcripts and Junie CLI history.

## Finding conversations for a review

Use [improve-junie](../../llm-setup/skills/improve-junie/SKILL.md) for learning from conversations,
daily logs and memory. Ask for the review period before reading historical content. Identify the actual provider
used in Air; Air does not imply that every chat is a Junie session.

Use [organize-air-chats](../../llm-setup/skills/organize-air-chats/SKILL.md) to classify unassigned conversations
into existing or new folders. It requires a preview and approval before changes, and limits destinations to two folder
levels; host capabilities and folder metadata must be verified for the installed version.

| Provider / evidence                  | Discovery starting point                                                                                                                                                                                             |
|--------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Junie                                | Resolve the configured Junie home, then inspect `sessions/<sessionId>/` for that installed version's transcript files. A local installation also has `history.jsonl`; do not assume `index.jsonl` exists everywhere. |
| Codex                                | Resolve the active Codex home; common candidates are `%USERPROFILE%/.codex/sessions/` and `archived_sessions/`. JSONL rollout metadata and event timestamps identify project and review-window membership.           |
| Air agent extensions                 | `%LOCALAPPDATA%/JetBrains/<Rider-version>/ai-agent-extensions/agents/air-views/` contains host/agent views. A view can contain only skill adapters; its existence does not identify a transcript store.              |
| Other provider or inaccessible store | Use that provider's supported history/export or request a scoped export. Report missing coverage; do not infer chat content from Air folder/identity metadata.                                                       |

The Junie session directories, Codex sessions/archive directories and Air metadata/view directories above were
observed locally on 2026-11-11. No transcript contents or cross-provider identity mapping were validated for this
guide. These are discovery hints, not portable guarantees. Verify actual settings and directory existence before use;
do not inspect credential stores to discover history. Match the project using session metadata and confirmed old
paths, then filter by event timestamps rather than file modification time. Keep all history stores read-only.

## Moving or re-cloning a project

Moving a checkout changes its absolute path. Junie CLI filters by stored `projectDir`; Rider folders may also reference the old path and local session IDs. Chats may remain visible while their folder assignments are missing.

1. **Check the UI first.** In Rider, show sessions from other projects or select the old project. For Junie CLI history, use `/history` separately.
2. **Back up before repair.** If Rider assignments still need migration, close all Rider instances and back up the folder and identity files.
3. **Match identities safely.** Pair registrations only by a unique `namespaceId` + `sessionId`. Do not match by title or local ID alone; leave missing, duplicate, or conflicting matches for manual review.
4. **Update confirmed assignments.** Set member `localSessionId` to the matched new ID and `projectDirectory` to the new checkout; update folder `paths` to the new project/solution path. Preserve folder IDs, names, and unrelated assignments.
5. **Verify or roll back.** Reopen Rider and check folder membership. If it is wrong, close Rider and restore the backup.

Rider does not document JSON editing as a supported migration; prefer its UI and treat manual repair as version-specific and at your own risk. The source markup mentions an environment-specific `Restore-RiderSessionFolders.ps1` clone-recovery script; it is not included in this repository or distribution. Do not run a copy unchanged elsewhere.
