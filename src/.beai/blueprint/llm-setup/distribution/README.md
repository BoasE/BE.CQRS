Recipients: open START.html and give its setup prompt to your coding agent.

# BE.AI setup

From this checkout, open `llm-setup/distribution/START.html` directly. It detects the repository root and uses
its existing guidance; no launcher or build is required. Keep the checkout together.

To share a standalone release, use the complete ZIP, not this source folder alone:

1. Extract the entire ZIP into its own folder.
2. Open **START.html** in your browser. Use **documentation.html** to explore the concepts.
3. Confirm the guidance source (the extracted `payload` folder), enter the target project path and choose new setup, merge, or update. Select any combination of Project blueprint, Agent team setup and LLM Awareness. With awareness enabled, choose assistants or let the AI ask during setup.
4. Copy the generated prompt into your file-capable coding agent with access to both folders.

No batch launcher, PowerShell script, Git clone or global installation is required. The HTML page generates a prompt;
the agent reads the bundled Markdown wizard, asks which skills to import and performs the agreed setup.
Choose preview for a conversational plan with no file writes. Existing-project migration preserves guidance and waits
for your scope choice. Keep the extracted source separate from your project.

The setup page and concept map show the two language outputs: the project glossary and bundled STE80 language pattern.
Confirmed .NET setups also link a technical glossary covering project pairs. Open the Solution setup view in documentation.html for a folder tree, dependency directions, bootstrap example and team handoff. Merges and updates preserve local terms.

If clipboard access is blocked, the page selects the prompt for manual copying. Without JavaScript, edit the visible
fallback prompt's paths manually. The adjacent ZIP SHA-256 sidecar can verify downloaded bytes; it does not authenticate
the distributor. A coding agent with file access is required; browser-only chat cannot edit your local repository.

Choose **Update previous adoption** for an already merged project. The agent compares the current payload with prior mappings and target adaptations, adds missing concepts such as IDRs, and preserves existing choices and history.
