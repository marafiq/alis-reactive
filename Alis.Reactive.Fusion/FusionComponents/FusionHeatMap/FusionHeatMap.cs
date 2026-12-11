using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A heat map: EJ2's HeatMap, a grid of cells colored by their values that a person clicks and selects.
/// </summary>
[Mirrors("@syncfusion/ej2-heatmap", "HeatMap")]
public sealed class FusionHeatMap : FusionComponent
{
    /// <summary>Enable or disable the selection of cells in heatmap.</summary>
    public Property<bool> AllowSelection => Property<bool>();

    /// <summary>Specifies the background color of the entire heatmap.</summary>
    public Property<string?> BackgroundColor => Property<string?>();

    /// <summary>Triggers when clicking on the heatmap cell.</summary>
    public Event<ICellClickEventArgs> CellClick => Event<ICellClickEventArgs>();

    /// <summary>Triggers when performing the double click operation on the cells in the HeatMap.</summary>
    public Event<ICellClickEventArgs> CellDoubleClick => Event<ICellClickEventArgs>();

    /// <summary>Triggers before each heatmap cell renders.</summary>
    public Event<ICellEventArgs> CellRender => Event<ICellEventArgs>();

    /// <summary>Triggers when heatmap cell gets selected.</summary>
    public Event<ISelectedEventArgs> CellSelected => Event<ISelectedEventArgs>();

    /// <summary>Sets and gets the options to customize the heatmap cells.</summary>
    public CellSettingsModel CellSettings => LiveObject<CellSettingsModel>();

    /// <summary>This method is used to clear the cell selection in the heatmap.</summary>
    public void ClearSelection() => Method();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Sets and gets the data to visualize in the heatmap.</summary>
    public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

    /// <summary>Sets and gets the options to customize the data mapping for the data in the heatmap.</summary>
    public DataModel DataSourceSettings => LiveObject<DataModel>();

    /// <summary>This method destroys the heatmap.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the HeatMap.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable the multiple selection of cells in heatmap.</summary>
    public Property<bool> EnableMultiSelect => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>This method is used to perform the export functionality for the heatmap.</summary>
    public void Export(Arg<FusionHeatMapExportType> type, Arg<string> fileName, Arg<FusionHeatMapPdfPageOrientation> orientation) => Method([type, fileName, orientation]);

    /// <summary>This method is used to perform the export functionality for the heatmap.</summary>
    public void Export(Arg<FusionHeatMapExportType> type, Arg<string> fileName) => Method([type, fileName]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's heatMapAxis.</summary>
    public AxisHelper HeatMapAxis => LiveObject<AxisHelper>();

    /// <summary>Mirrors EJ2's heatMapSeries.</summary>
    public Series HeatMapSeries => LiveObject<Series>();

    /// <summary>Sets and gets the height of the heatmap.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers before the legend is rendered.</summary>
    public Event<ILegendRenderEventArgs> LegendRender => Event<ILegendRenderEventArgs>();

    /// <summary>Sets and gets the options for customizing the legend of the heatmap.</summary>
    public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

    /// <summary>Triggers before heatmap gets loaded.</summary>
    public Event<ILoadedEventArgs> Load => Event<ILoadedEventArgs>();

    /// <summary>Triggers after heatmap is loaded.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets and gets the options to customize left, right, top and bottom margins of the heatmap.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Sets and gets the options for customizing the cell color of the heatmap.</summary>
    public PaletteSettingsModel PaletteSettings => LiveObject<PaletteSettingsModel>();

    /// <summary>This method is used to print the rendered heatmap.</summary>
    public void Print() => Method();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's refreshBound.</summary>
    public void RefreshBound() => Method();

    /// <summary>Specifies the rendering mode of heatmap.</summary>
    public Property<FusionHeatMapDrawType> RenderingMode => Property<FusionHeatMapDrawType>();

    /// <summary>Triggers to notify the resize of the heatmap when the window is resized.</summary>
    public Event<IResizeEventArgs> Resized => Event<IResizeEventArgs>();

    /// <summary>Enable or disable the visibility of the tooltip for heatmap.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>Sets and gets the theme styles supported for heatmap.</summary>
    public Property<FusionHeatMapHeatMapTheme> Theme => Property<FusionHeatMapHeatMapTheme>();

    /// <summary>Sets and gets the options to customize the title of the heatmap.</summary>
    public TitleModel TitleSettings => LiveObject<TitleModel>();

    /// <summary>Triggers before the tooltip of the heatmap is rendered on the heatmap cell.</summary>
    public Event<ITooltipEventArgs> TooltipRender => Event<ITooltipEventArgs>();

    /// <summary>Sets and gets the options for customizing the tooltip of the heatmap.</summary>
    public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>();

    /// <summary>Sets and gets the width of the heatmap.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Sets and gets the options to configure the horizontal axis.</summary>
    public AxisModel XAxis => LiveObject<AxisModel>();

    /// <summary>Sets and gets the options to configure the vertical axis.</summary>
    public AxisModel YAxis => LiveObject<AxisModel>();

    /// <summary>Specifies the event arguments for the cell clicked event in the heatmap.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ICellClickEventArgs")]
    public sealed class ICellClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines current cell element on which click is performed.</summary>
        public ElementObject CellElement => LiveObject<ElementObject>();

        /// <summary>Defines the pointer event for the click action.</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>Specifies whether the right-click action has been performed.</summary>
        public Property<bool> HasRightClicked => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines current value of the cell on which click is performed.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines x-axis label of the cell on which click is performed.</summary>
        public Property<string> XLabel => Property<string>();

        /// <summary>Gets xValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> XValue => Property<string>();

        /// <summary>Defines y-axis label of the cell on which click is performed.</summary>
        public Property<string> YLabel => Property<string>();

        /// <summary>Gets yValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> YValue => Property<string>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event argument for the cell render event.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ICellEventArgs")]
    public sealed class ICellEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines color of the cell that is currently rendered.</summary>
        public Property<string> CellColor => Property<string>();

        /// <summary>Defines label of the cell that is currently rendered.</summary>
        public Property<string> DisplayText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines value of the cell that is currently rendered.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines x-axis label of the cell that is currently rendered.</summary>
        public Property<string> XLabel => Property<string>();

        /// <summary>Gets xValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> XValue => Property<string>();

        /// <summary>Defines y-axis label of the cell that is currently rendered.</summary>
        public Property<string> YLabel => Property<string>();

        /// <summary>Gets yValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> YValue => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ISelectedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ISelectedEventArgs")]
    public sealed class ISelectedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines details of the current selected cells.</summary>
        public LiveObjects<SelectedCellDetails> Data => LiveObjects<SelectedCellDetails>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CellSettings.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "CellSettingsModel")]
    public sealed class CellSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the cell border style.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the minimum and maximum radius value of the cell in percentage.</summary>
        public BubbleSizeModel BubbleSize => LiveObject<BubbleSizeModel>(optional: true);

        /// <summary>Specifies the type of the bubble heatmap.</summary>
        public Property<FusionHeatMapBubbleType> BubbleType => Property<FusionHeatMapBubbleType>(optional: true);

        /// <summary>Enable or disable the cell highlighting on mouse hover.</summary>
        public Property<bool> EnableCellHighlighting => Property<bool>(optional: true);

        /// <summary>Used to format the label in the heatmap cells.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Enable or disable the bubble to display in inverse when Size and SizeAndColor bubble types are set.</summary>
        public Property<bool> IsInversedBubbleSize => Property<bool>(optional: true);

        /// <summary>Gets or sets the template that will be used to render custom elements for cell values.</summary>
        public WriteOnly<string> LabelTemplate => WriteOnly<string>(optional: true);

        /// <summary>Enables or disables the visibility of data label over the heatmap cells.</summary>
        public Property<bool> ShowLabel => Property<bool>(optional: true);

        /// <summary>Sets and gets the options to customize the cell label style.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the type of the cells in heatmap.</summary>
        public Property<FusionHeatMapCellType> TileType => Property<FusionHeatMapCellType>(optional: true);
    }

    /// <summary>Interface for a class Data.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "DataModel")]
    public sealed class DataModel : JsObject
    {
        /// <summary>Specifies the type of the adaptor to process the data set in the heatmap.</summary>
        public Property<FusionHeatMapAdaptorType> AdaptorType => Property<FusionHeatMapAdaptorType>(optional: true);

        /// <summary>Specifies the options to configure the data mapping for size and color bubble types.</summary>
        public BubbleDataModel BubbleDataMapping => LiveObject<BubbleDataModel>(optional: true);

        /// <summary>Specifies whether the provided data source is a JSON data or not.</summary>
        public Property<bool> IsJsonData => Property<bool>(optional: true);

        /// <summary>Specifies the field name in the JSON data that maps to the value in the heatmap cell.</summary>
        public Property<string> ValueMapping => Property<string>(optional: true);

        /// <summary>Specifies the field name in the JSON data that maps to the labels on the x-axis.</summary>
        public Property<string> XDataMapping => Property<string>(optional: true);

        /// <summary>Specifies the field name in the JSON data that maps to the labels on the y-axis.</summary>
        public Property<string> YDataMapping => Property<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as AxisHelper.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "AxisHelper")]
    public sealed class AxisHelper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Series.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "Series")]
    public sealed class Series : JsObject
    {
        /// <summary>Mirrors EJ2's checkLabelXDisplay.</summary>
        public Property<bool> CheckLabelXDisplay => Property<bool>();

        /// <summary>Mirrors EJ2's checkLabelYDisplay.</summary>
        public Property<bool> CheckLabelYDisplay => Property<bool>();

        /// <summary>Mirrors EJ2's hoverXAxisLabel.</summary>
        public WriteOnly<double> HoverXAxisLabelNumber => WriteOnly<double>(name: "hoverXAxisLabel");

        /// <summary>Mirrors EJ2's hoverXAxisLabel.</summary>
        public WriteOnly<string> HoverXAxisLabel => WriteOnly<string>();

        /// <summary>Mirrors EJ2's hoverXAxisValue.</summary>
        public WriteOnly<DateTime> HoverXAxisValueDate => WriteOnly<DateTime>(name: "hoverXAxisValue");

        /// <summary>Mirrors EJ2's hoverXAxisValue.</summary>
        public WriteOnly<double> HoverXAxisValueNumber => WriteOnly<double>(name: "hoverXAxisValue");

        /// <summary>Mirrors EJ2's hoverXAxisValue.</summary>
        public WriteOnly<string> HoverXAxisValue => WriteOnly<string>();

        /// <summary>Mirrors EJ2's hoverYAxisLabel.</summary>
        public WriteOnly<double> HoverYAxisLabelNumber => WriteOnly<double>(name: "hoverYAxisLabel");

        /// <summary>Mirrors EJ2's hoverYAxisLabel.</summary>
        public WriteOnly<string> HoverYAxisLabel => WriteOnly<string>();

        /// <summary>Mirrors EJ2's hoverYAxisValue.</summary>
        public WriteOnly<DateTime> HoverYAxisValueDate => WriteOnly<DateTime>(name: "hoverYAxisValue");

        /// <summary>Mirrors EJ2's hoverYAxisValue.</summary>
        public WriteOnly<double> HoverYAxisValueNumber => WriteOnly<double>(name: "hoverYAxisValue");

        /// <summary>Mirrors EJ2's hoverYAxisValue.</summary>
        public WriteOnly<string> HoverYAxisValue => WriteOnly<string>();

        /// <summary>Mirrors EJ2's rectPositionCollection.</summary>
        public LiveObjects<CurrentRect> RectPositionCollection => LiveObjects<CurrentRect>();
    }

    /// <summary>Specifies the event arguments for the legend render event.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ILegendRenderEventArgs")]
    public sealed class ILegendRenderEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the legend text of the legend item that is currently rendered.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Specifies the alignment of the legend.</summary>
        public Property<FusionHeatMapAlignment> Alignment => Property<FusionHeatMapAlignment>(optional: true);

        /// <summary>Specifies whether smart legend should be displayed or not when palette type is fixed.</summary>
        public Property<bool> EnableSmartLegend => Property<bool>(optional: true);

        /// <summary>Sets and gets the height of the legend.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Specifies the display mode for label for smart legend.</summary>
        public Property<FusionHeatMapLabelDisplayType> LabelDisplayType => Property<FusionHeatMapLabelDisplayType>(optional: true);

        /// <summary>Used to format the legend label.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Sets and gets the position of the legend.</summary>
        public Property<FusionHeatMapLegendPosition> Position => Property<FusionHeatMapLegendPosition>(optional: true);

        /// <summary>Enables or disables the visibility of the gradient pointer in the gradient legend.</summary>
        public Property<bool> ShowGradientPointer => Property<bool>(optional: true);

        /// <summary>Specifies whether the labels in the legend should be visible or not.</summary>
        public Property<bool> ShowLabel => Property<bool>(optional: true);

        /// <summary>Sets and gets the options to customize the font style of the legend label.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the options to customize the title of the legend.</summary>
        public TitleModel Title => LiveObject<TitleModel>(optional: true);

        /// <summary>Enables or disables the toggle visibility of heatmap cells based on legend item selection.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>Specifies whether the legend should be visible or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Sets and gets the width of the legend.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ILoadedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Specifies the bottom margin in pixels.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Specifies the left margin in pixels.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the right margin in pixels.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Specifies the top margin in pixels.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PaletteSettings.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "PaletteSettingsModel")]
    public sealed class PaletteSettingsModel : JsObject
    {
        /// <summary>Specifies the color gradient mode in heatmap.</summary>
        public Property<FusionHeatMapColorGradientMode> ColorGradientMode => Property<FusionHeatMapColorGradientMode>(optional: true);

        /// <summary>Specifies the color for the empty points in heatmap.</summary>
        public Property<string> EmptyPointColor => Property<string>(optional: true);

        /// <summary>Specifies the options to set fill colors.</summary>
        public FillColorModel FillColor => LiveObject<FillColorModel>(optional: true);

        /// <summary>Sets and gets the color palette collection for heatmap cell.</summary>
        public LiveObjects<PaletteCollectionModel> Palette => LiveObjects<PaletteCollectionModel>(optional: true);

        /// <summary>Specifies the style in which the color is to be applied to the cells.</summary>
        public Property<FusionHeatMapPaletteType> Type => Property<FusionHeatMapPaletteType>(optional: true);
    }

    /// <summary>Specifies the event arguments for the resize event in heatmap.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the size of the heatmap after it gets resized.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the size of the heatmap before it gets resized.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Interface for a class Title.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "TitleModel")]
    public sealed class TitleModel : JsObject
    {
        /// <summary>Sets and gets the text for the title.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the text of the title.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Specifies the event argument for the tooltip render event in heatmap.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "ITooltipEventArgs")]
    public sealed class ITooltipEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines content of the tooltip.</summary>
        public Property<IReadOnlyList<string>> Content => Property<IReadOnlyList<string>>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines value of the cell on which the tooltip is rendered.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines x-axis label of the cell on which tooltip is rendered.</summary>
        public Property<string> XLabel => Property<string>();

        /// <summary>Gets xValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> XValue => Property<string>();

        /// <summary>Defines y-axis label of the cell on which tooltip is rendered.</summary>
        public Property<string> YLabel => Property<string>();

        /// <summary>Gets yValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> YValue => Property<string>();
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the cell border style.</summary>
        public TooltipBorderModel Border => LiveObject<TooltipBorderModel>(optional: true);

        /// <summary>Specifies the color to be applied to the tooltip.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public Property<string> Template => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the cell label style.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class Axis.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "AxisModel")]
    public sealed class AxisModel : JsObject
    {
        /// <summary>Set and gets the options to customize the border of the axis labels.</summary>
        public AxisLabelBorderModel Border => LiveObject<AxisLabelBorderModel>(optional: true);

        /// <summary>Enables or disables the trimming of the axis labels when the label exceeds maximum length.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>Specifies the increment for an axis label.</summary>
        public Property<double> Increment => Property<double>(optional: true);

        /// <summary>Specifies the interval for an axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Specifies the type of the interval between the axis labels in date time axis.The available types are, Years: Defines the interval of the axis labels in years.</summary>
        public Property<FusionHeatMapIntervalType> IntervalType => Property<FusionHeatMapIntervalType>(optional: true);

        /// <summary>Enables or disables the axis to be rendered in an inversed manner.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Used to format the axis label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Specifies the actions when the axis labels intersect with each other.The actions available are, None: Shows all the labels.</summary>
        public Property<FusionHeatMapLabelIntersectAction> LabelIntersectAction => Property<FusionHeatMapLabelIntersectAction>(optional: true);

        /// <summary>Sets and gets the angle to rotate the axis label.</summary>
        public Property<double> LabelRotation => Property<double>(optional: true);

        /// <summary>Sets and gets the list of texts to be displayed in an axis as labels.</summary>
        public Property<IReadOnlyList<string>?> Labels => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies the maximum length of the axis labels.</summary>
        public Property<double> MaxLabelLength => Property<double>(optional: true);

        /// <summary>Sets and gets the options to customize the multi level labels for an axis.</summary>
        public LiveObjects<MultiLevelLabelsModel> MultiLevelLabels => LiveObjects<MultiLevelLabelsModel>(optional: true);

        /// <summary>Enables or disables the axis to render in opposed position.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Specifies the axis label display type for the date time axis.</summary>
        public Property<FusionHeatMapLabelType> ShowLabelOn => Property<FusionHeatMapLabelType>(optional: true);

        /// <summary>Sets and gets the options to customize the axis labels.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the options to customize the title of heatmap axis.</summary>
        public TitleModel Title => LiveObject<TitleModel>(optional: true);

        /// <summary>Specifies the type of data the axis is handling.</summary>
        public Property<FusionHeatMapValueType> ValueType => Property<FusionHeatMapValueType>(optional: true);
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

    /// <summary>The PointerEvent interface represents the state of a DOM event produced by a pointer such as the geometry of the contact point, the device type that generated the event, the amount of pressure that was applied on the contact surface, etc.</summary>
    [Mirrors("lib.dom", "PointerEvent")]
    public sealed class PointerEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Specifies the details of the selected cells.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "SelectedCellDetails")]
    public sealed class SelectedCellDetails : JsObject
    {
        /// <summary>Defines the cell element that is currently selected.</summary>
        public ElementObject CellElement => LiveObject<ElementObject>();

        /// <summary>Defines the value of the cell that is currently selected.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines the value of the cell that is currently selected.</summary>
        public LiveObjects<BubbleTooltipData> ValueObjects => LiveObjects<BubbleTooltipData>(name: "value");

        /// <summary>Defines x-axis label of the cell that is currently selected.</summary>
        public Property<string> XLabel => Property<string>();

        /// <summary>Defines x-axis value of the cell that is currently selected.</summary>
        public WriteOnly<DateTime> XValueDate => WriteOnly<DateTime>(name: "xValue");

        /// <summary>Defines x-axis value of the cell that is currently selected.</summary>
        public WriteOnly<double> XValueNumber => WriteOnly<double>(name: "xValue");

        /// <summary>Defines x-axis value of the cell that is currently selected.</summary>
        public WriteOnly<string> XValue => WriteOnly<string>();

        /// <summary>Defines y-axis label of the cell that is currently selected.</summary>
        public Property<string> YLabel => Property<string>();

        /// <summary>Defines y-axis value of the cell that is currently selected.</summary>
        public WriteOnly<DateTime> YValueDate => WriteOnly<DateTime>(name: "yValue");

        /// <summary>Defines y-axis value of the cell that is currently selected.</summary>
        public WriteOnly<double> YValueNumber => WriteOnly<double>(name: "yValue");

        /// <summary>Defines y-axis value of the cell that is currently selected.</summary>
        public WriteOnly<string> YValue => WriteOnly<string>();
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Sets and gets the color of the border that accepts value in hex value and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the radius of the border in pixels.</summary>
        public Property<double> Radius => Property<double>(optional: true);

        /// <summary>Specifies the width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class BubbleSize.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "BubbleSizeModel")]
    public sealed class BubbleSizeModel : JsObject
    {
        /// <summary>Specifies the maximum radius value of the cell in percentage.</summary>
        public Property<string> Maximum => Property<string>(optional: true);

        /// <summary>Specifies the minimum radius value of the cell in percentage.</summary>
        public Property<string> Minimum => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Specifies the color for the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the font family for the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Specifies the font style for the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Specifies the font weight for the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Specifies the font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Specifies the text alignment.</summary>
        public Property<FusionHeatMapAlignment> TextAlignment => Property<FusionHeatMapAlignment>(optional: true);

        /// <summary>Specifies the overflow style for the text in heatmap.</summary>
        public Property<FusionHeatMapTextOverflow> TextOverflow => Property<FusionHeatMapTextOverflow>(optional: true);
    }

    /// <summary>Interface for a class BubbleData.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "BubbleDataModel")]
    public sealed class BubbleDataModel : JsObject
    {
        /// <summary>Specifies the mapping value to set color from the data source.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the mapping value to set size from the data source.</summary>
        public Property<string?> Size => Property<string?>(optional: true);
    }

    /// <summary>Class to define currentRect private property.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "CurrentRect")]
    public sealed class CurrentRect : JsObject
    {
        /// <summary>Mirrors EJ2's allowCollection.</summary>
        public Property<bool> AllowCollection => Property<bool>();

        /// <summary>Mirrors EJ2's displayText.</summary>
        public Property<string> DisplayText => Property<string>();

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Mirrors EJ2's textId.</summary>
        public Property<string> TextId => Property<string>();

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Mirrors EJ2's value.</summary>
        public LiveObjects<BubbleTooltipData> ValueObjects => LiveObjects<BubbleTooltipData>(name: "value");

        /// <summary>Mirrors EJ2's visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's xIndex.</summary>
        public Property<int> XIndex => Property<int>();

        /// <summary>Mirrors EJ2's xValue.</summary>
        public Property<double> XValue => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Mirrors EJ2's yIndex.</summary>
        public Property<int> YIndex => Property<int>();

        /// <summary>Mirrors EJ2's yValue.</summary>
        public Property<double> YValue => Property<double>();
    }

    /// <summary>Interface for a class FillColor.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "FillColorModel")]
    public sealed class FillColorModel : JsObject
    {
        /// <summary>Specifies the maximum fill color for cell color range.</summary>
        public Property<string> MaxColor => Property<string>(optional: true);

        /// <summary>Specifies the minimum fill color for cell color range.</summary>
        public Property<string> MinColor => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PaletteCollection.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "PaletteCollectionModel")]
    public sealed class PaletteCollectionModel : JsObject
    {
        /// <summary>Sets and gets the color for a palette.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets and gets the end value in the heatmap data to set the palette color.</summary>
        public Property<double?> EndValue => Property<double?>(optional: true);

        /// <summary>Sets and gets the label to be set in the corresponding legend for the palette color.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Sets and gets the maximum color for color range in a palette.</summary>
        public Property<string?> MaxColor => Property<string?>(optional: true);

        /// <summary>Sets and gets the minimum color for color range in a palette.</summary>
        public Property<string?> MinColor => Property<string?>(optional: true);

        /// <summary>Sets and gets the start value in the heatmap data to set the palette color.</summary>
        public Property<double?> StartValue => Property<double?>(optional: true);

        /// <summary>Sets and gets the value in the heatmap data to set the palette color.</summary>
        public Property<double?> Value => Property<double?>(optional: true);
    }

    /// <summary>Specifies the size information of an element.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Specifies the height of an element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Specifies the width of an element.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class TooltipBorder.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "TooltipBorderModel")]
    public sealed class TooltipBorderModel : JsObject
    {
        /// <summary>Specifies the color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets and gets the width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class AxisLabelBorder.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "AxisLabelBorderModel")]
    public sealed class AxisLabelBorderModel : JsObject
    {
        /// <summary>Sets and gets the color of the border that accepts value in hex value and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the type of the border for the axis labels.</summary>
        public Property<FusionHeatMapBorderType> Type => Property<FusionHeatMapBorderType>(optional: true);

        /// <summary>Specifies the width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MultiLevelLabels.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "MultiLevelLabelsModel")]
    public sealed class MultiLevelLabelsModel : JsObject
    {
        /// <summary>Specifies the position of the multi-level labels.</summary>
        public Property<FusionHeatMapAlignment> Alignment => Property<FusionHeatMapAlignment>(optional: true);

        /// <summary>Sets and gets the options to customize the border of the multi-level labels.</summary>
        public AxisLabelBorderModel Border => LiveObject<AxisLabelBorderModel>(optional: true);

        /// <summary>Sets and gets the options to configure the multi-level labels.</summary>
        public LiveObjects<MultiLevelCategoriesModel> Categories => LiveObjects<MultiLevelCategoriesModel>(optional: true);

        /// <summary>Sets and gets the overflow style of the multi-level labels.</summary>
        public Property<FusionHeatMapTextOverflow> Overflow => Property<FusionHeatMapTextOverflow>(optional: true);

        /// <summary>Sets and gets the options to customize the text of the multi-level labels.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Specifies the current data of the bubble cell.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "BubbleTooltipData")]
    public sealed class BubbleTooltipData : JsObject
    {
        /// <summary>Defines the value which mapped to the bubble cell.</summary>
        public Property<double> BubbleData => Property<double>();

        /// <summary>Defines the field name from the data source which is mapped to the bubble cell.</summary>
        public Property<string> MappingName => Property<string>();

        /// <summary>Defines the type of the bubble heatmap.</summary>
        public Property<string> ValueType => Property<string>();
    }

    /// <summary>Interface for a class MultiLevelCategories.</summary>
    [Mirrors("@syncfusion/ej2-heatmap", "MultiLevelCategoriesModel")]
    public sealed class MultiLevelCategoriesModel : JsObject
    {
        /// <summary>Specifies the end value of the multi-level label.</summary>
        public WriteOnly<DateTime> EndDate => WriteOnly<DateTime>(name: "end", optional: true);

        /// <summary>Specifies the end value of the multi-level label.</summary>
        public WriteOnly<double> EndNumber => WriteOnly<double>(name: "end", optional: true);

        /// <summary>Specifies the end value of the multi-level label.</summary>
        public WriteOnly<string> End => WriteOnly<string>(optional: true);

        /// <summary>Specifies the maximum width of the text for multi-level label.</summary>
        public Property<double?> MaximumTextWidth => Property<double?>(optional: true);

        /// <summary>Specifies the start value of the multi-level label.</summary>
        public WriteOnly<DateTime> StartDate => WriteOnly<DateTime>(name: "start", optional: true);

        /// <summary>Specifies the start value of the multi-level label.</summary>
        public WriteOnly<double> StartNumber => WriteOnly<double>(name: "start", optional: true);

        /// <summary>Specifies the start value of the multi-level label.</summary>
        public WriteOnly<string> Start => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text for multi-level label.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapAdaptorType>))]
public enum FusionHeatMapAdaptorType
{
    /// <summary>EJ2's Cell.</summary>
    [JsonStringEnumMemberName("Cell")]
    Cell,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapAlignment>))]
public enum FusionHeatMapAlignment
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Far.</summary>
    [JsonStringEnumMemberName("Far")]
    Far,

    /// <summary>EJ2's Near.</summary>
    [JsonStringEnumMemberName("Near")]
    Near,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapBorderType>))]
public enum FusionHeatMapBorderType
{
    /// <summary>EJ2's Brace.</summary>
    [JsonStringEnumMemberName("Brace")]
    Brace,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's WithoutBorder.</summary>
    [JsonStringEnumMemberName("WithoutBorder")]
    WithoutBorder,

    /// <summary>EJ2's WithoutBottomBorder.</summary>
    [JsonStringEnumMemberName("WithoutBottomBorder")]
    WithoutBottomBorder,

    /// <summary>EJ2's WithoutTopBorder.</summary>
    [JsonStringEnumMemberName("WithoutTopBorder")]
    WithoutTopBorder,

    /// <summary>EJ2's WithoutTopandBottomBorder.</summary>
    [JsonStringEnumMemberName("WithoutTopandBottomBorder")]
    WithoutTopandBottomBorder,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapBubbleType>))]
public enum FusionHeatMapBubbleType
{
    /// <summary>EJ2's Color.</summary>
    [JsonStringEnumMemberName("Color")]
    Color,

    /// <summary>EJ2's Sector.</summary>
    [JsonStringEnumMemberName("Sector")]
    Sector,

    /// <summary>EJ2's Size.</summary>
    [JsonStringEnumMemberName("Size")]
    Size,

    /// <summary>EJ2's SizeAndColor.</summary>
    [JsonStringEnumMemberName("SizeAndColor")]
    SizeAndColor,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapCellType>))]
public enum FusionHeatMapCellType
{
    /// <summary>EJ2's Bubble.</summary>
    [JsonStringEnumMemberName("Bubble")]
    Bubble,

    /// <summary>EJ2's Rect.</summary>
    [JsonStringEnumMemberName("Rect")]
    Rect,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapColorGradientMode>))]
public enum FusionHeatMapColorGradientMode
{
    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapDrawType>))]
public enum FusionHeatMapDrawType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Canvas.</summary>
    [JsonStringEnumMemberName("Canvas")]
    Canvas,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapExportType>))]
public enum FusionHeatMapExportType
{
    /// <summary>EJ2's JPEG.</summary>
    [JsonStringEnumMemberName("JPEG")]
    JPEG,

    /// <summary>EJ2's PDF.</summary>
    [JsonStringEnumMemberName("PDF")]
    PDF,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapHeatMapTheme>))]
public enum FusionHeatMapHeatMapTheme
{
    /// <summary>EJ2's Bootstrap.</summary>
    [JsonStringEnumMemberName("Bootstrap")]
    Bootstrap,

    /// <summary>EJ2's Bootstrap4.</summary>
    [JsonStringEnumMemberName("Bootstrap4")]
    Bootstrap4,

    /// <summary>EJ2's Bootstrap5.</summary>
    [JsonStringEnumMemberName("Bootstrap5")]
    Bootstrap5,

    /// <summary>EJ2's Bootstrap5Dark.</summary>
    [JsonStringEnumMemberName("Bootstrap5Dark")]
    Bootstrap5Dark,

    /// <summary>EJ2's BootstrapDark.</summary>
    [JsonStringEnumMemberName("BootstrapDark")]
    BootstrapDark,

    /// <summary>EJ2's Fabric.</summary>
    [JsonStringEnumMemberName("Fabric")]
    Fabric,

    /// <summary>EJ2's FabricDark.</summary>
    [JsonStringEnumMemberName("FabricDark")]
    FabricDark,

    /// <summary>EJ2's Fluent.</summary>
    [JsonStringEnumMemberName("Fluent")]
    Fluent,

    /// <summary>EJ2's Fluent2.</summary>
    [JsonStringEnumMemberName("Fluent2")]
    Fluent2,

    /// <summary>EJ2's Fluent2Dark.</summary>
    [JsonStringEnumMemberName("Fluent2Dark")]
    Fluent2Dark,

    /// <summary>EJ2's Fluent2HighContrast.</summary>
    [JsonStringEnumMemberName("Fluent2HighContrast")]
    Fluent2HighContrast,

    /// <summary>EJ2's FluentDark.</summary>
    [JsonStringEnumMemberName("FluentDark")]
    FluentDark,

    /// <summary>EJ2's HighContrast.</summary>
    [JsonStringEnumMemberName("HighContrast")]
    HighContrast,

    /// <summary>EJ2's HighContrastLight.</summary>
    [JsonStringEnumMemberName("HighContrastLight")]
    HighContrastLight,

    /// <summary>EJ2's Material.</summary>
    [JsonStringEnumMemberName("Material")]
    Material,

    /// <summary>EJ2's Material3.</summary>
    [JsonStringEnumMemberName("Material3")]
    Material3,

    /// <summary>EJ2's Material3Dark.</summary>
    [JsonStringEnumMemberName("Material3Dark")]
    Material3Dark,

    /// <summary>EJ2's MaterialDark.</summary>
    [JsonStringEnumMemberName("MaterialDark")]
    MaterialDark,

    /// <summary>EJ2's Tailwind.</summary>
    [JsonStringEnumMemberName("Tailwind")]
    Tailwind,

    /// <summary>EJ2's Tailwind3.</summary>
    [JsonStringEnumMemberName("Tailwind3")]
    Tailwind3,

    /// <summary>EJ2's Tailwind3Dark.</summary>
    [JsonStringEnumMemberName("Tailwind3Dark")]
    Tailwind3Dark,

    /// <summary>EJ2's TailwindDark.</summary>
    [JsonStringEnumMemberName("TailwindDark")]
    TailwindDark,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapIntervalType>))]
public enum FusionHeatMapIntervalType
{
    /// <summary>EJ2's Days.</summary>
    [JsonStringEnumMemberName("Days")]
    Days,

    /// <summary>EJ2's Hours.</summary>
    [JsonStringEnumMemberName("Hours")]
    Hours,

    /// <summary>EJ2's Minutes.</summary>
    [JsonStringEnumMemberName("Minutes")]
    Minutes,

    /// <summary>EJ2's Months.</summary>
    [JsonStringEnumMemberName("Months")]
    Months,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapLabelDisplayType>))]
public enum FusionHeatMapLabelDisplayType
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Edge.</summary>
    [JsonStringEnumMemberName("Edge")]
    Edge,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapLabelIntersectAction>))]
public enum FusionHeatMapLabelIntersectAction
{
    /// <summary>EJ2's MultipleRows.</summary>
    [JsonStringEnumMemberName("MultipleRows")]
    MultipleRows,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Rotate45.</summary>
    [JsonStringEnumMemberName("Rotate45")]
    Rotate45,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapLabelType>))]
public enum FusionHeatMapLabelType
{
    /// <summary>EJ2's Days.</summary>
    [JsonStringEnumMemberName("Days")]
    Days,

    /// <summary>EJ2's Hours.</summary>
    [JsonStringEnumMemberName("Hours")]
    Hours,

    /// <summary>EJ2's Months.</summary>
    [JsonStringEnumMemberName("Months")]
    Months,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapLegendPosition>))]
public enum FusionHeatMapLegendPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapPaletteType>))]
public enum FusionHeatMapPaletteType
{
    /// <summary>EJ2's Fixed.</summary>
    [JsonStringEnumMemberName("Fixed")]
    Fixed,

    /// <summary>EJ2's Gradient.</summary>
    [JsonStringEnumMemberName("Gradient")]
    Gradient,
}

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionHeatMapPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapTextOverflow>))]
public enum FusionHeatMapTextOverflow
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionHeatMapValueType>))]
public enum FusionHeatMapValueType
{
    /// <summary>EJ2's Category.</summary>
    [JsonStringEnumMemberName("Category")]
    Category,

    /// <summary>EJ2's DateTime.</summary>
    [JsonStringEnumMemberName("DateTime")]
    DateTime,

    /// <summary>EJ2's Numeric.</summary>
    [JsonStringEnumMemberName("Numeric")]
    Numeric,
}
