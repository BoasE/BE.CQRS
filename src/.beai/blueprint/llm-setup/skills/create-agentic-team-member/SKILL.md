---
name: create-agentic-team-member
description: Interview the user and integrate a team member.
---

# Create an agentic team member

Read the target's root index, project soul, and existing team guidance. Find the team, role profiles, workflows, boards, task source, and record conventions. Reuse local names and accepted decisions.

Ask only for missing choices. Group related questions and wait for answers that decide the member's authority or team assignment.

- Which team will the member join? Is this a new role or another member using an existing role?
- Which tasks should the member pick up? What may it decide, what must it hand off, and to whom?
- Which inputs, completion checks, board moves, flags, and role-specific behaviors matter? Ask for one representative ticket.
- Which source does this team use? Offer a dedicated Markdown folder (default `specs/agentic-team/tasks/`) or a Notion task database through MCP. For Notion, obtain the database reference and confirm the actual fields for state, assignee, record links, and relevant flags.

## Integrate the answers

1. Locate the project's agentic team root or create `specs/agentic-team/` on first use. Register it in the specs index and soul. Create a shared `specs/README.md` under that root and link the [shared task rules](../../../library/agentic-team/task-relations.md) using the installed path relative to the new file.
2. Add or reuse `personalities/<role>/README.md` and its `specs/README.md`. Describe decision scope, inputs, and handoff in the profile. Put role-specific behaviors in its specs and link shared behavior. For developers include prompt capture of unhandled and deferred issues through a linked IDR and actionable follow-up.
3. Add the member to the team's roster. Link the profile, workflow, board, and task source. Update the workflow's pickup conditions and handoff using the agreed example. Reuse existing roles and boards when adding a second member.
4. For Markdown, create the selected folder and its task format if missing. For Notion, record the selected database and verified mapping. If unavailable, record the missing setup and report that the team cannot run yet.
5. Apply the shared task rules to the new work-related specs. Associate the authoring task and relevant FDRs. Rebase all links to the target project. Preserve unrelated content and prior decisions on repeat invocation.

## Optional named Kiro agent

When Kiro is selected, offer to expose the agreed role as a named agent. Ask which role and skills to expose unless already supplied. For each explicitly selected role, create or merge `.kiro/agents/<role>.json` using the installed Kiro version's schema. Set the name and description from the profile. Use the role profile as the `prompt` file URI, relative to the agent configuration directory. Link its shared guidance, role behaviors, workflow and handoff from that profile. Include explicit `skill://` resources for the selected skills. Match tools to the role's agreed authority and retain existing permission decisions. For example, a review-only role can use `"tools": ["read"]` on CLI v3. Verify the prompt path, role links and skill resources. If Kiro is available, select the agent and walk the agreed ticket. [Kiro agent configuration](https://kiro.dev/docs/custom-agents/configuration-reference/) · [Kiro agent skills](https://kiro.dev/docs/skills/)

Walk the example ticket from the source through pickup and handoff. Check that the member can find shared and role-specific behavior and follow the task/spec links both ways. Report what you created, reused, and verified. Distinguish a documented walkthrough from a live team run.
