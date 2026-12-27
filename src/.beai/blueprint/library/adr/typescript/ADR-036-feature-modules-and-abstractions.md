---
summary: "UI devs: organize code by feature and justify every new abstraction."
title: feature modules and justified abstractions
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-036: feature modules and justified abstractions

Candidate for confirmed TypeScript UI components; adapt module boundaries to the target's existing architecture.

## Decision

- Group related UI, state, data access and tests around cohesive features or domain concepts, using explicit imports
  and clear ownership. Keep the rendering, state and data responsibilities defined by
  [ADR-031](ADR-031-ui-state-ownership.md); do not force a new directory tree or framework.
- Give modules and exported contracts names that describe their feature or responsibility. Avoid catch-all modules
  such as generic `utils`, `common` or `helpers` buckets unless the contents truly share a stable purpose.
- Introduce an abstraction when it captures a real repeated policy, ownership boundary or independently useful
  behavior—not just to wrap one call, rename a value, satisfy a pattern, or predict an unconfirmed future need.
  Prefer a small amount of clear local code over a premature general framework.
- Apply the same review standard to human- and AI-generated changes: connect each new file, dependency, wrapper,
  comment and configuration option to a requirement and a real use site. Remove unused scaffolding, placeholder
  branches, dead imports and boilerplate that add no behavior or useful explanation.

## Context

Code grouped only by technical kind can scatter one feature's behavior, while speculative layers, generic helpers and
duplicate wrappers increase indirection without making a requirement clearer. Generated code is not maintainable
merely because it compiles or contains more files.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Cohesive feature modules and evidence-led abstractions | Selected: discoverable ownership without speculative machinery. |
| Organize only by technical file type | Familiar in small apps; feature changes spread across unrelated folders. |
| Build generic layers before a second use case exists | May aid future reuse; adds indirection and unverified contracts now. |

## Consequences

- Feature changes stay near related responsibilities; choosing a good boundary still requires judgment.
- Some duplication can remain intentionally until the common behavior and its owner are understood.

## Verification and review

- For each new module or abstraction, identify its requirement, owner, callers and behavior; remove unused or
  placeholder output. Review imports and dependency direction, then run the target's relevant type, lint and tests.
- Revisit when feature ownership, team boundaries or a repeated behavior becomes materially different.

## References

- [Angular style guide: project structure and focused components](https://angular.dev/style-guide)
- [TypeScript: Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)