---
summary: "Devs: When Bruno is used, maintain its collection with every API change."
title: Bruno API parity
type: adr
status: template
profile: bruno
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-028: Bruno API parity

Candidate. Review target fit before adoption.

## Decision

- **API changes.** When a project uses Bruno, then every API creation or update must maintain the affected collection in the same change,
  including renamed or removed endpoints. Use environment variables, valid UTF-8 without BOM, and the checks in the
  [Bruno guide](../tooling/bruno.md).
- **Collection and environments.** During setup, merge and update, discover collection markers, requests and environment files. Present discovered paths
  as assumptions and ask whether they are correct; resolve multiple collections and their API scopes. If none is found,
  ask whether Bruno should be used and where its collection should be maintained. Confirm existing environment names and
  roles without exposing secrets. Propose Test, Local and Production when appropriate; work out URLs, variable names,
  secret injection and any omissions with the user. Unknown choices remain pending and do not authorize collection creation.
  Reuse prior confirmed choices unless evidence conflicts or the user changes them.

## Context

API contracts and manually maintained requests drift. Encoding defaults can also create requests that Bruno does not
recognize. Projects need an explicit collection location and environment agreement.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Maintain alongside API changes (chosen) | Reviewable parity, with added maintenance effort. |
| Update requests later | Less immediate work, but stale executable examples. |
| Require Bruno everywhere | Uniform tooling, but overrides target choices. |

## Consequences

Collection maintenance adds review effort and executable examples. Target-specific paths, environments and execution
remain explicit choices; adoption alone does not prove implementation.

## Verification and review

Review affected API/request diffs, encoding and confirmed environments. Use local parser/UI checks where available;
report gaps. Revisit when API tooling or collection ownership changes.
