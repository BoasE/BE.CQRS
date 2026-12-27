---
summary: "Devs: when naming branches, express intent and verify actual workflow rules."
title: branch conventions
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-020: branch conventions

Candidate. Review target fit before adoption.

## Decision

- **Existing workflow.** Inspect the target Git root, actual integration branch and versioned/inherited CI rules before choosing a workflow.
  Preserve an established convention unless a workflow change is explicitly requested. Do not assume that a solution
  directory is its Git root or rename an integration branch to match a generic example.
- **New conventions.** For a new convention, use intent prefixes such as `feature/` or `feat/`, `bugfix/` or `fix/`, `hotfix/`, `release/`,
  `chore/` and `exp/`. Describe the change with short lowercase words separated by hyphens; include a work-item identifier
  where applicable. Avoid spaces and repeated/leading/trailing separators. Maintenance, feature and fix categories reflect
  actual intent rather than change size. These are neutral defaults, not inferred target automation settings.
- **Actual gates.** Inspect pipeline creation rules, job filters, required checks, review policy and promotion rules independently. A branch
  prefix or stage name does not prove that a job runs or an environment receives a deployment.

## Context

Names communicate change intent, but do not establish review gates, deployment triggers or environment selection.

## Alternatives

Retain an existing naming/workflow convention when it communicates intent and matches target automation. A new branching
model is a separate project decision; this guidance does not require a shared development branch or release branches.

## Consequences

Intent is easier to discover. Names and automation still require separate maintenance and evidence.

## State analysis

| State                           | Handling                                                                           | Evidence                                            |
|---------------------------------|------------------------------------------------------------------------------------|-----------------------------------------------------|
| New repository                  | Select a minimal intent convention and document the actual integration branch.     | Owner input and Git/CI configuration.               |
| Existing repository             | Preserve names, review policy and branch filters unless changing them is in scope. | Current Git and complete applicable pipeline rules. |
| Missing or inherited automation | Keep triggers and deployment outcomes unverified.                                  | Named missing configuration or execution evidence.  |

## Verification and review triggers

Review branch intent against the change and actual configured workflow. Revisit when integration branches, CI
inheritance,
required checks or release/promotion behavior change. Naming checks do not prove a successful pipeline or deployment.
