using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Move between an application’s menus with one tab stop.</summary>
public sealed partial class NativeWebMenubar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the trigger that holds the menubar's tab stop: the one used last, or the first. `isOpen()`: Whether one of its menus is open. `close()`: Closes the open menu, if any, and its submenus. Returns false when the close was canceled or it was already closed.</summary>
    public ApiFocusIsOpenCloseObject Api => LiveObject<ApiFocusIsOpenCloseObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the trigger that holds the menubar's tab stop: the one used last, or the first. `isOpen()`: Whether one of its menus is open. `close()`: Closes the open menu, if any, and its submenus. Returns false when the close was canceled or it was already closed.</summary>
    public ReadOnly<ApiFocusIsOpenCloseObject> ApiReference => ReadOnly<ApiFocusIsOpenCloseObject>(name: "api");

    /// <summary>Opens, closes and focuses the menubar from anywhere. Create one with `createMenubarController()`.</summary>
    public ControllerFocusIsOpenCloseObject Controller => LiveObject<ControllerFocusIsOpenCloseObject>(name: "controller");

    /// <summary>Opens, closes and focuses the menubar from anywhere. Create one with `createMenubarController()`.</summary>
    public Property<ControllerFocusIsOpenCloseObject> ControllerReference => Property<ControllerFocusIsOpenCloseObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Stops every menu from opening. Triggers stay focusable with `aria-disabled`, so the menubar keeps its tab stop and stays discoverable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether arrow keys wrap from the last menu to the first, between triggers and between open menus.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>The `modal` setting of every menu in the menubar that doesn't set its own. `"pointer"`: an outside press only closes the open menu. `true`: also locks scroll, traps focus and makes the rest of the page inert, except the menubar. `false`: outside presses reach what they hit.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>Which arrow keys move between menus: left and right, or up and down. A vertical menubar opens its menus to the side.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The values UI SDK accepts for ApiCloseOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiCloseOptionsReasonChoice>))]
    public enum ApiCloseOptionsReasonChoice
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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>submenu-switch</summary>
        [JsonStringEnumMemberName("submenu-switch")]
        SubmenuSwitch,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>trigger-release</summary>
        [JsonStringEnumMemberName("trigger-release")]
        TriggerRelease,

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

    /// <summary>The ChangeOptions&lt;MenuOpenChangeReason&gt; object.</summary>
    public sealed class ChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiCloseOptionsReasonChoice?> Reason => Property<ApiCloseOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { focus: () =&gt; void; isOpen: () =&gt; boolean; close: (options?: ChangeOptions&lt;MenuOpenChangeReason&gt; | undefined) =&gt; boolean; } object.</summary>
    public sealed class ApiFocusIsOpenCloseObject : JsObject
    {
        /// <summary>Moves focus to the trigger that holds the menubar's tab stop: the one used last, or the first.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Whether one of its menus is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Closes the open menu, if any, and its submenus.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the open menu, if any, and its submenus.</summary>
        public MethodResult<bool> Close(TypedSource<ChangeOptionsObject> @options) => Method<bool>([(Arg<ChangeOptionsObject>)@options], name: "close");
    }

    /// <summary>The AlisCatalogType115 object.</summary>
    public sealed class ControllerFocusIsOpenCloseObject : JsObject
    {
        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Accesses isOpen.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Accesses close.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Accesses close.</summary>
        public MethodResult<bool> Close<TOptions>(Arg<TOptions> @options) => Method<bool>([@options], name: "close");
    }

    /// <summary>The values UI SDK accepts for Modal.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModalChoice>))]
    public enum ModalChoice
    {
        /// <summary>pointer</summary>
        [JsonStringEnumMemberName("pointer")]
        Pointer,
    }

    /// <summary>The values UI SDK accepts for Orientation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OrientationChoice>))]
    public enum OrientationChoice
    {
        /// <summary>horizontal</summary>
        [JsonStringEnumMemberName("horizontal")]
        Horizontal,

        /// <summary>vertical</summary>
        [JsonStringEnumMemberName("vertical")]
        Vertical,
    }
}

/// <summary>Builds the server-rendered ui-menubar element.</summary>
public sealed partial class NativeWebMenubarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menubar");

    internal NativeWebMenubarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenubarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenubarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenubarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which arrow keys move between menus: left and right, or up and down. A vertical menubar opens its menus to the side.</summary>
    public NativeWebMenubarMarkup Orientation(NativeWebMenubarOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebMenubarOrientationOption.Horizontal => "horizontal",
            NativeWebMenubarOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last menu to the first, between triggers and between open menus.</summary>
    public NativeWebMenubarMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Stops every menu from opening. Triggers stay focusable with `aria-disabled`, so the menubar keeps its tab stop and stays discoverable.</summary>
    public NativeWebMenubarMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The `modal` setting of every menu in the menubar that doesn't set its own. `"pointer"`: an outside press only closes the open menu. `true`: also locks scroll, traps focus and makes the rest of the page inert, except the menubar. `false`: outside presses reach what they hit.</summary>
    public NativeWebMenubarMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>The `modal` setting of every menu in the menubar that doesn't set its own. `"pointer"`: an outside press only closes the open menu. `true`: also locks scroll, traps focus and makes the rest of the page inert, except the menubar. `false`: outside presses reach what they hit.</summary>
    public NativeWebMenubarMarkup Modal(NativeWebMenubarModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebMenubarModalOption.Pointer => "pointer",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebMenubarMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebMenubarOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Values for modal.</summary>
public enum NativeWebMenubarModalOption
{
    /// <summary>pointer</summary>
    Pointer
}
