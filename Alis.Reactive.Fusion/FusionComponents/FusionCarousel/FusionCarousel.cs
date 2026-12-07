using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A carousel: EJ2's Carousel, slides a person moves through one at a time.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Carousel")]
public sealed class FusionCarousel : FusionComponent
{
    /// <summary>Defines whether to enable keyboard actions or not.</summary>
    public Property<bool> AllowKeyboardInteraction => Property<bool>();

    /// <summary>Specifies the type of animation effects.</summary>
    public Property<FusionCarouselCarouselAnimationEffect> AnimationEffect => Property<FusionCarouselCarouselAnimationEffect>();

    /// <summary>Defines whether the slide transition is automatic or manual.</summary>
    public Property<bool> AutoPlay => Property<bool>();

    /// <summary>Defines how to show the previous, next and play pause buttons visibility.</summary>
    public Property<FusionCarouselCarouselButtonVisibility> ButtonsVisibility => Property<FusionCarouselCarouselButtonVisibility>();

    /// <summary>Accepts single/multiple classes (separated by a space) to be used for carousel customization.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the datasource for the carousel items.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Method for destroy the carousel component.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Defines whether to enable swipe action in touch devices or not.</summary>
    public Property<bool> EnableTouchSwipe => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the height of the Carousel in pixels/number/percentage.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Carousel in pixels/number/percentage.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Accepts the template for indicator buttons.</summary>
    public WriteOnly<string> IndicatorsTemplate => WriteOnly<string>();

    /// <summary>Accepts the template for indicator buttons. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<IndicatorsTemplateArgs, string> IndicatorsTemplateCallback => Callback<IndicatorsTemplateArgs, string>(name: "indicatorsTemplate");

    /// <summary>Specifies the type of indicators.</summary>
    public Property<FusionCarouselCarouselIndicatorsType> IndicatorsType => Property<FusionCarouselCarouselIndicatorsType>();

    /// <summary>Specifies the interval duration in milliseconds for carousel item transition.</summary>
    public Property<double> Interval => Property<double>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the template option for carousel items.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template option for carousel items. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Allows defining the collection of carousel item to be displayed on the Carousel.</summary>
    public LiveObjects<CarouselItemModel> Items => LiveObjects<CarouselItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines whether the slide transitions loop end or not.</summary>
    public Property<bool> Loop => Property<bool>();

    /// <summary>Method to transit from the current slide to the next slide.</summary>
    public void Next() => Method();

    /// <summary>Accepts the template for next navigation button.</summary>
    public WriteOnly<string> NextButtonTemplate => WriteOnly<string>();

    /// <summary>Accepts the template for next navigation button. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<NextButtonTemplateArgs, string> NextButtonTemplateCallback => Callback<NextButtonTemplateArgs, string>(name: "nextButtonTemplate");

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<CarouselModel> newProp, TypedSource<CarouselModel> oldProp) => Method([(Arg<CarouselModel>)newProp, (Arg<CarouselModel>)oldProp]);

    /// <summary>Enables active slide with partial previous/next slides.</summary>
    public Property<bool> PartialVisible => Property<bool>();

    /// <summary>Method to pause the slides programmatically.</summary>
    public void Pause() => Method();

    /// <summary>Defines whether the slide transition gets pause on hover or not.</summary>
    public Property<bool> PauseOnHover => Property<bool>();

    /// <summary>Method to play the slides programmatically.</summary>
    public void Play() => Method();

    /// <summary>Accepts the template for play/pause button.</summary>
    public WriteOnly<string> PlayButtonTemplate => WriteOnly<string>();

    /// <summary>Accepts the template for play/pause button. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<PlayButtonTemplateArgs, string> PlayButtonTemplateCallback => Callback<PlayButtonTemplateArgs, string>(name: "playButtonTemplate");

    /// <summary>Method to transit from the current slide to the previous slide.</summary>
    public void Prev() => Method();

    /// <summary>Accepts the template for previous navigation button.</summary>
    public WriteOnly<string> PreviousButtonTemplate => WriteOnly<string>();

    /// <summary>Accepts the template for previous navigation button. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<PreviousButtonTemplateArgs, string> PreviousButtonTemplateCallback => Callback<PreviousButtonTemplateArgs, string>(name: "previousButtonTemplate");

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies index of the current carousel item.</summary>
    public Property<int> SelectedIndex => Property<int>();

    /// <summary>Defines whether to show the indicator positions or not.</summary>
    public Property<bool> ShowIndicators => Property<bool>();

    /// <summary>Defines whether to show play button or not.</summary>
    public Property<bool> ShowPlayButton => Property<bool>();

    /// <summary>The event will be fired after the slide changed.</summary>
    public Event<SlideChangedEventArgs> SlideChanged => Event<SlideChangedEventArgs>();

    /// <summary>The event will be fired before the slide change.</summary>
    public Event<SlideChangingEventArgs> SlideChanging => Event<SlideChangingEventArgs>();

    /// <summary>Specifies whether the slide transition should occur while performing swiping via touch/mouse.</summary>
    public Property<FusionCarouselCarouselSwipeMode> SwipeMode => Property<FusionCarouselCarouselSwipeMode>();

    /// <summary>Specifies the width of the Carousel in pixels/number/percentage.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Carousel in pixels/number/percentage.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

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

    /// <summary>What EJ2 passes or holds as Carousel.indicatorsTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Carousel.indicatorsTemplate")]
    public sealed class IndicatorsTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets selectedIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> SelectedIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Carousel.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Carousel.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>Interface for a class CarouselItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "CarouselItemModel")]
    public sealed class CarouselItemModel : JsObject
    {
        /// <summary>Accepts single/multiple classes (separated by a space) to be used for individual carousel item customization.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Accepts the interval duration in milliseconds for individual carousel item transition.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Accepts the template for individual carousel item.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Carousel.nextButtonTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Carousel.nextButtonTemplate")]
    public sealed class NextButtonTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class Carousel.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "CarouselModel")]
    public sealed class CarouselModel : JsObject
    {
        /// <summary>Defines whether to enable keyboard actions or not.</summary>
        public Property<bool> AllowKeyboardInteraction => Property<bool>(optional: true);

        /// <summary>Specifies the type of animation effects.</summary>
        public Property<FusionCarouselCarouselAnimationEffect> AnimationEffect => Property<FusionCarouselCarouselAnimationEffect>(optional: true);

        /// <summary>Defines whether the slide transition is automatic or manual.</summary>
        public Property<bool> AutoPlay => Property<bool>(optional: true);

        /// <summary>Defines how to show the previous, next and play pause buttons visibility.</summary>
        public Property<FusionCarouselCarouselButtonVisibility> ButtonsVisibility => Property<FusionCarouselCarouselButtonVisibility>(optional: true);

        /// <summary>Accepts single/multiple classes (separated by a space) to be used for carousel customization.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Specifies the datasource for the carousel items.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines whether to enable swipe action in touch devices or not.</summary>
        public Property<bool> EnableTouchSwipe => Property<bool>(optional: true);

        /// <summary>Specifies the height of the Carousel in pixels/number/percentage.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the height of the Carousel in pixels/number/percentage.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template for indicator buttons.</summary>
        public WriteOnly<string> IndicatorsTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template for indicator buttons. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<IndicatorsTemplateArgs, string> IndicatorsTemplateCallback => Callback<IndicatorsTemplateArgs, string>(name: "indicatorsTemplate", optional: true);

        /// <summary>Specifies the type of indicators.</summary>
        public Property<FusionCarouselCarouselIndicatorsType> IndicatorsType => Property<FusionCarouselCarouselIndicatorsType>(optional: true);

        /// <summary>Specifies the interval duration in milliseconds for carousel item transition.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Specifies the template option for carousel items.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template option for carousel items. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate", optional: true);

        /// <summary>Allows defining the collection of carousel item to be displayed on the Carousel.</summary>
        public LiveObjects<CarouselItemModel> Items => LiveObjects<CarouselItemModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Defines whether the slide transitions loop end or not.</summary>
        public Property<bool> Loop => Property<bool>(optional: true);

        /// <summary>Accepts the template for next navigation button.</summary>
        public WriteOnly<string> NextButtonTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template for next navigation button. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<NextButtonTemplateArgs, string> NextButtonTemplateCallback => Callback<NextButtonTemplateArgs, string>(name: "nextButtonTemplate", optional: true);

        /// <summary>Enables active slide with partial previous/next slides.</summary>
        public Property<bool> PartialVisible => Property<bool>(optional: true);

        /// <summary>Defines whether the slide transition gets pause on hover or not.</summary>
        public Property<bool> PauseOnHover => Property<bool>(optional: true);

        /// <summary>Accepts the template for play/pause button.</summary>
        public WriteOnly<string> PlayButtonTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template for play/pause button. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<PlayButtonTemplateArgs, string> PlayButtonTemplateCallback => Callback<PlayButtonTemplateArgs, string>(name: "playButtonTemplate", optional: true);

        /// <summary>Accepts the template for previous navigation button.</summary>
        public WriteOnly<string> PreviousButtonTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template for previous navigation button. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<PreviousButtonTemplateArgs, string> PreviousButtonTemplateCallback => Callback<PreviousButtonTemplateArgs, string>(name: "previousButtonTemplate", optional: true);

        /// <summary>Specifies index of the current carousel item.</summary>
        public Property<int> SelectedIndex => Property<int>(optional: true);

        /// <summary>Defines whether to show the indicator positions or not.</summary>
        public Property<bool> ShowIndicators => Property<bool>(optional: true);

        /// <summary>Defines whether to show play button or not.</summary>
        public Property<bool> ShowPlayButton => Property<bool>(optional: true);

        /// <summary>Specifies whether the slide transition should occur while performing swiping via touch/mouse.</summary>
        public Property<FusionCarouselCarouselSwipeMode> SwipeMode => Property<FusionCarouselCarouselSwipeMode>(optional: true);

        /// <summary>Specifies the width of the Carousel in pixels/number/percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Carousel in pixels/number/percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Carousel.playButtonTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Carousel.playButtonTemplate")]
    public sealed class PlayButtonTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as Carousel.previousButtonTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Carousel.previousButtonTemplate")]
    public sealed class PreviousButtonTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>An interface that holds details once slide change done.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "SlideChangedEventArgs")]
    public sealed class SlideChangedEventArgs : JsObject
    {
        /// <summary>Specifies the index of current slide.</summary>
        public Property<int> CurrentIndex => Property<int>();

        /// <summary>Specifies the element of current slide.</summary>
        public HTMLElement CurrentSlide => LiveObject<HTMLElement>();

        /// <summary>Specifies whether the slide transition done through swiping or not.</summary>
        public Property<bool> IsSwiped => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the index of slide from which it changed.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Specifies the element of slide from which it changed.</summary>
        public HTMLElement PreviousSlide => LiveObject<HTMLElement>();

        /// <summary>Specifies the slide direction in which transition occurred.</summary>
        public Property<FusionCarouselCarouselSlideDirection> SlideDirection => Property<FusionCarouselCarouselSlideDirection>();
    }

    /// <summary>An interface that holds details when changing the slide.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "SlideChangingEventArgs")]
    public sealed class SlideChangingEventArgs : JsObject
    {
        /// <summary>Specifies whether the slide transition should occur or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the index of current slide.</summary>
        public Property<int> CurrentIndex => Property<int>();

        /// <summary>Specifies the element of current slide.</summary>
        public HTMLElement CurrentSlide => LiveObject<HTMLElement>();

        /// <summary>Specifies whether the slide transition occur through swiping or not.</summary>
        public Property<bool> IsSwiped => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the index of slide to be changed.</summary>
        public Property<int> NextIndex => Property<int>();

        /// <summary>Specifies the element of slide to be changed.</summary>
        public HTMLElement NextSlide => LiveObject<HTMLElement>();

        /// <summary>Specifies the slide direction in which transition occurs.</summary>
        public Property<FusionCarouselCarouselSlideDirection> SlideDirection => Property<FusionCarouselCarouselSlideDirection>();
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCarouselCarouselAnimationEffect>))]
public enum FusionCarouselCarouselAnimationEffect
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Slide.</summary>
    [JsonStringEnumMemberName("Slide")]
    Slide,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCarouselCarouselButtonVisibility>))]
public enum FusionCarouselCarouselButtonVisibility
{
    /// <summary>EJ2's Hidden.</summary>
    [JsonStringEnumMemberName("Hidden")]
    Hidden,

    /// <summary>EJ2's Visible.</summary>
    [JsonStringEnumMemberName("Visible")]
    Visible,

    /// <summary>EJ2's VisibleOnHover.</summary>
    [JsonStringEnumMemberName("VisibleOnHover")]
    VisibleOnHover,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCarouselCarouselIndicatorsType>))]
public enum FusionCarouselCarouselIndicatorsType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Dynamic.</summary>
    [JsonStringEnumMemberName("Dynamic")]
    Dynamic,

    /// <summary>EJ2's Fraction.</summary>
    [JsonStringEnumMemberName("Fraction")]
    Fraction,

    /// <summary>EJ2's Progress.</summary>
    [JsonStringEnumMemberName("Progress")]
    Progress,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCarouselCarouselSlideDirection>))]
public enum FusionCarouselCarouselSlideDirection
{
    /// <summary>EJ2's Next.</summary>
    [JsonStringEnumMemberName("Next")]
    Next,

    /// <summary>EJ2's Previous.</summary>
    [JsonStringEnumMemberName("Previous")]
    Previous,
}

/// <summary>Specifies the action (touch &amp; mouse) which enables the slide swiping action in carousel.</summary>
public enum FusionCarouselCarouselSwipeMode
{
    /// <summary>EJ2's 2.</summary>
    Mouse = 2,

    /// <summary>EJ2's 1.</summary>
    Touch = 1,
}
