using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Browse a hierarchy of files, pages, or choices with expandable branches.</summary>
public sealed partial class NativeWebTree : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether moving focus with the keyboard selects, with one item selectable: `"automatic"` selects the focused item, `"manual"` waits for Enter, Space or a press.</summary>
    public Property<ActivationChoice?> Activation => Property<ActivationChoice?>(name: "activation");

    /// <summary>What screen readers hear when a branch expands, collapses, starts loading or fails to load.</summary>
    public Callback<TreeAnnouncementObject, string?> Announcement => Callback<TreeAnnouncementObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `getExpanded()`: The values of the expanded branches. `setExpanded()`: Expands exactly these branches. Returns false when canceled. `isExpanded()`: Whether a branch is expanded. `expand()`: Expands a branch, loading its children first with `loadChildren` when it has none. `collapse()`: Collapses a branch. Focus inside it moves to the branch. `toggle()`: Expands a collapsed branch, or collapses an expanded one. `expandAll()`: Expands every branch, and every branch that renders inside one later. `collapseAll()`: Collapses every branch. `getValue()`: The selected value: a value or `null`, or a list with `mode: "multiple"`. `setValue()`: Selects these items. `getChecked()`: The checked value, as `checkStrategy` reports it. `setChecked()`: Sets the checked value. `checkedState()`: Whether an item's checkbox is checked, unchecked or `"indeterminate"`. `reveal()`: Expands an item's ancestors, scrolls it into view and focuses it. `focus()`: Focuses an item, or the item with the tab stop.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getExpanded()`: The values of the expanded branches. `setExpanded()`: Expands exactly these branches. Returns false when canceled. `isExpanded()`: Whether a branch is expanded. `expand()`: Expands a branch, loading its children first with `loadChildren` when it has none. `collapse()`: Collapses a branch. Focus inside it moves to the branch. `toggle()`: Expands a collapsed branch, or collapses an expanded one. `expandAll()`: Expands every branch, and every branch that renders inside one later. `collapseAll()`: Collapses every branch. `getValue()`: The selected value: a value or `null`, or a list with `mode: "multiple"`. `setValue()`: Selects these items. `getChecked()`: The checked value, as `checkStrategy` reports it. `setChecked()`: Sets the checked value. `checkedState()`: Whether an item's checkbox is checked, unchecked or `"indeterminate"`. `reveal()`: Expands an item's ancestors, scrolls it into view and focuses it. `focus()`: Focuses an item, or the item with the tab stop.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Which items the checked value lists: `"leaf"` the checked leaves, `"trunk"` the outermost fully checked items, `"branch"` every fully checked item, and `"independent"` each item on its own, with no cascading.</summary>
    public Property<CheckStrategyChoice?> CheckStrategy => Property<CheckStrategyChoice?>(name: "checkStrategy");

    /// <summary>Gives every item a tri-state checkbox, kept apart from the selection. Checking a branch checks everything in it, and a branch shows mixed while only some of it is checked. Space checks the focused item.</summary>
    public Property<bool> Checkable => Property<bool>(name: "checkable");

    /// <summary>The checked items, as `check-strategy` reports them.</summary>
    public Property<string[]> Checked => Property<string[]>(name: "checked");

    /// <summary>Drives the tree from anywhere. Create one with `createTreeController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Drives the tree from anywhere. Create one with `createTreeController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>The value of the item for the current page. It gets `aria-current="page"`, takes the tab stop first, and its ancestors expand, at first and whenever it changes.</summary>
    public Property<string?> Current => Property<string?>(name: "current");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The items checked at first, when uncontrolled. A branch stands for everything in it.</summary>
    public Property<string[]?> DefaultChecked => Property<string[]?>(name: "defaultChecked");

    /// <summary>The branches expanded at first, when uncontrolled. The ancestors of `current` are added.</summary>
    public Property<string[]?> DefaultExpanded => Property<string[]?>(name: "defaultExpanded");

    /// <summary>The value selected at first, when uncontrolled.</summary>
    public Property<NativeWebChoice<string, string[]>?> DefaultValue => Property<NativeWebChoice<string, string[]>?>(name: "defaultValue");

    /// <summary>Disables every item. Items stay focusable unless `focusableWhenDisabled` is false.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether pressing a branch's row expands or collapses it. Its indicator always does.</summary>
    public Property<bool> ExpandOnPress => Property<bool>(name: "expandOnPress");

    /// <summary>The expanded branches.</summary>
    public Property<string[]> Expanded => Property<string[]>(name: "expanded");

    /// <summary>Whether disabled items take focus, so a screen reader still finds them.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Keeps collapsed groups in the page as `hidden="until-found"`, so the browser's find in page can match their text and expand them.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>The items as data. Renders them for you.</summary>
    public LiveObjects<TreeItemDataObject> Items => LiveObjects<TreeItemDataObject>(name: "items", optional: true, nullable: true);

    /// <summary>The items as data. Renders them for you.</summary>
    public Property<TreeItemDataData[]?> ItemsData => Property<TreeItemDataData[]?>(name: "items", optional: true);

    /// <summary>The items as data. Renders them for you.</summary>
    public Property<TreeItemDataObject[]?> ItemsReference => Property<TreeItemDataObject[]?>(name: "items", optional: true);

    /// <summary>Whether collapsed branches keep their groups in the page, hidden.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>How many items can be selected.</summary>
    public Property<ModeChoice?> Mode => Property<ModeChoice?>(name: "mode");

    /// <summary>Items from file paths. Renders them for you.</summary>
    public Property<string[]?> Paths => Property<string[]?>(name: "paths", optional: true);

    /// <summary>What screen readers hear once an item's action has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>The selected value, a list with `mode="multiple"`.</summary>
    public Property<NativeWebChoice<string, string[]>?> Value => Property<NativeWebChoice<string, string[]>?>(name: "value");

    /// <summary>Runs when an item is pressed or Enter is pressed on it, apart from selecting it, like opening a file. Return a Promise to mark the item pending until it settles.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>Runs when checkboxes want to change. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<CheckedChangeEventArgs> CheckedChange => Event<CheckedChangeEventArgs>("checkedchange");

    /// <summary>Runs when branches want to expand or collapse. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ExpandedChangeEventArgs> ExpandedChange => Event<ExpandedChangeEventArgs>("expandedchange");

    /// <summary>Runs when the keyboard moves focus to an item, with its row among the items that show, from 0. A virtualized list scrolls that row into view here, so an item it hasn't rendered can take focus once it does.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when the selection wants to change. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for Activation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ActivationChoice>))]
    public enum ActivationChoice
    {
        /// <summary>automatic</summary>
        [JsonStringEnumMemberName("automatic")]
        Automatic,

        /// <summary>manual</summary>
        [JsonStringEnumMemberName("manual")]
        Manual,
    }

    /// <summary>The values UI SDK accepts for AnnouncementChangeType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnnouncementChangeTypeChoice>))]
    public enum AnnouncementChangeTypeChoice
    {
        /// <summary>collapsed</summary>
        [JsonStringEnumMemberName("collapsed")]
        Collapsed,

        /// <summary>expanded</summary>
        [JsonStringEnumMemberName("expanded")]
        Expanded,

        /// <summary>load-failed</summary>
        [JsonStringEnumMemberName("load-failed")]
        LoadFailed,

        /// <summary>loading</summary>
        [JsonStringEnumMemberName("loading")]
        Loading,
    }

    /// <summary>The TreeAnnouncement object.</summary>
    public sealed class TreeAnnouncementObject : JsObject
    {
        /// <summary>What happened: a branch expanded or collapsed, its children started loading, or loading them failed.</summary>
        public Property<AnnouncementChangeTypeChoice> Type => Property<AnnouncementChangeTypeChoice>(name: "type");

        /// <summary>The branch's value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>The branch's text.</summary>
        public Property<string> Label => Property<string>(name: "label");
    }

    /// <summary>The values UI SDK accepts for ApiSetExpandedOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetExpandedOptionsReasonChoice>))]
    public enum ApiSetExpandedOptionsReasonChoice
    {
        /// <summary>find-in-page</summary>
        [JsonStringEnumMemberName("find-in-page")]
        FindInPage,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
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

    /// <summary>The TreeChangeOptions&lt;TreeExpandedChangeReason&gt; object.</summary>
    public sealed class TreeChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetExpandedOptionsReasonChoice?> Reason => Property<ApiSetExpandedOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,
    }

    /// <summary>The TreeChangeOptions&lt;TreeValueChangeReason&gt; object.</summary>
    public sealed class TreeChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetCheckedOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetCheckedOptionsReasonChoice>))]
    public enum ApiSetCheckedOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
    }

    /// <summary>The TreeChangeOptions&lt;TreeCheckedChangeReason&gt; object.</summary>
    public sealed class TreeChangeOptionsObjectTypeType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetCheckedOptionsReasonChoice?> Reason => Property<ApiSetCheckedOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiCheckedStateResult.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiCheckedStateResultChoice>))]
    public enum ApiCheckedStateResultChoice
    {
        /// <summary>indeterminate</summary>
        [JsonStringEnumMemberName("indeterminate")]
        Indeterminate,
    }

    /// <summary>The { getExpanded: () =&gt; string[]; setExpanded: (expanded: string[], options?: TreeChangeOptions&lt;TreeExpandedChangeReason&gt; | undefined) =&gt; boolean; ... 12 more ...; focus: (value?: string | undefined) =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The values of the expanded branches.</summary>
        public MethodResult<string[]> GetExpanded() => Method<string[]>(name: "getExpanded");

        /// <summary>Expands exactly these branches. Returns false when canceled.</summary>
        public MethodResult<bool> SetExpanded(Arg<string[]> @expanded) => Method<bool>([@expanded], name: "setExpanded");

        /// <summary>Expands exactly these branches. Returns false when canceled.</summary>
        public MethodResult<bool> SetExpanded(Arg<string[]> @expanded, TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([@expanded, (Arg<TreeChangeOptionsObject>)@options], name: "setExpanded");

        /// <summary>Whether a branch is expanded.</summary>
        public MethodResult<bool> IsExpanded(Arg<string> @value) => Method<bool>([@value], name: "isExpanded");

        /// <summary>Expands a branch, loading its children first with `loadChildren` when it has none.</summary>
        public MethodResult<bool> Expand(Arg<string> @value) => Method<bool>([@value], name: "expand");

        /// <summary>Expands a branch, loading its children first with `loadChildren` when it has none.</summary>
        public MethodResult<bool> Expand(Arg<string> @value, TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TreeChangeOptionsObject>)@options], name: "expand");

        /// <summary>Collapses a branch. Focus inside it moves to the branch.</summary>
        public MethodResult<bool> Collapse(Arg<string> @value) => Method<bool>([@value], name: "collapse");

        /// <summary>Collapses a branch. Focus inside it moves to the branch.</summary>
        public MethodResult<bool> Collapse(Arg<string> @value, TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TreeChangeOptionsObject>)@options], name: "collapse");

        /// <summary>Expands a collapsed branch, or collapses an expanded one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Expands a collapsed branch, or collapses an expanded one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value, TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TreeChangeOptionsObject>)@options], name: "toggle");

        /// <summary>Expands every branch, and every branch that renders inside one later.</summary>
        public MethodResult<bool> ExpandAll() => Method<bool>(name: "expandAll");

        /// <summary>Expands every branch, and every branch that renders inside one later.</summary>
        public MethodResult<bool> ExpandAll(TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([(Arg<TreeChangeOptionsObject>)@options], name: "expandAll");

        /// <summary>Collapses every branch.</summary>
        public MethodResult<bool> CollapseAll() => Method<bool>(name: "collapseAll");

        /// <summary>Collapses every branch.</summary>
        public MethodResult<bool> CollapseAll(TypedSource<TreeChangeOptionsObject> @options) => Method<bool>([(Arg<TreeChangeOptionsObject>)@options], name: "collapseAll");

        /// <summary>The selected value: a value or `null`, or a list with `mode: "multiple"`.</summary>
        public MethodResult<NativeWebChoice<string, string[]>?> GetValue() => Method<NativeWebChoice<string, string[]>?>(name: "getValue");

        /// <summary>Selects these items.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, string[]>?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects these items.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, string[]>?> @value, TypedSource<TreeChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<TreeChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>The checked value, as `checkStrategy` reports it.</summary>
        public MethodResult<string[]> GetChecked() => Method<string[]>(name: "getChecked");

        /// <summary>Sets the checked value.</summary>
        public MethodResult<bool> SetChecked(Arg<string[]> @checked) => Method<bool>([@checked], name: "setChecked");

        /// <summary>Sets the checked value.</summary>
        public MethodResult<bool> SetChecked(Arg<string[]> @checked, TypedSource<TreeChangeOptionsObjectTypeType> @options) => Method<bool>([@checked, (Arg<TreeChangeOptionsObjectTypeType>)@options], name: "setChecked");

        /// <summary>Whether an item's checkbox is checked, unchecked or `"indeterminate"`.</summary>
        public MethodResult<NativeWebChoice<ApiCheckedStateResultChoice, bool>> CheckedState(Arg<string> @value) => Method<NativeWebChoice<ApiCheckedStateResultChoice, bool>>([@value], name: "checkedState");

        /// <summary>Expands an item's ancestors, scrolls it into view and focuses it.</summary>
        public void Reveal(Arg<string> @value) => Method([@value], name: "reveal");

        /// <summary>Focuses an item, or the item with the tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses an item, or the item with the tab stop.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

    /// <summary>The values UI SDK accepts for CheckStrategy.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckStrategyChoice>))]
    public enum CheckStrategyChoice
    {
        /// <summary>branch</summary>
        [JsonStringEnumMemberName("branch")]
        Branch,

        /// <summary>independent</summary>
        [JsonStringEnumMemberName("independent")]
        Independent,

        /// <summary>leaf</summary>
        [JsonStringEnumMemberName("leaf")]
        Leaf,

        /// <summary>trunk</summary>
        [JsonStringEnumMemberName("trunk")]
        Trunk,
    }

    /// <summary>Data accepted by ItemsItemChildrenEntry.</summary>
    public sealed record TreeItemDataData
    {
        /// <summary>Identifies the item. Unique in the tree.</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>What it shows, and what typeahead matches.</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>Its children. Leave it out for a leaf. An empty array is a branch with no children, or one whose children load when it opens.</summary>
        [JsonPropertyName("children")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public TreeItemDataData[]? Children { get; init; }

        /// <summary>Whether it can't be selected, checked or activated. It can still take focus.</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }

        /// <summary>Makes the item a link to this address.</summary>
        [JsonPropertyName("href")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Href { get; init; }
    }

    /// <summary>The TreeItemData object.</summary>
    public sealed class TreeItemDataObject : JsObject
    {
        /// <summary>Identifies the item. Unique in the tree.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>What it shows, and what typeahead matches.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>Its children. Leave it out for a leaf. An empty array is a branch with no children, or one whose children load when it opens.</summary>
        public LiveObjects<TreeItemDataObject> Children => LiveObjects<TreeItemDataObject>(name: "children", optional: true, nullable: true);

        /// <summary>Its children. Leave it out for a leaf. An empty array is a branch with no children, or one whose children load when it opens.</summary>
        public Property<TreeItemDataData[]?> ChildrenData => Property<TreeItemDataData[]?>(name: "children", optional: true);

        /// <summary>Its children. Leave it out for a leaf. An empty array is a branch with no children, or one whose children load when it opens.</summary>
        public Property<TreeItemDataObject[]?> ChildrenReference => Property<TreeItemDataObject[]?>(name: "children", optional: true);

        /// <summary>Whether it can't be selected, checked or activated. It can still take focus.</summary>
        public Property<bool?> Disabled => Property<bool?>(name: "disabled", optional: true);

        /// <summary>Makes the item a link to this address.</summary>
        public Property<string?> Href => Property<string?>(name: "href", optional: true);
    }

    /// <summary>The AbortSignal object.</summary>
    public sealed class AbortSignalObject : JsObject
    {

    }

    /// <summary>The { signal: AbortSignal; } object.</summary>
    public sealed class LoadChildrenDetailsSignalObject : JsObject
    {
        /// <summary>Accesses signal.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal");

        /// <summary>Accesses signal.</summary>
        public Property<AbortSignalObject> SignalReference => Property<AbortSignalObject>(name: "signal");
    }

    /// <summary>Arguments passed to loadChildren.</summary>
    public sealed class LoadChildrenArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<string> Value => Argument<string>(0);

        /// <summary>details</summary>
        public ReadOnly<LoadChildrenDetailsSignalObject> Details => Argument<LoadChildrenDetailsSignalObject>(1);
    }

    /// <summary>The values UI SDK accepts for Mode.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModeChoice>))]
    public enum ModeChoice
    {
        /// <summary>multiple</summary>
        [JsonStringEnumMemberName("multiple")]
        Multiple,

        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,

        /// <summary>single</summary>
        [JsonStringEnumMemberName("single")]
        Single,
    }

    /// <summary>The { value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; } object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Accesses event.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CustomEvent&lt;{ value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; }&gt; object.</summary>
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ActionDetail Detail => LiveObject<ActionDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ActionDetail> DetailReference => ReadOnly<ActionDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class CheckedchangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail");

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

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailSourceChoice>))]
    public enum CheckedchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;string[], { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class CheckedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetCheckedOptionsReasonChoice> Reason => Property<ApiSetCheckedOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public CheckedchangeEventDetailEventObject EventValue => LiveObject<CheckedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<CheckedchangeEventDetailEventObject?> EventValueReference => Property<CheckedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CheckedchangeEventDetailSourceChoice> Source => Property<CheckedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailValueReasonChoice>))]
    public enum CheckedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string[], TreeCheckedChangeReason&gt; object.</summary>
    public sealed class CheckedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public CheckedChangeDetail Detail => LiveObject<CheckedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<CheckedChangeDetail> DetailReference => ReadOnly<CheckedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class ExpandedchangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;string[], { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class ExpandedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetExpandedOptionsReasonChoice> Reason => Property<ApiSetExpandedOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ExpandedchangeEventDetailEventObject EventValue => LiveObject<ExpandedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ExpandedchangeEventDetailEventObject?> EventValueReference => Property<ExpandedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CheckedchangeEventDetailSourceChoice> Source => Property<CheckedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ExpandedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ExpandedchangeEventDetailValueReasonChoice>))]
    public enum ExpandedchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The UiChangeEvent&lt;string[], TreeExpandedChangeReason&gt; object.</summary>
    public sealed class ExpandedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ExpandedChangeDetail Detail => LiveObject<ExpandedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ExpandedChangeDetail> DetailReference => ReadOnly<ExpandedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: string; index: number; event?: Event | undefined; } object.</summary>
    public sealed class HighlightDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses index.</summary>
        public Property<double> Index => Property<double>(name: "index");

        /// <summary>Accesses event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Accesses event.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CustomEvent&lt;{ value: string; index: number; event?: Event | undefined; }&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string | string[] | null, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | ... 1 more ... | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public CheckedchangeEventDetailEventObject EventValue => LiveObject<CheckedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<CheckedchangeEventDetailEventObject?> EventValueReference => Property<CheckedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CheckedchangeEventDetailSourceChoice> Source => Property<CheckedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<NativeWebChoice<string, string[]>?> Value => Property<NativeWebChoice<string, string[]>?>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;string | string[] | null, TreeValueChangeReason&gt; object.</summary>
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

    /// <summary>Listens to callbacks invoked by the element.</summary>
    public sealed class CallbackHandlers : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>Runs when UI SDK calls loadChildren.</summary>
        public Event<LoadChildrenArguments> LoadChildren => Event<LoadChildrenArguments>("loadChildren");
    }
}

/// <summary>Builds the server-rendered ui-tree element.</summary>
public sealed partial class NativeWebTreeMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree");

    internal NativeWebTreeMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>How many items can be selected.</summary>
    public NativeWebTreeMarkup Mode(NativeWebTreeModeOption value)
    {
        Markup.Set("mode", value switch
        {
            NativeWebTreeModeOption.Multiple => "multiple",
            NativeWebTreeModeOption.None => "none",
            NativeWebTreeModeOption.Single => "single",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The selected value. Pass it to control the selection. `null` selects nothing, and with `mode: "multiple"` it's a list.</summary>
    public NativeWebTreeMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value selected at first, when uncontrolled.</summary>
    public NativeWebTreeMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether moving focus with the keyboard selects, with one item selectable: `"automatic"` selects the focused item, `"manual"` waits for Enter, Space or a press.</summary>
    public NativeWebTreeMarkup Activation(NativeWebTreeActivationOption value)
    {
        Markup.Set("activation", value switch
        {
            NativeWebTreeActivationOption.Automatic => "automatic",
            NativeWebTreeActivationOption.Manual => "manual",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The expanded branches' values. Pass it to control which branches are open. In the attribute, separate values with commas.</summary>
    public NativeWebTreeMarkup Expanded(string value)
    {
        Markup.Set("expanded", value);
        return this;
    }

    /// <summary>The branches expanded at first, when uncontrolled. The ancestors of `current` are added. In the attribute, separate values with commas.</summary>
    public NativeWebTreeMarkup DefaultExpanded(string value)
    {
        Markup.Set("default-expanded", value);
        return this;
    }

    /// <summary>Whether pressing a branch's row expands or collapses it. Its indicator always does.</summary>
    public NativeWebTreeMarkup ExpandOnPress(bool value)
    {
        Markup.Boolean("expand-on-press", value);
        return this;
    }

    /// <summary>Gives every item a tri-state checkbox, kept apart from the selection. Checking a branch checks everything in it, and a branch shows mixed while only some of it is checked. Space checks the focused item.</summary>
    public NativeWebTreeMarkup Checkable(bool value)
    {
        Markup.Boolean("checkable", value);
        return this;
    }

    /// <summary>The checked items' values, as `checkStrategy` reports them. Pass it to control the checkboxes. In the attribute, separate values with commas.</summary>
    public NativeWebTreeMarkup Checked(string value)
    {
        Markup.Set("checked", value);
        return this;
    }

    /// <summary>The items checked at first, when uncontrolled. A branch stands for everything in it. In the attribute, separate values with commas.</summary>
    public NativeWebTreeMarkup DefaultChecked(string value)
    {
        Markup.Set("default-checked", value);
        return this;
    }

    /// <summary>Which items the checked value lists: `"leaf"` the checked leaves, `"trunk"` the outermost fully checked items, `"branch"` every fully checked item, and `"independent"` each item on its own, with no cascading.</summary>
    public NativeWebTreeMarkup CheckStrategy(NativeWebTreeCheckStrategyOption value)
    {
        Markup.Set("check-strategy", value switch
        {
            NativeWebTreeCheckStrategyOption.Branch => "branch",
            NativeWebTreeCheckStrategyOption.Leaf => "leaf",
            NativeWebTreeCheckStrategyOption.Trunk => "trunk",
            NativeWebTreeCheckStrategyOption.Independent => "independent",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>What screen readers hear once an item's action has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebTreeMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>The value of the item for the current page. It gets `aria-current="page"`, takes the tab stop first, and its ancestors expand, at first and whenever it changes.</summary>
    public NativeWebTreeMarkup Current(string value)
    {
        Markup.Set("current", value);
        return this;
    }

    /// <summary>Disables every item. Items stay focusable unless `focusableWhenDisabled` is false.</summary>
    public NativeWebTreeMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether disabled items take focus, so a screen reader still finds them.</summary>
    public NativeWebTreeMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>Whether collapsed branches keep their groups in the page, hidden.</summary>
    public NativeWebTreeMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Keeps collapsed groups in the page as `hidden="until-found"`, so the browser's find in page can match their text and expand them.</summary>
    public NativeWebTreeMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTreeMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-tree-item in the documented composition.</summary>
    public NativeWebTreeMarkup Item(Action<NativeWebTreeItemMarkup> configure)
    {
        var part = new NativeWebTreeItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for mode.</summary>
public enum NativeWebTreeModeOption
{
    /// <summary>multiple</summary>
    Multiple,
    /// <summary>none</summary>
    None,
    /// <summary>single</summary>
    Single
}

/// <summary>Values for activation.</summary>
public enum NativeWebTreeActivationOption
{
    /// <summary>automatic</summary>
    Automatic,
    /// <summary>manual</summary>
    Manual
}

/// <summary>Values for check-strategy.</summary>
public enum NativeWebTreeCheckStrategyOption
{
    /// <summary>branch</summary>
    Branch,
    /// <summary>leaf</summary>
    Leaf,
    /// <summary>trunk</summary>
    Trunk,
    /// <summary>independent</summary>
    Independent
}

/// <summary>Part of `&lt;ui-tree&gt;`.</summary>
public sealed partial class NativeWebTreeGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the group stays findable with `hidden="until-found"` while collapsed. Overrides the tree's.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether the group stays in the page, hidden, while collapsed. Overrides the tree's.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-tree-group element.</summary>
public sealed partial class NativeWebTreeGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree-group");

    internal NativeWebTreeGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the group stays in the page, hidden, while collapsed. Overrides the tree's.</summary>
    public NativeWebTreeGroupMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Whether the group stays findable with `hidden="until-found"` while collapsed. Overrides the tree's.</summary>
    public NativeWebTreeGroupMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tree&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTreeGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTreeGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-tree-item in the documented composition.</summary>
    public NativeWebTreeGroupMarkup Item(Action<NativeWebTreeItemMarkup> configure)
    {
        var part = new NativeWebTreeItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>An item's parent is the item around it, and a group inside it makes it a branch.</summary>
public sealed partial class NativeWebTreeItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether it's a branch. Adapters set it when it has a group; set it yourself for a branch whose children load later.</summary>
    public Property<bool> Branch => Property<bool>(name: "branch");

    /// <summary>Stops it from being selected, checked, expanded or run. It stays focusable unless `focusableWhenDisabled` is false.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The text typeahead matches, when its label isn't plain text.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>Identifies the item, unique in the tree. Passed to `action`, and listed by the value, `expanded` and `checked`.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-tree-item element.</summary>
public sealed partial class NativeWebTreeItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree-item");

    internal NativeWebTreeItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the item, unique in the tree. Passed to `action`, and listed by the value, `expanded` and `checked`.</summary>
    public NativeWebTreeItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Whether it's a branch. Adapters set it when it has a group; set it yourself for a branch whose children load later.</summary>
    public NativeWebTreeItemMarkup Branch(bool value)
    {
        Markup.Boolean("branch", value);
        return this;
    }

    /// <summary>Stops it from being selected, checked, expanded or run. It stays focusable unless `focusableWhenDisabled` is false.</summary>
    public NativeWebTreeItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The text typeahead matches, when its label isn't plain text.</summary>
    public NativeWebTreeItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tree&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTreeItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTreeItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-tree-group in the documented composition.</summary>
    public NativeWebTreeItemMarkup Group(Action<NativeWebTreeGroupMarkup> configure)
    {
        var part = new NativeWebTreeGroupMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-tree-item-label in the documented composition.</summary>
    public NativeWebTreeItemMarkup ItemLabel(Action<NativeWebTreeItemLabelMarkup> configure)
    {
        var part = new NativeWebTreeItemLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-tree&gt;`.</summary>
public sealed partial class NativeWebTreeItemCheckbox : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-tree-item-checkbox element.</summary>
public sealed partial class NativeWebTreeItemCheckboxMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree-item-checkbox");

    internal NativeWebTreeItemCheckboxMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeItemCheckboxMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeItemCheckboxMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeItemCheckboxMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tree&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTreeItemCheckboxMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTreeItemCheckboxMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-tree&gt;`.</summary>
public sealed partial class NativeWebTreeItemIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-tree-item-indicator element.</summary>
public sealed partial class NativeWebTreeItemIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree-item-indicator");

    internal NativeWebTreeItemIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeItemIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeItemIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeItemIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tree&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTreeItemIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTreeItemIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-tree&gt;`.</summary>
public sealed partial class NativeWebTreeItemLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-tree-item-label element.</summary>
public sealed partial class NativeWebTreeItemLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tree-item-label");

    internal NativeWebTreeItemLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTreeItemLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTreeItemLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTreeItemLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tree&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTreeItemLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTreeItemLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-tree-item-indicator in the documented composition.</summary>
    public NativeWebTreeItemLabelMarkup ItemIndicator(Action<NativeWebTreeItemIndicatorMarkup> configure)
    {
        var part = new NativeWebTreeItemIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}
