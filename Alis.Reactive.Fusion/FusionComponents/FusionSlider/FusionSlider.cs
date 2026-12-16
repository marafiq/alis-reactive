using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A slider: EJ2's Slider, a value or a range a person picks by dragging a handle along a track.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "Slider")]
public sealed class FusionSlider<TValue> : FusionComponent, IInputComponent
{
    /// <summary>We can trigger change event whenever Slider value is changed.</summary>
    public Event<FusionSlider.SliderChangeEventArgs> Change => Event<FusionSlider.SliderChangeEventArgs>();

    /// <summary>Fires whenever the Slider value is changed.</summary>
    public Event<FusionSlider.SliderChangeEventArgs> Changed => Event<FusionSlider.SliderChangeEventArgs>();

    /// <summary>Specifies the color to the slider based on given value.</summary>
    public LiveObjects<FusionSlider.ColorRangeDataModel> ColorRange => LiveObjects<FusionSlider.ColorRangeDataModel>();

    /// <summary>Specifies the custom classes to be added to the element used to customize the slider.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionSlider.HTMLElement Element => LiveObject<FusionSlider.HTMLElement>();

    /// <summary>Enable or Disable the animation for slider movement.</summary>
    public Property<bool> EnableAnimation => Property<bool>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the Slider component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enable or Disable the slider.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionSlider.HTMLElement GetRootElement() => ReturnedObject<FusionSlider.HTMLElement>();

    /// <summary>Mirrors EJ2's initialTooltip.</summary>
    public Property<bool> InitialTooltip => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specified the limit within which the slider to be moved.</summary>
    public FusionSlider.LimitDataModel Limits => LiveObject<FusionSlider.LimitDataModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Gets/Sets the maximum value of the slider.</summary>
    public Property<double> Max => Property<double>();

    /// <summary>Gets/Sets the minimum value of the slider.</summary>
    public Property<double> Min => Property<double>();

    /// <summary>Specifies whether to render the slider in vertical or horizontal orientation.</summary>
    public Property<FusionSliderSliderOrientation> Orientation => Property<FusionSliderSliderOrientation>();

    /// <summary>Specifies whether the render the slider in read-only mode to restrict any user interaction.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers when the ticks are rendered on the Slider.</summary>
    public Event<FusionSlider.SliderTickRenderedEventArgs> RenderedTicks => Event<FusionSlider.SliderTickRenderedEventArgs>();

    /// <summary>Triggers on rendering the ticks element in the Slider, which is used to customize the ticks labels dynamically.</summary>
    public Event<FusionSlider.SliderTickEventArgs> RenderingTicks => Event<FusionSlider.SliderTickEventArgs>();

    /// <summary>It is used to reposition slider.</summary>
    public void Reposition() => Method();

    /// <summary>Mirrors EJ2's setTooltip.</summary>
    public void SetTooltip(Arg<string> args) => Method([args]);

    /// <summary>Mirrors EJ2's setTooltip.</summary>
    public void SetTooltip() => Method();

    /// <summary>Specifies whether to show or hide the increase/decrease buttons of Slider to change the slider value.</summary>
    public Property<bool> ShowButtons => Property<bool>();

    /// <summary>Specifies the step value for each value change when the increase / decrease button is clicked or on arrow keys press or on dragging the thumb.</summary>
    public Property<double> Step => Property<double>();

    /// <summary>It is used to render the slider ticks options such as placement and step values.</summary>
    public FusionSlider.TicksDataModel Ticks => LiveObject<FusionSlider.TicksDataModel>();

    /// <summary>Specifies the visibility, position of the tooltip over the slider element.</summary>
    public FusionSlider.TooltipDataModel Tooltip => LiveObject<FusionSlider.TooltipDataModel>();

    /// <summary>Triggers when the Sider tooltip value is changed.</summary>
    public Event<FusionSlider.SliderTooltipEventArgs> TooltipChange => Event<FusionSlider.SliderTooltipEventArgs>();

    /// <summary>Defines the type of the Slider.</summary>
    public Property<FusionSliderSliderType> Type => Property<FusionSliderSliderType>();

    /// <summary>It is used to denote the current value of the Slider.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    /// <summary>Specifies the width of the Slider.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Slider.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Changed);
}

/// <summary>
/// The EJ2 objects <see cref="FusionSlider{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionSlider
{

    /// <summary>It is used to denote the Slider Change/Changed Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SliderChangeEventArgs")]
    public sealed class SliderChangeEventArgs : JsObject
    {
        /// <summary>It is used to get the action applied on the Slider.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>It is used to check whether the event triggered is via user or programmatic way.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>It is used to get the previous value of the Slider.</summary>
        public Property<double> PreviousValue => Property<double>();

        /// <summary>It is used to get the previous value of the Slider.</summary>
        public Property<IReadOnlyList<double>> PreviousValueList => Property<IReadOnlyList<double>>(name: "previousValue");

        /// <summary>It is used to get the current text or formatted text of the Slider, which is placed in tooltip.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>It is used to get the current value of the Slider.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>It is used to get the current value of the Slider.</summary>
        public Property<IReadOnlyList<double>> ValueList => Property<IReadOnlyList<double>>(name: "value");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ColorRangeData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ColorRangeDataModel")]
    public sealed class ColorRangeDataModel : JsObject
    {
        /// <summary>It is used to set the color in the slider bar.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>It is used to get the end value for applying color.</summary>
        public Property<double?> End => Property<double?>(optional: true);

        /// <summary>It is used to get the starting value for applying color.</summary>
        public Property<double?> Start => Property<double?>(optional: true);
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

    /// <summary>Interface for a class LimitData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "LimitDataModel")]
    public sealed class LimitDataModel : JsObject
    {
        /// <summary>It is used to enable the limit in the slider.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>It is used to lock the second handle.</summary>
        public Property<bool> EndHandleFixed => Property<bool>(optional: true);

        /// <summary>It is used to set the maximum end limit value.</summary>
        public Property<double?> MaxEnd => Property<double?>(optional: true);

        /// <summary>It is used to set the maximum start limit value.</summary>
        public Property<double?> MaxStart => Property<double?>(optional: true);

        /// <summary>It is used to set the minimum end limit value.</summary>
        public Property<double?> MinEnd => Property<double?>(optional: true);

        /// <summary>It is used to set the minimum start limit value.</summary>
        public Property<double?> MinStart => Property<double?>(optional: true);

        /// <summary>It is used to lock the first handle.</summary>
        public Property<bool> StartHandleFixed => Property<bool>(optional: true);
    }

    /// <summary>It is used t denote the ticks rendered Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SliderTickRenderedEventArgs")]
    public sealed class SliderTickRenderedEventArgs : JsObject
    {
        /// <summary>It returns the collection of tick elements.</summary>
        public LiveObjects<HTMLElement> TickElements => LiveObjects<HTMLElement>();

        /// <summary>It returns the wrapper of the ticks element.</summary>
        public HTMLElement TicksWrapper => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>It is used to denote the TicksRender Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SliderTickEventArgs")]
    public sealed class SliderTickEventArgs : JsObject
    {
        /// <summary>It is used to get the label text of the tick.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>It is used to get the current tick element.</summary>
        public ElementObject TickElement => LiveObject<ElementObject>();

        /// <summary>It is used to get the value of the tick.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class TicksData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TicksDataModel")]
    public sealed class TicksDataModel : JsObject
    {
        /// <summary>It is used to customize the Slider scale value to the desired format using Internationalization or events(custom formatting).</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>It is used to denote the distance between two major (large) ticks from the scale of the Slider.</summary>
        public Property<double> LargeStep => Property<double>(optional: true);

        /// <summary>It is used to denote the position of the ticks in the Slider.</summary>
        public Property<FusionSliderPlacement> Placement => Property<FusionSliderPlacement>(optional: true);

        /// <summary>We can show or hide the small ticks in the Slider, which will be appeared in between the largeTicks.</summary>
        public Property<bool> ShowSmallTicks => Property<bool>(optional: true);

        /// <summary>It is used to denote the distance between two minor (small) ticks from the scale of the Slider.</summary>
        public Property<double> SmallStep => Property<double>(optional: true);
    }

    /// <summary>Interface for a class TooltipData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TooltipDataModel")]
    public sealed class TooltipDataModel : JsObject
    {
        /// <summary>It is used to customize the Tooltip which accepts custom CSS class names that define specific user-defined styles and themes to be applied on the Tooltip element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>It is used to customize the Tooltip content to the desired format using internationalization or events (custom formatting).</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>It is used to show or hide the Tooltip of Slider Component.</summary>
        public Property<bool> IsVisible => Property<bool>(optional: true);

        /// <summary>It is used to denote the position for the tooltip element in the Slider.</summary>
        public Property<FusionSliderTooltipPlacement> Placement => Property<FusionSliderTooltipPlacement>(optional: true);

        /// <summary>It is used to determine the device mode to show the Tooltip.</summary>
        public Property<FusionSliderTooltipShowOn> ShowOn => Property<FusionSliderTooltipShowOn>(optional: true);
    }

    /// <summary>It is used to denote the TooltipChange Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SliderTooltipEventArgs")]
    public sealed class SliderTooltipEventArgs : JsObject
    {
        /// <summary>It is used to get the text shown in the Slider tooltip.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>It is used to get the value of the Slider.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>It is used to get the value of the Slider.</summary>
        public Property<IReadOnlyList<double>> ValueList => Property<IReadOnlyList<double>>(name: "value");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Element is the most general base class from which all element objects (i.e., objects that represent elements) in a Document inherit.</summary>
    [Mirrors("lib.dom", "Element")]
    public sealed class ElementObject : JsObject
    {
        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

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
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSliderPlacement>))]
public enum FusionSliderPlacement
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,

    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSliderSliderOrientation>))]
public enum FusionSliderSliderOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSliderSliderType>))]
public enum FusionSliderSliderType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's MinRange.</summary>
    [JsonStringEnumMemberName("MinRange")]
    MinRange,

    /// <summary>EJ2's Range.</summary>
    [JsonStringEnumMemberName("Range")]
    Range,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSliderTooltipPlacement>))]
public enum FusionSliderTooltipPlacement
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSliderTooltipShowOn>))]
public enum FusionSliderTooltipShowOn
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Focus.</summary>
    [JsonStringEnumMemberName("Focus")]
    Focus,

    /// <summary>EJ2's Hover.</summary>
    [JsonStringEnumMemberName("Hover")]
    Hover,
}
