using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show dated events in order, like an activity feed, a changelog or an order's progress, with arrow keys between them.</summary>
public sealed partial class NativeWebTimeline : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to an event by its `value`, or to the event that holds the tab stop.</summary>
    public ApiFocusObject Api => LiveObject<ApiFocusObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to an event by its `value`, or to the event that holds the tab stop.</summary>
    public ReadOnly<ApiFocusObject> ApiReference => ReadOnly<ApiFocusObject>(name: "api");

    /// <summary>Whether a feed is loading or changing events, which sets `aria-busy` so screen readers wait until it's done. Only a feed reads it.</summary>
    public Property<bool> Busy => Property<bool>(name: "busy");

    /// <summary>Focuses an event from anywhere. Create one with `createTimelineController()`.</summary>
    public ApiFocusObject Controller => LiveObject<ApiFocusObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Focuses an event from anywhere. Create one with `createTimelineController()`.</summary>
    public Property<ApiFocusObject?> ControllerReference => Property<ApiFocusObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the events are a feed that loads more as people scroll, rather than a list. Each event becomes an article with its position, and Page Down and Page Up move between them from anywhere inside one.</summary>
    public Property<bool> Feed => Property<bool>(name: "feed");

    /// <summary>Whether arrow keys wrap from the last event to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Which arrow keys move between events: up and down, or left and right.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The { focus: (value?: string | undefined) =&gt; void; } object.</summary>
    public sealed class ApiFocusObject : JsObject
    {
        /// <summary>Moves focus to an event by its `value`, or to the event that holds the tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Moves focus to an event by its `value`, or to the event that holds the tab stop.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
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

/// <summary>Builds the server-rendered ui-timeline element.</summary>
public sealed partial class NativeWebTimelineMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline");

    internal NativeWebTimelineMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which arrow keys move between events: up and down, or left and right.</summary>
    public NativeWebTimelineMarkup Orientation(NativeWebTimelineOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebTimelineOrientationOption.Horizontal => "horizontal",
            NativeWebTimelineOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last event to the first.</summary>
    public NativeWebTimelineMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Whether the events are a feed that loads more as people scroll, rather than a list. Each event becomes an article with its position, and Page Down and Page Up move between them from anywhere inside one.</summary>
    public NativeWebTimelineMarkup Feed(bool value)
    {
        Markup.Boolean("feed", value);
        return this;
    }

    /// <summary>Whether a feed is loading or changing events, which sets `aria-busy` so screen readers wait until it's done. Only a feed reads it.</summary>
    public NativeWebTimelineMarkup Busy(bool value)
    {
        Markup.Boolean("busy", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTimelineMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-timeline-item in the documented composition.</summary>
    public NativeWebTimelineMarkup Item(Action<NativeWebTimelineItemMarkup> configure)
    {
        var part = new NativeWebTimelineItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebTimelineOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-timeline&gt;`.</summary>
public sealed partial class NativeWebTimelineConnector : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-timeline-connector element.</summary>
public sealed partial class NativeWebTimelineConnectorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-connector");

    internal NativeWebTimelineConnectorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineConnectorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineConnectorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineConnectorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineConnectorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTimelineConnectorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-timeline&gt;`.</summary>
public sealed partial class NativeWebTimelineDescription : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-timeline-description element.</summary>
public sealed partial class NativeWebTimelineDescriptionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-description");

    internal NativeWebTimelineDescriptionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineDescriptionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineDescriptionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineDescriptionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineDescriptionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTimelineDescriptionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-timeline&gt;`.</summary>
public sealed partial class NativeWebTimelineItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Where the event stands in a process. The `"current"` one sets `aria-current="step"` and takes the tab stop first.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>Names the event for the controller's `focus()`. Generated when left out.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>The values UI SDK accepts for Status.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<StatusChoice>))]
    public enum StatusChoice
    {
        /// <summary>complete</summary>
        [JsonStringEnumMemberName("complete")]
        Complete,

        /// <summary>current</summary>
        [JsonStringEnumMemberName("current")]
        Current,

        /// <summary>upcoming</summary>
        [JsonStringEnumMemberName("upcoming")]
        Upcoming,
    }
}

/// <summary>Builds the server-rendered ui-timeline-item element.</summary>
public sealed partial class NativeWebTimelineItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-item");

    internal NativeWebTimelineItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Names the event for the controller's `focus()`. Generated when left out.</summary>
    public NativeWebTimelineItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Where the event stands in a process. The `"current"` one sets `aria-current="step"` and takes the tab stop first.</summary>
    public NativeWebTimelineItemMarkup Status(NativeWebTimelineItemStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebTimelineItemStatusOption.Complete => "complete",
            NativeWebTimelineItemStatusOption.Current => "current",
            NativeWebTimelineItemStatusOption.Upcoming => "upcoming",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTimelineItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-timeline-connector in the documented composition.</summary>
    public NativeWebTimelineItemMarkup Connector(Action<NativeWebTimelineConnectorMarkup> configure)
    {
        var part = new NativeWebTimelineConnectorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-timeline-description in the documented composition.</summary>
    public NativeWebTimelineItemMarkup Description(Action<NativeWebTimelineDescriptionMarkup> configure)
    {
        var part = new NativeWebTimelineDescriptionMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-timeline-marker in the documented composition.</summary>
    public NativeWebTimelineItemMarkup Marker(Action<NativeWebTimelineMarkerMarkup> configure)
    {
        var part = new NativeWebTimelineMarkerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-timeline-time in the documented composition.</summary>
    public NativeWebTimelineItemMarkup Time(Action<NativeWebTimelineTimeMarkup> configure)
    {
        var part = new NativeWebTimelineTimeMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-timeline-title in the documented composition.</summary>
    public NativeWebTimelineItemMarkup Title(Action<NativeWebTimelineTitleMarkup> configure)
    {
        var part = new NativeWebTimelineTitleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for status.</summary>
public enum NativeWebTimelineItemStatusOption
{
    /// <summary>complete</summary>
    Complete,
    /// <summary>current</summary>
    Current,
    /// <summary>upcoming</summary>
    Upcoming
}

/// <summary>Part of `&lt;ui-timeline&gt;`.</summary>
public sealed partial class NativeWebTimelineMarker : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-timeline-marker element.</summary>
public sealed partial class NativeWebTimelineMarkerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-marker");

    internal NativeWebTimelineMarkerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineMarkerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineMarkerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineMarkerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineMarkerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTimelineMarkerMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Binds to the `&lt;time&gt;` inside it, so its `datetime` stays machine readable.</summary>
public sealed partial class NativeWebTimelineTime : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-timeline-time element.</summary>
public sealed partial class NativeWebTimelineTimeMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-time");

    internal NativeWebTimelineTimeMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineTimeMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineTimeMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineTimeMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineTimeMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-timeline&gt;`.</summary>
public sealed partial class NativeWebTimelineTitle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-timeline-title element.</summary>
public sealed partial class NativeWebTimelineTitleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-timeline-title");

    internal NativeWebTimelineTitleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTimelineTitleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTimelineTitleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTimelineTitleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-timeline&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTimelineTitleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTimelineTitleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
