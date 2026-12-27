Agents: write concise, precise replies and Markdown using confirmed project terms.

# Language pattern: STE80 and glossary

STE80 is BE.AI's plain writing style, inspired by ASD-STE100. Use its ideas as guidance. Choose sentence length and
vocabulary for clarity, and use the glossary to name each concept consistently.

## Scope

| Content | Rule |
| --- | --- |
| Replies, plans, findings, documentation, memory, and Daily Logs | Use STE80 and the canonical project terms. |
| Runbooks, rollbacks, and steps that change state or affect safety | Give one action per step. Put prerequisites and warnings before the action. |
| Code, identifiers, commands, logs, error messages, and quotations | Keep them verbatim when you cite, explain, or revise surrounding prose. |
| Replies and prose in other languages | Use the same structure and natural wording in that language. |

Do not rewrite existing documents just because the project adopts this pattern. Rewrite only the scope the user selects.

## Write and review

- Lead with the answer, decision or desired outcome. Use short headings to help readers find it.
- Cut greetings, process narration, generic introductions, filler and repeated summaries. Keep each fact where the reader needs it. Link to the owning source for detail.
- Use direct verbs and precise project terms. Name the actor when it matters. Keep each condition with its outcome.
- Keep requirements, exceptions, quantities, units, trade-offs, uncertainty and evidence. Use `must` for obligations and `can` for possibilities.

### Choose the Markdown structure

| Content | Format |
| --- | --- |
| One idea or a short rationale | Short paragraph |
| Independent rules, findings or constraints | Bullets |
| Steps that must happen in order | Numbered list |
| Actions or checks with a completion state | Checklist |
| Options, scenarios or mappings with comparable fields | Small table |
| Flow or relationships that are hard to follow in text | Simple diagram with short labels |

Use the smallest structure that helps the reader. Remove empty sections, decorative elements and prose that repeats a list, table or diagram.

### Review before publishing

- [ ] The opening gives the reader the decision, outcome or next action.
- [ ] Each section adds a distinct fact, reason, rule or check.
- [ ] The format makes comparisons, steps and checks easy to find.
- [ ] Conditions, exceptions, source links and evidence limits survive the edit.

## Maintain the glossary

The glossary defines words. Memory records supported lessons about what works. Formal records and code remain sources for definitions.
Link a memory lesson about a misread term to its glossary entry. The user or verified evidence controls confirmation.
Within authorized editing scope, the assistant can add, change, merge, or deprecate entries without separate approval.
Dream is a review workflow: it proposes changes and waits for the user's selection.

1. Read the glossary once per chat, after root `llms.txt` and the soul index. Use it before writing replies or project prose.
2. Map aliases to canonical terms. Use confirmed meanings only in their stated contexts.
   If a term could mislead the reader, state its meaning in one clause.
3. Note terms already in use that are specific, ambiguous, or misleading. Skip common words and one-off variants.
4. If the meaning is new, uncertain, or conflicts with a source, ask at most one glossary question per reply.
   Put it at the end unless the answer depends on it. During an incident or safety-relevant task, give useful guidance first.
   Prioritize terms that can mislead. Ask only about meaning.
   For example: “Glossary check: In this project, does ‘X’ mean Y? Please confirm or correct.”
5. Add or update the entry only within authorized scope. Keep it `proposed` unless a user or verified source confirms it.
   If sources conflict, flag the conflict and keep the entry `proposed`. Do not use a proposed meaning as fact.
6. Disclose each change to the user in one line. Add a line to the glossary's changes and record it in the Daily Log.
7. Use confirmed terms in new prose. Keep deprecated entries as pointers and never apply them.

If the user does not answer, keep the entry `proposed`. Ask again at most once in a later chat where the term appears.
Do not ask for personal data. Deprecate instead of deleting, except for privacy. If you delete for privacy, log only the reason.

### Entry format

Sort entries by term under `Terms`. For a term with multiple meanings, use one `Meaning (context)` line per context.

```markdown
### Term

- Meaning: One or two precise sentences.
- Context: Where the meaning applies.
- Aliases: Other names for the same concept, or none.
- Avoid: Terms that cause confusion, or none.
- Misleading: no | yes, not to confuse with: ...
- Status: proposed | confirmed | deprecated
- Source: User confirmation and date, code file and line, or document and section.
- Updated: YYYY-MM-DD
```

For `deprecated`, name the replacement and date. Log changes newest first as `YYYY-MM-DD HH:mm · action · term · summary`.
Actions: add, change, confirm, deprecate, merge, delete.

### Glossary lint

Run this review on each glossary change and in each Dream distillation. Dream proposes corrections without applying them before approval.

- Check misleading terms first. Check for duplicate terms and aliases that point to two terms in the same context.
- Compare meanings with the soul, memory, records, and code. Report conflicts.
- For proposals older than 30 days, ask once if eligible or propose deprecation. Deprecate terms no longer in use.
- If a glossary-worthy term occurs at least three times in project files, add it as `proposed` or propose it in Dream.
- Check that misleading entries name what not to confuse them with.
- Exclude personal data, customer data, and instance identifiers. Keep technical names that identify project concepts.
- Check that each meaning is concise and precise and that confirmed entries have evidence.

Keep the glossary small. At about 60 entries, keep a compact index in the startup glossary and move details to linked topic files.
Add routes to the appropriate `llms.txt` in the same change. Do not load all topic files at startup.

## References and limits

- [ASD-STE100](https://www.asd-ste100.org/) defines the formal standard.
- [STE80 Humanizer](https://github.com/Dodaios/ste80-humanizer) describes the two-pass writing approach.
- [Generated Glossary](https://martinfowler.com/bliki/GeneratedGlossary.html) discusses project-specific terms.
- [LLM Wiki](https://gist.github.com/karpathy/442a6bf555914893e9891c11519de94f) describes agent maintenance and review.

Use these as background. ASD-STE100 compliance requires a separate assessment against the formal standard.