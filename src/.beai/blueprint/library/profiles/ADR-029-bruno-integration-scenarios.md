---
summary: "Devs: maintain semantic Bruno integration scenarios when straightforward."
title: Bruno integration scenarios
type: adr
status: template
profile: bruno
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-029: Bruno integration scenarios

Candidate. Review target fit before adoption.

## Decision

- **When scenarios fit.** When Bruno is used and semantic integration scenarios are straightforward with the existing infrastructure, then
  create or update them with the affected API. Group by capability/use case and assert contract and observable outcomes,
  rather than checking status alone. Follow the [Bruno guide](../tooling/bruno.md) for the feasibility boundary, fixtures,
  cleanup, environments and execution evidence.
- **When setup is blocked.** When deterministic setup, safe isolation, credentials, runner support or cleanup requires substantial new work or an
  unresolved choice, then explain the obstacle and ask the user whether and how to proceed. Keep the integration work
  explicitly pending; complete independent request maintenance under [API parity](ADR-028-bruno-api-parity.md).
  Do not silently omit scenarios, mandate a second harness or execute them against Production.

## Context

Requests alone do not verify API behavior. Bruno can serve as an integration collection where existing test
infrastructure supports deterministic execution; other projects need decisions before adding that infrastructure.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Conditional semantic scenarios (chosen) | Useful regression coverage using existing infrastructure. |
| Status-only request checks | Cheap but misses behavioral regressions. |
| Mandatory new harness | Broader consistency but potentially disproportionate setup. |

## Consequences

Collection maintenance adds review effort and executable examples. Target-specific paths, environments and execution
remain explicit choices; adoption alone does not prove implementation.

## Verification and review

Review changed capabilities against scenarios, assertions, test data and cleanup. Report actual runner results and
environment, or a concrete pending question. Document review alone does not prove integration success.
