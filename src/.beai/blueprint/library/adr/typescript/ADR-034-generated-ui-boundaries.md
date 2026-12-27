---
summary: "UI devs: when regenerating TypeScript UI, protect application integration seams."
title: generated UI boundaries
type: adr
status: template
profile: typescript-generated-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-034: generated UI boundaries

Candidate only when both TypeScript UI and UI-code generation are confirmed; not an accepted target decision.

## Decision

- Identify generated presentation and application-owned behavior explicitly. Use the
  [UI/state seams](ADR-031-ui-state-ownership.md) rather than embedding durable application logic in replaceable output.
- Maintain a small integration map outside replaceable output: owned paths/regions, typed inputs/callbacks, required
  hooks/controllers, [stable anchors](ADR-033-stable-ui-anchors.md), loading/error slots and permitted layout changes.
- Before generation, provide a concise, version-controlled UI contract: semantic component responsibilities, typed
  view state/props and callbacks, required user-visible states, allowed dependencies, protected and writable paths,
  and acceptance criteria. Reuse an API schema or data shape reviewed by its owner where available. If API access or
  a reviewed contract is unavailable, mark unknown endpoint, authorization, error and data behavior as pending;
  do not ask the generator to invent it.
- Keep generated components presentational: consume the typed contract and emit semantic callbacks, but do not call
  production APIs, own credentials, or replace application data/state ownership. Application-owned view models,
  controllers or data services adapt the real API to this contract and connect its callbacks, following
  [API-first transitions](ADR-032-api-first-ui-transitions.md) where applicable.
- Use deterministic synthetic fixtures only in an explicit preview, story or test adapter, separate from production
  composition. Cover the relevant success, loading, empty and error states (and disabled/busy states when applicable);
  never use a fixture as a silent production fallback.
- Stage regeneration in a reviewable diff using the target's branch/directory workflow. Review mixed-ownership files
  semantically; do not apply blanket ours/theirs rules. Accept compatible visual changes and settings additions while
  preserving application-owned values, real data bindings, API-first actions, cleanup, accessibility and required assets.
- Keep generator-owned visual tokens separate from behavioral/runtime configuration where feasible. Examples/mock
  adapters must remain explicit and isolated, never silently replace the production path.
- Include a short handoff with the changed files, contract/schema version, fixture states, assumptions and unresolved
  API questions. Verify the generated presentation against the contract, then verify the production adapter and
  composition against the real provider or an agreed provider contract. A mock preview alone does not establish API
  compatibility; if the provider is unavailable, report that integration verification is pending.
- Resolve ownership conflicts before integration. Generator instructions are advisory input, not enforcement or
  authorization to delete application code or protected guidance.

## Context

Regenerated layouts can replace real data with examples, remove handlers or overwrite state, assets and configuration.
An LLM generating only part of a UI may have no API access and can invent endpoints or data behavior if its boundary
is unclear. A generator's integration instructions reduce risk but do not prove that the output preserves behavior.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Protected seams and reviewed regeneration | Selected: accepts design changes while retaining real behavior. |
| Overwrite with generated output | Fast but can erase integrations and configuration. |
| Hand-edit all generated code indefinitely | Immediate control; later regeneration becomes harder to reconcile. |

## Consequences

- Integration maps and focused regression tests add maintenance; manual review remains necessary for shared files.
- The generator can work without credentials or live API access, but its output covers presentation contracts only;
  application owners remain responsible for real data integration and provider compatibility.
- No generator product, branch names or source-specific file list is mandated. Hand-written UI projects omit this ADR.

## Verification and review

- Inspect the diff, run target type/build checks and test real-data success/failure, busy states, navigation,
  cleanup, anchors and required assets. Confirm preview fixtures cannot enter production composition and that the
  application-owned adapter satisfies the reviewed API/provider contract; record unverified integration explicitly.
  Compilation or a mock preview alone does not demonstrate preserved integration.
- Revisit when generator output shape, integration contracts or ownership changes.

## Extension history

- 2026-11-11: Added the offline LLM-generation handoff and production-integration safeguards; source evidence is
  recorded in the repository's TypeScript UI quality research register.