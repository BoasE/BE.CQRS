# Link project specs and tasks

A Feature Definition Record (FDR) describes a desired system state or behavior. It tells a reader who benefits, under what conditions, and how to recognize success. An agent should be able to recover feature intent after the original tickets close.

A task is a call to action. Name the work with a verb, bound its scope, and say how the worker knows it is complete. Keep assignment, progress, and handoff in the task source.

For example, “Exported rows match the active filter” is feature intent. “Apply the filter to CSV exports” and “Check exports with an empty filter” are tasks for that feature. A single test task might also verify a second FDR about access permissions. Several requests can reveal one feature, and a feature can generate several tasks.

## During work

1. On task creation or pickup, find the FDRs whose intent the work introduces, changes, restores, or verifies. Read their acceptance criteria. Link every applicable FDR on the task.
2. When a request reveals meaningful new behavior, create or refine the FDR. Routine chores and standalone bugs can proceed without a feature link.
3. When creating an FDR, IDR, or other work-related spec, associate the originating or delivery task. If none covers the work, create a task in the team's source. Link both ways using stable task and record references. Keep multiple links when several tasks or specs contribute.
4. For a deferred code issue, search the source by IDR and affected behavior. Reuse an existing follow-up or create one with the next action and completion check. Link the originating task and affected FDRs. A completed discovery task alone cannot track outstanding repair work.
5. Before handoff, check that each reference resolves to the intended record. Closing a task records completed work. Change an FDR when intent changes and resolve an IDR after checking the fix.

## Task source and recovery

A team run requires a configured, accessible task source. Use a dedicated Markdown folder by default, or a team-selected Notion task database through MCP. Read the team's source definition before selecting or creating work.

If a write is unavailable or only one side succeeds, preserve the finding and mark the missing relation **Pending task link** in the spec. Record the intended task, source, and any known reference. Tell the user what remains. When access returns, search for the task first, complete the links, verify both ends, and clear the pending marker. For a preview, describe the proposed records and links without writing them.

## Basis

NASA's requirements checklist separates product behavior from work assignments and asks authors to make requirements verifiable and traceable. [NASA Systems Engineering Handbook, Appendix C](https://www.nasa.gov/reference/appendix-c-how-to-write-a-good-requirement/)

The Scrum Guide distinguishes a future product state from the team's evolving plan to deliver it. BE.AI applies this distinction at feature level through FDRs and linked tasks. [Scrum Guide, Product Backlog and Sprint Backlog](https://scrumguides.org/scrum-guide.html#product-backlog)
