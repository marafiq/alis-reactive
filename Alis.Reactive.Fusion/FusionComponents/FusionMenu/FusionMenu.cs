using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A menu: EJ2's Menu, a bar of commands whose items open lists of further commands.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Menu")]
public sealed class FusionMenu : FusionComponent
{
    /// <summary>Specifies the animation settings for the sub menu open.</summary>
    public MenuAnimationSettingsModel AnimationSettings => LiveObject<MenuAnimationSettingsModel>();

    /// <summary>Triggers before closing the menu.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> BeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers while rendering each menu item.</summary>
    public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

    /// <summary>Triggers before opening the menu item.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> BeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Closes the Menu if it is opened in hamburger mode.</summary>
    public void Close() => Method();

    /// <summary>Defines class/multiple classes separated by a space in the Menu wrapper.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLUListElement Element => LiveObject<HTMLUListElement>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Menu component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isUniqueId) => Method([items, enable, isUniqueId]);

    /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

    /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies whether to enable / disable the scrollable option in Menu.</summary>
    public Property<bool> EnableScrolling => Property<bool>();

    /// <summary>Specifies mapping fields from the dataSource.</summary>
    public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>();

    /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
    public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item, isUniqueId]);

    /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
    public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([item, isUniqueId]);

    /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
    public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item]);

    /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
    public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item) => Method<IReadOnlyList<int>>([item]);

    /// <summary>Mirrors EJ2's getMenuWidth.</summary>
    public MethodResult<double> GetMenuWidth(TypedSource<ElementObject> menuElement, Arg<double> width, Arg<bool> isRtl) => Method<double>([(Arg<ElementObject>)menuElement, width, isRtl]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies whether to enable / disable the hamburger mode in Menu.</summary>
    public Property<bool> HamburgerMode => Property<bool>();

    /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
    public void HideItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

    /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
    public void HideItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>If hoverDelay is set by particular number, the menu will open after that period.</summary>
    public Property<double> HoverDelay => Property<double>();

    /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
    public void InsertAfter(Arg<IReadOnlyList<FusionMenuMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

    /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
    public void InsertAfter(Arg<IReadOnlyList<FusionMenuMenuItemModel>> items, Arg<string> text) => Method([items, text]);

    /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
    public void InsertBefore(Arg<IReadOnlyList<FusionMenuMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

    /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
    public void InsertBefore(Arg<IReadOnlyList<FusionMenuMenuItemModel>> items, Arg<string> text) => Method([items, text]);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies menu items with its properties which will be rendered as Menu.</summary>
    public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Triggers while closing the menu.</summary>
    public Event<OpenCloseMenuEventArgs> OnClose => Event<OpenCloseMenuEventArgs>();

    /// <summary>Triggers while opening the menu item.</summary>
    public Event<OpenCloseMenuEventArgs> OnOpen => Event<OpenCloseMenuEventArgs>();

    /// <summary>This method is used to open the Menu in hamburger mode.</summary>
    public void Open() => Method();

    /// <summary>Specified the orientation of Menu whether it can be horizontal or vertical.</summary>
    public Property<FusionMenuOrientation> Orientation => Property<FusionMenuOrientation>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
    public void RemoveItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

    /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
    public void RemoveItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Triggers while selecting menu item.</summary>
    public Event<MenuEventArgs> Select => Event<MenuEventArgs>();

    /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
    public void SetItem(TypedSource<MenuItem> item, Arg<string> id, Arg<bool> isUniqueId) => Method([(Arg<MenuItem>)item, id, isUniqueId]);

    /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
    public void SetItem(TypedSource<MenuItem> item, Arg<string> id) => Method([(Arg<MenuItem>)item, id]);

    /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
    public void SetItem(TypedSource<MenuItem> item) => Method([(Arg<MenuItem>)item]);

    /// <summary>Specifies whether to show the sub menu or not on click.</summary>
    public Property<bool> ShowItemOnClick => Property<bool>();

    /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
    public void ShowItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

    /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
    public void ShowItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Specifies target element to open/close Menu while click in Hamburger mode.</summary>
    public Property<string> Target => Property<string>();

    /// <summary>Specifies the template for Menu item.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Specifies the template for Menu item. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Specifies the title text for hamburger mode in Menu.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Interface for a class MenuAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuAnimationSettingsModel")]
    public sealed class MenuAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform object.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the easing effect applied while transform.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the effect that shown in the sub menu transform.</summary>
        public Property<FusionMenuMenuEffect> Effect => Property<FusionMenuMenuEffect>(optional: true);
    }

    /// <summary>Interface for before open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BeforeOpenCloseMenuEventArgs")]
    public sealed class BeforeOpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Mirrors EJ2's isFocused.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(nullable: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionMenuMenuOpenType> ShowSubMenuOn => Property<FusionMenuMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for before item render/select event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs")]
    public sealed class MenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The HTMLUListElement interface provides special properties (beyond those defined on the regular HTMLElement interface it also has available to it by inheritance) for manipulating unordered list ( ) elements.</summary>
    [Mirrors("lib.dom", "HTMLUListElement")]
    public sealed class HTMLUListElement : JsObject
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

    /// <summary>Interface for a class FieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "FieldSettingsModel")]
    public sealed class FieldSettingsModel : JsObject
    {
        /// <summary>Specifies the children field for Menu item.</summary>
        public Property<string> Children => Property<string>(optional: true);

        /// <summary>Specifies the children field for Menu item.</summary>
        public Property<IReadOnlyList<string>> ChildrenList => Property<IReadOnlyList<string>>(name: "children", optional: true);

        /// <summary>Specifies the css icon field for Menu item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the css icon field for Menu item.</summary>
        public Property<IReadOnlyList<string>> IconCssList => Property<IReadOnlyList<string>>(name: "iconCss", optional: true);

        /// <summary>Specifies the itemId field for Menu item.</summary>
        public Property<string> ItemId => Property<string>(optional: true);

        /// <summary>Specifies the itemId field for Menu item.</summary>
        public Property<IReadOnlyList<string>> ItemIdList => Property<IReadOnlyList<string>>(name: "itemId", optional: true);

        /// <summary>Specifies the parentId field for Menu item.</summary>
        public Property<string> ParentId => Property<string>(optional: true);

        /// <summary>Specifies the parentId field for Menu item.</summary>
        public Property<IReadOnlyList<string>> ParentIdList => Property<IReadOnlyList<string>>(name: "parentId", optional: true);

        /// <summary>Specifies the separator field for Menu item.</summary>
        public Property<string> Separator => Property<string>(optional: true);

        /// <summary>Specifies the separator field for Menu item.</summary>
        public Property<IReadOnlyList<string>> SeparatorList => Property<IReadOnlyList<string>>(name: "separator", optional: true);

        /// <summary>Specifies the text field for Menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text field for Menu item.</summary>
        public Property<IReadOnlyList<string>> TextList => Property<IReadOnlyList<string>>(name: "text", optional: true);

        /// <summary>Specifies the Url field for Menu item.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Specifies the Url field for Menu item.</summary>
        public Property<IReadOnlyList<string>> UrlList => Property<IReadOnlyList<string>>(name: "url", optional: true);
    }

    /// <summary>Specifies menu items.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItem")]
    public sealed class MenuItem : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>();

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>();

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>();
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

    /// <summary>Interface for open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "OpenCloseMenuEventArgs")]
    public sealed class OpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(nullable: true);
    }

    /// <summary>What EJ2 passes or holds as Menu.template.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Menu.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets separator, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Separator => Property<bool>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets url, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Url => Property<string>();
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

    /// <summary>Interface for a class MenuItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
    public sealed class MenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionMenuMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMenuMenuEffect>))]
public enum FusionMenuMenuEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMenuMenuOpenType>))]
public enum FusionMenuMenuOpenType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's Hover.</summary>
    [JsonStringEnumMemberName("Hover")]
    Hover,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMenuOrientation>))]
public enum FusionMenuOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}
