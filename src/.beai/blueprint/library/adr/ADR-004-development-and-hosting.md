---
summary: "Devs/operators: before implementation, declare the development and hosting stacks."
title: development and hosting
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-004: development and hosting

Candidate. Review target fit before adoption.

## Decision

- **Stack.** Declare development location/OS, IDE/tools, applicable SDK/runtime and language targets; application surfaces and
  dependency boundaries; hosting environment/location/provider, runtime/deployment stack and operational owner;
  persistence and external integration locations; transport/authentication and test conventions.
- **Evidence.** Verify each against current project files, build configuration, deployment manifests or owner input. State unknowns with
  `[FILL: ...]` and distinguish declared, configured and live-verified. Do not inherit another project's provider,
  database, auth service, version, endpoint or credentials. A local CLI/library may legitimately have no service hosting;
  state that explicitly.
- **Delivery.** For hosted targets, document the delivery chain: build/test gate, package or image identity, publication, environment
  selection, rollout, promotion and rollback. Inspect both pipeline-level and job-level rules, including inherited
  configuration. Branch names and stage labels alone do not establish deployment behavior. A declared container port does
  not establish a listener, network route or public access; a floating image tag does not identify a running image.
- **Operations.** Record applicable workload placement, configuration/secret providers, permissions, health/readiness probes, resource
  limits and scaling controls. Separate owner-described topology, versioned configuration and live observations. Missing
  deployment steps remain explicit gaps; distinct releases do not prove isolation of shared dependencies.

## Context

A technology choice does not establish where a system develops, runs or persists its data.

## Consequences

The context is concrete and reviewable, but drift requires checks when environments or targets change.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
