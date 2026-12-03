using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show an image with a fallback while it loads or if it fails.</summary>
public sealed partial class NativeWebAvatar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Runs when the image's loading status changes: `"loading"` when it gets a source, `"loaded"`, `"error"`, and `"idle"` when it leaves the page. `event.detail.reason` says why, and `event.detail.event` is the image's `load` or `error` event, or undefined when the status was known at once, like for a cached image.</summary>
    public Event<LoadingstatusChangeEventArgs> LoadingstatusChange => Event<LoadingstatusChangeEventArgs>("loadingstatuschange");

    /// <summary>The values UI SDK accepts for LoadingstatuschangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LoadingstatuschangeEventDetailReasonChoice>))]
    public enum LoadingstatuschangeEventDetailReasonChoice
    {
        /// <summary>image-error</summary>
        [JsonStringEnumMemberName("image-error")]
        ImageError,

        /// <summary>image-load</summary>
        [JsonStringEnumMemberName("image-load")]
        ImageLoad,

        /// <summary>src-change</summary>
        [JsonStringEnumMemberName("src-change")]
        SrcChange,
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

    /// <summary>The values UI SDK accepts for LoadingstatuschangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LoadingstatuschangeEventDetailSourceChoice>))]
    public enum LoadingstatuschangeEventDetailSourceChoice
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

    /// <summary>The values UI SDK accepts for LoadingstatuschangeEventDetailValue.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LoadingstatuschangeEventDetailValueChoice>))]
    public enum LoadingstatuschangeEventDetailValueChoice
    {
        /// <summary>error</summary>
        [JsonStringEnumMemberName("error")]
        Error,

        /// <summary>idle</summary>
        [JsonStringEnumMemberName("idle")]
        Idle,

        /// <summary>loaded</summary>
        [JsonStringEnumMemberName("loaded")]
        Loaded,

        /// <summary>loading</summary>
        [JsonStringEnumMemberName("loading")]
        Loading,
    }

    /// <summary>The UiChangeDetail&lt;AvatarLoadingStatus, { reason: "image-load"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class LoadingstatusChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<LoadingstatuschangeEventDetailReasonChoice> Reason => Property<LoadingstatuschangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<LoadingstatuschangeEventDetailSourceChoice> Source => Property<LoadingstatuschangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<LoadingstatuschangeEventDetailValueChoice> Value => Property<LoadingstatuschangeEventDetailValueChoice>(name: "value");
    }

    /// <summary>The values UI SDK accepts for LoadingstatuschangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LoadingstatuschangeEventDetailValueReasonChoice>))]
    public enum LoadingstatuschangeEventDetailValueReasonChoice
    {
        /// <summary>image-load</summary>
        [JsonStringEnumMemberName("image-load")]
        ImageLoad,
    }

    /// <summary>The UiChangeEvent&lt;AvatarLoadingStatus, AvatarLoadingStatusChangeReason&gt; object.</summary>
    public sealed class LoadingstatusChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public LoadingstatusChangeDetail Detail => LiveObject<LoadingstatusChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<LoadingstatusChangeDetail> DetailReference => ReadOnly<LoadingstatusChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-avatar element.</summary>
public sealed partial class NativeWebAvatarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-avatar");

    internal NativeWebAvatarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAvatarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAvatarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAvatarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebAvatarMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-avatar-fallback in the documented composition.</summary>
    public NativeWebAvatarMarkup Fallback(Action<NativeWebAvatarFallbackMarkup> configure)
    {
        var part = new NativeWebAvatarFallbackMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-avatar&gt;`.</summary>
public sealed partial class NativeWebAvatarFallback : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How long to wait, in milliseconds, before showing the fallback, so a fast image appears without the fallback flashing first. Without one, the fallback shows at once, server markup included.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");
}

/// <summary>Builds the server-rendered ui-avatar-fallback element.</summary>
public sealed partial class NativeWebAvatarFallbackMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-avatar-fallback");

    internal NativeWebAvatarFallbackMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAvatarFallbackMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAvatarFallbackMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAvatarFallbackMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>How long to wait, in milliseconds, before showing the fallback, so a fast image appears without the fallback flashing first. Without one, the fallback shows at once, server markup included.</summary>
    public NativeWebAvatarFallbackMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-avatar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAvatarFallbackMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAvatarFallbackMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
