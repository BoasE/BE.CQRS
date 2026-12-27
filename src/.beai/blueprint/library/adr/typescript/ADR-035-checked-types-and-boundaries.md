---
summary: "UI devs: use strict TypeScript and validate values at runtime boundaries."
title: checked types and runtime boundaries
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-035: checked types and runtime boundaries

Candidate for confirmed TypeScript UI components; review compatibility and existing type policy before adoption.

## Decision

- Enable the compiler's strict checking for new or substantially changed TypeScript UI code where the target can
  support it. Record narrow, temporary exceptions for legacy constraints instead of weakening the whole project.
- Treat values from network responses, browser storage, URL parameters, user input and untyped libraries as unknown
  at the boundary. Validate their runtime shape and narrow with type guards or the target's validation library
  before using them as trusted domain values.
- Avoid `any`, unchecked narrowing assertions and error-suppression comments as routine fixes. Prefer `unknown`,
  discriminated unions and explicit checks; when an escape hatch is unavoidable, keep it local and state its invariant.
- Run the target's actual type-check command in CI. A successful type check proves neither runtime validation nor
  correct server behavior.

## Context

Implicit `any`, broad assertions and unchecked external values make TypeScript look safer than the runtime actually
is. Static types do not validate API, storage, URL or JavaScript interop data when it arrives.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Strict checking and validated boundaries | Selected: compiler feedback plus explicit runtime trust transitions. |
| Broad `any` and assertions | Faster to silence errors; transfers failures to runtime and reviewers. |
| Enable every strict rule in all legacy files at once | Consistent end state; may create disproportionate migration risk. |

## Consequences

- Invalid external data fails near its boundary; validation code and occasional legacy exceptions require upkeep.
- This decision does not mandate a schema library or replace the API owner in [ADR-032](ADR-032-api-first-ui-transitions.md).

## Verification and review

- Confirm the UI type-check runs in CI and inspect new `any`, narrowing assertions and suppressions for a bounded
  reason. Test malformed and absent external values on important boundaries.
- Revisit when the target changes compiler, validation or legacy-migration policy.

## References

- [TypeScript: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript: Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [typescript-eslint: no-unsafe-type-assertion](https://typescript-eslint.io/rules/no-unsafe-type-assertion/)