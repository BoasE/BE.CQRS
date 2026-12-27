---
summary: "Devs: direct project references toward domain contracts."
title: Domain and gateway projects
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-041: Domain and gateway projects

## Decision

Apply this table to production project references within the solution. NuGet packages are allowed.

| Project | Owns | Allowed solution references |
| --- | --- | --- |
| `<Name>.SharedKernel` | Domain-independent tools such as collection extensions | None |
| `<Name>.Domain` | Business logic and interfaces for services it needs | SharedKernel |
| Gateway | Implementations of domain contracts for one provider, with their mapping and transport details | The domain it serves and SharedKernel |

Define each interface in the language of the domain. An active-user query can have in-memory and MongoDB implementations.
A token provider can obtain tokens through a third-party HTTP service. Keep BSON, driver types, and provider responses inside the gateway.
Gateways cannot reference one another. The runtime selects implementations through [dependency injection](ADR-042-runtime-bootstrap.md).

Start with one domain project. When distinct business areas warrant separate domains, give each its own project pair.
Domains are independent peers by default. Before adding a domain-to-domain reference, record the reason and permitted direction
in a solution-specific ADR. Keep references acyclic.

## Context

Business rules need to work with different storage systems and external services.

## Trade-offs

Using a concrete provider in Domain saves wiring but makes provider changes affect business logic.
Domain-owned interfaces add a registration step and let providers change independently.

## Verification

Inspect the effective project references, including references from shared build files. Check that domain contracts expose domain types.
For each domain-to-domain reference, find the ADR that authorizes its direction.
