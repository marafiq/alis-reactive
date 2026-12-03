using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Navigate pages with buttons, links, or your router.</summary>
public sealed partial class NativeWebPagination
{
    /// <summary>The controller's methods, undefined until the element connects. `getPage()`: The current page, from 1. `getPageCount()`: How many pages there are. `setPage()`: Goes to a page, clamped to the range. Returns false when canceled or already there. `next()`: Goes to the next page. Returns false on the last page. `previous()`: Goes to the previous page. Returns false on the first page. `first()`: Goes to the first page. `last()`: Goes to the last page.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getPage()`: The current page, from 1. `getPageCount()`: How many pages there are. `setPage()`: Goes to a page, clamped to the range. Returns false when canceled or already there. `next()`: Goes to the next page. Returns false on the last page. `previous()`: Goes to the previous page. Returns false on the first page. `first()`: Goes to the first page. `last()`: Goes to the last page.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>How many pages always show at each end.</summary>
    public Property<double?> Boundaries => Property<double?>(name: "boundaries");

    /// <summary>Pages it from anywhere. Create one with `createPaginationController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Pages it from anywhere. Create one with `createPaginationController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The page it starts on, when uncontrolled.</summary>
    public Property<double?> DefaultPage => Property<double?>(name: "defaultPage");

    /// <summary>Whether every page and step does nothing, like a step at its end. A controller still pages it.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The URL of a page. With it, wrap links instead of buttons.</summary>
    public Callback<GetHrefArguments, string> GetHref => Callback<GetHrefArguments, string>(name: "getHref", optional: true);

    /// <summary>How many pages there are. Or pass `total` and `pageSize`.</summary>
    public Property<double?> PageCount => Property<double?>(name: "pageCount");

    /// <summary>How many items fit on a page, with `total`.</summary>
    public Property<double?> PageSize => Property<double?>(name: "pageSize");

    /// <summary>How many pages show on each side of the current one.</summary>
    public Property<double?> Siblings => Property<double?>(name: "siblings");

    /// <summary>How many items there are, for `pageCount` from `pageSize`.</summary>
    public Property<double?> Total => Property<double?>(name: "total");

    /// <summary>Runs when the page wants to change: a page link (`"item-press"`), the Previous, Next, First or Last part, or a controller (`"imperative"`). `event.preventDefault()` keeps the page, and stops a link from navigating.</summary>
    public Event<PageChangeEventArgs> PageChangeEvent => Event<PageChangeEventArgs>("pagechange");

    /// <summary>The values UI SDK accepts for ApiSetPageOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetPageOptionsReasonChoice>))]
    public enum ApiSetPageOptionsReasonChoice
    {
        /// <summary>first-press</summary>
        [JsonStringEnumMemberName("first-press")]
        FirstPress,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>last-press</summary>
        [JsonStringEnumMemberName("last-press")]
        LastPress,

        /// <summary>next-press</summary>
        [JsonStringEnumMemberName("next-press")]
        NextPress,

        /// <summary>previous-press</summary>
        [JsonStringEnumMemberName("previous-press")]
        PreviousPress,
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

    /// <summary>The PaginationChangeOptions object.</summary>
    public sealed class PaginationChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetPageOptionsReasonChoice?> Reason => Property<ApiSetPageOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getPage: () =&gt; number; getPageCount: () =&gt; number; setPage: (page: number, options?: PaginationChangeOptions | undefined) =&gt; boolean; next: (options?: PaginationChangeOptions | undefined) =&gt; boolean; previous: (options?: PaginationChangeOptions | undefined) =&gt; boolean; first: (options?: PaginationChangeOptions | u... object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The current page, from 1.</summary>
        public MethodResult<double> GetPage() => Method<double>(name: "getPage");

        /// <summary>How many pages there are.</summary>
        public MethodResult<double> GetPageCount() => Method<double>(name: "getPageCount");

        /// <summary>Goes to a page, clamped to the range. Returns false when canceled or already there.</summary>
        public MethodResult<bool> SetPage(Arg<double> @page) => Method<bool>([@page], name: "setPage");

        /// <summary>Goes to a page, clamped to the range. Returns false when canceled or already there.</summary>
        public MethodResult<bool> SetPage(Arg<double> @page, TypedSource<PaginationChangeOptionsObject> @options) => Method<bool>([@page, (Arg<PaginationChangeOptionsObject>)@options], name: "setPage");

        /// <summary>Goes to the next page. Returns false on the last page.</summary>
        public MethodResult<bool> Next() => Method<bool>(name: "next");

        /// <summary>Goes to the next page. Returns false on the last page.</summary>
        public MethodResult<bool> Next(TypedSource<PaginationChangeOptionsObject> @options) => Method<bool>([(Arg<PaginationChangeOptionsObject>)@options], name: "next");

        /// <summary>Goes to the previous page. Returns false on the first page.</summary>
        public MethodResult<bool> Previous() => Method<bool>(name: "previous");

        /// <summary>Goes to the previous page. Returns false on the first page.</summary>
        public MethodResult<bool> Previous(TypedSource<PaginationChangeOptionsObject> @options) => Method<bool>([(Arg<PaginationChangeOptionsObject>)@options], name: "previous");

        /// <summary>Goes to the first page.</summary>
        public MethodResult<bool> First() => Method<bool>(name: "first");

        /// <summary>Goes to the first page.</summary>
        public MethodResult<bool> First(TypedSource<PaginationChangeOptionsObject> @options) => Method<bool>([(Arg<PaginationChangeOptionsObject>)@options], name: "first");

        /// <summary>Goes to the last page.</summary>
        public MethodResult<bool> Last() => Method<bool>(name: "last");

        /// <summary>Goes to the last page.</summary>
        public MethodResult<bool> Last(TypedSource<PaginationChangeOptionsObject> @options) => Method<bool>([(Arg<PaginationChangeOptionsObject>)@options], name: "last");
    }

    /// <summary>Arguments passed to getHref.</summary>
    public sealed class GetHrefArguments : JsObject
    {
        /// <summary>page</summary>
        public ReadOnly<double> Page => Argument<double>(0);
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class PagechangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for PagechangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PagechangeEventDetailSourceChoice>))]
    public enum PagechangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;number, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; } ... object.</summary>
    public sealed class PageChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetPageOptionsReasonChoice> Reason => Property<ApiSetPageOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PagechangeEventDetailEventObject EventValue => LiveObject<PagechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PagechangeEventDetailEventObject?> EventValueReference => Property<PagechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PagechangeEventDetailSourceChoice> Source => Property<PagechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double> Value => Property<double>(name: "value");
    }

    /// <summary>The values UI SDK accepts for PagechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PagechangeEventDetailValueReasonChoice>))]
    public enum PagechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;number, PaginationPageChangeReason&gt; object.</summary>
    public sealed class PageChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PageChangeDetail Detail => LiveObject<PageChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PageChangeDetail> DetailReference => ReadOnly<PageChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-pagination element.</summary>
public sealed partial class NativeWebPaginationMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination");

    internal NativeWebPaginationMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The current page, from 1. Pass it to control the pagination.</summary>
    public NativeWebPaginationMarkup Page(double value)
    {
        Markup.Number("page", value);
        return this;
    }

    /// <summary>The page it starts on, when uncontrolled.</summary>
    public NativeWebPaginationMarkup DefaultPage(double value)
    {
        Markup.Number("default-page", value);
        return this;
    }

    /// <summary>How many pages there are. Or pass `total` and `pageSize`.</summary>
    public NativeWebPaginationMarkup PageCount(double value)
    {
        Markup.Number("page-count", value);
        return this;
    }

    /// <summary>How many items there are, for `pageCount` from `pageSize`.</summary>
    public NativeWebPaginationMarkup Total(double value)
    {
        Markup.Number("total", value);
        return this;
    }

    /// <summary>How many items fit on a page, with `total`.</summary>
    public NativeWebPaginationMarkup PageSize(double value)
    {
        Markup.Number("page-size", value);
        return this;
    }

    /// <summary>How many pages show on each side of the current one.</summary>
    public NativeWebPaginationMarkup Siblings(double value)
    {
        Markup.Number("siblings", value);
        return this;
    }

    /// <summary>How many pages always show at each end.</summary>
    public NativeWebPaginationMarkup Boundaries(double value)
    {
        Markup.Number("boundaries", value);
        return this;
    }

    /// <summary>Whether every page and step does nothing, like a step at its end. A controller still pages it.</summary>
    public NativeWebPaginationMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebPaginationMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-pagination-list in the documented composition.</summary>
    public NativeWebPaginationMarkup List(Action<NativeWebPaginationListMarkup> configure)
    {
        var part = new NativeWebPaginationListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationEllipsis : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-ellipsis element.</summary>
public sealed partial class NativeWebPaginationEllipsisMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-ellipsis");

    internal NativeWebPaginationEllipsisMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationEllipsisMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationEllipsisMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationEllipsisMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationEllipsisMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPaginationEllipsisMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationFirst : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-first element.</summary>
public sealed partial class NativeWebPaginationFirstMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-first");

    internal NativeWebPaginationFirstMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationFirstMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationFirstMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationFirstMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationFirstMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-item element.</summary>
public sealed partial class NativeWebPaginationItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-item");

    internal NativeWebPaginationItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPaginationItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-pagination-ellipsis in the documented composition.</summary>
    public NativeWebPaginationItemMarkup Ellipsis(Action<NativeWebPaginationEllipsisMarkup> configure)
    {
        var part = new NativeWebPaginationEllipsisMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-pagination-link in the documented composition.</summary>
    public NativeWebPaginationItemMarkup Link(Action<NativeWebPaginationLinkMarkup> configure)
    {
        var part = new NativeWebPaginationLinkMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-pagination-next in the documented composition.</summary>
    public NativeWebPaginationItemMarkup Next(Action<NativeWebPaginationNextMarkup> configure)
    {
        var part = new NativeWebPaginationNextMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-pagination-previous in the documented composition.</summary>
    public NativeWebPaginationItemMarkup Previous(Action<NativeWebPaginationPreviousMarkup> configure)
    {
        var part = new NativeWebPaginationPreviousMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationLast : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-last element.</summary>
public sealed partial class NativeWebPaginationLastMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-last");

    internal NativeWebPaginationLastMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationLastMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationLastMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationLastMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationLastMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationLink : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The page the link goes to, from 1.</summary>
    public Property<double?> Page => Property<double?>(name: "page");
}

/// <summary>Builds the server-rendered ui-pagination-link element.</summary>
public sealed partial class NativeWebPaginationLinkMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-link");

    internal NativeWebPaginationLinkMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationLinkMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationLinkMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationLinkMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The page the link goes to, from 1.</summary>
    public NativeWebPaginationLinkMarkup Page(double value)
    {
        Markup.Number("page", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationLinkMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-list element.</summary>
public sealed partial class NativeWebPaginationListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-list");

    internal NativeWebPaginationListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPaginationListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-pagination-item in the documented composition.</summary>
    public NativeWebPaginationListMarkup Item(Action<NativeWebPaginationItemMarkup> configure)
    {
        var part = new NativeWebPaginationItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationNext : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-next element.</summary>
public sealed partial class NativeWebPaginationNextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-next");

    internal NativeWebPaginationNextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationNextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationNextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationNextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationNextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-pagination&gt;`.</summary>
public sealed partial class NativeWebPaginationPrevious : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-pagination-previous element.</summary>
public sealed partial class NativeWebPaginationPreviousMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-pagination-previous");

    internal NativeWebPaginationPreviousMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPaginationPreviousMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPaginationPreviousMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPaginationPreviousMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-pagination&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPaginationPreviousMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
