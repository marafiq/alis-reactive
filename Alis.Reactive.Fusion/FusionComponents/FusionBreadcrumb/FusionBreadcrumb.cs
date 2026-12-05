using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A breadcrumb: EJ2's Breadcrumb, the trail of places above the current one, each a link back.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Breadcrumb")]
public sealed class FusionBreadcrumb : FusionComponent
{
    /// <summary>Specifies the Url of the active Breadcrumb item.</summary>
    public Property<string> ActiveItem => Property<string>();

    /// <summary>Triggers while rendering each breadcrumb item.</summary>
    public Event<BreadcrumbBeforeItemRenderEventArgs> BeforeItemRender => Event<BreadcrumbBeforeItemRenderEventArgs>();

    /// <summary>Defines class/multiple classes separated by a space in the Breadcrumb element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Enable or disable the breadcrumb, when set to true, the breadcrumb will be disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable the active item navigation, when set to true, active item will be navigable.</summary>
    public Property<bool> EnableActiveItemNavigation => Property<bool>();

    /// <summary>Enable or disable the item's navigation, when set to false, each item navigation will be prevented.</summary>
    public Property<bool> EnableNavigation => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers while clicking the breadcrumb item.</summary>
    public Event<BreadcrumbClickEventArgs> ItemClick => Event<BreadcrumbClickEventArgs>();

    /// <summary>Specifies the template for Breadcrumb item.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for Breadcrumb item.</summary>
    public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Defines the list of Breadcrumb items.</summary>
    public LiveObjects<BreadcrumbItemModel> Items => LiveObjects<BreadcrumbItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies an integer to enable overflow behavior when the Breadcrumb items count exceeds and it is based on the overflowMode property.</summary>
    public Property<double> MaxItems => Property<double>();

    /// <summary>Specifies the overflow mode of the Breadcrumb item when it exceeds maxItems count.</summary>
    public Property<FusionBreadcrumbBreadcrumbOverflowMode> OverflowMode => Property<FusionBreadcrumbBreadcrumbOverflowMode>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies the separator template for Breadcrumb.</summary>
    public WriteOnly<string> SeparatorTemplate => WriteOnly<string>();

    /// <summary>Specifies the separator template for Breadcrumb.</summary>
    public Callback<SeparatorTemplateArgs, string> SeparatorTemplateCallback => Callback<SeparatorTemplateArgs, string>(name: "separatorTemplate");

    /// <summary>Defines the Url based on which the Breadcrumb items are generated.</summary>
    public Property<string> Url => Property<string>();

    /// <summary>Interface for before item render event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BreadcrumbBeforeItemRenderEventArgs")]
    public sealed class BreadcrumbBeforeItemRenderEventArgs : JsObject
    {
        /// <summary>Cancels the Breadcrumb item rendering.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the item's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies the Breadcrumb item.</summary>
        public BreadcrumbItemModel Item => LiveObject<BreadcrumbItemModel>();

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

    /// <summary>Interface for item click event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BreadcrumbClickEventArgs")]
    public sealed class BreadcrumbClickEventArgs : JsObject
    {
        /// <summary>Cancels the Breadcrumb item after click action.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the item's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies the item click event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies the Breadcrumb item.</summary>
        public BreadcrumbItemModel Item => LiveObject<BreadcrumbItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Breadcrumb.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Breadcrumb.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets url, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class BreadcrumbItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BreadcrumbItemModel")]
    public sealed class BreadcrumbItemModel : JsObject
    {
        /// <summary>Enable or disable the breadcrumb item, when set to true, the breadcrumb item will be disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines a class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id of the Breadcrumb item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the text content of the Breadcrumb item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the Url of the Breadcrumb item that will be activated when clicked.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Breadcrumb.separatorTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Breadcrumb.separatorTemplate")]
    public sealed class SeparatorTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets nextItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public SeparatorTemplateArgsNextItem NextItem => LiveObject<SeparatorTemplateArgsNextItem>();

        /// <summary>Gets previousItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public SeparatorTemplateArgsPreviousItem PreviousItem => LiveObject<SeparatorTemplateArgsPreviousItem>();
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

    /// <summary>What EJ2 passes or holds as Breadcrumb.separatorTemplate.nextItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Breadcrumb.separatorTemplate.nextItem")]
    public sealed class SeparatorTemplateArgsNextItem : JsObject
    {
        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets url, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Breadcrumb.separatorTemplate.previousItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Breadcrumb.separatorTemplate.previousItem")]
    public sealed class SeparatorTemplateArgsPreviousItem : JsObject
    {
        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets url, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Url => Property<string>();
    }
}

/// <summary>Defines the Breadcrumb overflow modes.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBreadcrumbBreadcrumbOverflowMode>))]
public enum FusionBreadcrumbBreadcrumbOverflowMode
{
    /// <summary>EJ2's Collapsed.</summary>
    [JsonStringEnumMemberName("Collapsed")]
    Collapsed,

    /// <summary>EJ2's Hidden.</summary>
    [JsonStringEnumMemberName("Hidden")]
    Hidden,

    /// <summary>EJ2's Menu.</summary>
    [JsonStringEnumMemberName("Menu")]
    Menu,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Scroll.</summary>
    [JsonStringEnumMemberName("Scroll")]
    Scroll,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}
