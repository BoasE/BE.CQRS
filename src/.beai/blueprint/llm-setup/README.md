Devs: when setting up coding-agent guidance, start with this wizard and preview the changes.

# LLM setup

Open `llm-setup/distribution/START.html` directly from the checkout for setup without scripts.

## Shareable HTML setup ZIP

Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File llm-setup/Build-SetupPackage.ps1`
from the repository root. Share `artifacts/BE.AI-Setup.zip` and its `.sha256` sidecar.
Use `-OutputPath <new.zip>` for a different local destination; existing releases are preserved.
Recipients extract everything and open `START.html`; see the [recipient instructions](distribution/README.md).
The package includes a path-based prompt builder and concept documentation. No batch or PowerShell files are deployed.
The builder script above is a maintainer utility, not a recipient setup requirement.
This optional distribution path does not replace the script-free workflow below.

## Direct agent setup

Give your LLM [blueprint-project](skills/blueprint-project/SKILL.md) for a new project or
[blueprint-merge](skills/blueprint-merge/SKILL.md) for existing AI guidance, plus the target path.
Bootstrap asks for the soul filename and proposes ADRs. Migration analyzes existing structures, asks for missing
locations, presents a short plan and waits for the user's detail/scope/execution choice before saving and migrating.
Both use the [wizard](wizard/README.md) for direct Markdown edits and checks. Say “preview only” for no
target writes. No PowerShell, other scripts or JSON answers file is needed. Install/authenticate agent clients separately.

The wizard installs the [STE80 language pattern](../library/language/language.pattern.md) and routes agents to the
target glossary. It preserves existing terms and asks for [scope](wizard/questions.md#documentation-scope) before rewriting prose.

- [Wizard](wizard/README.md): complete LLM workflow and acceptance checklist.
- [Questions](wizard/questions.md): facts, evidence and template token mapping.
- [Templates](templates/README.md): neutral project, record, sidecar and report scaffolds.
- [Skills](skills/README.md): setup, merge and record workflows.
- [Memory lifecycle](../library/memory/README.md): startup learning, derived topics/patterns and forgetting.
- [Application guide](../specs/guides/apply-and-merge.md): new-project and existing-project routing.
- [Library](../library/README.md): reusable knowledge, separate from this repository's specifications.

The existing PowerShell helpers, JSON manifest and JSON question/answer files are optional legacy automation.
They are not prerequisites or the source of the Markdown wizard's instructions. The wizard copies only Markdown
into its portable bundle. Repository maintainers may still run the legacy automation checks separately.

[Dream](skills/dream/SKILL.md) reviews all project memories and proposes changes for user selection.
[Daily Logs](../library/daily-logs/README.md) record knowledge changes and Dream review outcomes.

Setup includes [ADR creation](skills/adr-create/SKILL.md) and [FDR creation](skills/fdr-create/SKILL.md). It asks which optional skills and agent hosts to enable; the complete reference catalogue stays bundled while selected skills receive discovery adapters. JetBrains Air/Junie targets always receive the [organize-air-chats](skills/organize-air-chats/SKILL.md) project skill, exposed as `/organize-air-chats`.

[JetBrains Air history and session folders](../library/tooling/jetbrains-air-history.md) ships in the portable payload and is linked from the generated tooling soul.

Choose **Update previous adoption** in `distribution/START.html` to add new guidance, such as IDRs, to an already merged project. The [wizard update procedure](wizard/README.md#update-previous-adoption) preserves local adaptations and prior selections.
