Authors: for TypeScript UI projects, review only the matching ADR candidates.

# TypeScript ADR candidates

Select these candidates only when a TypeScript UI component is confirmed. TypeScript backend/tooling use alone
does not qualify. No, unknown or missing applicability excludes new proposals; retain existing records and mappings.
In mixed projects, scope adoption to the matching UI component. No framework, state library or bundler is required.

| Applicability | Candidate |
| --- | --- |
| TypeScript UI=yes | [ADR-031: semantic components, MVVM-style UI/state ownership and delegated data retrieval](ADR-031-ui-state-ownership.md) |
| TypeScript UI=yes, API-backed transitions | [ADR-032: API-first UI transitions](ADR-032-api-first-ui-transitions.md) |
| TypeScript UI=yes | [ADR-033: stable UI anchors](ADR-033-stable-ui-anchors.md) |
| TypeScript UI=yes and generated UI=yes, including partial LLM-generated UI without API access | [ADR-034: generated-UI boundaries](ADR-034-generated-ui-boundaries.md) |
| TypeScript UI=yes | [ADR-035: checked types and runtime boundaries](ADR-035-checked-types-and-boundaries.md) |
| TypeScript UI=yes | [ADR-036: feature modules and justified abstractions](ADR-036-feature-modules-and-abstractions.md) |
| TypeScript UI=yes | [ADR-037: behavior-focused UI tests](ADR-037-behavior-focused-ui-tests.md) |
| Browser-rendered TypeScript UI | [ADR-038: accessible native UI](ADR-038-accessible-native-ui.md) and [ADR-040: browser trust boundary](ADR-040-browser-trust-boundary.md) |
| TypeScript UI that is built or deployed | [ADR-039: reproducible UI delivery](ADR-039-reproducible-ui-delivery.md) |

Review target fit before adoption; these remain templates and become proposed records in a consuming project.
Resolve existing owners through the setup ledger rather than assuming these source IDs are the target's IDs.
Load adopted owners only for relevant work: type boundaries, module changes, test design, accessibility, delivery or
browser security. ADR-034 applies only to generator integration or regeneration; ADR-038/040 apply to browser-rendered
interfaces, and ADR-039 applies when the UI is built or deployed. ADR-034 applies to LLM-generated or otherwise
regenerated UI even when the generator cannot access the API; keep its generation contract separate from production
data integration.

Review [common candidates](../README.md) independently; folder presence does not adopt a language.
