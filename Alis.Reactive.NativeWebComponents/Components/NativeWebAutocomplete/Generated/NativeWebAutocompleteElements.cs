using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Suggest text while someone types, without limiting what they can enter.</summary>
public sealed partial class NativeWebAutocomplete : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>What screen readers hear after typing pauses, when no `AutocompleteStatus` is rendered. Return null for nothing.</summary>
    public Callback<ListAnnouncementObject, string?> Announcement => Callback<ListAnnouncementObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the suggestions are open. `setOpen()`: Opens or closes the suggestions. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the suggestions, and resolves once they close, with why and how. Resolves exactly once and never rejects: on the next close, when `signal` aborts, or with reason `"unmount"`. `close()`: Closes the suggestions. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the suggestions when they're closed, and closes them when they're open. Returns false when the change was canceled. `getValue()`: The text. `setValue()`: Changes the text, which filters the suggestions. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field. Returns false when the change was canceled or nothing changed. `getHighlighted()`: The value of the highlighted suggestion, or null when none is. `highlight()`: Highlights the suggestion with this value in the open list, scrolled into view, or none with null. Returns false when the suggestions are closed, or no enabled suggestion has the value. `focus()`: Moves focus to the field.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the suggestions are open. `setOpen()`: Opens or closes the suggestions. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the suggestions, and resolves once they close, with why and how. Resolves exactly once and never rejects: on the next close, when `signal` aborts, or with reason `"unmount"`. `close()`: Closes the suggestions. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the suggestions when they're closed, and closes them when they're open. Returns false when the change was canceled. `getValue()`: The text. `setValue()`: Changes the text, which filters the suggestions. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field. Returns false when the change was canceled or nothing changed. `getHighlighted()`: The value of the highlighted suggestion, or null when none is. `highlight()`: Highlights the suggestion with this value in the open list, scrolled into view, or none with null. Returns false when the suggestions are closed, or no enabled suggestion has the value. `focus()`: Moves focus to the field.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether the first suggestion is highlighted while typing, so Enter chooses it.</summary>
    public Property<bool> AutoHighlight => Property<bool>(name: "autoHighlight");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes, reads and sets the autocomplete from anywhere. Create one with `createAutocompleteController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes, reads and sets the autocomplete from anywhere. Create one with `createAutocompleteController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the suggestions start open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>The text at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Disables the field like a native input: it can't be focused or changed, and its text isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>Suggestions shown instead of `items` while the field is empty, like recent searches, with `openOnFocus`. Groups work, like `{ type: "group", label: "Recent", items }`. Needs `items`.</summary>
    public Property<ListDataList?> EmptyItems => Property<ListDataList?>(name: "emptyItems", optional: true);

    /// <summary>How typing narrows the suggestions: `"contains"`, `"startsWith"`, `"fuzzy"`, a function of the item and the text, or `false` to keep every one, for results a server already filtered.</summary>
    public Property<bool?> FilterBoolean => Property<bool?>(name: "filter", optional: true);

    /// <summary>How typing narrows the suggestions: `"contains"`, `"startsWith"`, `"fuzzy"`, a function of the item and the text, or `false` to keep every one, for results a server already filtered.</summary>
    public Property<FilterChoice?> FilterAsChoice => Property<FilterChoice?>(name: "filter", optional: true);

    /// <summary>How typing narrows the suggestions: `"contains"`, `"startsWith"`, `"fuzzy"`, a function of the item and the text, or `false` to keep every one, for results a server already filtered.</summary>
    public Callback<FilterCallbackArguments, NativeWebChoice<double, bool>> FilterCallback => Callback<FilterCallbackArguments, NativeWebChoice<double, bool>>(name: "filter", optional: true);

    /// <summary>The id of a form to belong to, when the field isn't inside that form.</summary>
    public Property<string?> Form => Property<string?>(name: "form");

    /// <summary>Whether typing completes the text with the first suggestion that starts with it, with the rest selected after the caret: ArrowRight or End accepts it, Backspace and Escape take it back out, and arrow keys fill in the suggestion they highlight.</summary>
    public Property<bool> InlineComplete => Property<bool>(name: "inlineComplete");

    /// <summary>The suggestions as data. Renders the list for you.</summary>
    public Property<ListDataList?> Items => Property<ListDataList?>(name: "items", optional: true);

    /// <summary>Whether arrow keys wrap from the last suggestion to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>`false`: the page stays usable while the suggestions are open. `"pointer"`: an outside press only closes them. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>The name the text submits under.</summary>
    public Property<string?> Name => Property<string?>(name: "name");

    /// <summary>Whether the suggestions are open. Pass it to control them.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>Whether the suggestions open when the field gets focus, like recent searches, even before anything is typed.</summary>
    public Property<bool> OpenOnFocus => Property<bool>(name: "openOnFocus");

    /// <summary>How the suggestions present. `"sheet"` slides them up from the bottom of the screen with the field in its header, where they can be swiped away, and `"auto"` does that on small touch screens. A tap that opens a sheet leaves the keyboard closed until the field in the header is tapped. Decided each time they open; the server renders `"popover"` for `"auto"`.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>Keeps the field focusable and its text submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Blocks form submission while the field is empty, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Whether results are loading or failed, for the empty and status parts. Sets `aria-busy` on the list while loading.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>Whether choosing a suggestion submits, like a search box: `submit` runs, then the form submits.</summary>
    public Property<bool> SubmitOnSelect => Property<bool>(name: "submitOnSelect");

    /// <summary>The text.</summary>
    public Property<string> Value => Property<string>(name: "value");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the highlight moves, with the suggestion's index among the visible ones, so a virtualized list can scroll to it.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when the highlight or scrolling reaches the last suggestion, so the next page can load, like `createAsyncOptions`'s `loadMore`. Not again for the same suggestions, unless the last load failed.</summary>
    public Event<LoadMoreEventArgs> LoadMore => Event<LoadMoreEventArgs>("loadmore");

    /// <summary>Runs when the suggestions want to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the suggestions have finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs with the text when Enter is pressed with no suggestion highlighted, or after choosing one with `submitOnSelect`. The surrounding form submits next, unless the event's `preventDefault()` is called.</summary>
    public Event<SubmitEventArgs> Submit => Event<SubmitEventArgs>("submit");

    /// <summary>Runs when the text wants to change: typing, choosing a suggestion, a Clear part, a form reset or a controller. `event.preventDefault()` keeps it as it was.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for AnnouncementChangeType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnnouncementChangeTypeChoice>))]
    public enum AnnouncementChangeTypeChoice
    {
        /// <summary>removed</summary>
        [JsonStringEnumMemberName("removed")]
        Removed,

        /// <summary>results</summary>
        [JsonStringEnumMemberName("results")]
        Results,
    }

    /// <summary>The ListAnnouncement object.</summary>
    public sealed class ListAnnouncementObject : JsObject
    {
        /// <summary>Accesses type.</summary>
        public Property<AnnouncementChangeTypeChoice> Type => Property<AnnouncementChangeTypeChoice>(name: "type");

        /// <summary>How many items match.</summary>
        public Property<double> Count => Property<double>(name: "count", optional: true);

        /// <summary>The text they match.</summary>
        public Property<string> Query => Property<string>(name: "query", optional: true);

        /// <summary>Whether results are still loading.</summary>
        public Property<bool> Loading => Property<bool>(name: "loading", optional: true);

        /// <summary>The label of the value that was removed.</summary>
        public Property<string> Label => Property<string>(name: "label", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetOpenOptionsReasonChoice>))]
    public enum ApiSetOpenOptionsReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-focus</summary>
        [JsonStringEnumMemberName("trigger-focus")]
        TriggerFocus,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The Event object.</summary>
    public sealed class EventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The AutocompleteChangeOptions&lt;AutocompleteOpenChangeReason&gt; object.</summary>
    public sealed class AutocompleteChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultReasonChoice>))]
    public enum ApiOpenResultReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-focus</summary>
        [JsonStringEnumMemberName("trigger-focus")]
        TriggerFocus,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>unmount</summary>
        [JsonStringEnumMemberName("unmount")]
        Unmount,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultSourceChoice>))]
    public enum ApiOpenResultSourceChoice
    {
        /// <summary>agent</summary>
        [JsonStringEnumMemberName("agent")]
        Agent,

        /// <summary>keyboard</summary>
        [JsonStringEnumMemberName("keyboard")]
        Keyboard,

        /// <summary>mouse</summary>
        [JsonStringEnumMemberName("mouse")]
        Mouse,

        /// <summary>pen</summary>
        [JsonStringEnumMemberName("pen")]
        Pen,

        /// <summary>programmatic</summary>
        [JsonStringEnumMemberName("programmatic")]
        Programmatic,

        /// <summary>touch</summary>
        [JsonStringEnumMemberName("touch")]
        Touch,

        /// <summary>virtual</summary>
        [JsonStringEnumMemberName("virtual")]
        Virtual,
    }

    /// <summary>The PopupResult&lt;AutocompleteOpenChangeReason, never&gt; object.</summary>
    public sealed class PopupResultObject : JsObject
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        public Property<ApiOpenResultReasonChoice> Reason => Property<ApiOpenResultReasonChoice>(name: "reason");

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");
    }

    /// <summary>The AbortSignal object.</summary>
    public sealed class AbortSignalObject : JsObject
    {

    }

    /// <summary>The AutocompleteChangeOptions&lt;AutocompleteOpenChangeReason&gt; &amp; { signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsReasonEventSignalObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Closes the suggestions, with reason `"imperative"`, when it aborts. An already aborted signal never opens them.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the suggestions, with reason `"imperative"`, when it aborts. An already aborted signal never opens them.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>clear-press</summary>
        [JsonStringEnumMemberName("clear-press")]
        ClearPress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,
    }

    /// <summary>The AutocompleteChangeOptions&lt;AutocompleteValueChangeReason&gt; object.</summary>
    public sealed class AutocompleteChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { isOpen: () =&gt; boolean; setOpen: (open: boolean, options?: AutocompleteChangeOptions&lt;AutocompleteOpenChangeReason&gt; | undefined) =&gt; boolean; ... 8 more ...; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Whether the suggestions are open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the suggestions.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the suggestions.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<AutocompleteChangeOptionsObject> @options) => Method<bool>([@open, (Arg<AutocompleteChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the suggestions, and resolves once they close, with why and how. Resolves exactly once</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the suggestions, and resolves once they close, with why and how. Resolves exactly once</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the suggestions. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the suggestions. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<AutocompleteChangeOptionsObject> @options) => Method<bool>([(Arg<AutocompleteChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens the suggestions when they're closed, and closes them when they're open.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the suggestions when they're closed, and closes them when they're open.</summary>
        public MethodResult<bool> Toggle(TypedSource<AutocompleteChangeOptionsObject> @options) => Method<bool>([(Arg<AutocompleteChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The text.</summary>
        public MethodResult<string> GetValue() => Method<string>(name: "getValue");

        /// <summary>Changes the text, which filters the suggestions.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Changes the text, which filters the suggestions.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value, TypedSource<AutocompleteChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<AutocompleteChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>Empties the field. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Empties the field. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> Clear(TypedSource<AutocompleteChangeOptionsObjectType> @options) => Method<bool>([(Arg<AutocompleteChangeOptionsObjectType>)@options], name: "clear");

        /// <summary>The value of the highlighted suggestion, or null when none is.</summary>
        public MethodResult<string?> GetHighlighted() => Method<string?>(name: "getHighlighted");

        /// <summary>Highlights the suggestion with this value in the open list, scrolled into view, or none with null.</summary>
        public MethodResult<bool> Highlight(Arg<string?> @value) => Method<bool>([@value], name: "highlight");

        /// <summary>Moves focus to the field.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The Element | DocumentFragment object.</summary>
    public sealed class ContainerObject : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id", optional: true);

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName", optional: true);

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute", optional: true);

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute", optional: true);
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListItemData
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        [JsonPropertyName("keywords")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? Keywords { get; init; }

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }
    }

    /// <summary>The values UI SDK accepts for EmptyItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EmptyItemsEntryValueTypeChoice>))]
    public enum EmptyItemsEntryValueTypeChoice
    {
        /// <summary>separator</summary>
        [JsonStringEnumMemberName("separator")]
        Separator,
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListSeparatorData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EmptyItemsEntryValueTypeChoice Type { get; init; }
    }

    /// <summary>The values UI SDK accepts for EmptyItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EmptyItemsEntryValueTypeChoiceType>))]
    public enum EmptyItemsEntryValueTypeChoiceType
    {
        /// <summary>group</summary>
        [JsonStringEnumMemberName("group")]
        Group,
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListGroupData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EmptyItemsEntryValueTypeChoiceType Type { get; init; }

        /// <summary>The group's heading, which names it.</summary>
        [JsonPropertyName("label")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Label { get; init; }

        /// <summary>items</summary>
        [JsonPropertyName("items")]
        public required NativeWebChoice<string, ListItemData>[] Items { get; init; }
    }

    /// <summary>Items accepted by ListData.</summary>
    public sealed class ListDataList : System.Collections.Generic.List<NativeWebChoice<string, NativeWebChoice<ListItemData, NativeWebChoice<ListSeparatorData, ListGroupData>>>>
    {
    }

    /// <summary>The values UI SDK accepts for Filter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FilterChoice>))]
    public enum FilterChoice
    {
        /// <summary>contains</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>fuzzy</summary>
        [JsonStringEnumMemberName("fuzzy")]
        Fuzzy,

        /// <summary>startsWith</summary>
        [JsonStringEnumMemberName("startsWith")]
        StartsWith,
    }

    /// <summary>The ListItem&lt;string&gt; object.</summary>
    public sealed class ListItemObject : JsObject
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        public Property<string[]?> Keywords => Property<string[]?>(name: "keywords", optional: true);

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        public Property<bool?> Disabled => Property<bool?>(name: "disabled", optional: true);
    }

    /// <summary>Arguments passed to filter.</summary>
    public sealed class FilterCallbackArguments : JsObject
    {
        /// <summary>item</summary>
        public ReadOnly<ListItemObject> Item => Argument<ListItemObject>(0);

        /// <summary>query</summary>
        public ReadOnly<string> Query => Argument<string>(1);
    }

    /// <summary>The values UI SDK accepts for Modal.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModalChoice>))]
    public enum ModalChoice
    {
        /// <summary>pointer</summary>
        [JsonStringEnumMemberName("pointer")]
        Pointer,
    }

    /// <summary>The values UI SDK accepts for Presentation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PresentationChoice>))]
    public enum PresentationChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>popover</summary>
        [JsonStringEnumMemberName("popover")]
        Popover,

        /// <summary>sheet</summary>
        [JsonStringEnumMemberName("sheet")]
        Sheet,
    }

    /// <summary>The values UI SDK accepts for Status.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<StatusChoice>))]
    public enum StatusChoice
    {
        /// <summary>error</summary>
        [JsonStringEnumMemberName("error")]
        Error,

        /// <summary>idle</summary>
        [JsonStringEnumMemberName("idle")]
        Idle,

        /// <summary>loading</summary>
        [JsonStringEnumMemberName("loading")]
        Loading,
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailReasonChoice>))]
    public enum DismissattemptEventDetailReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,
    }

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class DismissattemptEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`height`** read-only property of the PointerEvent interface represents the height of the pointer's contact geometry, along the y-axis (in CSS pixels). Depending on the source of the pointer device (for example a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Height => ReadOnly<double>(name: "height", optional: true);

        /// <summary>The **`width`** read-only property of the PointerEvent interface represents the width of the pointer's contact geometry along the x-axis, measured in CSS pixels. Depending on the source of the pointer device (such as a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Width => ReadOnly<double>(name: "width", optional: true);

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The { reason: "outside-press"; event?: MouseEvent | undefined; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; } | { reason: "back"; event?: Event | undefined; } | { ...; } object.</summary>
    public sealed class DismissAttemptDetail : JsObject
    {
        /// <summary>How the user tried to dismiss it, like `"escape-key"`.</summary>
        public Property<DismissattemptEventDetailReasonChoice> Reason => Property<DismissattemptEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it.</summary>
        public DismissattemptEventDetailEventObject EventValue => LiveObject<DismissattemptEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it.</summary>
        public Property<DismissattemptEventDetailEventObject?> EventValueReference => Property<DismissattemptEventDetailEventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailValueReasonChoice>))]
    public enum DismissattemptEventDetailValueReasonChoice
    {
        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,
    }

    /// <summary>The UiDismissAttemptEvent&lt;AutocompleteDismissReason&gt; object.</summary>
    public sealed class DismissAttemptEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public DismissAttemptDetail Detail => LiveObject<DismissAttemptDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<DismissAttemptDetail> DetailReference => ReadOnly<DismissAttemptDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The ListHighlightDetails &amp; { value: unknown; } object.</summary>
    public sealed class HighlightDetail : JsObject
    {
        /// <summary>The item's index among the visible items, for a virtualizer to scroll to. -1 when nothing is highlighted.</summary>
        public Property<double> Index => Property<double>(name: "index");

        /// <summary>The event behind it, if any.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind it, if any.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses value.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The UiHighlightEvent object.</summary>
    public sealed class HighlightEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public HighlightDetail Detail => LiveObject<HighlightDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<HighlightDetail> DetailReference => ReadOnly<HighlightDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The {} object.</summary>
    public sealed class LoadMoreDetail : JsObject
    {

    }

    /// <summary>The UiLoadMoreEvent object.</summary>
    public sealed class LoadMoreEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public LoadMoreDetail Detail => LiveObject<LoadMoreDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<LoadMoreDetail> DetailReference => ReadOnly<LoadMoreDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
    public sealed class OpenchangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`height`** read-only property of the PointerEvent interface represents the height of the pointer's contact geometry, along the y-axis (in CSS pixels). Depending on the source of the pointer device (for example a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Height => ReadOnly<double>(name: "height", optional: true);

        /// <summary>The **`width`** read-only property of the PointerEvent interface represents the width of the pointer's contact geometry along the x-axis, measured in CSS pixels. Depending on the source of the pointer device (such as a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Width => ReadOnly<double>(name: "width", optional: true);

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 12 more ... | { ...; }&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetOpenOptionsReasonChoice> Reason => Property<ApiSetOpenOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailValueReasonChoice>))]
    public enum OpenchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The UiChangeEvent&lt;boolean, AutocompleteOpenChangeReason&gt; object.</summary>
    public sealed class OpenChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeDetail Detail => LiveObject<OpenChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeDetail> DetailReference => ReadOnly<OpenChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: boolean; } object.</summary>
    public sealed class OpenChangeCompleteDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>Data accepted by OpenchangecompleteEventDetail.</summary>
    public sealed record OpenchangecompleteEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required bool Value { get; init; }
    }

    /// <summary>The UiOpenChangeCompleteEvent object.</summary>
    public sealed class OpenChangeCompleteEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeCompleteDetail Detail => LiveObject<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeCompleteDetail> DetailReference => ReadOnly<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: string; } object.</summary>
    public sealed class SubmitDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>Data accepted by SubmitEventDetail.</summary>
    public sealed record SubmitEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }
    }

    /// <summary>The CustomEvent&lt;{ value: string; }&gt; object.</summary>
    public sealed class SubmitEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public SubmitDetail Detail => LiveObject<SubmitDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<SubmitDetail> DetailReference => ReadOnly<SubmitDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: string; label: string; } object.</summary>
    public sealed class ValuechangeEventDetailItemValueLabelObject : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses label.</summary>
        public Property<string> Label => Property<string>(name: "label");
    }

    /// <summary>Data accepted by ValuechangeEventDetailItem.</summary>
    public sealed record ValuechangeEventDetailItemValueLabelData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent object.</summary>
    public sealed class ValuechangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The UiChangeDetail&lt;string, AutocompleteValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>The suggestion chosen, for `"item-press"`, so two with the same label can be told apart.</summary>
        public ValuechangeEventDetailItemValueLabelObject Item => LiveObject<ValuechangeEventDetailItemValueLabelObject>(name: "item", optional: true, nullable: true);

        /// <summary>The suggestion chosen, for `"item-press"`, so two with the same label can be told apart.</summary>
        public Property<ValuechangeEventDetailItemValueLabelData?> ItemData => Property<ValuechangeEventDetailItemValueLabelData?>(name: "item", optional: true);

        /// <summary>The suggestion chosen, for `"item-press"`, so two with the same label can be told apart.</summary>
        public Property<ValuechangeEventDetailItemValueLabelObject?> ItemReference => Property<ValuechangeEventDetailItemValueLabelObject?>(name: "item", optional: true);

        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Whether an input method is still converting the text, like a half-typed `とうk` on its way to `東京`. Search once it's `false`: when a conversion ends, its text is reported again with `false`. Android keyboards and Hangul compose plain typing, so it stays `false` for them.</summary>
        public Property<bool> Composing => Property<bool>(name: "composing");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, AutocompleteValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueChangeDetail Detail => LiveObject<ValueChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueChangeDetail> DetailReference => ReadOnly<ValueChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }
}

/// <summary>Builds the server-rendered ui-autocomplete element.</summary>
public sealed partial class NativeWebAutocompleteMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete");

    internal NativeWebAutocompleteMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebAutocompleteMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>The text. Pass it to control it.</summary>
    public NativeWebAutocompleteMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebAutocompleteMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether the suggestions are open. Pass it to control them.</summary>
    public NativeWebAutocompleteMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the suggestions start open, when uncontrolled.</summary>
    public NativeWebAutocompleteMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>How typing narrows the suggestions: `"contains"`, `"startsWith"`, `"fuzzy"`, a function of the item and the text, or `false` to keep every one, for results a server already filtered.</summary>
    public NativeWebAutocompleteMarkup Filter(NativeWebAutocompleteFilterOption value)
    {
        Markup.Set("filter", value switch
        {
            NativeWebAutocompleteFilterOption.False => "false",
            NativeWebAutocompleteFilterOption.StartsWith => "startsWith",
            NativeWebAutocompleteFilterOption.Contains => "contains",
            NativeWebAutocompleteFilterOption.Fuzzy => "fuzzy",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether typing completes the text with the first suggestion that starts with it, with the rest selected after the caret: ArrowRight or End accepts it, Backspace and Escape take it back out, and arrow keys fill in the suggestion they highlight.</summary>
    public NativeWebAutocompleteMarkup InlineComplete(bool value)
    {
        Markup.Boolean("inline-complete", value);
        return this;
    }

    /// <summary>Whether the first suggestion is highlighted while typing, so Enter chooses it.</summary>
    public NativeWebAutocompleteMarkup AutoHighlight(bool value)
    {
        Markup.Boolean("auto-highlight", value);
        return this;
    }

    /// <summary>Whether the suggestions open when the field gets focus, like recent searches, even before anything is typed.</summary>
    public NativeWebAutocompleteMarkup OpenOnFocus(bool value)
    {
        Markup.Boolean("open-on-focus", value);
        return this;
    }

    /// <summary>Whether choosing a suggestion submits, like a search box: `submit` runs, then the form submits.</summary>
    public NativeWebAutocompleteMarkup SubmitOnSelect(bool value)
    {
        Markup.Boolean("submit-on-select", value);
        return this;
    }

    /// <summary>Whether results are loading or failed, for the empty and status parts. Sets `aria-busy` on the list while loading.</summary>
    public NativeWebAutocompleteMarkup Status(NativeWebAutocompleteStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebAutocompleteStatusOption.Error => "error",
            NativeWebAutocompleteStatusOption.Idle => "idle",
            NativeWebAutocompleteStatusOption.Loading => "loading",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last suggestion to the first.</summary>
    public NativeWebAutocompleteMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>`false`: the page stays usable while the suggestions are open. `"pointer"`: an outside press only closes them. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public NativeWebAutocompleteMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`false`: the page stays usable while the suggestions are open. `"pointer"`: an outside press only closes them. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public NativeWebAutocompleteMarkup Modal(NativeWebAutocompleteModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebAutocompleteModalOption.Pointer => "pointer",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the suggestions present. `"sheet"` slides them up from the bottom of the screen with the field in its header, where they can be swiped away, and `"auto"` does that on small touch screens. A tap that opens a sheet leaves the keyboard closed until the field in the header is tapped. Decided each time they open; the server renders `"popover"` for `"auto"`.</summary>
    public NativeWebAutocompleteMarkup Presentation(NativeWebAutocompletePresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebAutocompletePresentationOption.Popover => "popover",
            NativeWebAutocompletePresentationOption.Sheet => "sheet",
            NativeWebAutocompletePresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables the field like a native input: it can't be focused or changed, and its text isn't submitted.</summary>
    public NativeWebAutocompleteMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the field focusable and its text submitted, but stops changes.</summary>
    public NativeWebAutocompleteMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission while the field is empty, with the browser's own message.</summary>
    public NativeWebAutocompleteMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the text submits under.</summary>
    public NativeWebAutocompleteMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the field isn't inside that form.</summary>
    public NativeWebAutocompleteMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebAutocompleteMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebAutocompleteMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-autocomplete-content in the documented composition.</summary>
    public NativeWebAutocompleteMarkup Content(Action<NativeWebAutocompleteContentMarkup> configure)
    {
        var part = new NativeWebAutocompleteContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-autocomplete-input in the documented composition.</summary>
    public NativeWebAutocompleteMarkup Input(Action<NativeWebAutocompleteInputMarkup> configure)
    {
        var part = new NativeWebAutocompleteInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-autocomplete-label in the documented composition.</summary>
    public NativeWebAutocompleteMarkup Label(Action<NativeWebAutocompleteLabelMarkup> configure)
    {
        var part = new NativeWebAutocompleteLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for filter.</summary>
public enum NativeWebAutocompleteFilterOption
{
    /// <summary>false</summary>
    False,
    /// <summary>startsWith</summary>
    StartsWith,
    /// <summary>contains</summary>
    Contains,
    /// <summary>fuzzy</summary>
    Fuzzy
}

/// <summary>Values for status.</summary>
public enum NativeWebAutocompleteStatusOption
{
    /// <summary>error</summary>
    Error,
    /// <summary>idle</summary>
    Idle,
    /// <summary>loading</summary>
    Loading
}

/// <summary>Values for modal.</summary>
public enum NativeWebAutocompleteModalOption
{
    /// <summary>pointer</summary>
    Pointer
}

/// <summary>Values for presentation.</summary>
public enum NativeWebAutocompletePresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteArrow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-arrow element.</summary>
public sealed partial class NativeWebAutocompleteArrowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-arrow");

    internal NativeWebAutocompleteArrowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteArrowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteArrowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteArrowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteArrowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteArrowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteClear : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the clear button stays in the page while the field is empty.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-autocomplete-clear element.</summary>
public sealed partial class NativeWebAutocompleteClearMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-clear");

    internal NativeWebAutocompleteClearMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteClearMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteClearMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteClearMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the clear button stays in the page while the field is empty.</summary>
    public NativeWebAutocompleteClearMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteClearMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the suggestions line up with the field along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the field, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Whether the suggestions stay in the page, hidden, while closed.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the field the suggestions open on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the field and the suggestions, in pixels.</summary>
    public Property<double?> SideOffset => Property<double?>(name: "sideOffset");

    /// <summary>The values UI SDK accepts for Align.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AlignChoice>))]
    public enum AlignChoice
    {
        /// <summary>center</summary>
        [JsonStringEnumMemberName("center")]
        Center,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,
    }

    /// <summary>The values UI SDK accepts for Side.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SideChoice>))]
    public enum SideChoice
    {
        /// <summary>bottom</summary>
        [JsonStringEnumMemberName("bottom")]
        Bottom,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>left</summary>
        [JsonStringEnumMemberName("left")]
        Left,

        /// <summary>right</summary>
        [JsonStringEnumMemberName("right")]
        Right,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,

        /// <summary>top</summary>
        [JsonStringEnumMemberName("top")]
        Top,
    }
}

/// <summary>Builds the server-rendered ui-autocomplete-content element.</summary>
public sealed partial class NativeWebAutocompleteContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-content");

    internal NativeWebAutocompleteContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the field the suggestions open on.</summary>
    public NativeWebAutocompleteContentMarkup Side(NativeWebAutocompleteContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebAutocompleteContentSideOption.Top => "top",
            NativeWebAutocompleteContentSideOption.Bottom => "bottom",
            NativeWebAutocompleteContentSideOption.Left => "left",
            NativeWebAutocompleteContentSideOption.Right => "right",
            NativeWebAutocompleteContentSideOption.Start => "start",
            NativeWebAutocompleteContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the suggestions line up with the field along that side.</summary>
    public NativeWebAutocompleteContentMarkup Align(NativeWebAutocompleteContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebAutocompleteContentAlignOption.Center => "center",
            NativeWebAutocompleteContentAlignOption.Start => "start",
            NativeWebAutocompleteContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the field and the suggestions, in pixels.</summary>
    public NativeWebAutocompleteContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the field, in pixels.</summary>
    public NativeWebAutocompleteContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebAutocompleteContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebAutocompleteContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebAutocompleteContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebAutocompleteContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Whether the suggestions stay in the page, hidden, while closed.</summary>
    public NativeWebAutocompleteContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-autocomplete-empty in the documented composition.</summary>
    public NativeWebAutocompleteContentMarkup Empty(Action<NativeWebAutocompleteEmptyMarkup> configure)
    {
        var part = new NativeWebAutocompleteEmptyMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-autocomplete-list in the documented composition.</summary>
    public NativeWebAutocompleteContentMarkup List(Action<NativeWebAutocompleteListMarkup> configure)
    {
        var part = new NativeWebAutocompleteListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebAutocompleteContentSideOption
{
    /// <summary>top</summary>
    Top,
    /// <summary>bottom</summary>
    Bottom,
    /// <summary>left</summary>
    Left,
    /// <summary>right</summary>
    Right,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Values for align.</summary>
public enum NativeWebAutocompleteContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteEmpty : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-empty element.</summary>
public sealed partial class NativeWebAutocompleteEmptyMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-empty");

    internal NativeWebAutocompleteEmptyMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteEmptyMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteEmptyMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteEmptyMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteEmptyMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteEmptyMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-group element.</summary>
public sealed partial class NativeWebAutocompleteGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-group");

    internal NativeWebAutocompleteGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-group-label element.</summary>
public sealed partial class NativeWebAutocompleteGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-group-label");

    internal NativeWebAutocompleteGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Wrappers, so the field stays a real input and the buttons real buttons.</summary>
public sealed partial class NativeWebAutocompleteInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-input element.</summary>
public sealed partial class NativeWebAutocompleteInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-input");

    internal NativeWebAutocompleteInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the suggestion from being chosen. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The suggestion's position among all visible ones, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public Property<double?> Index => Property<double?>(name: "index");

    /// <summary>More words filtering matches.</summary>
    public Property<string[]?> Keywords => Property<string[]?>(name: "keywords");

    /// <summary>The text the field gets and filtering matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>Identifies the suggestion. Choosing it fills the field with its `label`, or with this when there's none.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-autocomplete-item element.</summary>
public sealed partial class NativeWebAutocompleteItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-item");

    internal NativeWebAutocompleteItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the suggestion. Choosing it fills the field with its `label`, or with this when there's none.</summary>
    public NativeWebAutocompleteItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text the field gets and filtering matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public NativeWebAutocompleteItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>More words filtering matches. In the attribute, separate values with commas.</summary>
    public NativeWebAutocompleteItemMarkup Keywords(string value)
    {
        Markup.Set("keywords", value);
        return this;
    }

    /// <summary>Keeps the suggestion from being chosen. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebAutocompleteItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The suggestion's position among all visible ones, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public NativeWebAutocompleteItemMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside a suggestion. Screen readers and filtering skip it.</summary>
public sealed partial class NativeWebAutocompleteItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-autocomplete-item-icon element.</summary>
public sealed partial class NativeWebAutocompleteItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-item-icon");

    internal NativeWebAutocompleteItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebAutocompleteItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Its text, with what the field's text matched in &lt;mark&gt;. It holds text only.</summary>
public sealed partial class NativeWebAutocompleteItemText : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-item-text element.</summary>
public sealed partial class NativeWebAutocompleteItemTextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-item-text");

    internal NativeWebAutocompleteItemTextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteItemTextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteItemTextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteItemTextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteItemTextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteItemTextMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-label element.</summary>
public sealed partial class NativeWebAutocompleteLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-label");

    internal NativeWebAutocompleteLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-list element.</summary>
public sealed partial class NativeWebAutocompleteListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-list");

    internal NativeWebAutocompleteListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-autocomplete-item in the documented composition.</summary>
    public NativeWebAutocompleteListMarkup Item(Action<NativeWebAutocompleteItemMarkup> configure)
    {
        var part = new NativeWebAutocompleteItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-separator element.</summary>
public sealed partial class NativeWebAutocompleteSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-separator");

    internal NativeWebAutocompleteSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteStatus : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-status element.</summary>
public sealed partial class NativeWebAutocompleteStatusMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-status");

    internal NativeWebAutocompleteStatusMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteStatusMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteStatusMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteStatusMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteStatusMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAutocompleteStatusMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-autocomplete&gt;`.</summary>
public sealed partial class NativeWebAutocompleteTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-autocomplete-trigger element.</summary>
public sealed partial class NativeWebAutocompleteTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-autocomplete-trigger");

    internal NativeWebAutocompleteTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAutocompleteTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAutocompleteTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAutocompleteTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-autocomplete&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAutocompleteTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
