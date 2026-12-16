using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A toast: EJ2's Toast, a short notice that pops up over the page, which a person reads, clicks or closes.
/// </summary>
[Mirrors("@syncfusion/ej2-notifications", "Toast")]
public sealed class FusionToast : FusionComponent
{
    /// <summary>Specifies the animation configuration settings for showing and hiding the Toast.</summary>
    public ToastAnimationSettingsModel Animation => LiveObject<ToastAnimationSettingsModel>();

    /// <summary>Triggers the event before the toast close.</summary>
    public Event<ToastBeforeCloseArgs> BeforeClose => Event<ToastBeforeCloseArgs>();

    /// <summary>Triggers the event before the toast shown.</summary>
    public Event<ToastBeforeOpenArgs> BeforeOpen => Event<ToastBeforeOpenArgs>();

    /// <summary>Event triggers before sanitize the value.</summary>
    public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

    /// <summary>Specifies the collection of Toast action buttons to be rendered with the given Button model properties and its click action handler.</summary>
    public LiveObjects<ButtonModelPropsModel> Buttons => LiveObjects<ButtonModelPropsModel>();

    /// <summary>The event will be fired while clicking on the Toast.</summary>
    public Event<ToastClickEventArgs> Click => Event<ToastClickEventArgs>();

    /// <summary>Trigger the event after the Toast hides.</summary>
    public Event<ToastCloseArgs> Close => Event<ToastCloseArgs>();

    /// <summary>Specifies the content to be displayed on the Toast.</summary>
    public WriteOnly<string> Content => WriteOnly<string>();

    /// <summary>Specifies the content to be displayed on the Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ContentArgs, string> ContentCallback => Callback<ContentArgs, string>(name: "content");

    /// <summary>Defines single/multiple classes (separated by space) to be used for customization of Toast.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers, attributes and classes.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers the event after the Toast gets destroyed.</summary>
    public Event<EventObject> Destroyed => Event<EventObject>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies the Toast display time duration after interacting with the Toast.</summary>
    public Property<double> ExtendedTimeout => Property<double>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the height of the Toast in pixels/number/percentage.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Toast in pixels/number/percentage.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>To Hide Toast element on a document.</summary>
    public void Hide(TypedSource<ElementObject?> element) => Method([(Arg<ElementObject?>)element]);

    /// <summary>To Hide Toast element on a document.</summary>
    public void Hide(TypedSource<HTMLElement?> element) => Method([(Arg<HTMLElement?>)element]);

    /// <summary>To Hide Toast element on a document.</summary>
    public void Hide(Arg<string> element) => Method([element]);

    /// <summary>To Hide Toast element on a document.</summary>
    public void Hide() => Method();

    /// <summary>Defines CSS classes to specify an icon for the Toast which is to be displayed at top left corner of the Toast.</summary>
    public Property<string?> Icon => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's needsID.</summary>
    public Property<bool> NeedsID => Property<bool>();

    /// <summary>Specifies the newly created Toast message display order while multiple toast's are added to page one after another.</summary>
    public Property<bool> NewestOnTop => Property<bool>();

    /// <summary>Triggers the event after the Toast shown on the target container.</summary>
    public Event<ToastOpenArgs> Open => Event<ToastOpenArgs>();

    /// <summary>Specifies the position of the Toast message to be displayed within target container.</summary>
    public ToastPositionModel Position => LiveObject<ToastPositionModel>();

    /// <summary>Specifies whether to show the progress bar with left to right direction to denote the Toast message display timeout.</summary>
    public Property<FusionToastProgressDirectionType> ProgressDirection => Property<FusionToastProgressDirectionType>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>To show Toast element on a document with the relative position.</summary>
    public void Show(TypedSource<ToastModel?> toastObj) => Method([(Arg<ToastModel?>)toastObj]);

    /// <summary>To show Toast element on a document with the relative position.</summary>
    public void Show() => Method();

    /// <summary>Specifies whether to show the close button in Toast message to close the Toast.</summary>
    public Property<bool> ShowCloseButton => Property<bool>();

    /// <summary>Specifies whether to show the progress bar to denote the Toast message display timeout.</summary>
    public Property<bool> ShowProgressBar => Property<bool>();

    /// <summary>Specifies the HTML element/element ID as a string that can be displayed as a Toast.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Specifies the HTML element/element ID as a string that can be displayed as a Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Specifies the Toast display time duration on the page in milliseconds.</summary>
    public Property<double> TimeOut => Property<double>();

    /// <summary>Specifies the title to be displayed on the Toast.</summary>
    public WriteOnly<string> Title => WriteOnly<string>();

    /// <summary>Specifies the title to be displayed on the Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TitleArgs, string> TitleCallback => Callback<TitleArgs, string>(name: "title");

    /// <summary>Specifies the width of the Toast in pixels/numbers/percentage.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Toast in pixels/numbers/percentage.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class ToastAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastAnimationSettingsModel")]
    public sealed class ToastAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation to appear while hiding the Toast.</summary>
        public ToastAnimationsModel Hide => LiveObject<ToastAnimationsModel>(optional: true);

        /// <summary>Specifies the animation to appear while showing the Toast.</summary>
        public ToastAnimationsModel Show => LiveObject<ToastAnimationsModel>(optional: true);
    }

    /// <summary>Specifies the event arguments of Toast before close.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastBeforeCloseArgs")]
    public sealed class ToastBeforeCloseArgs : JsObject
    {
        /// <summary>Defines the prevent action for before closing toast.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the Toast element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines current Toast model properties as options.</summary>
        public ToastModel Options => LiveObject<ToastModel>(optional: true);

        /// <summary>Defines the Toast container element.</summary>
        public HTMLElement ToastContainer => LiveObject<HTMLElement>();

        /// <summary>Defines the interaction type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Defines the Toast element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Defines current Toast model properties as options.</summary>
        public ReadOnly<ToastModel?> OptionsSource => ReadOnly<ToastModel?>(name: "options", optional: true);

        /// <summary>Defines the Toast container element.</summary>
        public ReadOnly<HTMLElement> ToastContainerSource => ReadOnly<HTMLElement>(name: "toastContainer");
    }

    /// <summary>Specifies the event arguments of Toast before open.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastBeforeOpenArgs")]
    public sealed class ToastBeforeOpenArgs : JsObject
    {
        /// <summary>Defines the prevent action for before opening toast.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the Toast element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines current Toast model properties as options.</summary>
        public ToastModel Options => LiveObject<ToastModel>(optional: true, nullable: true);

        /// <summary>Defines the Toast element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Defines current Toast model properties as options.</summary>
        public ReadOnly<ToastModel?> OptionsSource => ReadOnly<ToastModel?>(name: "options", optional: true);
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ButtonModelProps.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ButtonModelPropsModel")]
    public sealed class ButtonModelPropsModel : JsObject
    {
        /// <summary>Specifies the Button component model properties to render the Toast action buttons.</summary>
        public ButtonModel Model => LiveObject<ButtonModel>(optional: true, nullable: true);
    }

    /// <summary>Specifies the event arguments of Toast click.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastClickEventArgs")]
    public sealed class ToastClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action for Toast click event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the close action for click or tab on the Toast.</summary>
        public Property<bool> ClickToClose => Property<bool>();

        /// <summary>Defines the Toast element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current event object.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Defines the Toast element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Specifies the event arguments of Toast close.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastCloseArgs")]
    public sealed class ToastCloseArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines current Toast model properties as options.</summary>
        public ToastModel Options => LiveObject<ToastModel>(optional: true, nullable: true);

        /// <summary>Defines the Toast container element.</summary>
        public HTMLElement ToastContainer => LiveObject<HTMLElement>();

        /// <summary>Defines current Toast model properties as options.</summary>
        public ReadOnly<ToastModel?> OptionsSource => ReadOnly<ToastModel?>(name: "options", optional: true);

        /// <summary>Defines the Toast container element.</summary>
        public ReadOnly<HTMLElement> ToastContainerSource => ReadOnly<HTMLElement>(name: "toastContainer");
    }

    /// <summary>What EJ2 passes or holds as Toast.content.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "Toast.content")]
    public sealed class ContentArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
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

    /// <summary>Specifies the event arguments of Toast open.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastOpenArgs")]
    public sealed class ToastOpenArgs : JsObject
    {
        /// <summary>Defines the Toast element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines current Toast model properties as options.</summary>
        public ToastModel Options => LiveObject<ToastModel>(optional: true, nullable: true);

        /// <summary>Defines the Toast element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Defines current Toast model properties as options.</summary>
        public ReadOnly<ToastModel?> OptionsSource => ReadOnly<ToastModel?>(name: "options", optional: true);
    }

    /// <summary>Interface for a class ToastPosition.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastPositionModel")]
    public sealed class ToastPositionModel : JsObject
    {
        /// <summary>Specifies the position of the Toast notification with respect to the target container's left edge.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "X", optional: true);

        /// <summary>Specifies the position of the Toast notification with respect to the target container's left edge.</summary>
        public WriteOnly<string> X => WriteOnly<string>(name: "X", optional: true);

        /// <summary>Specifies the position of the Toast notification with respect to the target container's top edge.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "Y", optional: true);

        /// <summary>Specifies the position of the Toast notification with respect to the target container's top edge.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(name: "Y", optional: true);
    }

    /// <summary>Interface for a class Toast.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastModel")]
    public sealed class ToastModel : JsObject
    {
        /// <summary>Specifies the animation configuration settings for showing and hiding the Toast.</summary>
        public ToastAnimationSettingsModel Animation => LiveObject<ToastAnimationSettingsModel>(optional: true);

        /// <summary>Specifies the collection of Toast action buttons to be rendered with the given Button model properties and its click action handler.</summary>
        public LiveObjects<ButtonModelPropsModel> Buttons => LiveObjects<ButtonModelPropsModel>(optional: true);

        /// <summary>Specifies the content to be displayed on the Toast.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the content to be displayed on the Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<ContentArgs, string> ContentCallback => Callback<ContentArgs, string>(name: "content", optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of Toast.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Specifies the Toast display time duration after interacting with the Toast.</summary>
        public Property<double> ExtendedTimeout => Property<double>(optional: true);

        /// <summary>Specifies the height of the Toast in pixels/number/percentage.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the height of the Toast in pixels/number/percentage.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Defines CSS classes to specify an icon for the Toast which is to be displayed at top left corner of the Toast.</summary>
        public Property<string?> Icon => Property<string?>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies the newly created Toast message display order while multiple toast's are added to page one after another.</summary>
        public Property<bool> NewestOnTop => Property<bool>(optional: true);

        /// <summary>Specifies the position of the Toast message to be displayed within target container.</summary>
        public ToastPositionModel Position => LiveObject<ToastPositionModel>(optional: true);

        /// <summary>Specifies whether to show the progress bar with left to right direction to denote the Toast message display timeout.</summary>
        public Property<FusionToastProgressDirectionType> ProgressDirection => Property<FusionToastProgressDirectionType>(optional: true);

        /// <summary>Specifies whether to show the close button in Toast message to close the Toast.</summary>
        public Property<bool> ShowCloseButton => Property<bool>(optional: true);

        /// <summary>Specifies whether to show the progress bar to denote the Toast message display timeout.</summary>
        public Property<bool> ShowProgressBar => Property<bool>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be displayed as a Toast.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be displayed as a Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template", optional: true);

        /// <summary>Specifies the Toast display time duration on the page in milliseconds.</summary>
        public Property<double> TimeOut => Property<double>(optional: true);

        /// <summary>Specifies the title to be displayed on the Toast.</summary>
        public WriteOnly<string> Title => WriteOnly<string>(optional: true);

        /// <summary>Specifies the title to be displayed on the Toast. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<TitleArgs, string> TitleCallback => Callback<TitleArgs, string>(name: "title", optional: true);

        /// <summary>Specifies the width of the Toast in pixels/numbers/percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toast in pixels/numbers/percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Toast.template.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "Toast.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as Toast.title.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "Toast.title")]
    public sealed class TitleArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Interface for a class ToastAnimations.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "ToastAnimationsModel")]
    public sealed class ToastAnimationsModel : JsObject
    {
        /// <summary>Specifies the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation timing function.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the type of animation.</summary>
        public Property<FusionToastEffect> Effect => Property<FusionToastEffect>(optional: true);
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Interface for a class Button.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ButtonModel")]
    public sealed class ButtonModel : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionToastIconPosition> IconPosition => Property<FusionToastIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-notifications", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }
}

/// <summary>Interface for a class ToastAnimationSettings.</summary>
[Mirrors("@syncfusion/ej2-notifications", "ToastAnimationSettingsModel")]
public sealed class FusionToastToastAnimationSettingsModel
{
    /// <summary>Specifies the animation to appear while hiding the Toast.</summary>
    [JsonPropertyName("hide")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionToastToastAnimationsModel? Hide { get; init; }

    /// <summary>Specifies the animation to appear while showing the Toast.</summary>
    [JsonPropertyName("show")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionToastToastAnimationsModel? Show { get; init; }
}

/// <summary>Interface for a class ToastAnimations.</summary>
[Mirrors("@syncfusion/ej2-notifications", "ToastAnimationsModel")]
public sealed class FusionToastToastAnimationsModel
{
    /// <summary>Specifies the duration to animate.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>Specifies the animation timing function.</summary>
    [JsonPropertyName("easing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Easing { get; init; }

    /// <summary>Specifies the type of animation.</summary>
    [JsonPropertyName("effect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionToastEffect? Effect { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionToastEffect>))]
public enum FusionToastEffect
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

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionToastIconPosition>))]
public enum FusionToastIconPosition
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionToastProgressDirectionType>))]
public enum FusionToastProgressDirectionType
{
    /// <summary>EJ2's Ltr.</summary>
    [JsonStringEnumMemberName("Ltr")]
    Ltr,

    /// <summary>EJ2's Rtl.</summary>
    [JsonStringEnumMemberName("Rtl")]
    Rtl,
}
