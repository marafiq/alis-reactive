# Grid editing in the resident service queue

The service queue uses local row data, a text reference as primary key and the Grid's normal inline editor. Staff can schedule follow-ups, close duplicate requests, decide which requests are ready for dispatch, and preview or apply a handover. The receipt records how many requests are ready when the handover arrives. [Service queue](../../../tests/Alis.Reactive.Conformance.App/Care/Grid/LiveEditing.cshtml) · [Incoming handover](../../../tests/Alis.Reactive.Conformance.App/Care/Grid/ServiceRequestHandover.cshtml) · [Browser tests](../../../tests/Alis.Reactive.Conformance.PlaywrightTests/FusionComponents/FusionGrid/WhenStaffManageServiceExceptions.cs) · [Official inline editing guide](https://ej2.syncfusion.com/javascript/documentation/grid/editing/in-line-editing)

## Which operations reach the pinned Grid?

The paths below start at the live Grid. The declaration and implementation line numbers refer to `@syncfusion/ej2-grids` 33.1.47, `src/grid/base/grid.d.ts` and `src/grid/base/grid.js`. Each C# name links to the same public surface on MVC 5 and ASP.NET Core. [Declaration](../../../Alis.Reactive.Fusion/FusionComponents/FusionGrid/FusionGrid.cs) · [net48 manifest](../../../Alis.Reactive.Fusion/PublicAPI/net48/PublicAPI.Unshipped.txt) · [net10 manifest](../../../Alis.Reactive.Fusion/PublicAPI/net10.0/PublicAPI.Unshipped.txt)

| Vendor call | Declaration / implementation | C# signature exercised | Browser observation |
|---|---|---|---|
| addRecordAsync(data) | 3491 / 4785 | AddRecordAsync&lt;TRow&gt;(data) | Escort becomes the first request. |
| addRecordAsync(data, index) | 3491 / 4785 | AddRecordAsync&lt;TRow&gt;(data, index) | The pharmacy callback takes position two. The receipt counts five outstanding. M21.X18101. |
| deleteRecordAsync(field, data) | 3441 / 4642 | DeleteRecordAsync&lt;TRow&gt;(field, data) | Closing the duplicate leaves two outstanding. |
| deleteRecordAsync() | 3441 / 4642 | DeleteRecordAsync() | Closing the selected laundry request leaves the medication request alone. M21.X18102. |
| endEditAsync() | 3464 / 4715 | EndEditAsync() | Saving the inline decision files the new status. One request is ready for dispatch. M21.X18103. |
| updateRowAsync(index, data) | 3559 / 4918 | UpdateRowAsync&lt;TRow&gt;(index, data) | Pharmacy cover becomes the medication assignment. Its Ready status contributes to the dispatch count. M21.X18104. |
| setCellValueAsync(key, field, value, delay) | 2711 / 2825 | SetCellValueAsync(text key, text field, text value, delay) | The preview changes the medication status and preserves its owner. M21.X18105. |
| setRowDataAsync(key, rowData) | 2760 / 3023 | SetRowDataAsync&lt;TRow&gt;(text key, rowData) | The preview replaces the laundry row's label, owner and status. Its assignment on file still reads Housekeeping. M21.X18105. |
| batchUpdate(changes) | 4212 / 7004 | BatchUpdate&lt;TRow&gt;(RowChanges&lt;TRow&gt;) | Two records are already ready when the receipt reads the data. The grid displays the addition and replacement and removes the duplicate. M21.X18106. |
| batchAsyncUpdate(changes) | 4219 / 7013 | BatchAsyncUpdate&lt;TRow&gt;(RowChanges&lt;TRow&gt;) | Two calls return before the queue changes. The receipt counts zero ready. Both changes reach the rendered grid. M21.X18107. |

The first eight calls return a Promise. The two keyed setters update the display before the Promise settles and accept a delay measured in milliseconds. The editor calls resolve on vendor completion or cancellation in the branches at the implementation lines above. The dispatch count reads the actual grid view after the call. A resolved Promise alone cannot certify that an edit was saved.

Both batch methods return void. The second method merges changes by primary key and processes them on its own timer. The public arguments reference the package's hidden type alias at `src/grid/base/type.d.ts:39–43`. Its optional properties are `addedRecords`, `changedRecords` and `deletedRecords`, each a list of the app's row. The C# argument initializes each list to empty. The installed Grid fills an omitted collection with an empty list in `grid.js:7019` and `grid.js:7038`. The three JSON names and their independent effects are exercised together. [Pinned browser probe](probe-grid-live-editing.mjs)

The editable queue and the incoming handover have separate routes. Opening the handover starts a fresh Grid so an incoming batch has its own initial data and rendered rows. The editable queue offers Save decision while the inline editor is active. A request that has already closed has no update position. The queue checks its live primary-key index before assigning cover or closing the duplicate, and checks the selection before deleting it. The fixed follow-up references and handover can each be submitted once per page.

## Which forms still need proof?

- The typed page exercises text primary keys, a text cell and a zero delay. The direct vendor probe also exercises numeric keys and a positive delay argument on the row setter. Numeric keys, numeric/boolean/date/null cell values, and the positive-delay row signature still need typed conformance cases.
- The declaration requires the fourth cell-setter argument even though its JSDoc describes it as optional. The row setter's declaration allows omission of the row. The installed grid passes that value to the renderer. No typed row-without-data form is claimed.
- Opening add mode without row data, deleting with a field alone, deleting multiple explicit records, and remote, cancellation, validation-failure or rejection paths are outside the exercised CRUD signatures. The pinned implementation also accepts forms under its weak Object parameter that the typed single-record lane does not establish.
- Both batches were exercised on a freshly rendered local grid. In a separate experiment a batch following a sequence of programmatic adds, deletes, an update and keyed display edits changed the local data while the rendered table retained the prior rows. That sequence has no verified completion guarantee in this record. The delayed batch tests wait for the rendered result.

To replay the exact input and return observations after installing the locked npm packages, use the pinned Playwright package from the browser test build.

```bash
. scripts/toolchain-env.sh
PLAYWRIGHT_PACKAGE="$PWD/tests/Alis.Reactive.Conformance.PlaywrightTests/bin/Release/net10.0/.playwright/package" node spec/FusionComponents/audit/probe-grid-live-editing.mjs
scripts/playwright.sh --screen grid-live-editing
```
