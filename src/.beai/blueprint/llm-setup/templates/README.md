Authors: when creating project records, fill these neutral scaffolds with target evidence.

# Template assets

[ADR](records/ADR-template.md), [FDR](records/FDR-template.md), and [DDR](records/DDR-template.md) are unadopted
scaffolds. Replace `[FILL: ...]` values, assign a unique target-family ID, and keep unknown facts visible. FDR/DDR
contain no source-project domain material.

Use the [visual record guide](guides/records.html) to choose between ADR, FDR, DDR and IDR. Deploy it at
`specs/guides/records.html`; rebase its links to the target's actual family indexes, authoring souls and portable
templates. Preserve an existing guide and expose differing content as a candidate for review.

[Project files](project/README.md) are rendered directly by an LLM following the [Markdown wizard](../wizard/README.md),
using [question/token mappings](../wizard/questions.md) and file tools.
Render the `project/soul.*.md` templates in the target's `specs/`. Rename the index to the chosen `SOUL_FILE`.
Rewrite index references to match. Render the other project templates at the root.
Use the [empty glossary](project/soul.glossary.md) for new projects. Never copy BE.AI terms into it.
The optional legacy renderer uses the default `soul.project.md`; custom naming is part of the Markdown skill workflow.
Soul-template links are relative to their rendered `specs/` location, not this source directory.
Reusable architectural candidates live separately in [baseline](../../library/README.md).
Templates are never this repository's own accepted records.

- [Product requirements](product/PRD.md): optional product-level draft with an AI section when applicable.

- [MCP instructions](mcp/instructions.md): dedicated runtime instruction source; render only for an adopted MCP contract.

The project soul template routes MCP server tasks to the bundled [MCP context](../../library/mcpContext/README.md).
Keep its topic selection and security subroutes conditional; do not inline the library into startup or runtime
instructions. The [refresh skill](../skills/update-mcp-guidance/SKILL.md) maintains these sources and routes.

- [Component sidecar](sidecars/component.doc.md): target-owned local contracts and evidence.
- [Analysis report](reports/analysis-template.md): dated review scope, findings and verification boundaries.

[Daily log pattern](daily-logs/dailylog.pattern.md) renders to `specs/daily-logs/dailylog.pattern.md`; set the
project timezone. Render [DAILYLOG.md](project/DAILYLOG.md) at the root and create the actual date's first entry
for bootstrap knowledge writes. Preserve existing history during migration; never copy BE.AI dated entries.
Dream travels as a portable skill, not as precomputed lessons or an automatic startup mutation.

Render `project/soul.adr.md`, `project/soul.fdr.md`, `project/soul.ddr.md` and `project/soul.idr.md` into the target specs directory with the soul graph. They own record presentation; the FDR scaffold describes intent, not current code.

Deploy the [portable skill catalogue](../skills/README.md#setup-selection) alongside templates. Ask which optional
skills to import and create their selected host adapters; when JetBrains Air or Junie is used, always add the
`organize-air-chats` adapter so `/organize-air-chats` is available. Record optional selections and the automatic
host-specific adapter in the setup ledger.

[IDR scaffold](records/IDR-template.md) captures discovered code issues. Render `project/soul.idr.md` into target specs alongside the other record souls; initialize empty IDR navigation without copying source issues.

The ADR and FDR scaffolds describe **Changes and extensions** in an authoring comment. Add the chapter on the first material update.
Remove unused history sections from new DDRs and IDRs. Preserve existing dated entries alongside the current record.
