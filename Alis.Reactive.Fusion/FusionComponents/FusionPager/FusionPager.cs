using System.Collections.Generic;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A pager: EJ2's Pager, the page numbers of a long list a person moves between.
/// </summary>
[Mirrors("@syncfusion/ej2-grids", "Pager")]
public sealed class FusionPager : FusionComponent
{
    /// <summary>Mirrors EJ2's checkAll.</summary>
    public Property<bool> CheckAll => Property<bool>();

    /// <summary>Triggers when click on the numeric items.</summary>
    public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

    /// <summary>containerModule is used to manipulate numeric container behavior of Pager.</summary>
    public NumericContainer ContainerModule => LiveObject<NumericContainer>();

    /// <summary>Defines the own class for the pager element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Defines the current page number of pager.</summary>
    public Property<int> CurrentPage => Property<int>();

    /// <summary>Defines the customized text to append with numeric items.</summary>
    public Property<string?> CustomText => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>To destroy the Pager component.</summary>
    public void Destroy() => Method();

    /// <summary>Destroys the given template reference.</summary>
    public void DestroyTemplate(Arg<IReadOnlyList<string>> propertyNames) => Method([propertyNames]);

    /// <summary>Destroys the given template reference.</summary>
    public void DestroyTemplate() => Method();

    /// <summary>Triggers after pageSize is selected in DropDownList.</summary>
    public Event<DropDownChangedEventArgs> DropDownChanged => Event<DropDownChangedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>If enableExternalMessage set to true, then it adds the message to Pager.</summary>
    public Property<bool> EnableExternalMessage => Property<bool>();

    /// <summary>If enablePagerMessage set to true, then it adds the pager information.</summary>
    public Property<bool> EnablePagerMessage => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>If enableQueryString set to true, then it pass current page information as a query string along with the URL while navigating to other page.</summary>
    public Property<bool> EnableQueryString => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Defines the external message of Pager.</summary>
    public Property<string?> ExternalMessage => Property<string?>();

    /// <summary>externalMessageModule is used to manipulate external message of Pager.</summary>
    public ExternalMessageObject ExternalMessageModule => LiveObject<ExternalMessageObject>();

    /// <summary>Gets the localized label by locale keyword.</summary>
    public MethodResult<string> GetLocalizedLabel(Arg<string> key) => Method<string>([key]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Navigate to target page by given number.</summary>
    public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines the number of pages to display in pager container.</summary>
    public Property<int> PageCount => Property<int>();

    /// <summary>Defines the records count of visible page.</summary>
    public Property<int> PageSize => Property<int>();

    /// <summary>pagerMessageModule is used to manipulate pager message of Pager.</summary>
    public PagerMessage PagerMessageModule => LiveObject<PagerMessage>();

    /// <summary>Refreshes page count, pager information and external message.</summary>
    public void Refresh() => Method();

    /// <summary>Defines the template as string or HTML element ID which renders customized elements in pager instead of default elements.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Defines the template as string or HTML element ID which renders customized elements in pager instead of default elements. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Gets or Sets the total records count which is used to render numeric container.</summary>
    public Property<int?> TotalRecordsCount => Property<int?>();

    /// <summary>What EJ2 passes or holds as Pager.click.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Pager.click")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>();

        /// <summary>Gets isInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets newProp, which EJ2 passes here at run time (seen by the probe).</summary>
        public ClickEventArgsNewProp NewProp => LiveObject<ClickEventArgsNewProp>();

        /// <summary>Gets oldProp, which EJ2 passes here at run time (seen by the probe).</summary>
        public ClickEventArgsOldProp OldProp => LiveObject<ClickEventArgsOldProp>();
    }

    /// <summary>NumericContainer module handles rendering and refreshing numeric container.</summary>
    [Mirrors("@syncfusion/ej2-grids", "NumericContainer")]
    public sealed class NumericContainer : JsObject
    {
        /// <summary>Refreshes the numeric container of Pager.</summary>
        public void Refresh() => Method();
    }

    /// <summary>What EJ2 passes or holds as Pager.dropDownChanged.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Pager.dropDownChanged")]
    public sealed class DropDownChangedEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>();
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

    /// <summary>ExternalMessage module is used to display user provided message.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExternalMessage")]
    public sealed class ExternalMessageObject : JsObject
    {
        /// <summary>Hides the external message of Pager.</summary>
        public void HideMessage() => Method();

        /// <summary>Refreshes the external message of Pager.</summary>
        public void Refresh() => Method();

        /// <summary>Shows the external message of the Pager.</summary>
        public void ShowMessage() => Method();
    }

    /// <summary>PagerMessage module is used to display pager information.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PagerMessage")]
    public sealed class PagerMessage : JsObject
    {
        /// <summary>Hides the Pager information.</summary>
        public void HideMessage() => Method();

        /// <summary>Refreshes the pager information.</summary>
        public void Refresh() => Method();

        /// <summary>Shows the Pager information.</summary>
        public void ShowMessage() => Method();
    }

    /// <summary>What EJ2 passes or holds as Pager.template.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Pager.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>();

        /// <summary>Gets pageCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageCount => Property<int>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>();

        /// <summary>Gets totalRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TotalRecordsCount => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Pager.click.newProp.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Pager.click.newProp")]
    public sealed class ClickEventArgsNewProp : JsObject
    {
        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Pager.click.oldProp.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Pager.click.oldProp")]
    public sealed class ClickEventArgsOldProp : JsObject
    {
        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>(optional: true);
    }
}
