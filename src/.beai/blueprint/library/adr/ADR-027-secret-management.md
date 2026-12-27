---
summary: "Devs/operators: never commit secrets; inject them at runtime."
title: secret management
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-027: secret management

Candidate. Review target fit before adoption.

## Decision

- Never store secrets in source code or any Git-tracked file, including `appsettings.json` and tracked
  `appsettings.*.json` files. Keep committed examples and defaults free of real credentials.
- Prefer the 1Password CLI or environment variables to supply secrets at runtime. Use other target-approved secret
  providers where required by the deployment environment.
- A local configuration file may contain secrets only when it is Git-ignored and confirmed untracked. An ignore rule
  does not untrack a file already committed.
- If a secret is committed, revoke or rotate it promptly; removing it from the current revision does not erase it from
  Git history or existing clones. Do not print secrets in logs or generated reports.

## Context

Secrets committed to a repository can be exposed through its history and copies even after the current file is changed.
Local development still needs a practical way to provide credentials to applications.

## Alternatives and consequences

Committing populated configuration is convenient but exposes credentials; Git-ignored local files are simple but need
per-machine protection. Runtime injection keeps secrets out of version control while adding setup and environment
management requirements.

## Verification and review

Review tracked and staged files, configuration examples and secret-scan results. Confirm any local secret file is both
ignored and untracked. Revisit when development or deployment secret providers change.