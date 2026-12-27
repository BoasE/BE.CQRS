---
summary: "Devs: when organizing solutions, align paths and expose specs recursively."
title: solution organization
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-011: solution organization

Devs: when organizing a solution, align owned paths and expose specifications recursively.

Candidate. Review target fit before adoption.

## Decision

Give every production project a companion test project named `<ProductionProject>.Tests`.
Place both project directories under one physical folder and put both projects in the matching solution folder.
Mirror intermediate folders such as `Gateways/` in the solution.

| Folder on disk and in the solution | Production project | Companion test project |
| --- | --- | --- |
| `Orders/` | `Orders.Domain` | `Orders.Domain.Tests` |
| `SharedKernel/` | `Orders.SharedKernel` | `Orders.SharedKernel.Tests` |
| `Gateways/MongoDb/` | `Orders.Gateways.MongoDb` | `Orders.Gateways.MongoDb.Tests` |
| `WebApi/` | `Orders.WebApi` | `Orders.WebApi.Tests` |

Apply this rule to additional domains, runtimes, and shared runtime registrations.
Keep assembly identities and namespaces stable during physical moves unless the change includes a semantic rename.
Reference only the production boundaries each test needs. See the [technical glossary](technical-glossary.md).

Attach `specs` and all nested folders/files as solution items, preserving physical nesting. Re-run attachment after
adding records; solution entries are explicit snapshots, not recursive wildcards. Keep library/template assets separate
from internal specs. Existing solutions retain their projects, configurations and unrelated items. Use Rider MCP to
verify visibility on the exact solution when available.

## Context

Solution/file mismatch hides ownership and leaves documentation invisible in the IDE.

## Consequences

IDE and filesystem navigation align. Solution items require refresh after changes; layout is not itself a dependency
boundary.

## Verification

Follow the [shared adoption and verification checks](../ADR-001-knowledge-authoring.md#state-analysis).

## Changes and extensions

### 2026-12-14 — Project pairs

Require a companion test project and matching physical and solution folders for each production project. Verify each pair in both views.
