Authors: when shortening a record, compare its material claims before and after the edit.

# Examples of editorial revisions

These are illustrative excerpts from hypothetical projects.

## FDR — Export the filtered list

**Before.** The export operation enables users to obtain rows matching the active filters. The export should preserve the current ordering, including when a filter is active. When the filtered set has no rows, disable the export action.

**After.** Users can export the filtered list in its displayed order.

| When | Then |
| --- | --- |
| The user exports a filtered list with matching rows | The export contains those rows in the displayed order. |
| The filtered list has no matching rows | The export action is disabled. |

**Check.** The rows, order and empty-list outcome are all present. A revision that offers an empty file changes the last behavior.

## ADR — Keep exports in a background job

**Before.** Generate exports asynchronously because users need to keep working while exports run. Synchronous requests require users to wait. Background execution means users need a place to find completed exports.

**After.** Generate exports in a background job so users can keep working. Synchronous requests make users wait. A background job requires a way to find completed exports.

**Check.** The choice, reason, rejected option and cost each remain visible. A new promise to email the completed export needs a source and a material amendment.
