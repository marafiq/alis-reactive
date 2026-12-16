using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A QR code: EJ2's QRCodeGenerator, a square code drawn from a value, which a person scans.
/// </summary>
[Mirrors("@syncfusion/ej2-barcode-generator", "QRCodeGenerator")]
public sealed class FusionQRCodeGenerator : FusionComponent
{
    /// <summary>Defines the background color of the QR code.</summary>
    public Property<string> BackgroundColor => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>It is used to destroy the Barcode component.</summary>
    public void Destroy() => Method();

    /// <summary>Defines the text properties for the QR code.</summary>
    public DisplayTextModel DisplayText => LiveObject<DisplayTextModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Defines the error correction level of the QR code.</summary>
    public Property<FusionQRCodeGeneratorErrorCorrectionLevel> ErrorCorrectionLevel => Property<FusionQRCodeGeneratorErrorCorrectionLevel>();

    /// <summary>Export the barcode as an image in the specified image type and returns it as base64 string.</summary>
    public MethodResult<string> ExportAsBase64Image(Arg<FusionQRCodeGeneratorBarcodeExportType> barcodeExportType) => MethodAsync<string>([barcodeExportType]);

    /// <summary>Export the barcode as an image in the specified image type and downloads it in the browser.</summary>
    public void ExportImage(Arg<string> filename, Arg<FusionQRCodeGeneratorBarcodeExportType> barcodeExportType) => Method([filename, barcodeExportType]);

    /// <summary>Defines the forecolor of the QR code.</summary>
    public Property<string> ForeColor => Property<string>();

    /// <summary>Returns the module name of the barcode.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Defines the height of the QR code model.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the QR code model.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Triggers if you enter any invalid character.</summary>
    public Event<InvalidEventArgs> Invalid => Event<InvalidEventArgs>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the logo overlay configuration for the QR code.</summary>
    public QRCodeLogoModel Logo => LiveObject<QRCodeLogoModel>();

    /// <summary>Defines the margin properties for the QR code.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Defines the QR code rendering mode.</summary>
    public Property<FusionQRCodeGeneratorRenderingMode> Mode => Property<FusionQRCodeGeneratorRenderingMode>();

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<QRCodeGeneratorModel> newProp, TypedSource<QRCodeGeneratorModel> oldProp) => Method([(Arg<QRCodeGeneratorModel>)newProp, (Arg<QRCodeGeneratorModel>)oldProp]);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Renders the barcode control .</summary>
    public void Render() => Method();

    /// <summary>Defines the type of barcode to be rendered.</summary>
    public Property<string> Value => Property<string>();

    /// <summary>Defines the width of the QR code model.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the QR code model.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Defines the xDimension of the QR code model.</summary>
    public Property<double> XDimension => Property<double>();

    /// <summary>Interface for a class DisplayText.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "DisplayTextModel")]
    public sealed class DisplayTextModel : JsObject
    {
        /// <summary>Defines the horizontal alignment of the text.</summary>
        public Property<FusionQRCodeGeneratorAlignment> Alignment => Property<FusionQRCodeGeneratorAlignment>(optional: true);

        /// <summary>Defines the font style of the text.</summary>
        public Property<string> Font => Property<string>(optional: true);

        /// <summary>Sets the space to be left between the text and its barcode.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the position of the text.</summary>
        public Property<FusionQRCodeGeneratorTextPosition> Position => Property<FusionQRCodeGeneratorTextPosition>(optional: true);

        /// <summary>Defines the size of the text.</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>Sets the textual description of the barcode.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the visibility of the text.</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);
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

    /// <summary>What EJ2 passes or holds as QRCodeGenerator.invalid.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "QRCodeGenerator.invalid")]
    public sealed class InvalidEventArgs : JsObject
    {
        /// <summary>Gets message, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Message => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class QRCodeLogo.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "QRCodeLogoModel")]
    public sealed class QRCodeLogoModel : JsObject
    {
        /// <summary>Sets the height of the logo in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies the source for the logo image.</summary>
        public Property<string> ImageSource => Property<string>(optional: true);

        /// <summary>Sets the width of the logo in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Sets the space to be left from the bottom side of the immediate parent of an element.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the left side of the immediate parent of an element.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the right side of the immediate parent of an element.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the top side of the immediate parent of an element.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class QRCodeGenerator.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "QRCodeGeneratorModel")]
    public sealed class QRCodeGeneratorModel : JsObject
    {
        /// <summary>Defines the background color of the QR code.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the text properties for the QR code.</summary>
        public DisplayTextModel DisplayText => LiveObject<DisplayTextModel>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines the error correction level of the QR code.</summary>
        public Property<FusionQRCodeGeneratorErrorCorrectionLevel> ErrorCorrectionLevel => Property<FusionQRCodeGeneratorErrorCorrectionLevel>(optional: true);

        /// <summary>Defines the forecolor of the QR code.</summary>
        public Property<string> ForeColor => Property<string>(optional: true);

        /// <summary>Defines the height of the QR code model.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the height of the QR code model.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies the logo overlay configuration for the QR code.</summary>
        public QRCodeLogoModel Logo => LiveObject<QRCodeLogoModel>(optional: true);

        /// <summary>Defines the margin properties for the QR code.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the QR code rendering mode.</summary>
        public Property<FusionQRCodeGeneratorRenderingMode> Mode => Property<FusionQRCodeGeneratorRenderingMode>(optional: true);

        /// <summary>Defines the type of barcode to be rendered.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Defines the width of the QR code model.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the QR code model.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Defines the xDimension of the QR code model.</summary>
        public Property<double> XDimension => Property<double>(optional: true);
    }
}

/// <summary>Interface for a class DisplayText.</summary>
[Mirrors("@syncfusion/ej2-barcode-generator", "DisplayTextModel")]
public sealed class FusionQRCodeGeneratorDisplayTextModel
{
    /// <summary>Defines the horizontal alignment of the text.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionQRCodeGeneratorAlignment? Alignment { get; init; }

    /// <summary>Defines the font style of the text.</summary>
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Font { get; init; }

    /// <summary>Sets the space to be left between the text and its barcode.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionQRCodeGeneratorMarginModel? Margin { get; init; }

    /// <summary>Defines the position of the text.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionQRCodeGeneratorTextPosition? Position { get; init; }

    /// <summary>Defines the size of the text.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Size { get; init; }

    /// <summary>Sets the textual description of the barcode.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Defines the visibility of the text.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visibility { get; init; }
}

/// <summary>Interface for a class Margin.</summary>
[Mirrors("@syncfusion/ej2-barcode-generator", "MarginModel")]
public sealed class FusionQRCodeGeneratorMarginModel
{
    /// <summary>Sets the space to be left from the bottom side of the immediate parent of an element.</summary>
    [JsonPropertyName("bottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Bottom { get; init; }

    /// <summary>Sets the space to be left from the left side of the immediate parent of an element.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Sets the space to be left from the right side of the immediate parent of an element.</summary>
    [JsonPropertyName("right")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Right { get; init; }

    /// <summary>Sets the space to be left from the top side of the immediate parent of an element.</summary>
    [JsonPropertyName("top")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Top { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQRCodeGeneratorAlignment>))]
public enum FusionQRCodeGeneratorAlignment
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQRCodeGeneratorBarcodeExportType>))]
public enum FusionQRCodeGeneratorBarcodeExportType
{
    /// <summary>EJ2's JPG.</summary>
    [JsonStringEnumMemberName("JPG")]
    JPG,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,
}

/// <summary>Indicated the recovery capacity of the qrcode.</summary>
public enum FusionQRCodeGeneratorErrorCorrectionLevel
{
    /// <summary>EJ2's 30.</summary>
    High = 30,

    /// <summary>EJ2's 7.</summary>
    Low = 7,

    /// <summary>EJ2's 15.</summary>
    Medium = 15,

    /// <summary>EJ2's 25.</summary>
    Quartile = 25,
}

/// <summary>Defines the Qrcode QRCodeVersion.</summary>
public enum FusionQRCodeGeneratorQRCodeVersion
{
    /// <summary>EJ2's 0.</summary>
    Auto = 0,

    /// <summary>EJ2's 1.</summary>
    Version01 = 1,

    /// <summary>EJ2's 2.</summary>
    Version02 = 2,

    /// <summary>EJ2's 3.</summary>
    Version03 = 3,

    /// <summary>EJ2's 4.</summary>
    Version04 = 4,

    /// <summary>EJ2's 5.</summary>
    Version05 = 5,

    /// <summary>EJ2's 6.</summary>
    Version06 = 6,

    /// <summary>EJ2's 7.</summary>
    Version07 = 7,

    /// <summary>EJ2's 8.</summary>
    Version08 = 8,

    /// <summary>EJ2's 9.</summary>
    Version09 = 9,

    /// <summary>EJ2's 10.</summary>
    Version10 = 10,

    /// <summary>EJ2's 11.</summary>
    Version11 = 11,

    /// <summary>EJ2's 12.</summary>
    Version12 = 12,

    /// <summary>EJ2's 13.</summary>
    Version13 = 13,

    /// <summary>EJ2's 14.</summary>
    Version14 = 14,

    /// <summary>EJ2's 15.</summary>
    Version15 = 15,

    /// <summary>EJ2's 16.</summary>
    Version16 = 16,

    /// <summary>EJ2's 17.</summary>
    Version17 = 17,

    /// <summary>EJ2's 18.</summary>
    Version18 = 18,

    /// <summary>EJ2's 19.</summary>
    Version19 = 19,

    /// <summary>EJ2's 20.</summary>
    Version20 = 20,

    /// <summary>EJ2's 21.</summary>
    Version21 = 21,

    /// <summary>EJ2's 22.</summary>
    Version22 = 22,

    /// <summary>EJ2's 23.</summary>
    Version23 = 23,

    /// <summary>EJ2's 24.</summary>
    Version24 = 24,

    /// <summary>EJ2's 25.</summary>
    Version25 = 25,

    /// <summary>EJ2's 26.</summary>
    Version26 = 26,

    /// <summary>EJ2's 27.</summary>
    Version27 = 27,

    /// <summary>EJ2's 28.</summary>
    Version28 = 28,

    /// <summary>EJ2's 29.</summary>
    Version29 = 29,

    /// <summary>EJ2's 30.</summary>
    Version30 = 30,

    /// <summary>EJ2's 31.</summary>
    Version31 = 31,

    /// <summary>EJ2's 32.</summary>
    Version32 = 32,

    /// <summary>EJ2's 33.</summary>
    Version33 = 33,

    /// <summary>EJ2's 34.</summary>
    Version34 = 34,

    /// <summary>EJ2's 35.</summary>
    Version35 = 35,

    /// <summary>EJ2's 36.</summary>
    Version36 = 36,

    /// <summary>EJ2's 37.</summary>
    Version37 = 37,

    /// <summary>EJ2's 38.</summary>
    Version38 = 38,

    /// <summary>EJ2's 39.</summary>
    Version39 = 39,

    /// <summary>EJ2's 40.</summary>
    Version40 = 40,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQRCodeGeneratorRenderingMode>))]
public enum FusionQRCodeGeneratorRenderingMode
{
    /// <summary>EJ2's Canvas.</summary>
    [JsonStringEnumMemberName("Canvas")]
    Canvas,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQRCodeGeneratorTextPosition>))]
public enum FusionQRCodeGeneratorTextPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}
