using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Search a list of options and choose one or several values.</summary>
public sealed partial class NativeWebCombobox : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether text that matches no item becomes the value, when Enter is pressed with nothing highlighted, or, without `multiple`, when the list closes. The value is the text itself.</summary>
    public Property<bool> AllowCustomValue => Property<bool>(name: "allowCustomValue");

    /// <summary>What screen readers hear after typing pauses, when no `ComboboxStatus` is rendered, and when a chip is removed. Return null for nothing.</summary>
    public Callback<ListAnnouncementObject, string?> Announcement => Callback<ListAnnouncementObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the list is open. `setOpen()`: Opens or closes the list. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the combobox leaves the page. `close()`: Closes the list. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only combobox ignores it. Returns false when the change was canceled or nothing changed. `clear()`: Selects nothing and empties the input. Returns false when the change was canceled or nothing changed. `getQuery()`: The input's text. `setQuery()`: Changes the input's text, which filters the list. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the input.</summary>
    public ComboboxControllerObject Api => LiveObject<ComboboxControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the list is open. `setOpen()`: Opens or closes the list. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the combobox leaves the page. `close()`: Closes the list. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only combobox ignores it. Returns false when the change was canceled or nothing changed. `clear()`: Selects nothing and empties the input. Returns false when the change was canceled or nothing changed. `getQuery()`: The input's text. `setQuery()`: Changes the input's text, which filters the list. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the input.</summary>
    public ReadOnly<ComboboxControllerObject> ApiReference => ReadOnly<ComboboxControllerObject>(name: "api");

    /// <summary>Whether the first matching item is highlighted while typing, so Enter chooses it. `"always"` also highlights the selected item, or the first, when the list opens, so arrows move from there. `"selected"` highlights only the selected item when the list opens, and nothing when none is.</summary>
    public Property<NativeWebChoice<AutoHighlightChoice, bool>?> AutoHighlight => Property<NativeWebChoice<AutoHighlightChoice, bool>?>(name: "autoHighlight");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes, reads and sets the combobox from anywhere. Create one with `createComboboxController()`.</summary>
    public ComboboxControllerObjectType Controller => LiveObject<ComboboxControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes, reads and sets the combobox from anywhere. Create one with `createComboboxController()`.</summary>
    public Property<ComboboxControllerObjectType?> ControllerReference => Property<ComboboxControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the list starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>The input's text at first, when uncontrolled. Defaults to the selected item's label.</summary>
    public Property<string?> DefaultQuery => Property<string?>(name: "defaultQuery");

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<TValue> DefaultValue<TValue>() => Property<TValue>(name: "defaultValue");

    /// <summary>Disables the combobox like a native input: it can't be focused or changed, and the value isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>Items shown instead of `items` while the input is empty, like recent choices or suggestions. Groups work, like `{ type: "group", label: "Recent", items }`. Needs `items`.</summary>
    public Property<ListDataList<TData>?> EmptyItems<TData>() => Property<ListDataList<TData>?>(name: "emptyItems", optional: true);

    /// <summary>How typing narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Property<bool?> FilterBoolean => Property<bool?>(name: "filter", optional: true);

    /// <summary>How typing narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Property<FilterChoice?> FilterAsChoice => Property<FilterChoice?>(name: "filter", optional: true);

    /// <summary>How typing narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Callback<FilterCallbackArguments, NativeWebChoice<double, bool>> FilterCallback => Callback<FilterCallbackArguments, NativeWebChoice<double, bool>>(name: "filter", optional: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>Whether an item's value is the selected value, for object values that aren't the same object.</summary>
    public Callback<IsItemEqualToValueArguments, bool> IsItemEqualToValue => Callback<IsItemEqualToValueArguments, bool>(name: "isItemEqualToValue", optional: true);

    /// <summary>The text a value shows, for values whose item isn't rendered, like async results.</summary>
    public Callback<ItemToLabelArguments, string> ItemToLabel => Callback<ItemToLabelArguments, string>(name: "itemToLabel", optional: true);

    /// <summary>The string an item's value submits as and is identified by, for object values. Strings pass through, and objects use their `value` or `id`.</summary>
    public Callback<ItemToValueArguments, string> ItemToValue => Callback<ItemToValueArguments, string>(name: "itemToValue", optional: true);

    /// <summary>The items as data. Renders the list for you.</summary>
    public Property<ListDataList<TData>?> Items<TData>() => Property<ListDataList<TData>?>(name: "items", optional: true);

    /// <summary>With `multiple`, whether the input keeps its text after an item is chosen.</summary>
    public Property<bool> KeepQuery => Property<bool>(name: "keepQuery");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>With `multiple`, how many items can be selected. Once reached, the other items are disabled.</summary>
    public Property<double?> MaxSelected => Property<double?>(name: "maxSelected");

    /// <summary>`false`: the page stays usable while the list is open. `"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>Whether several items can be selected.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>The name the value submits under. Without one, the combobox submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Whether the list is open. Pass it to control it.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What screen readers hear once the Create part's `create` has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>How the list presents. `"sheet"` slides it up from the bottom of the screen with the input in its header, where it can be swiped away, and `"auto"` does that on small touch screens. A tap that opens a sheet leaves the keyboard closed until the input in the header is tapped. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>The input's text.</summary>
    public Property<string> Query => Property<string>(name: "query");

    /// <summary>Keeps the combobox focusable and its value submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>Whether results are loading or failed, for the status and empty parts. Sets `aria-busy` on the list while loading.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The selected value. A string names an item by its key, comma-separated with `multiple`.</summary>
    public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Fires on create.</summary>
    public Event<CreateEventArgs> Create => Event<CreateEventArgs>("create");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the highlight moves, with the item's index among the visible items, so a virtualized list can scroll to it.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when the highlight or scrolling reaches the last item, so the next page can load, like `createAsyncOptions`'s `loadMore`. Not again for the same items, unless the last load failed.</summary>
    public Event<LoadMoreEventArgs> LoadMore => Event<LoadMoreEventArgs>("loadmore");

    /// <summary>Runs when the list wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the list has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the input's text wants to change: typing, choosing an item, or closing with text that wasn't chosen. While an input method composes, `event.detail.composing` is `true`; search once it's `false`.</summary>
    public Event<QueryChangeEventArgs> QueryChange => Event<QueryChangeEventArgs>("querychange");

    /// <summary>Runs when a user, a form reset or a controller wants to change the value. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The ComboboxChangeOptions&lt;ComboboxOpenChangeReason&gt; object.</summary>
    public sealed class ComboboxChangeOptionsObject : JsObject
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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The PopupResult&lt;ComboboxOpenChangeReason, never&gt; object.</summary>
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

    /// <summary>The ComboboxChangeOptions&lt;ComboboxOpenChangeReason&gt; &amp; { signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsReasonEventSignalObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Closes the list, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the list, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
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

        /// <summary>remove-press</summary>
        [JsonStringEnumMemberName("remove-press")]
        RemovePress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,
    }

    /// <summary>The ComboboxChangeOptions&lt;ComboboxValueChangeReason&gt; object.</summary>
    public sealed class ComboboxChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetQueryOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetQueryOptionsReasonChoice>))]
    public enum ApiSetQueryOptionsReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>clear-press</summary>
        [JsonStringEnumMemberName("clear-press")]
        ClearPress,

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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The ComboboxChangeOptions&lt;ComboboxQueryChangeReason&gt; object.</summary>
    public sealed class ComboboxChangeOptionsObjectTypeType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetQueryOptionsReasonChoice?> Reason => Property<ApiSetQueryOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The ComboboxController&lt;unknown, boolean&gt; object.</summary>
    public sealed class ComboboxControllerObject : JsObject
    {
        /// <summary>Whether the list is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the list.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the list.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([@open, (Arg<ComboboxChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens the list when it's closed, and closes it when it's open.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the list when it's closed, and closes it when it's open.</summary>
        public MethodResult<bool> Toggle(TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only combobox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only combobox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<ComboboxChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<ComboboxChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>Selects nothing and empties the input.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing and empties the input.</summary>
        public MethodResult<bool> Clear(TypedSource<ComboboxChangeOptionsObjectType> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObjectType>)@options], name: "clear");

        /// <summary>The input's text.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>Changes the input's text, which filters the list.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query) => Method<bool>([@query], name: "setQuery");

        /// <summary>Changes the input's text, which filters the list.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query, TypedSource<ComboboxChangeOptionsObjectTypeType> @options) => Method<bool>([@query, (Arg<ComboboxChangeOptionsObjectTypeType>)@options], name: "setQuery");

        /// <summary>The value of the highlighted item, or null when none is.</summary>
        public MethodResult<TResult> GetHighlighted<TResult>() => Method<TResult>(name: "getHighlighted");

        /// <summary>Highlights the item with this value in the open list, scrolled into view, or none with null.</summary>
        public MethodResult<bool> Highlight<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "highlight");

        /// <summary>Moves focus to the input.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The values UI SDK accepts for AutoHighlight.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AutoHighlightChoice>))]
    public enum AutoHighlightChoice
    {
        /// <summary>always</summary>
        [JsonStringEnumMemberName("always")]
        Always,

        /// <summary>selected</summary>
        [JsonStringEnumMemberName("selected")]
        Selected,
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

    /// <summary>The ComboboxController&lt;any, any&gt; object.</summary>
    public sealed class ComboboxControllerObjectType : JsObject
    {
        /// <summary>Whether the list is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the list.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the list.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([@open, (Arg<ComboboxChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens the list when it's closed, and closes it when it's open.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the list when it's closed, and closes it when it's open.</summary>
        public MethodResult<bool> Toggle(TypedSource<ComboboxChangeOptionsObject> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only combobox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only combobox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<ComboboxChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<ComboboxChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>Selects nothing and empties the input.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing and empties the input.</summary>
        public MethodResult<bool> Clear(TypedSource<ComboboxChangeOptionsObjectType> @options) => Method<bool>([(Arg<ComboboxChangeOptionsObjectType>)@options], name: "clear");

        /// <summary>The input's text.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>Changes the input's text, which filters the list.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query) => Method<bool>([@query], name: "setQuery");

        /// <summary>Changes the input's text, which filters the list.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query, TypedSource<ComboboxChangeOptionsObjectTypeType> @options) => Method<bool>([@query, (Arg<ComboboxChangeOptionsObjectTypeType>)@options], name: "setQuery");

        /// <summary>The value of the highlighted item, or null when none is.</summary>
        public MethodResult<TResult> GetHighlighted<TResult>() => Method<TResult>(name: "getHighlighted");

        /// <summary>Highlights the item with this value in the open list, scrolled into view, or none with null.</summary>
        public MethodResult<bool> Highlight<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "highlight");

        /// <summary>Moves focus to the input.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListItemData<TData>
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        [JsonPropertyName("value")]
        public required TData Value { get; init; }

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
    public sealed record ListGroupData<TData>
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
        public required NativeWebChoice<string, ListItemData<TData>>[] Items { get; init; }
    }

    /// <summary>Items accepted by ListData.</summary>
    public sealed class ListDataList<TData> : System.Collections.Generic.List<NativeWebChoice<string, NativeWebChoice<ListItemData<TData>, NativeWebChoice<ListSeparatorData, ListGroupData<TData>>>>>
    {
    }

    /// <summary>The values UI SDK accepts for Filter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FilterChoice>))]
    public enum FilterChoice
    {
        /// <summary>contains</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>startsWith</summary>
        [JsonStringEnumMemberName("startsWith")]
        StartsWith,
    }

    /// <summary>The ListItem&lt;unknown&gt; object.</summary>
    public sealed class ListItemObject : JsObject
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");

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

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The HTMLFormElement object.</summary>
    public sealed class HTMLFormElementObject : JsObject
    {
        /// <summary>The **`HTMLFormElement.length`** read-only property returns the number of controls in the &lt;form&gt; element.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`HTMLFormElement.name`** property represents the name of the current &lt;form&gt; element as a string.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>The **`checkValidity()`** method of the HTMLFormElement interface returns a boolean value which indicates if all associated controls meet any constraint validation rules applied to them. The method also fires an invalid event on each invalid element, but not on the form element itself. Because there's no default browser behavior for checkValidity(), canceling this invalid event has no effect.</summary>
        public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

        /// <summary>The **`reportValidity()`** method of the HTMLFormElement interface performs the same validity checking steps as the checkValidity() method. In addition, for each invalid event that was fired and not canceled, the browser displays the problem to the user.</summary>
        public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit() => Method(name: "requestSubmit");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit(TypedSource<HTMLElementObject> @submitter) => Method([(Arg<HTMLElementObject>)@submitter], name: "requestSubmit");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>Arguments passed to isItemEqualToValue.</summary>
    public sealed class IsItemEqualToValueArguments : JsObject
    {
        /// <summary>itemValue</summary>
        public ReadOnly<TValue> ItemValue<TValue>() => Argument<TValue>(0);

        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(1);
    }

    /// <summary>Arguments passed to itemToLabel.</summary>
    public sealed class ItemToLabelArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(0);
    }

    /// <summary>Arguments passed to itemToValue.</summary>
    public sealed class ItemToValueArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(0);
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
    }

    /// <summary>The NodeList object.</summary>
    public sealed class NodeListObject : JsObject
    {
        /// <summary>The **`NodeList.length`** property returns the number of items in a NodeList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>Returns a node from a NodeList by index. This method doesn't throw exceptions as long as you provide arguments. A value of null is returned if the index is out of range, and a TypeError is thrown if no argument is provided.</summary>
        public NodeObject Item(Arg<double> @index) => ReturnedObject<NodeObject>([@index], name: "item", nullable: true);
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

    /// <summary>The ValidityState object.</summary>
    public sealed class ValidityStateObject : JsObject
    {
        /// <summary>The read-only **`badInput`** property of the ValidityState interface indicates if the user has provided input that the browser is unable to convert. For example, if you have a number input element whose content is a string.</summary>
        public ReadOnly<bool> BadInput => ReadOnly<bool>(name: "badInput");

        /// <summary>The read-only **`customError`** property of the ValidityState interface returns true if an element doesn't meet the validation required in the custom validity set by the element's setCustomValidity() method.</summary>
        public ReadOnly<bool> CustomError => ReadOnly<bool>(name: "customError");

        /// <summary>The read-only **`patternMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's pattern attribute.</summary>
        public ReadOnly<bool> PatternMismatch => ReadOnly<bool>(name: "patternMismatch");

        /// <summary>The read-only **`rangeOverflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's max attribute.</summary>
        public ReadOnly<bool> RangeOverflow => ReadOnly<bool>(name: "rangeOverflow");

        /// <summary>The read-only **`rangeUnderflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's min attribute.</summary>
        public ReadOnly<bool> RangeUnderflow => ReadOnly<bool>(name: "rangeUnderflow");

        /// <summary>The read-only **`stepMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's step attribute.</summary>
        public ReadOnly<bool> StepMismatch => ReadOnly<bool>(name: "stepMismatch");

        /// <summary>The read-only **`tooLong`** property of the ValidityState interface indicates if the value of an &lt;input&gt; or &lt;textarea&gt;, after having been edited by the user, exceeds the maximum code-unit length established by the element's maxlength attribute.</summary>
        public ReadOnly<bool> TooLong => ReadOnly<bool>(name: "tooLong");

        /// <summary>The read-only **`tooShort`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, &lt;button&gt;, &lt;select&gt;, &lt;output&gt;, &lt;fieldset&gt; or &lt;textarea&gt;, after having been edited by the user, is less than the minimum code-unit length established by the element's minlength attribute.</summary>
        public ReadOnly<bool> TooShort => ReadOnly<bool>(name: "tooShort");

        /// <summary>The read-only **`typeMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's type attribute.</summary>
        public ReadOnly<bool> TypeMismatch => ReadOnly<bool>(name: "typeMismatch");

        /// <summary>The read-only **`valid`** property of the ValidityState interface indicates if the value of an &lt;input&gt; element meets all its validation constraints, and is therefore considered to be valid.</summary>
        public ReadOnly<bool> Valid => ReadOnly<bool>(name: "valid");

        /// <summary>The read-only **`valueMissing`** property of the ValidityState interface indicates if a required control, such as an &lt;input&gt;, &lt;select&gt;, or &lt;textarea&gt;, has an empty value.</summary>
        public ReadOnly<bool> ValueMissing => ReadOnly<bool>(name: "valueMissing");
    }

    /// <summary>The { value: string; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; } object.</summary>
    public sealed class CreateDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The CustomEvent&lt;{ value: string; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; }&gt; object.</summary>
    public sealed class CreateEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public CreateDetail Detail => LiveObject<CreateDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<CreateDetail> DetailReference => ReadOnly<CreateDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiDismissAttemptEvent&lt;ComboboxDismissReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 10 more ... | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;boolean, ComboboxOpenChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string, TextChangeDetails&lt;ComboboxQueryChangeReason&gt;&gt; object.</summary>
    public sealed class QueryChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetQueryOptionsReasonChoice> Reason => Property<ApiSetQueryOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Whether an input method is still converting the text, like a half-typed `とうk` on its way to `東京`. Search once it's `false`: when a conversion ends, its text is reported again with `false`. Android keyboards and Hangul compose plain typing, so it stays `false` for them.</summary>
        public Property<bool> Composing => Property<bool>(name: "composing");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for QuerychangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<QuerychangeEventDetailValueReasonChoice>))]
    public enum QuerychangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, TextChangeDetails&lt;ComboboxQueryChangeReason&gt;&gt; object.</summary>
    public sealed class QueryChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public QueryChangeDetail Detail => LiveObject<QueryChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<QueryChangeDetail> DetailReference => ReadOnly<QueryChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiChangeDetail&lt;unknown, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 5 more ... | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;unknown, ComboboxValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-combobox element.</summary>
public sealed partial class NativeWebComboboxMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox");

    internal NativeWebComboboxMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebComboboxMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>The selected value, or values with `multiple`. Pass it to control the combobox.</summary>
    public NativeWebComboboxMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebComboboxMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The input's text, which filters the list. Pass it to control it. Choosing an item sets it to the item's label, or empties it with `multiple`.</summary>
    public NativeWebComboboxMarkup Query(string value)
    {
        Markup.Set("query", value);
        return this;
    }

    /// <summary>The input's text at first, when uncontrolled. Defaults to the selected item's label.</summary>
    public NativeWebComboboxMarkup DefaultQuery(string value)
    {
        Markup.Set("default-query", value);
        return this;
    }

    /// <summary>Whether the list is open. Pass it to control it.</summary>
    public NativeWebComboboxMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the list starts open, when uncontrolled.</summary>
    public NativeWebComboboxMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>Whether several items can be selected.</summary>
    public NativeWebComboboxMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>With `multiple`, how many items can be selected. Once reached, the other items are disabled.</summary>
    public NativeWebComboboxMarkup MaxSelected(double value)
    {
        Markup.Number("max-selected", value);
        return this;
    }

    /// <summary>What screen readers hear once the Create part's `create` has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebComboboxMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>How typing narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public NativeWebComboboxMarkup Filter(NativeWebComboboxFilterOption value)
    {
        Markup.Set("filter", value switch
        {
            NativeWebComboboxFilterOption.False => "false",
            NativeWebComboboxFilterOption.StartsWith => "startsWith",
            NativeWebComboboxFilterOption.Contains => "contains",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether the first matching item is highlighted while typing, so Enter chooses it. `"always"` also highlights the selected item, or the first, when the list opens, so arrows move from there. `"selected"` highlights only the selected item when the list opens, and nothing when none is.</summary>
    public NativeWebComboboxMarkup AutoHighlight(bool value)
    {
        Markup.Boolean("auto-highlight", value);
        return this;
    }

    /// <summary>Whether the first matching item is highlighted while typing, so Enter chooses it. `"always"` also highlights the selected item, or the first, when the list opens, so arrows move from there. `"selected"` highlights only the selected item when the list opens, and nothing when none is.</summary>
    public NativeWebComboboxMarkup AutoHighlight(NativeWebComboboxAutoHighlightOption value)
    {
        Markup.Set("auto-highlight", value switch
        {
            NativeWebComboboxAutoHighlightOption.Always => "always",
            NativeWebComboboxAutoHighlightOption.Selected => "selected",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>With `multiple`, whether the input keeps its text after an item is chosen.</summary>
    public NativeWebComboboxMarkup KeepQuery(bool value)
    {
        Markup.Boolean("keep-query", value);
        return this;
    }

    /// <summary>Whether text that matches no item becomes the value, when Enter is pressed with nothing highlighted, or, without `multiple`, when the list closes. The value is the text itself.</summary>
    public NativeWebComboboxMarkup AllowCustomValue(bool value)
    {
        Markup.Boolean("allow-custom-value", value);
        return this;
    }

    /// <summary>Whether results are loading or failed, for the status and empty parts. Sets `aria-busy` on the list while loading.</summary>
    public NativeWebComboboxMarkup Status(NativeWebComboboxStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebComboboxStatusOption.Error => "error",
            NativeWebComboboxStatusOption.Idle => "idle",
            NativeWebComboboxStatusOption.Loading => "loading",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebComboboxMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>`false`: the page stays usable while the list is open. `"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public NativeWebComboboxMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`false`: the page stays usable while the list is open. `"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert.</summary>
    public NativeWebComboboxMarkup Modal(NativeWebComboboxModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebComboboxModalOption.Pointer => "pointer",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the list presents. `"sheet"` slides it up from the bottom of the screen with the input in its header, where it can be swiped away, and `"auto"` does that on small touch screens. A tap that opens a sheet leaves the keyboard closed until the input in the header is tapped. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public NativeWebComboboxMarkup Presentation(NativeWebComboboxPresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebComboboxPresentationOption.Popover => "popover",
            NativeWebComboboxPresentationOption.Sheet => "sheet",
            NativeWebComboboxPresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables the combobox like a native input: it can't be focused or changed, and the value isn't submitted.</summary>
    public NativeWebComboboxMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the combobox focusable and its value submitted, but stops changes.</summary>
    public NativeWebComboboxMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public NativeWebComboboxMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the value submits under. Without one, the combobox submits nothing.</summary>
    public NativeWebComboboxMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the combobox isn't inside that form.</summary>
    public NativeWebComboboxMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebComboboxMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebComboboxMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-combobox-content in the documented composition.</summary>
    public NativeWebComboboxMarkup Content(Action<NativeWebComboboxContentMarkup> configure)
    {
        var part = new NativeWebComboboxContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-combobox-input in the documented composition.</summary>
    public NativeWebComboboxMarkup Input(Action<NativeWebComboboxInputMarkup> configure)
    {
        var part = new NativeWebComboboxInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-combobox-label in the documented composition.</summary>
    public NativeWebComboboxMarkup Label(Action<NativeWebComboboxLabelMarkup> configure)
    {
        var part = new NativeWebComboboxLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for filter.</summary>
public enum NativeWebComboboxFilterOption
{
    /// <summary>false</summary>
    False,
    /// <summary>startsWith</summary>
    StartsWith,
    /// <summary>contains</summary>
    Contains
}

/// <summary>Values for auto-highlight.</summary>
public enum NativeWebComboboxAutoHighlightOption
{
    /// <summary>always</summary>
    Always,
    /// <summary>selected</summary>
    Selected
}

/// <summary>Values for status.</summary>
public enum NativeWebComboboxStatusOption
{
    /// <summary>error</summary>
    Error,
    /// <summary>idle</summary>
    Idle,
    /// <summary>loading</summary>
    Loading
}

/// <summary>Values for modal.</summary>
public enum NativeWebComboboxModalOption
{
    /// <summary>pointer</summary>
    Pointer
}

/// <summary>Values for presentation.</summary>
public enum NativeWebComboboxPresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxArrow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-arrow element.</summary>
public sealed partial class NativeWebComboboxArrowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-arrow");

    internal NativeWebComboboxArrowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxArrowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxArrowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxArrowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxArrowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxArrowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxChip : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The selected value this chip shows.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-combobox-chip element.</summary>
public sealed partial class NativeWebComboboxChipMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-chip");

    internal NativeWebComboboxChipMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxChipMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxChipMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxChipMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The selected value this chip shows.</summary>
    public NativeWebComboboxChipMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxChipMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxChipMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxChipRemove : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-chip-remove element.</summary>
public sealed partial class NativeWebComboboxChipRemoveMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-chip-remove");

    internal NativeWebComboboxChipRemoveMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxChipRemoveMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxChipRemoveMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxChipRemoveMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxChipRemoveMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxChips : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-chips element.</summary>
public sealed partial class NativeWebComboboxChipsMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-chips");

    internal NativeWebComboboxChipsMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxChipsMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxChipsMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxChipsMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxChipsMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxChipsMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>"+2 more" once chips don't fit on the chips' line. Rendering it turns collapsing on.</summary>
public sealed partial class NativeWebComboboxChipsOverflow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-chips-overflow element.</summary>
public sealed partial class NativeWebComboboxChipsOverflowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-chips-overflow");

    internal NativeWebComboboxChipsOverflowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxChipsOverflowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxChipsOverflowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxChipsOverflowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxChipsOverflowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxChipsOverflowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxClear : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the clear button stays in the page while there's nothing to clear.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-combobox-clear element.</summary>
public sealed partial class NativeWebComboboxClearMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-clear");

    internal NativeWebComboboxClearMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxClearMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxClearMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxClearMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the clear button stays in the page while there's nothing to clear.</summary>
    public NativeWebComboboxClearMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxClearMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the input along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the input, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Whether the list stays in the page, hidden, while closed.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the input the list opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the input and the list, in pixels.</summary>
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

/// <summary>Builds the server-rendered ui-combobox-content element.</summary>
public sealed partial class NativeWebComboboxContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-content");

    internal NativeWebComboboxContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the input the list opens on.</summary>
    public NativeWebComboboxContentMarkup Side(NativeWebComboboxContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebComboboxContentSideOption.Top => "top",
            NativeWebComboboxContentSideOption.Bottom => "bottom",
            NativeWebComboboxContentSideOption.Left => "left",
            NativeWebComboboxContentSideOption.Right => "right",
            NativeWebComboboxContentSideOption.Start => "start",
            NativeWebComboboxContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the input along that side.</summary>
    public NativeWebComboboxContentMarkup Align(NativeWebComboboxContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebComboboxContentAlignOption.Center => "center",
            NativeWebComboboxContentAlignOption.Start => "start",
            NativeWebComboboxContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the input and the list, in pixels.</summary>
    public NativeWebComboboxContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the input, in pixels.</summary>
    public NativeWebComboboxContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebComboboxContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebComboboxContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebComboboxContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebComboboxContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Whether the list stays in the page, hidden, while closed.</summary>
    public NativeWebComboboxContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-combobox-list in the documented composition.</summary>
    public NativeWebComboboxContentMarkup List(Action<NativeWebComboboxListMarkup> configure)
    {
        var part = new NativeWebComboboxListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebComboboxContentSideOption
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
public enum NativeWebComboboxContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Without content, it offers to create the text: Create “…”. Listen for `create`.</summary>
public sealed partial class NativeWebComboboxCreate : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How many characters the text needs before the option shows.</summary>
    public Property<double?> MinLength => Property<double?>(name: "minLength");
}

/// <summary>Builds the server-rendered ui-combobox-create element.</summary>
public sealed partial class NativeWebComboboxCreateMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-create");

    internal NativeWebComboboxCreateMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxCreateMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxCreateMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxCreateMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>How many characters the text needs before the option shows.</summary>
    public NativeWebComboboxCreateMarkup MinLength(double value)
    {
        Markup.Number("min-length", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxCreateMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxCreateMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxEmpty : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-empty element.</summary>
public sealed partial class NativeWebComboboxEmptyMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-empty");

    internal NativeWebComboboxEmptyMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxEmptyMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxEmptyMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxEmptyMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxEmptyMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxEmptyMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-group element.</summary>
public sealed partial class NativeWebComboboxGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-group");

    internal NativeWebComboboxGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-group-label element.</summary>
public sealed partial class NativeWebComboboxGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-group-label");

    internal NativeWebComboboxGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the input stays a real input.</summary>
public sealed partial class NativeWebComboboxInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-input element.</summary>
public sealed partial class NativeWebComboboxInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-input");

    internal NativeWebComboboxInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the item from being chosen. The keyboard and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The item's position among all visible items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public Property<double?> Index => Property<double?>(name: "index");

    /// <summary>More words filtering matches.</summary>
    public Property<string[]?> Keywords => Property<string[]?>(name: "keywords");

    /// <summary>The text the input shows once chosen, and filtering matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
}

/// <summary>Builds the server-rendered ui-combobox-item element.</summary>
public sealed partial class NativeWebComboboxItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-item");

    internal NativeWebComboboxItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The text the input shows once chosen, and filtering matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public NativeWebComboboxItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>More words filtering matches. In the attribute, separate values with commas.</summary>
    public NativeWebComboboxItemMarkup Keywords(string value)
    {
        Markup.Set("keywords", value);
        return this;
    }

    /// <summary>Keeps the item from being chosen. The keyboard and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebComboboxItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The item's position among all visible items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public NativeWebComboboxItemMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public NativeWebComboboxItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside an item. Screen readers and filtering skip it.</summary>
public sealed partial class NativeWebComboboxItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-combobox-item-icon element.</summary>
public sealed partial class NativeWebComboboxItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-item-icon");

    internal NativeWebComboboxItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebComboboxItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxItemIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the indicator stays in the page while its item isn't selected.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-combobox-item-indicator element.</summary>
public sealed partial class NativeWebComboboxItemIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-item-indicator");

    internal NativeWebComboboxItemIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxItemIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxItemIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxItemIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the indicator stays in the page while its item isn't selected.</summary>
    public NativeWebComboboxItemIndicatorMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxItemIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxItemIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Its text, with what the input's text matched in &lt;mark&gt;. It holds text only.</summary>
public sealed partial class NativeWebComboboxItemText : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-item-text element.</summary>
public sealed partial class NativeWebComboboxItemTextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-item-text");

    internal NativeWebComboboxItemTextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxItemTextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxItemTextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxItemTextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxItemTextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxItemTextMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-label element.</summary>
public sealed partial class NativeWebComboboxLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-label");

    internal NativeWebComboboxLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-list element.</summary>
public sealed partial class NativeWebComboboxListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-list");

    internal NativeWebComboboxListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-combobox-item in the documented composition.</summary>
    public NativeWebComboboxListMarkup Item(Action<NativeWebComboboxItemMarkup> configure)
    {
        var part = new NativeWebComboboxItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Selects every item that matches, in its &lt;ui-combobox-group&gt; or in the whole list.</summary>
public sealed partial class NativeWebComboboxSelectAll : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-select-all element.</summary>
public sealed partial class NativeWebComboboxSelectAllMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-select-all");

    internal NativeWebComboboxSelectAllMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxSelectAllMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxSelectAllMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxSelectAllMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxSelectAllMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxSelectAllMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-separator element.</summary>
public sealed partial class NativeWebComboboxSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-separator");

    internal NativeWebComboboxSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxStatus : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-status element.</summary>
public sealed partial class NativeWebComboboxStatusMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-status");

    internal NativeWebComboboxStatusMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxStatusMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxStatusMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxStatusMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxStatusMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxStatusMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-combobox&gt;`.</summary>
public sealed partial class NativeWebComboboxTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-trigger element.</summary>
public sealed partial class NativeWebComboboxTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-trigger");

    internal NativeWebComboboxTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>The selected item's icon, copied from its &lt;ui-combobox-item-icon&gt;, like next to the input.</summary>
public sealed partial class NativeWebComboboxValueIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-combobox-value-icon element.</summary>
public sealed partial class NativeWebComboboxValueIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-combobox-value-icon");

    internal NativeWebComboboxValueIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebComboboxValueIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebComboboxValueIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebComboboxValueIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-combobox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebComboboxValueIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebComboboxValueIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
