# Native web components

The owner, 2026-12-02: build Alis.Reactive.NativeWebComponents as the production component library and give its builders a distinct prefix. This package ships as AlisReactive.NativeWebComponents.

A view uses Html.NativeWebSelect for a named string-option select and Html.NativeWebSelectFor for a model-bound remote select. The other verified controls use the same NativeWeb prefix. An input binds through MVC's field expression and renders its validation field through Alis.Reactive.

The component library is a consumer on both MVC hosts. The vendor package names, custom element tags, public members and events come from the installed npm lock. The tool validates the recipe before emitting a component. Each component owns one generated declaration and the render helpers its Razor callers need. The package includes the browser entries that register those elements.

The remote select renders its initial key and display text before any HTTP request. The option window requests its next range through Alis.Reactive. A query replaces the prior request under HandlerPolicy.Replace. The row window retains the committed key when the resident falls outside the loaded page. Execution/Lanes.tla supplies the replacement ordering. The application supplies the endpoint and its query members.

The first recipes cover the existing experiment's input, textarea, select, switch, toggle and pagination scenarios. Inventory enumerates the installed catalog, including parts. A recipe establishes only the member contracts and builder behavior it declares. A missing recipe or changed signature refuses generation for that slice.

Each slice records the hashes of its generated C# files. A catalog write retires files from a removed recipe after checking their content against that record. Check reports obsolete outputs without writing. Handwritten files live beside the generated directory.
