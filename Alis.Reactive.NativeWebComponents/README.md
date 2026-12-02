# Alis.Reactive.NativeWebComponents

## How do I use a builder in Razor?

Reference the AlisReactive.NativeWebComponents package and import the Alis.Reactive.NativeWebComponents.Components namespace in your views. Enable Alis.Reactive on the host and render the page's reactive plan after its controls.

Load the component script before the core script. On .NET 10 the package serves it at /_content/AlisReactive.NativeWebComponents/js/alis-reactive-native-web-components.js. On MVC 5 it is copied to Content/AlisReactive.NativeWebComponents/js/alis-reactive-native-web-components.js. Load both scripts after the controls have been parsed, for example using deferred scripts in the document head. The component bundle registers the six supported UI SDK elements and the remote select's option window. The application supplies its styling.

## Which calls can I use?

| Razor helper | What the application supplies |
|---|---|
| Html.NativeWebSelect | The plan, a unique id, label, placeholder and optional disabled state. Supply string options through the typed Items property. |
| Html.NativeWebSelectFor | The plan, a string model member and label. Virtualize configures row height, viewport size and overscan. Pages binds a GET endpoint to typed query and offset members. |
| Html.NativeWebInputFor and Html.NativeWebTextAreaFor | The plan, a string model member, a label and optional fluent configuration. Both support reactive validation. |
| Html.NativeWebSwitch and Html.NativeWebToggle | The plan, a unique id and an accessible label. Bind the checked or pressed change event to the plan. |
| Html.NativeWebPagination | The plan, a unique id, a positive page count and a label. Bind PageChange to the application’s page selection. |

## How does a saved selection work?

The MVC model supplies the initial key. Pass its display text as selectedLabel when calling Pages. The server renders both before a list request. The endpoint returns NativeWebSelectPage with NativeWebSelectOption entries and HasMore. Each new query starts at offset zero. Additional pages use the number of accepted options. Confirming the field submits the selected key independently of the currently rendered rows.
