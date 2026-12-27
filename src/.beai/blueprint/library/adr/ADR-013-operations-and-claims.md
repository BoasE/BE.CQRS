---
summary: "Devs/operators: before live work, protect secrets and separate evidence stages."
title: operations and claims
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-013: operations and claims

Candidate. Review target fit before adoption.

## Decision

- **Sensitive data.** Keep credentials, tokens, connection strings and sensitive user/domain data out of versioned templates, reports and
  logs. Use target-owned secret/configuration providers; do not copy credentials between clients.
  For source/configuration storage and runtime injection rules, see [secret management](ADR-027-secret-management.md).
- **Evidence.** Report document checks, build/test, packaging, deployment, discovery/authentication, protected tool calls and live
  effects as distinct stages. Configuration is not connectivity; submitted is not acknowledged/applied; an accepted
  decision is not runtime proof. A source example that logs configuration does not authorize logging secrets.
- **Live work.** For live operations follow the task's authorized target and current runbook. Record side-effect and rollback evidence
  when relevant. The blueprint does not publish, deploy, create database connections or perform live mutations.

## Context

Configured credentials, successful builds and submitted commands can be mistaken for live success.

## Consequences

Claims become precise. Operational verification requires the actual environment and cannot be inferred from local
scaffolding.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
