using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A barcode: EJ2's BarcodeGenerator, a linear barcode drawn from a value, which a person scans.
/// </summary>
[Mirrors("@syncfusion/ej2-barcode-generator", "BarcodeGenerator")]
public sealed class FusionBarcodeGenerator : FusionComponent
{
    /// <summary>Defines the background color of the barcode.</summary>
    public Property<string> BackgroundColor => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>It is used to destroy the Barcode component.</summary>
    public void Destroy() => Method();

    /// <summary>Defines the text properties for the barcode.</summary>
    public DisplayTextModel DisplayText => LiveObject<DisplayTextModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines the checksum for the barcode.</summary>
    public Property<bool> EnableCheckSum => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Export the barcode as an image in the specified image type and returns it as base64 string.</summary>
    public MethodResult<string> ExportAsBase64Image(Arg<FusionBarcodeGeneratorBarcodeExportType> exportType) => MethodAsync<string>([exportType]);

    /// <summary>Export the barcode as an image in the specified image type and downloads it in the browser.</summary>
    public void ExportImage(Arg<string> filename, Arg<FusionBarcodeGeneratorBarcodeExportType> exportType) => Method([filename, exportType]);

    /// <summary>Defines the forecolor of the barcode.</summary>
    public Property<string> ForeColor => Property<string>();

    /// <summary>Returns the module name of the barcode.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Defines the height of the barcode model.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the barcode model.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Triggers if you enter any invalid character.</summary>
    public Event<InvalidEventArgs> Invalid => Event<InvalidEventArgs>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines the margin properties for the barcode.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Defines the barcode rendering mode.</summary>
    public Property<FusionBarcodeGeneratorRenderingMode> Mode => Property<FusionBarcodeGeneratorRenderingMode>();

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<BarcodeGeneratorModel> newProp, TypedSource<BarcodeGeneratorModel> oldProp) => Method([(Arg<BarcodeGeneratorModel>)newProp, (Arg<BarcodeGeneratorModel>)oldProp]);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Renders the barcode control with nodes and connectors.</summary>
    public void Render() => Method();

    /// <summary>Defines the type of barcode to be rendered.</summary>
    public Property<FusionBarcodeGeneratorBarcodeType> Type => Property<FusionBarcodeGeneratorBarcodeType>();

    /// <summary>Defines the value of the barcode to be rendered.</summary>
    public Property<string> Value => Property<string>();

    /// <summary>Defines the width of the barcode model.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the barcode model.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Interface for a class DisplayText.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "DisplayTextModel")]
    public sealed class DisplayTextModel : JsObject
    {
        /// <summary>Defines the horizontal alignment of the text.</summary>
        public Property<FusionBarcodeGeneratorAlignment> Alignment => Property<FusionBarcodeGeneratorAlignment>(optional: true);

        /// <summary>Defines the font style of the text.</summary>
        public Property<string> Font => Property<string>(optional: true);

        /// <summary>Sets the space to be left between the text and its barcode.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the position of the text.</summary>
        public Property<FusionBarcodeGeneratorTextPosition> Position => Property<FusionBarcodeGeneratorTextPosition>(optional: true);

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

    /// <summary>What EJ2 passes or holds as BarcodeGenerator.invalid.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "BarcodeGenerator.invalid")]
    public sealed class InvalidEventArgs : JsObject
    {
        /// <summary>Gets message, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Message => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Interface for a class BarcodeGenerator.</summary>
    [Mirrors("@syncfusion/ej2-barcode-generator", "BarcodeGeneratorModel")]
    public sealed class BarcodeGeneratorModel : JsObject
    {
        /// <summary>Defines the background color of the barcode.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the text properties for the barcode.</summary>
        public DisplayTextModel DisplayText => LiveObject<DisplayTextModel>(optional: true);

        /// <summary>Defines the checksum for the barcode.</summary>
        public Property<bool> EnableCheckSum => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines the forecolor of the barcode.</summary>
        public Property<string> ForeColor => Property<string>(optional: true);

        /// <summary>Defines the height of the barcode model.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the height of the barcode model.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Defines the margin properties for the barcode.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the barcode rendering mode.</summary>
        public Property<FusionBarcodeGeneratorRenderingMode> Mode => Property<FusionBarcodeGeneratorRenderingMode>(optional: true);

        /// <summary>Defines the type of barcode to be rendered.</summary>
        public Property<FusionBarcodeGeneratorBarcodeType> Type => Property<FusionBarcodeGeneratorBarcodeType>(optional: true);

        /// <summary>Defines the value of the barcode to be rendered.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Defines the width of the barcode model.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the barcode model.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }
}

/// <summary>Interface for a class DisplayText.</summary>
[Mirrors("@syncfusion/ej2-barcode-generator", "DisplayTextModel")]
public sealed class FusionBarcodeGeneratorDisplayTextModel
{
    /// <summary>Defines the horizontal alignment of the text.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionBarcodeGeneratorAlignment? Alignment { get; init; }

    /// <summary>Defines the font style of the text.</summary>
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Font { get; init; }

    /// <summary>Sets the space to be left between the text and its barcode.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionBarcodeGeneratorMarginModel? Margin { get; init; }

    /// <summary>Defines the position of the text.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionBarcodeGeneratorTextPosition? Position { get; init; }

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
public sealed class FusionBarcodeGeneratorMarginModel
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBarcodeGeneratorAlignment>))]
public enum FusionBarcodeGeneratorAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBarcodeGeneratorBarcodeExportType>))]
public enum FusionBarcodeGeneratorBarcodeExportType
{
    /// <summary>EJ2's JPG.</summary>
    [JsonStringEnumMemberName("JPG")]
    JPG,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBarcodeGeneratorBarcodeType>))]
public enum FusionBarcodeGeneratorBarcodeType
{
    /// <summary>EJ2's Codabar.</summary>
    [JsonStringEnumMemberName("Codabar")]
    Codabar,

    /// <summary>EJ2's Code11.</summary>
    [JsonStringEnumMemberName("Code11")]
    Code11,

    /// <summary>EJ2's Code128.</summary>
    [JsonStringEnumMemberName("Code128")]
    Code128,

    /// <summary>EJ2's Code128A.</summary>
    [JsonStringEnumMemberName("Code128A")]
    Code128A,

    /// <summary>EJ2's Code128B.</summary>
    [JsonStringEnumMemberName("Code128B")]
    Code128B,

    /// <summary>EJ2's Code128C.</summary>
    [JsonStringEnumMemberName("Code128C")]
    Code128C,

    /// <summary>EJ2's Code32.</summary>
    [JsonStringEnumMemberName("Code32")]
    Code32,

    /// <summary>EJ2's Code39.</summary>
    [JsonStringEnumMemberName("Code39")]
    Code39,

    /// <summary>EJ2's Code39Extension.</summary>
    [JsonStringEnumMemberName("Code39Extension")]
    Code39Extension,

    /// <summary>EJ2's Code93.</summary>
    [JsonStringEnumMemberName("Code93")]
    Code93,

    /// <summary>EJ2's Code93Extension.</summary>
    [JsonStringEnumMemberName("Code93Extension")]
    Code93Extension,

    /// <summary>EJ2's Ean13.</summary>
    [JsonStringEnumMemberName("Ean13")]
    Ean13,

    /// <summary>EJ2's Ean8.</summary>
    [JsonStringEnumMemberName("Ean8")]
    Ean8,

    /// <summary>EJ2's UpcA.</summary>
    [JsonStringEnumMemberName("UpcA")]
    UpcA,

    /// <summary>EJ2's UpcE.</summary>
    [JsonStringEnumMemberName("UpcE")]
    UpcE,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBarcodeGeneratorRenderingMode>))]
public enum FusionBarcodeGeneratorRenderingMode
{
    /// <summary>EJ2's Canvas.</summary>
    [JsonStringEnumMemberName("Canvas")]
    Canvas,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBarcodeGeneratorTextPosition>))]
public enum FusionBarcodeGeneratorTextPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}
