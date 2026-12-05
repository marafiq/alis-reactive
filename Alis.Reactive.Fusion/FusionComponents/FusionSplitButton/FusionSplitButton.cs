using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A split button: EJ2's SplitButton, a button for one action beside an arrow that opens a list of others.
/// </summary>
[Mirrors("@syncfusion/ej2-splitbuttons", "SplitButton")]
public sealed class FusionSplitButton : FusionComponent
{
    /// <summary>Adds a new item to the menu.</summary>
    public void AddItems(Arg<IReadOnlyList<FusionSplitButtonItemModel>> items, Arg<string> text) => Method([items, text]);

    /// <summary>Adds a new item to the menu.</summary>
    public void AddItems(Arg<IReadOnlyList<FusionSplitButtonItemModel>> items) => Method([items]);

    /// <summary>Specifies the animation settings for opening the sub menu in the DropDownMenu.</summary>
    public DropDownMenuAnimationSettingsModel AnimationSettings => LiveObject<DropDownMenuAnimationSettingsModel>();

    /// <summary>Triggers before closing the SplitButton popup.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> BeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers while rendering each Popup item of SplitButton.</summary>
    public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

    /// <summary>Triggers before opening the SplitButton popup.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> BeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers when the primary button of SplitButton has been clicked.</summary>
    public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

    /// <summary>Triggers while closing the SplitButton popup.</summary>
    public Event<OpenCloseMenuEventArgs> Close => Event<OpenCloseMenuEventArgs>();

    /// <summary>Specifies the event to close the DropDownButton popup.</summary>
    public Property<string> CloseActionEvents => Property<string>();

    /// <summary>Defines the content of the SplitButton primary action button can either be a text or HTML elements.</summary>
    public Property<string> Content => Property<string>();

    /// <summary>Specifies the popup element creation on open.</summary>
    public Property<bool> CreatePopupOnClick => Property<bool>();

    /// <summary>Defines class/multiple classes separated by a space in the SplitButton element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Specifies a value that indicates whether the SplitButton is disabled or not.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLButtonElement Element => LiveObject<HTMLButtonElement>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the DropDownButton component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Sets the focus to SplitButton its native method.</summary>
    public void FocusIn() => Method();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Defines class/multiple classes separated by a space for the SplitButton that is used to include an icon.</summary>
    public Property<string> IconCss => Property<string>();

    /// <summary>Positions the icon before/top of the text content in the SplitButton.</summary>
    public Property<FusionSplitButtonSplitButtonIconPosition> IconPosition => Property<FusionSplitButtonSplitButtonIconPosition>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the template content to be displayed.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Specifies action items with its properties which will be rendered as SplitButton secondary button popup.</summary>
    public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Called internally if any of the property value changed.</summary>
    public void OnPropertyChanged(TypedSource<SplitButtonModel> newProp, TypedSource<SplitButtonModel> oldProp) => Method([(Arg<SplitButtonModel>)newProp, (Arg<SplitButtonModel>)oldProp]);

    /// <summary>Triggers while opening the SplitButton popup.</summary>
    public Event<OpenCloseMenuEventArgs> Open => Event<OpenCloseMenuEventArgs>();

    /// <summary>This property defines the width of the dropdown popup for the DropDownButton component.</summary>
    public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth");

    /// <summary>This property defines the width of the dropdown popup for the DropDownButton component.</summary>
    public WriteOnly<string> PopupWidth => WriteOnly<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Removes the items from the menu.</summary>
    public void RemoveItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

    /// <summary>Removes the items from the menu.</summary>
    public void RemoveItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Triggers while selecting action item of SplitButton popup.</summary>
    public Event<MenuEventArgs> Select => Event<MenuEventArgs>();

    /// <summary>Allows to specify the SplitButton popup item element.</summary>
    public Property<string> Target => Property<string>();

    /// <summary>Allows to specify the SplitButton popup item element.</summary>
    public ElementObject TargetElement => LiveObject<ElementObject>(name: "target");

    /// <summary>To open/close SplitButton popup based on current state of the SplitButton.</summary>
    public void Toggle() => Method();

    /// <summary>Interface for a class DropDownMenuAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "DropDownMenuAnimationSettingsModel")]
    public sealed class DropDownMenuAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration (in milliseconds) of the animation effect when the DropDownMenu is displayed.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the easing function applied during the animation effect of the DropDownMenu.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the animation effect applied when the DropDownMenu is shown.</summary>
        public Property<FusionSplitButtonDropDownAnimationEffect> Effect => Property<FusionSplitButtonDropDownAnimationEffect>(optional: true);
    }

    /// <summary>Interface for before open / close event.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "BeforeOpenCloseMenuEventArgs")]
    public sealed class BeforeOpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for before item render / select event.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "MenuEventArgs")]
    public sealed class MenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for Split Button click event arguments.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for open/close event.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "OpenCloseMenuEventArgs")]
    public sealed class OpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public ItemModel ParentItem => LiveObject<ItemModel>(optional: true);
    }

    /// <summary>The HTMLButtonElement interface provides properties and methods (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating elements.</summary>
    [Mirrors("lib.dom", "HTMLButtonElement")]
    public sealed class HTMLButtonElement : JsObject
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

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Used to enable or disable the item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id for item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies separator between the items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SplitButton.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "SplitButtonModel")]
    public sealed class SplitButtonModel : JsObject
    {
        /// <summary>Specifies the animation settings for opening the sub menu in the DropDownMenu.</summary>
        public DropDownMenuAnimationSettingsModel AnimationSettings => LiveObject<DropDownMenuAnimationSettingsModel>(optional: true);

        /// <summary>Triggers before closing the SplitButton popup.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Triggers while rendering each Popup item of SplitButton.</summary>
        public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

        /// <summary>Triggers before opening the SplitButton popup.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Triggers when the primary button of SplitButton has been clicked.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Triggers while closing the SplitButton popup.</summary>
        public Event<OpenCloseMenuEventArgs> Close => Event<OpenCloseMenuEventArgs>();

        /// <summary>Specifies the event to close the DropDownButton popup.</summary>
        public Property<string> CloseActionEvents => Property<string>(optional: true);

        /// <summary>Defines the content of the SplitButton primary action button can either be a text or HTML elements.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the popup element creation on open.</summary>
        public Property<bool> CreatePopupOnClick => Property<bool>(optional: true);

        /// <summary>Triggers once the component rendering is completed.</summary>
        public Event<EventObject> Created => Event<EventObject>();

        /// <summary>Defines class/multiple classes separated by a space in the SplitButton element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the SplitButton is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the DropDownButton component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the SplitButton that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/top of the text content in the SplitButton.</summary>
        public Property<FusionSplitButtonSplitButtonIconPosition> IconPosition => Property<FusionSplitButtonSplitButtonIconPosition>(optional: true);

        /// <summary>Specifies the template content to be displayed.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies action items with its properties which will be rendered as SplitButton secondary button popup.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Triggers while opening the SplitButton popup.</summary>
        public Event<OpenCloseMenuEventArgs> Open => Event<OpenCloseMenuEventArgs>();

        /// <summary>This property defines the width of the dropdown popup for the DropDownButton component.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>This property defines the width of the dropdown popup for the DropDownButton component.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Triggers while selecting action item of SplitButton popup.</summary>
        public Event<MenuEventArgs> Select => Event<MenuEventArgs>();

        /// <summary>Allows to specify the SplitButton popup item element.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Allows to specify the SplitButton popup item element.</summary>
        public ElementObject TargetElement => LiveObject<ElementObject>(name: "target", optional: true);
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

/// <summary>Interface for a class DropDownMenuAnimationSettings.</summary>
[Mirrors("@syncfusion/ej2-splitbuttons", "DropDownMenuAnimationSettingsModel")]
public sealed class FusionSplitButtonDropDownMenuAnimationSettingsModel
{
    /// <summary>Specifies the time duration (in milliseconds) of the animation effect when the DropDownMenu is displayed.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>Specifies the easing function applied during the animation effect of the DropDownMenu.</summary>
    [JsonPropertyName("easing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Easing { get; init; }

    /// <summary>Specifies the animation effect applied when the DropDownMenu is shown.</summary>
    [JsonPropertyName("effect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSplitButtonDropDownAnimationEffect? Effect { get; init; }
}

/// <summary>Interface for a class Item.</summary>
[Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
public sealed class FusionSplitButtonItemModel
{
    /// <summary>Used to enable or disable the item.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Disabled { get; init; }

    /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSplitButtonDropDownAnimationEffect>))]
public enum FusionSplitButtonDropDownAnimationEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSplitButtonSplitButtonIconPosition>))]
public enum FusionSplitButtonSplitButtonIconPosition
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}
