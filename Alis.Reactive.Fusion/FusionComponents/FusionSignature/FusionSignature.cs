using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A signature pad: EJ2's Signature, a canvas a person signs on with a pointer.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "Signature")]
public sealed class FusionSignature : FusionComponent
{
    /// <summary>Gets or sets the background color of the component.</summary>
    public Property<string> BackgroundColor => Property<string>();

    /// <summary>Gets or sets the background image for the component.</summary>
    public Property<string> BackgroundImage => Property<string>();

    /// <summary>Gets or sets an event callback that is raised while saving the signature.</summary>
    public Event<SignatureBeforeSaveEventArgs> BeforeSave => Event<SignatureBeforeSaveEventArgs>();

    /// <summary>To check whether the redo collection is empty or not.</summary>
    public MethodResult<bool> CanRedo() => Method<bool>();

    /// <summary>To check whether the undo collection is empty or not.</summary>
    public MethodResult<bool> CanUndo() => Method<bool>();

    /// <summary>Gets or sets an event callback that is raised for the actions like undo, redo, clear and while user complete signing on signature component.</summary>
    public Event<SignatureChangeEventArgs> Change => Event<SignatureChangeEventArgs>();

    /// <summary>Erases all the signature strokes signed by user.</summary>
    public void Clear() => Method();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Gets or sets whether to disable the signature component where the opacity is set to show disabled state.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>To draw the signature based on the given text, with the font family and font size.</summary>
    public void Draw(Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<double> x, Arg<double> y) => Method([text, fontFamily, fontSize, x, y]);

    /// <summary>To draw the signature based on the given text, with the font family and font size.</summary>
    public void Draw(Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<double> x) => Method([text, fontFamily, fontSize, x]);

    /// <summary>To draw the signature based on the given text, with the font family and font size.</summary>
    public void Draw(Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize) => Method([text, fontFamily, fontSize]);

    /// <summary>To draw the signature based on the given text, with the font family and font size.</summary>
    public void Draw(Arg<string> text, Arg<string> fontFamily) => Method([text, fontFamily]);

    /// <summary>To draw the signature based on the given text, with the font family and font size.</summary>
    public void Draw(Arg<string> text) => Method([text]);

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLCanvasElement Element => LiveObject<HTMLCanvasElement>();

    /// <summary>Gets or sets whether to persist component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>To get the signature as Blob.</summary>
    public void GetBlob(Arg<string> url) => Method([url]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Gets the signature as a Base 64 string.</summary>
    public MethodResult<string> GetSignature(Arg<FusionSignatureSignatureFileType> type) => Method<string>([type]);

    /// <summary>Gets the signature as a Base 64 string.</summary>
    public MethodResult<string> GetSignature() => Method<string>();

    /// <summary>To Initialize the component rendering.</summary>
    public void Initialize() => Method();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>To check whether the signature is empty or not.</summary>
    public MethodResult<bool> IsEmpty() => Method<bool>();

    /// <summary>Gets or sets whether to prevent the interaction in signature component.</summary>
    public Property<bool> IsReadOnly => Property<bool>();

    /// <summary>To load the signature with the given base 64 string, height and width.</summary>
    public void Load(Arg<string> signature, Arg<double> width, Arg<double> height) => Method([signature, width, height]);

    /// <summary>To load the signature with the given base 64 string, height and width.</summary>
    public void Load(Arg<string> signature, Arg<double> width) => Method([signature, width]);

    /// <summary>To load the signature with the given base 64 string, height and width.</summary>
    public void Load(Arg<string> signature) => Method([signature]);

    /// <summary>Gets or sets the maximum stroke width for signature.</summary>
    public Property<double> MaxStrokeWidth => Property<double>();

    /// <summary>Gets or sets the minimum stroke width for signature.</summary>
    public Property<double> MinStrokeWidth => Property<double>();

    /// <summary>Redo the last user action.</summary>
    public void Redo() => Method();

    /// <summary>To refresh the signature.</summary>
    public void Refresh() => Method();

    /// <summary>To save the signature with the given file type and file name.</summary>
    public void Save(Arg<FusionSignatureSignatureFileType> type, Arg<string> fileName) => Method([type, fileName]);

    /// <summary>To save the signature with the given file type and file name.</summary>
    public void Save(Arg<FusionSignatureSignatureFileType> type) => Method([type]);

    /// <summary>To save the signature with the given file type and file name.</summary>
    public void Save() => Method();

    /// <summary>To save the signature as Blob.</summary>
    public void SaveAsBlob() => Method();

    /// <summary>Gets or sets whether to save the signature along with Background Color and background Image while saving.</summary>
    public Property<bool> SaveWithBackground => Property<bool>();

    /// <summary>Gets or sets the last signature url to maintain the persist state.</summary>
    public Property<string> SignatureValue => Property<string>();

    /// <summary>Gets or sets the stroke color of the signature.</summary>
    public Property<string> StrokeColor => Property<string>();

    /// <summary>Undo the last user action.</summary>
    public void Undo() => Method();

    /// <summary>Gets or sets the velocity to calculate the stroke thickness based on the pressure of the contact on the digitizer surface.</summary>
    public Property<double> Velocity => Property<double>();

    /// <summary>Interface for before save the canvas as image.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SignatureBeforeSaveEventArgs")]
    public sealed class SignatureBeforeSaveEventArgs : JsObject
    {
        /// <summary>Gets or sets whether to cancel the save action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets or sets the file name to be saved.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Gets or sets the file type to be saved.</summary>
        public Property<FusionSignatureSignatureFileType> Type => Property<FusionSignatureSignatureFileType>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for changes occur in the signature.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SignatureChangeEventArgs")]
    public sealed class SignatureChangeEventArgs : JsObject
    {
        /// <summary>Gets or sets the action name of the signature.</summary>
        public Property<string> ActionName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The HTMLCanvasElement interface provides properties and methods for manipulating the layout and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLCanvasElement")]
    public sealed class HTMLCanvasElement : JsObject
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
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSignatureSignatureFileType>))]
public enum FusionSignatureSignatureFileType
{
    /// <summary>EJ2's Jpeg.</summary>
    [JsonStringEnumMemberName("Jpeg")]
    Jpeg,

    /// <summary>EJ2's Png.</summary>
    [JsonStringEnumMemberName("Png")]
    Png,

    /// <summary>EJ2's Svg.</summary>
    [JsonStringEnumMemberName("Svg")]
    Svg,
}
