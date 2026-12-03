# The component bench

The conformance app's own standard is `tests/Alis.Reactive.Conformance.App/CLAUDE.md`; this is its bench's.

- `tests/Alis.Reactive.Conformance.App/Bench/` holds the component bench, a folder for each family of cells of
  `spec/Reference/native.json` (`Properties/` the first; `Poc15/` holds a controller for each member the event.poc15
  cells reach; a page reaches another family's endpoint by its constant of `BenchEndpoints` alone, as `Lanes/` loads
  the card): a controller with an action for each cell's page, and for each endpoint of the test app its cells call,
  named in `BenchEndpoints` of the world contract (`Http/HttpCellsController.cs`), a plugin of the bench a cell calls
  beside the cell that calls it (`Sources/PageLog.cs`), the page's model, the app events its buttons raise, declared
  as static members, and a view for each cell, named for it. A page starts its component from what its world holds, so
  one page serves a cell and its opposite case. A cell that holds a Native input binds it to a member of the page's
  model through `Html.InputField`, with the label a person finds it by (`Sources/SourceConditionRight.cshtml`). A cell
  that sends a container's inputs renders it as a block, `Html.BeginRequestContainer`, ended by `using`, with the
  pipeline that sends it inside the block (`Http/HttpBesideHidden.cshtml`); the conformance component bound to a
  member is rendered by its second render helper, for a field
  (`../Components/ConformanceComponent/ConformanceComponentHtml.cs`). `Vendors/` holds the pages of module 12's
  feature tests, each on the conformance declaration that holds its vendor kind; each of those declarations has its
  render helper beside it (`../Components/ConformanceStore/ConformanceStoreHtml.cs`). `Declarations/`, `Plugins/` and
  `Execution/` hold the pages of the bench's other feature tests, a folder a module; a page whose plugins are scripts
  takes its own folder's scripted layout, `Plugins/_ScriptedLayout.cshtml` the first, since each folder here and under
  `../Care/` is a slice of its own (ALIS010), and the layout links the conformance script, then the scripts the page
  names, then the framework's. A page's plugin script sits beside the page, a TypeScript file named as its address
  names it (`Plugins/visitor-desk.ts`, at the address `DeskScripts` gives it), imports nothing, and provides its
  plugins on `window.__alisPlugins`; `build.mjs` bundles each into the app's wwwroot, at its path in lower case, where
  git ignores it. `Schema/` holds the bench's page of module 14, two plans that handle one element's events.
  `Validation/` holds the validation cells: their forms, their validators (`Validation/ValidationRules.cs`; a request
  names its validator by `Validate<TValidator>()`) and the form endpoints, which answer what they bound.
  `../AppHost.cs` registers each validator a page's request names, an endpoint resolves or a promise of the condensed
  default checks, one `Add` each, and no other, since a registered validator gives its model the condensed default
  (D16.2); a model has one validator, so the condition cell's form is a model of its own, `StrictConformanceForm`,
  posted to its own endpoint; a page groups each field it checks in a fieldset or a region that names it, the scope a
  test reads its message in.
