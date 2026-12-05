# How does the visit register query the Grid?

Open `/care/grid/query-tools` on the net10 conformance app. The coordinator sorts individual bookings, reviews nursing minutes across pages, and switches between a staffing breakdown by ward and service, ward totals, and individual visits. The register uses an ungrouped local array for workload calculations. The staffing breakdown uses a separate grouped view of the same visits. [View](../../../tests/Alis.Reactive.Conformance.App/Care/Grid/ServiceVisitRegister.cshtml) · [Browser cases](../../../tests/Alis.Reactive.Conformance.PlaywrightTests/FusionComponents/FusionGrid/WhenStaffReviewTheVisitRegister.cs)

## Which public signatures does this page exercise?

The source lines below refer to `@syncfusion/ej2-grids` 33.1.47, `src/grid/base/grid.d.ts` and its adjacent `grid.js`. Each C# declaration is on `FusionGrid` in both shipped hosts. [Declarations](../../../Alis.Reactive.Fusion/FusionComponents/FusionGrid/FusionGrid.cs) · [net10 API](../../../Alis.Reactive.Fusion/PublicAPI/net10.0/PublicAPI.Unshipped.txt) · [net48 API](../../../Alis.Reactive.Fusion/PublicAPI/net48/PublicAPI.Unshipped.txt)

| EJ2 method and lines in the declaration / implementation | Typed call on the visit register | Observable result |
|---|---|---|
| `clearSortingAsync()` 3273 / 4394 | `ClearSortingAsync()` after sorting by resident | The sorted page starts with Ada Park. Restoring booking order makes Rosa Velasquez first on the page and in the handoff. M21.X18201. |
| `filterByColumnAsync(field, operator, value)` 3321 / 4466 | `FilterByColumnAsync` with a typed text field, `Equal` and a scalar string | The next read identifies Ada Park as the first nursing visit. Two visits are visible on page one and three qualify across pages. M21.X18202. |
| `clearFilteringAsync()` 3341 / 4496 | `ClearFilteringAsync()` with the fields argument omitted | The first booking returns and the handoff reports all five visits. M21.X18202. |
| `getFilteredRecords()` 4090 / 6649 | `GetFilteredLocalRecords<RegisterVisit>()` with a local, ungrouped row array | Three matching visits total 105 minutes. With the filter cleared EJ2 returns an empty list and the register shows the total across services. M21.X18202. |
| `groupColumnAsync(field)` 3891 / 6273 | `GroupColumnAsync` on the ward and then the service | The grouped handoff starts with Ada Park. Cedar shows two service groups, including two nursing visits. M21.X18203. |
| `ungroupColumnAsync(field)` 3945 / 6360 | `UngroupColumnAsync` on the service field | The Service column reappears, the next visit is Noah Bell and Cedar now counts its three visits. In `@syncfusion/ej2-data` 33.1.45, `src/util.js:258` sets the count of a group to the number of immediate children. M21.X18203. |
| `clearGroupingAsync()` 3924 / 6329 | `ClearGroupingAsync()` with an active ward grouping | Both the Ward and Service columns are visible and Rosa Velasquez is first again. M21.X18203. |

All six async calls return `Promise<void>`. In `grid.js:4267–4296`, EJ2 observes the completion or cancellation of the matching request type. An absent module resolves immediately. For example, with a filtering module present but no active filters, `actions/filter.js:762–765` skips its refresh, so the no-argument clear has no matching completion from that call. The page exercises changes to active sorts, filters and groups. The XML docs likewise identify the state from which each operation applies. [Official Grid API](https://ej2.syncfusion.com/documentation/api/grid/index-default) · [Official filtering examples](https://ej2.syncfusion.com/aspnetcore/documentation/grid/filtering/filtering)

## What did the planted faults change?

Each substitution of a synchronous Grid method for its awaited counterpart failed the named handoff. Reading current-view records in place of the filtered result also failed against the three qualifying visits. The observations below came from the net10 browser cases on the register.

| Planted call | What staff saw with the defect | What the promise requires |
|---|---|---|
| Synchronous clear sorting | Ada Park still led the handoff. | Rosa Velasquez leads in booking order. |
| Synchronous filter | Rosa Velasquez led the nursing handoff. | Ada Park is the first nursing visit. |
| Current page in place of all filtered records | Two nursing visits, 75 minutes. | Three nursing visits, 105 minutes. |
| Synchronous clear filtering | The restored handoff still named Ada Park. | Rosa Velasquez is first across all services. |
| Synchronous group | The grouped handoff still named Rosa Velasquez. | Ada Park is first by ward and service. |
| Synchronous ungroup | The ward-only handoff still named Ada Park. | Noah Bell is first by ward. |
| Synchronous clear grouping | The first resident in the handoff was empty. | Rosa Velasquez leads the individual bookings. |

## Which signatures remain open?

- `clearFilteringAsync(fields)` accepts one array of field names, including a one-field array. Clearing a subset must preserve the other filters. The core converts a top-level `Field` argument into its member name, while literal collections go through the ordinary serializer. A typed list of column-name arguments needs a verified encoding. [Field encoding](../../../Alis.Reactive/Declarations/Field.cs) · [Argument encoding](../../../Alis.Reactive/ValuesAndSources/Arg.cs)
- `filterByColumnAsync` also declares numeric, Date, boolean, null and array values, followed by optional predicate, matchCase, ignoreAccent, actualFilterValue and actualOperator. This page exercises scalar text with equality and omits all five optional arguments. It provides no evidence for other value shapes, operators, predicate combinations, accent/case rules or foreign-key metadata.
- `getFilteredRecords` executes an active remote DataManager query through `getData`, whose result returns through a Promise. An unfiltered remote source returns the immediate empty array. Grouping is incorporated by `actions/data.js:77–104` and can return group objects. The local ungrouped row projection has no coverage claim for remote results, grouped results, search-only queries or a locally configured DataManager.
- The call coverage above uses successful state changes. Cancellation, action failure, no-change calls, concurrent operations on the same request type, missing modules and server-backed completion remain separate vendor paths.
