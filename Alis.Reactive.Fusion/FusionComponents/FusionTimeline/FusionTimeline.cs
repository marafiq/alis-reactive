using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A timeline: EJ2's Timeline, events in the order they happened, each with its time beside it.
/// </summary>
[Mirrors("@syncfusion/ej2-layouts", "Timeline")]
public sealed class FusionTimeline : FusionComponent
{
    /// <summary>Defines the alignment of item content within the Timeline.</summary>
    public Property<FusionTimelineTimelineAlign> Align => Property<FusionTimelineTimelineAlign>();

    /// <summary>Event triggers before rendering each item.</summary>
    public Event<TimelineRenderingEventArgs> BeforeItemRender => Event<TimelineRenderingEventArgs>();

    /// <summary>Defines the CSS class to customize the Timeline appearance.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Defines the list of items.</summary>
    public LiveObjects<TimelineItemModel> Items => LiveObjects<TimelineItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines the orientation type of the Timeline.</summary>
    public Property<FusionTimelineTimelineOrientation> Orientation => Property<FusionTimelineTimelineOrientation>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Defines whether to show the timeline items in reverse order or not.</summary>
    public Property<bool> Reverse => Property<bool>();

    /// <summary>Defines the template content for each timeline item.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Defines the template content for each timeline item. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Provides information about beforeItemRender event callback.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "TimelineRenderingEventArgs")]
    public sealed class TimelineRenderingEventArgs : JsObject
    {
        /// <summary>Provides the timeline element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the index of the current item.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The HTMLElement interface represents any HTML element.</summary>
    [Mirrors("lib.dom", "HTMLElement")]
    public sealed class HTMLElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>Interface for a class TimelineItem.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "TimelineItemModel")]
    public sealed class TimelineItemModel : JsObject
    {
        /// <summary>Defines the text content or template for the Timeline item.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Defines the CSS class to customize the Timeline item appearance.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to enable or disable the timeline item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to include an icon or image in the Timeline item.</summary>
        public Property<string> DotCss => Property<string>(optional: true);

        /// <summary>Defines the additional text content or template to be displayed opposite side of the item.</summary>
        public WriteOnly<string> OppositeContent => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Timeline.template.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "Timeline.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public TemplateArgsItem Item => LiveObject<TemplateArgsItem>();

        /// <summary>Gets itemIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ItemIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Timeline.template.item.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "Timeline.template.item")]
    public sealed class TemplateArgsItem : JsObject
    {
        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets oppositeContent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> OppositeContent => Property<string>();
    }
}

/// <summary>Specifies the alignment of item content within the Timeline.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimelineTimelineAlign>))]
public enum FusionTimelineTimelineAlign
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Alternate.</summary>
    [JsonStringEnumMemberName("Alternate")]
    Alternate,

    /// <summary>EJ2's AlternateReverse.</summary>
    [JsonStringEnumMemberName("AlternateReverse")]
    AlternateReverse,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>Defines the orientation type of the Timeline.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimelineTimelineOrientation>))]
public enum FusionTimelineTimelineOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}
