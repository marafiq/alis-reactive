# Alis.Reactive.NativeWebComponents

## How do I use a builder in Razor?

Reference the AlisReactive.NativeWebComponents package and import the Alis.Reactive.NativeWebComponents.Components namespace in your views. Enable Alis.Reactive on the host and render the page's reactive plan after its controls.

Load the component script before the core script. On .NET 10 the package serves it at /_content/AlisReactive.NativeWebComponents/js/alis-reactive-native-web-components.js. On MVC 5 it is copied to Content/AlisReactive.NativeWebComponents/js/alis-reactive-native-web-components.js. Load both scripts after the controls have been parsed, for example using deferred scripts in the document head. The single component bundle registers the installed UI SDK catalog, the remote select window, the tree child loader and the event-work helper. The application supplies its styling.

## How do I compose a component?

Every catalog tag has a NativeWeb helper. Passing the plan and id registers the element for typed reactive access. A child overload returns encoded MVC content. The builder exposes its SSR attributes, its documented child parts and its native controls.

```cshtml
@(Html.NativeWebTree(plan, "directory", tree => tree.AriaLabel("Neighborhoods")
    .Item(item => item.Value("campus")
        .ItemLabel(label => label.Text("Cedar campus"))
        .Group(group => group.Css("pl-6")))
    .Child(Html.NativeWebTreeLoader(plan, "directory-loader")
        .From<BranchQuery>("/api/branches", query => query.Key))))
```

The endpoint returns an array of NativeWebTreeChild values. Each expanded branch gets its own Reactive HTTP request. UI SDK receives a promise immediately and expands the branch after its children arrive. For an event that provides waitUntil, its generated Work helper registers a promise before the event returns. Its Requested handler completes or fails the ticket after its work finishes.

Place Html.NativeWebToastWork inside Html.NativeWebToastRegion to report an operation through the SDK's toaster.promise. Begin takes the loading text and returns the toast id. In the HTTP success or error handler call Complete or Fail with that id and the message to display.

## Which model-bound and convenience helpers can I use?

| Razor helper | What the application supplies |
|---|---|
| Html.NativeWebSelect | The plan, a unique id, label, placeholder and optional disabled state. Supply string options through the typed Items property. |
| Html.NativeWebSelectFor | The plan, a string model member and label. Virtualize configures row height, viewport size and overscan. Pages binds a GET endpoint to typed query and offset members. |
| Html.NativeWebInputFor and Html.NativeWebTextAreaFor | The plan, a string model member, a label and optional fluent configuration. Both support reactive validation. |
| Html.NativeWebSwitch and Html.NativeWebToggle | The plan, a unique id and an accessible label. Bind the checked or pressed change event to the plan. |
| Html.NativeWebPagination | The plan, a unique id, a positive page count and a label. Bind PageChange to the application’s page selection. |

## How does a saved selection work?

The MVC model supplies the initial key. Pass its display text as selectedLabel when calling Pages. The server renders both before a list request. The endpoint returns NativeWebSelectPage with NativeWebSelectOption entries and HasMore. Each new query starts at offset zero. Additional pages use the number of accepted options. Confirming the field submits the selected key independently of the currently rendered rows.

## How do I regenerate an entry?

From the repository root run `node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts onboard tree`. Omit the name to run the installed catalog. The strict command refreshes source and both public API surfaces, builds the package and reports unresolved signatures. The package includes a per-entry report under `spec/NativeWebComponents/coverage` in the repository.
