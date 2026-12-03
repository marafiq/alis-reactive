using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Run an action, show that it's working, and keep it reachable when disabled.</summary>
public sealed partial class NativeWebButton : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Stops presses. The button is natively disabled, so it leaves the tab order and its form doesn't submit through it, unless `focusableWhenDisabled` is set.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled button in the tab order with `aria-disabled` instead of the native attribute, so it can hold focus while it becomes disabled and host a tooltip that says why. Presses still do nothing.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>What screen readers hear once the button has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>Fires on action.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>The values UI SDK accepts for ActionEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ActionEventDetailSourceChoice>))]
    public enum ActionEventDetailSourceChoice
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

    /// <summary>The UiActionDetail object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>How it was pressed, like `"mouse"`, `"keyboard"` or `"agent"`. When an</summary>
        public Property<ActionEventDetailSourceChoice> Source => Property<ActionEventDetailSourceChoice>(name: "source");
    }

    /// <summary>The CustomEvent&lt;UiActionDetail&gt; object.</summary>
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
}

/// <summary>Builds the server-rendered ui-button element.</summary>
public sealed partial class NativeWebButtonMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-button");

    internal NativeWebButtonMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebButtonMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebButtonMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebButtonMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops presses. The button is natively disabled, so it leaves the tab order and its form doesn't submit through it, unless `focusableWhenDisabled` is set.</summary>
    public NativeWebButtonMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled button in the tab order with `aria-disabled` instead of the native attribute, so it can hold focus while it becomes disabled and host a tooltip that says why. Presses still do nothing.</summary>
    public NativeWebButtonMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>What screen readers hear once the button has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebButtonMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebButtonMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}
