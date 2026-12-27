---
name: blueprint-project
description: Bootstrap a new AI-guided project.
---

# Bootstrap a project with the AI pattern

Use for a new project's AI guidance. This skill owns the bootstrap conversation; the
[Markdown wizard](../../wizard/README.md) owns rendering and verification mechanics. No script runtime or JSON input
is required. Establish the target root and inspect existing agent instructions, project/solution files and records.
For .NET discovery use Rider MCP on the exact project when available. If substantial AI guidance already exists,
route to [blueprint-merge](../blueprint-merge/SKILL.md) instead of layering a competing pattern.

Ask: “What should the soul index file be named inside specs? Suggested: soul.project.md.”
Reuse an already supplied answer; do not silently choose the suggestion. Accept a plain .md filename within specs,
without path separators, traversal, or a collision with `soul.glossary.md`, `soul.memory.md`, or a unit. The four routing units
keep their names unless the user also asks to rename them. Record the chosen SOUL_FILE and resolve collisions first.
Ask only other missing facts from [questions](../../wizard/questions.md); keep unknowns explicit.
When product context applies, follow the wizard's [optional PRD adoption](../../wizard/README.md#optional-product-requirements).

Ask “Does this project use .NET?” unless already answered. No or unknown excludes new .NET ADR proposals;
for yes, review the [.NET candidates](../../../library/adr/dotnet/README.md), with WPF additionally requiring WPF=yes.
Record the other languages/frameworks and scope language-specific ADRs to matching components.

Confirm a TypeScript UI component before proposing [UI candidates](../../../library/adr/typescript/README.md).
TypeScript backend/tooling alone is insufficient. Offer generated-UI boundaries only when generator use is separately
confirmed; no, unknown or missing facts exclude new dependent proposals. Record component scope and owner mappings.

Review the [common ADR catalogue](../../../library/adr/README.md) and
[conditional profiles](../../../library/profiles/README.md). Present a compact proposal table: candidate, why it fits,
target evidence, proposed destination/owner and open decisions. Recommend a useful subset; do not install every
candidate by default or select profiles from unknowns. Explain exclusions briefly. Invite a different selection;
reuse an explicit selection, and keep any generated record proposed rather than silently accepting architecture.
If the user requested setup with recommendations, proposed records in that scope need no extra approval round.

Before skill import, show the [skill catalogue](../README.md#setup-selection), ask recommended/custom/none and applicable hosts, and reuse supplied choices.

Show the short file/action plan, chosen soul filename, ADR recommendations and unknowns before writes. Preview-only
requests stop without target writes. Otherwise follow the wizard's output map with file/IDE tools. Put the chosen
index, routing units, soul.memory.md and soul.adr.md/soul.fdr.md/soul.ddr.md/soul.idr.md directly in specs; replace every SOUL_FILE reference in generated links and
native imports with the actual filename. Bootstrap empty project memory from its template, never BE.AI's learnings.
After root `llms.txt` and the soul index, startup reads the empty project glossary. The bundled language pattern defines STE80.
Load memory only when relevant. Bundle the memory skills and create only the selected project adapters.
If existing prose needs a rewrite, ask for its [scope](../../wizard/questions.md#documentation-scope).
Preserve unrelated files and do not invent FDR or DDR content.

When attaching specs to a selected solution, use the wizard's solution-item ownership check: one canonical file path in exactly one matching folder. Recursive coverage does not mean listing descendants again in a parent folder. Inspect the saved solution after IDE edits before reporting success.

Save non-secret answers, chosen paths, mappings, unresolved facts and checks in .beai/setup.md. Follow the wizard's
acceptance checklist and re-read the actual outputs. Report files, ADR proposals, remaining questions and verification
limits. Explicitly tell the user that soul.memory.md was created and that no project lessons were invented.

For material specs, soul or memory writes, follow the [Daily Logs lifecycle](../../../library/daily-logs/README.md):
reuse the current date's file, maintain the root index and report every entry addition/update. Preview-only writes
nothing. For deliberate project-wide distillation use [Dream](../dream/SKILL.md); its proposals wait for user selection.
