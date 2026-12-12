using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A rating: EJ2's Rating, a row of symbols a person clicks to give a score.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "Rating")]
public sealed class FusionRating : FusionComponent, IInputComponent
{
    /// <summary>Defines whether to show or hide the reset button in a rating component.</summary>
    public Property<bool> AllowReset => Property<bool>();

    /// <summary>Event callback that is raised before rendering each item.</summary>
    public Event<RatingItemEventArgs> BeforeItemRender => Event<RatingItemEventArgs>();

    /// <summary>Defines one or more CSS classes that can be used to customize the appearance of a rating component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the Rating instance.</summary>
    public void Destroy() => Method();

    /// <summary>Defines whether a rating component is enabled or disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines the template that defines the appearance of each un-rated item in a rating component.</summary>
    public WriteOnly<string> EmptyTemplate => WriteOnly<string>();

    /// <summary>Defines the template that defines the appearance of each un-rated item in a rating component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<EmptyTemplateArgs, string> EmptyTemplateCallback => Callback<EmptyTemplateArgs, string>(name: "emptyTemplate");

    /// <summary>Defines whether to add animation (to provide visual feedback to the user) when an item in a rating component is hovered.</summary>
    public Property<bool> EnableAnimation => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Defines whether to select all the items before the selected item should be in selected state in a rating component.</summary>
    public Property<bool> EnableSingleSelection => Property<bool>();

    /// <summary>Defines the template that defines the appearance of each rated item in a rating component.</summary>
    public WriteOnly<string> FullTemplate => WriteOnly<string>();

    /// <summary>Defines the template that defines the appearance of each rated item in a rating component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<FullTemplateArgs, string> FullTemplateCallback => Callback<FullTemplateArgs, string>(name: "fullTemplate");

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Defines the specific number of items (symbols) in rating component.</summary>
    public Property<int> ItemsCount => Property<int>();

    /// <summary>Defines the position of the label in rating component.</summary>
    public Property<FusionRatingLabelPosition> LabelPosition => Property<FusionRatingLabelPosition>();

    /// <summary>Defines the template that used as label over default label of the rating.</summary>
    public WriteOnly<string> LabelTemplate => WriteOnly<string>();

    /// <summary>Defines the template that used as label over default label of the rating. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<LabelTemplateArgs, string> LabelTemplateCallback => Callback<LabelTemplateArgs, string>(name: "labelTemplate");

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines the value that specifies minimum rating that a user can select.</summary>
    public Property<double> Min => Property<double>();

    /// <summary>Event callback that is raised when a user hovers over an item.</summary>
    public Event<RatingHoverEventArgs> OnItemHover => Event<RatingHoverEventArgs>();

    /// <summary>Defines the precision type of the rating which used to component the granularity of the rating, allowing users to provide ratings with varying levels of precision.</summary>
    public Property<FusionRatingPrecisionType> Precision => Property<FusionRatingPrecisionType>();

    /// <summary>Defines a boolean value that specifies whether the read-only mode is enabled for a rating component, which prevents the user from modifying or interacting with the rating value but allows them to read it.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's render.</summary>
    public void Render() => Method();

    /// <summary>Reset’s the value to minimum.</summary>
    public void Reset() => Method();

    /// <summary>Defines a value that specifies whether to display a label that shows the current value of a rating.</summary>
    public Property<bool> ShowLabel => Property<bool>();

    /// <summary>Defines a value that defines whether to show tooltip for the items.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>Defines the template that used as tooltip content over default tooltip content of the rating.</summary>
    public WriteOnly<string> TooltipTemplate => WriteOnly<string>();

    /// <summary>Defines the template that used as tooltip content over default tooltip content of the rating. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TooltipTemplateArgs, string> TooltipTemplateCallback => Callback<TooltipTemplateArgs, string>(name: "tooltipTemplate");

    /// <summary>Defines the current rating value which used to display and update the rating selected by the user.</summary>
    public Property<double> Value => Property<double>();

    /// <summary>Event callback that is raised when the value is changed.</summary>
    public Event<RatingChangedEventArgs> ValueChanged => Event<RatingChangedEventArgs>();

    /// <summary>Defines a value that indicates whether the rating component is visible or hidden.</summary>
    public Property<bool> Visible => Property<bool>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: ValueChanged);

    /// <summary>Provides information about beforeItemRender event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RatingItemEventArgs")]
    public sealed class RatingItemEventArgs : JsObject
    {
        /// <summary>Provides the rating item element reference.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the place value of the item.</summary>
        public Property<double> Value => Property<double>();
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

    /// <summary>What EJ2 passes or holds as Rating.emptyTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Rating.emptyTemplate")]
    public sealed class EmptyTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets ratingValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RatingValue => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Rating.fullTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Rating.fullTemplate")]
    public sealed class FullTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets ratingValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RatingValue => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Rating.labelTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Rating.labelTemplate")]
    public sealed class LabelTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>Provides information about onItemHover event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RatingHoverEventArgs")]
    public sealed class RatingHoverEventArgs : JsObject
    {
        /// <summary>Provides the rating item element reference.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the hover value at hovered point of rating.</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Rating.tooltipTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Rating.tooltipTemplate")]
    public sealed class TooltipTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>Provides information about valueChanged event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RatingChangedEventArgs")]
    public sealed class RatingChangedEventArgs : JsObject
    {
        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Provides whether the change is triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the previous value.</summary>
        public Property<double> PreviousValue => Property<double>();

        /// <summary>Provides the current value.</summary>
        public Property<double> Value => Property<double>();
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
}

/// <summary>Defines where to position the label in rating.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRatingLabelPosition>))]
public enum FusionRatingLabelPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>Defines the precision type of the rating.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRatingPrecisionType>))]
public enum FusionRatingPrecisionType
{
    /// <summary>EJ2's Exact.</summary>
    [JsonStringEnumMemberName("Exact")]
    Exact,

    /// <summary>EJ2's Full.</summary>
    [JsonStringEnumMemberName("Full")]
    Full,

    /// <summary>EJ2's Half.</summary>
    [JsonStringEnumMemberName("Half")]
    Half,

    /// <summary>EJ2's Quarter.</summary>
    [JsonStringEnumMemberName("Quarter")]
    Quarter,
}
