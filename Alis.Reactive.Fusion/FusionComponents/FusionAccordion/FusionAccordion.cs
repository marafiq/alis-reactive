using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// An accordion: EJ2's Accordion, stacked sections a person opens and closes by their headers.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Accordion")]
public sealed class FusionAccordion : FusionComponent
{
    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem(Arg<FusionAccordionAccordionItemModel> item, Arg<int> index) => Method([item, index]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem(Arg<IReadOnlyList<FusionAccordionAccordionItemModel>> item, Arg<int> index) => Method([item, index]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem<TRow>(Arg<TRow> item, Arg<int> index) => Method([item, index]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> item, Arg<int> index) => Method([item, index]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem(Arg<FusionAccordionAccordionItemModel> item) => Method([item]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem(Arg<IReadOnlyList<FusionAccordionAccordionItemModel>> item) => Method([item]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Adds new item to the Accordion with the specified index of the Accordion.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> item) => Method([item]);

    /// <summary>Specifies the animation configuration settings for expanding and collapsing the panel.</summary>
    public AccordionAnimationSettingsModel Animation => LiveObject<AccordionAnimationSettingsModel>();

    /// <summary>The event will be fired while clicking anywhere within the Accordion.</summary>
    public Event<AccordionClickArgs> Clicked => Event<AccordionClickArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the datasource for the accordion items.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Removes the control from the DOM and also removes all its related events.</summary>
    public void Destroy() => Method();

    /// <summary>The event will be fired when the control gets destroyed.</summary>
    public Event<EventObject> Destroyed => Event<EventObject>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Accordion component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables/Disables the specified Accordion item.</summary>
    public void EnableItem(Arg<int> index, Arg<bool> isEnable) => Method([index, isEnable]);

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Expands/Collapses the specified Accordion item.</summary>
    public void ExpandItem(Arg<bool> isExpand, Arg<int> index) => Method([isExpand, index]);

    /// <summary>Expands/Collapses the specified Accordion item.</summary>
    public void ExpandItem(Arg<bool> isExpand) => Method([isExpand]);

    /// <summary>Specifies the options to expand single or multiple panel at a time.</summary>
    public Property<FusionAccordionExpandMode> ExpandMode => Property<FusionAccordionExpandMode>();

    /// <summary>The event will be fired after the item gets collapsed/expanded.</summary>
    public Event<ExpandedEventArgs> Expanded => Event<ExpandedEventArgs>();

    /// <summary>Specifies the expanded items at initial load.</summary>
    public Property<IReadOnlyList<double>> ExpandedIndices => Property<IReadOnlyList<double>>();

    /// <summary>The event will be fired before the item gets collapsed/expanded.</summary>
    public Event<ExpandEventArgs> Expanding => Event<ExpandEventArgs>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the header title template option for accordion items.</summary>
    public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

    /// <summary>Specifies the header title template option for accordion items. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate");

    /// <summary>Specifies the height of the Accordion in pixels/number/percentage.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Accordion in pixels/number/percentage.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Shows or hides the specified item from Accordion.</summary>
    public void HideItem(Arg<int> index, Arg<bool> isHidden) => Method([index, isHidden]);

    /// <summary>Shows or hides the specified item from Accordion.</summary>
    public void HideItem(Arg<int> index) => Method([index]);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the template option for accordion items.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template option for accordion items. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>An array of item that is used to specify Accordion items.</summary>
    public LiveObjects<AccordionItemModel> Items => LiveObjects<AccordionItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Dynamically removes item from Accordion.</summary>
    public void RemoveItem(Arg<int> index) => Method([index]);

    /// <summary>Sets focus to the specified index item header in Accordion.</summary>
    public void Select(Arg<int> index) => Method([index]);

    /// <summary>Specifies the width of the Accordion in pixels/number/percentage.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Accordion in pixels/number/percentage.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Interface for a class AccordionAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "AccordionAnimationSettingsModel")]
    public sealed class AccordionAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation to appear while collapsing the Accordion item.</summary>
        public AccordionActionSettingsModel Collapse => LiveObject<AccordionActionSettingsModel>(optional: true);

        /// <summary>Specifies the animation to appear while expanding the Accordion item.</summary>
        public AccordionActionSettingsModel Expand => LiveObject<AccordionActionSettingsModel>(optional: true);
    }

    /// <summary>An interface that holds options to control the accordion click action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "AccordionClickArgs")]
    public sealed class AccordionClickArgs : JsObject
    {
        /// <summary>Defines whether to cancel the Accordion click action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Accordion Item Object.</summary>
        public AccordionItemModel Item => LiveObject<AccordionItemModel>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>(optional: true);
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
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

    /// <summary>An interface that holds options to control the expanded item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ExpandedEventArgs")]
    public sealed class ExpandedEventArgs : JsObject
    {
        /// <summary>Defines the Accordion Item Content.</summary>
        public HTMLElement Content => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the current Accordion Item Element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the Accordion Item Index.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the expand/collapse state.</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Defines the current Accordion Item Object.</summary>
        public AccordionItemModel Item => LiveObject<AccordionItemModel>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>An interface that holds options to control the expanding item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ExpandEventArgs")]
    public sealed class ExpandEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the Accordion Item Content.</summary>
        public HTMLElement Content => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the current Accordion Item Element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the Accordion Item Index.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the expand/collapse state.</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Defines the current Accordion Item Object.</summary>
        public AccordionItemModel Item => LiveObject<AccordionItemModel>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Accordion.headerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Accordion.headerTemplate")]
    public sealed class HeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets header, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Header => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Accordion.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Accordion.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>Interface for a class AccordionItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "AccordionItemModel")]
    public sealed class AccordionItemModel : JsObject
    {
        /// <summary>Sets the text content to be displayed for the Accordion item.</summary>
        public Property<string?> Content => Property<string?>(optional: true);

        /// <summary>Defines single/multiple classes (separated by a space) are to be used for Accordion item customization.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Sets true to disable an accordion item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Sets the expand (true) or collapse (false) state of the Accordion item.</summary>
        public Property<bool> Expanded => Property<bool>(optional: true);

        /// <summary>Sets the header text to be displayed for the Accordion item.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>Defines an icon with the given custom CSS class that is to be rendered before the header text.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Sets unique ID to accordion item.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>Sets false to hide an accordion item.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class AccordionActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "AccordionActionSettingsModel")]
    public sealed class AccordionActionSettingsModel : JsObject
    {
        /// <summary>Specifies the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation timing function.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the type of animation.</summary>
        public Property<FusionAccordionEffect> Effect => Property<FusionAccordionEffect>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }
}

/// <summary>Interface for a class AccordionItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "AccordionItemModel")]
public sealed class FusionAccordionAccordionItemModel
{
    /// <summary>Sets the text content to be displayed for the Accordion item.</summary>
    [JsonPropertyName("content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Content { get; init; }

    /// <summary>Defines single/multiple classes (separated by a space) are to be used for Accordion item customization.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Sets true to disable an accordion item.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Disabled { get; init; }

    /// <summary>Sets the expand (true) or collapse (false) state of the Accordion item.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expanded { get; init; }

    /// <summary>Sets the header text to be displayed for the Accordion item.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines an icon with the given custom CSS class that is to be rendered before the header text.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Sets unique ID to accordion item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Sets false to hide an accordion item.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAccordionEffect>))]
public enum FusionAccordionEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's FadeOut.</summary>
    [JsonStringEnumMemberName("FadeOut")]
    FadeOut,

    /// <summary>EJ2's FadeZoomIn.</summary>
    [JsonStringEnumMemberName("FadeZoomIn")]
    FadeZoomIn,

    /// <summary>EJ2's FadeZoomOut.</summary>
    [JsonStringEnumMemberName("FadeZoomOut")]
    FadeZoomOut,

    /// <summary>EJ2's FlipLeftDownIn.</summary>
    [JsonStringEnumMemberName("FlipLeftDownIn")]
    FlipLeftDownIn,

    /// <summary>EJ2's FlipLeftDownOut.</summary>
    [JsonStringEnumMemberName("FlipLeftDownOut")]
    FlipLeftDownOut,

    /// <summary>EJ2's FlipLeftUpIn.</summary>
    [JsonStringEnumMemberName("FlipLeftUpIn")]
    FlipLeftUpIn,

    /// <summary>EJ2's FlipLeftUpOut.</summary>
    [JsonStringEnumMemberName("FlipLeftUpOut")]
    FlipLeftUpOut,

    /// <summary>EJ2's FlipRightDownIn.</summary>
    [JsonStringEnumMemberName("FlipRightDownIn")]
    FlipRightDownIn,

    /// <summary>EJ2's FlipRightDownOut.</summary>
    [JsonStringEnumMemberName("FlipRightDownOut")]
    FlipRightDownOut,

    /// <summary>EJ2's FlipRightUpIn.</summary>
    [JsonStringEnumMemberName("FlipRightUpIn")]
    FlipRightUpIn,

    /// <summary>EJ2's FlipRightUpOut.</summary>
    [JsonStringEnumMemberName("FlipRightUpOut")]
    FlipRightUpOut,

    /// <summary>EJ2's FlipXDownIn.</summary>
    [JsonStringEnumMemberName("FlipXDownIn")]
    FlipXDownIn,

    /// <summary>EJ2's FlipXDownOut.</summary>
    [JsonStringEnumMemberName("FlipXDownOut")]
    FlipXDownOut,

    /// <summary>EJ2's FlipXUpIn.</summary>
    [JsonStringEnumMemberName("FlipXUpIn")]
    FlipXUpIn,

    /// <summary>EJ2's FlipXUpOut.</summary>
    [JsonStringEnumMemberName("FlipXUpOut")]
    FlipXUpOut,

    /// <summary>EJ2's FlipYLeftIn.</summary>
    [JsonStringEnumMemberName("FlipYLeftIn")]
    FlipYLeftIn,

    /// <summary>EJ2's FlipYLeftOut.</summary>
    [JsonStringEnumMemberName("FlipYLeftOut")]
    FlipYLeftOut,

    /// <summary>EJ2's FlipYRightIn.</summary>
    [JsonStringEnumMemberName("FlipYRightIn")]
    FlipYRightIn,

    /// <summary>EJ2's FlipYRightOut.</summary>
    [JsonStringEnumMemberName("FlipYRightOut")]
    FlipYRightOut,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottomIn.</summary>
    [JsonStringEnumMemberName("SlideBottomIn")]
    SlideBottomIn,

    /// <summary>EJ2's SlideBottomOut.</summary>
    [JsonStringEnumMemberName("SlideBottomOut")]
    SlideBottomOut,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideLeftIn.</summary>
    [JsonStringEnumMemberName("SlideLeftIn")]
    SlideLeftIn,

    /// <summary>EJ2's SlideLeftOut.</summary>
    [JsonStringEnumMemberName("SlideLeftOut")]
    SlideLeftOut,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideRightIn.</summary>
    [JsonStringEnumMemberName("SlideRightIn")]
    SlideRightIn,

    /// <summary>EJ2's SlideRightOut.</summary>
    [JsonStringEnumMemberName("SlideRightOut")]
    SlideRightOut,

    /// <summary>EJ2's SlideTopIn.</summary>
    [JsonStringEnumMemberName("SlideTopIn")]
    SlideTopIn,

    /// <summary>EJ2's SlideTopOut.</summary>
    [JsonStringEnumMemberName("SlideTopOut")]
    SlideTopOut,

    /// <summary>EJ2's SlideUp.</summary>
    [JsonStringEnumMemberName("SlideUp")]
    SlideUp,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAccordionExpandMode>))]
public enum FusionAccordionExpandMode
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}
