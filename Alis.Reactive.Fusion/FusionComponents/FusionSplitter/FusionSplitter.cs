using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A splitter: EJ2's Splitter, panes side by side a person resizes by dragging the bar between them, or collapses and expands.
/// </summary>
[Mirrors("@syncfusion/ej2-layouts", "Splitter")]
public sealed class FusionSplitter : FusionComponent
{
    /// <summary>Allows you to add a pane dynamically to the specified index position by passing the pane properties.</summary>
    public void AddPane(Arg<FusionSplitterPanePropertiesModel> paneProperties, Arg<int> index) => Method([paneProperties, index]);

    /// <summary>Triggers when before panes get collapsed.</summary>
    public Event<BeforeExpandEventArgs> BeforeCollapse => Event<BeforeExpandEventArgs>();

    /// <summary>Triggers when before panes get expanded.</summary>
    public Event<BeforeExpandEventArgs> BeforeExpand => Event<BeforeExpandEventArgs>();

    /// <summary>Event triggers before sanitize the value.</summary>
    public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

    /// <summary>collapses corresponding pane based on the index is passed.</summary>
    public void Collapse(Arg<int> index) => Method([index]);

    /// <summary>Triggers when after panes get collapsed.</summary>
    public Event<ExpandedEventArgs> Collapsed => Event<ExpandedEventArgs>();

    /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on the root element of the Splitter.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the control from the DOM and also removes all its related events.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables or disables the persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Specifies the value whether splitter panes are reordered or not .</summary>
    public Property<bool> EnableReversePanes => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies boolean value that indicates whether the component is enabled or disabled.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>expands corresponding pane based on the index is passed.</summary>
    public void Expand(Arg<int> index) => Method([index]);

    /// <summary>Triggers when after panes get expanded.</summary>
    public Event<ExpandedEventArgs> Expanded => Event<ExpandedEventArgs>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the height of the Splitter component that accepts both string and number values.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>Specifies a value that indicates whether to align the split panes horizontally or vertically.</summary>
    public Property<FusionSplitterOrientation> Orientation => Property<FusionSplitterOrientation>();

    /// <summary>Configures the individual pane behaviors such as content, size, resizable, minimum, maximum validation, collapsible and collapsed.</summary>
    public LiveObjects<PanePropertiesModel> PaneSettings => LiveObjects<PanePropertiesModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Allows you to remove the specified pane dynamically by passing its index value.</summary>
    public void RemovePane(Arg<int> index) => Method([index]);

    /// <summary>Triggers when the split pane is started to resize.</summary>
    public Event<ResizeEventArgs> ResizeStart => Event<ResizeEventArgs>();

    /// <summary>Triggers when the resizing of split pane is stopped.</summary>
    public Event<ResizingEventArgs> ResizeStop => Event<ResizingEventArgs>();

    /// <summary>Triggers when a split pane is being resized.</summary>
    public Event<ResizingEventArgs> Resizing => Event<ResizingEventArgs>();

    /// <summary>Specifies the size of the separator line for both horizontal or vertical orientation.</summary>
    public Property<double?> SeparatorSize => Property<double?>();

    /// <summary>Specifies the width of the Splitter control, which accepts both string and number values as width.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>Provides information about a BeforeExpand event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "BeforeExpandEventArgs")]
    public sealed class BeforeExpandEventArgs : JsObject
    {
        /// <summary>cancel argument.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>To access root element after control created.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Index of pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>To get pane elements.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Respective split-bar element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a Expanded event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ExpandedEventArgs")]
    public sealed class ExpandedEventArgs : JsObject
    {
        /// <summary>To access root element after control created.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Index of pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>To get pane elements.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Respective split-bar element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>L10n modules provides localized text for different culture.</summary>
    [Mirrors("@syncfusion/ej2-base", "L10n")]
    public sealed class L10n : JsObject
    {
        /// <summary>Returns current locale text for the property based on the culture name and control name.</summary>
        public MethodResult<string> GetConstant(Arg<string> prop) => Method<string>([prop]);

        /// <summary>Sets the locale text.</summary>
        public void SetLocale(Arg<string> locale) => Method([locale]);
    }

    /// <summary>Interface for a class PaneProperties.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "PanePropertiesModel")]
    public sealed class PanePropertiesModel : JsObject
    {
        /// <summary>Specifies whether a pane is collapsed or not collapsed at the initial rendering of splitter.</summary>
        public Property<bool> Collapsed => Property<bool>(optional: true);

        /// <summary>Specifies whether a pane is collapsible or not collapsible.</summary>
        public Property<bool> Collapsible => Property<bool>(optional: true);

        /// <summary>Specifies the content of split pane as plain text, HTML markup, or any other JavaScript controls.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the content of split pane as plain text, HTML markup, or any other JavaScript controls.</summary>
        public HTMLElement ContentElement => LiveObject<HTMLElement>(name: "content", optional: true);

        /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on corresponding pane of the Splitter.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the maximum size of a pane.</summary>
        public Property<string?> Max => Property<string?>(optional: true);

        /// <summary>Specifies the minimum size of a pane.</summary>
        public Property<string?> Min => Property<string?>(optional: true);

        /// <summary>Specifies the value whether a pane is resizable.</summary>
        public Property<bool> Resizable => Property<bool>(optional: true);

        /// <summary>Configures the properties for each pane.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Provides information about a Resize event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizeEventArgs")]
    public sealed class ResizeEventArgs : JsObject
    {
        /// <summary>Control the resize action whether the resize action happens continuously.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a Resizing event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizingEventArgs")]
    public sealed class ResizingEventArgs : JsObject
    {
        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains a pane size when it resizes.</summary>
        public Property<IReadOnlyList<double>> PaneSize => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }
}

/// <summary>Interface for a class PaneProperties.</summary>
[Mirrors("@syncfusion/ej2-layouts", "PanePropertiesModel")]
public sealed class FusionSplitterPanePropertiesModel
{
    /// <summary>Specifies whether a pane is collapsed or not collapsed at the initial rendering of splitter.</summary>
    [JsonPropertyName("collapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Collapsed { get; init; }

    /// <summary>Specifies whether a pane is collapsible or not collapsible.</summary>
    [JsonPropertyName("collapsible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Collapsible { get; init; }

    /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on corresponding pane of the Splitter.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the maximum size of a pane.</summary>
    [JsonPropertyName("max")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Max { get; init; }

    /// <summary>Specifies the minimum size of a pane.</summary>
    [JsonPropertyName("min")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Min { get; init; }

    /// <summary>Specifies the value whether a pane is resizable.</summary>
    [JsonPropertyName("resizable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Resizable { get; init; }

    /// <summary>Configures the properties for each pane.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSplitterOrientation>))]
public enum FusionSplitterOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}
