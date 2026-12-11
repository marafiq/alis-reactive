using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A map: EJ2's Maps, shapes, markers and bubbles drawn from geographic data that a person hovers, selects, zooms and pans.
/// </summary>
[Mirrors("@syncfusion/ej2-maps", "Maps")]
public sealed class FusionMaps : FusionComponent
{
    /// <summary>This method is used to add markers dynamically in the maps.</summary>
    public void AddMarker(Arg<int> layerIndex) => Method([layerIndex]);

    /// <summary>This method is used to add markers dynamically in the maps.</summary>
    public void AddMarker() => Method();

    /// <summary>Enables or disables the export to image functionality in maps.</summary>
    public Property<bool> AllowImageExport => Property<bool>();

    /// <summary>Enables or disables the export to PDF functionality in maps.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>Enables or disables the print functionality in maps.</summary>
    public Property<bool> AllowPrint => Property<bool>();

    /// <summary>Triggers after the animation is completed in the maps.</summary>
    public Event<IAnimationCompleteEventArgs> AnimationComplete => Event<IAnimationCompleteEventArgs>();

    /// <summary>Triggers before rendering an annotation in the maps.</summary>
    public Event<IAnnotationRenderingEventArgs> AnnotationRendering => Event<IAnnotationRenderingEventArgs>();

    /// <summary>Gets or sets the options for customizing the annotations in the maps.</summary>
    public LiveObjects<AnnotationModel> Annotations => LiveObjects<AnnotationModel>();

    /// <summary>Gets or sets the background color of the maps container.</summary>
    public Property<string?> Background => Property<string?>();

    /// <summary>Gets or sets the index of the layer of maps which will be the base layer.</summary>
    public Property<int> BaseLayerIndex => Property<int>();

    /// <summary>Triggers before the print gets started.</summary>
    public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

    /// <summary>Gets or sets the options for customizing the style properties of the maps border.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>Triggers when performing the click operation on the bubble element in maps.</summary>
    public Event<IBubbleClickEventArgs> BubbleClick => Event<IBubbleClickEventArgs>();

    /// <summary>Triggers when hovering the mouse on the bubble element in maps.</summary>
    public Event<IBubbleMoveEventArgs> BubbleMouseMove => Event<IBubbleMoveEventArgs>();

    /// <summary>Triggers before the bubble element gets rendered on the map.</summary>
    public Event<IBubbleRenderingEventArgs> BubbleRendering => Event<IBubbleRenderingEventArgs>();

    /// <summary>Gets or sets the center position of the maps.</summary>
    public CenterPositionModel CenterPosition => LiveObject<CenterPositionModel>();

    /// <summary>Triggers when a user clicks on an element in Maps. While a page listens to Onclick, EJ2 raises Onclick in place of Click, so the page hears no Click.</summary>
    public Event<IMouseEventArgs> Click => Event<IMouseEventArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Mirrors EJ2's dataLabel.</summary>
    public DataLabelObject DataLabel => LiveObject<DataLabelObject>();

    /// <summary>Triggers before the data-label gets rendered.</summary>
    public Event<ILabelRenderingEventArgs> DataLabelRendering => Event<ILabelRenderingEventArgs>();

    /// <summary>Mirrors EJ2's dataLabelShape.</summary>
    public Property<IReadOnlyList<double>> DataLabelShape => Property<IReadOnlyList<double>>();

    /// <summary>Gets or sets the description of the maps for assistive technology.</summary>
    public Property<string?> Description => Property<string?>();

    /// <summary>This method destroys the maps.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when performing the double click operation on an element in maps.</summary>
    public Event<IMouseEventArgs> DoubleClick => Event<IMouseEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>This method handles the export functionality for the maps.</summary>
    public MethodResult<string> Export(Arg<FusionMapsExportType> type, Arg<string> fileName, Arg<FusionMapsPdfPageOrientation> orientation, Arg<bool> allowDownload) => MethodAsync<string>([type, fileName, orientation, allowDownload]);

    /// <summary>This method handles the export functionality for the maps.</summary>
    public MethodResult<string> Export(Arg<FusionMapsExportType> type, Arg<string> fileName, Arg<FusionMapsPdfPageOrientation> orientation) => MethodAsync<string>([type, fileName, orientation]);

    /// <summary>This method handles the export functionality for the maps.</summary>
    public MethodResult<string> Export(Arg<FusionMapsExportType> type, Arg<string> fileName) => MethodAsync<string>([type, fileName]);

    /// <summary>Gets or sets the format to apply internationalization for the text in the maps.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>This method is used to get the Bing maps URL.</summary>
    public MethodResult<string> GetBingUrlTemplate(Arg<string> url) => MethodAsync<string>([url]);

    /// <summary>This method is used to get the geographical coordinates for location points in pixels when shape maps are rendered in the maps.</summary>
    public MethodResult<FusionMapsGeoPosition> GetGeoLocation(Arg<int> layerIndex, Arg<double> x, Arg<double> y) => Method<FusionMapsGeoPosition>([layerIndex, x, y]);

    /// <summary>Mirrors EJ2's getMinMaxLatitudeLongitude.</summary>
    public MethodResult<FusionMapsMinMaxLatitudeLongitude> GetMinMaxLatitudeLongitude() => Method<FusionMapsMinMaxLatitudeLongitude>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>This method is used to get the geographical coordinates for location points in pixels when an online map provider is rendered in the maps.</summary>
    public MethodResult<FusionMapsGeoPosition> GetTileGeoLocation(Arg<double> x, Arg<double> y) => Method<FusionMapsGeoPosition>([x, y]);

    /// <summary>Gets or sets the height in which the maps is to be rendered.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies whether the shape is selected in the maps or not.</summary>
    public ReadOnly<bool> IsShapeSelected => ReadOnly<bool>();

    /// <summary>Trigger before the shape, bubble or marker gets highlighted.</summary>
    public Event<ISelectionEventArgs> ItemHighlight => Event<ISelectionEventArgs>();

    /// <summary>Triggers before the shape, bubble or marker gets selected.</summary>
    public Event<ISelectionEventArgs> ItemSelection => Event<ISelectionEventArgs>();

    /// <summary>Triggers before the maps layer gets rendered.</summary>
    public Event<ILayerRenderingEventArgs> LayerRendering => Event<ILayerRenderingEventArgs>();

    /// <summary>Gets or sets the options to customize the layers of the maps.</summary>
    public LiveObjects<LayerSettingsModel> Layers => LiveObjects<LayerSettingsModel>();

    /// <summary>Triggers before the legend gets rendered.</summary>
    public Event<ILegendRenderingEventArgs> LegendRendering => Event<ILegendRenderingEventArgs>();

    /// <summary>Gets or sets the options to customize the legend of the maps.</summary>
    public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

    /// <summary>Triggers before the maps gets rendered.</summary>
    public Event<ILoadEventArgs> Load => Event<ILoadEventArgs>();

    /// <summary>Triggers after the maps gets rendered.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's mapScaleValue.</summary>
    public Property<double> MapScaleValue => Property<double>();

    /// <summary>Gets or sets the options to customize the area around the map.</summary>
    public MapsAreaSettingsModel MapsArea => LiveObject<MapsAreaSettingsModel>();

    /// <summary>Mirrors EJ2's mapsOnResize.</summary>
    public MethodResult<bool> MapsOnResize(TypedSource<EventObject> e) => Method<bool>([(Arg<EventObject>)e]);

    /// <summary>Gets or sets the options to customize the margin of the maps.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Triggers when clicking on a marker element.</summary>
    public Event<IMarkerClickEventArgs> MarkerClick => Event<IMarkerClickEventArgs>();

    /// <summary>Triggers when clicking the marker cluster in maps.</summary>
    public Event<IMarkerClusterClickEventArgs> MarkerClusterClick => Event<IMarkerClusterClickEventArgs>();

    /// <summary>Triggers when moving the mouse over the marker cluster element in maps.</summary>
    public Event<IMarkerClusterMoveEventArgs> MarkerClusterMouseMove => Event<IMarkerClusterMoveEventArgs>();

    /// <summary>Triggers before the maps marker cluster gets rendered.</summary>
    public Event<IMarkerClusterRenderingEventArgs> MarkerClusterRendering => Event<IMarkerClusterRenderingEventArgs>();

    /// <summary>When the marker has stopped dragging on the map, this event is triggered.</summary>
    public Event<IMarkerDragEventArgs> MarkerDragEnd => Event<IMarkerDragEventArgs>();

    /// <summary>When the marker begins to drag on the map, this event is triggered.</summary>
    public Event<IMarkerDragEventArgs> MarkerDragStart => Event<IMarkerDragEventArgs>();

    /// <summary>Triggers when moving the mouse over the marker element in maps.</summary>
    public Event<IMarkerMoveEventArgs> MarkerMouseMove => Event<IMarkerMoveEventArgs>();

    /// <summary>Triggers before the maps marker gets rendered.</summary>
    public Event<IMarkerRenderingEventArgs> MarkerRendering => Event<IMarkerRenderingEventArgs>();

    /// <summary>This event is triggered when the mouse pointer moves over the map.</summary>
    public Event<IMouseMoveEventArgs> MouseMove => Event<IMouseMoveEventArgs>();

    /// <summary>Triggers when a user clicks on an element in Maps. While a page listens to Onclick, EJ2 raises Onclick in place of Click, so the page hears no Click.</summary>
    public Event<IMouseEventArgs> Onclick => Event<IMouseEventArgs>();

    /// <summary>Triggers before performing the panning operation.</summary>
    public Event<IMapPanEventArgs> Pan => Event<IMapPanEventArgs>();

    /// <summary>This method is used to perform panning by specifying the direction.</summary>
    public void PanByDirection(Arg<FusionMapsPanDirection> direction, TypedSource<EventObject?> mouseLocation) => Method([direction, (Arg<EventObject?>)mouseLocation]);

    /// <summary>This method is used to perform panning by specifying the direction.</summary>
    public void PanByDirection(Arg<FusionMapsPanDirection> direction) => Method([direction]);

    /// <summary>This event is triggered after performing the panning action.</summary>
    public Event<IMapPanEventArgs> PanComplete => Event<IMapPanEventArgs>();

    /// <summary>This method is used to convert the point in pixels to latitude and longitude in maps.</summary>
    public MethodResult<TRow?> PointToLatLong<TRow>(Arg<double> pageX, Arg<double> pageY) => Method<TRow?>([pageX, pageY]);

    /// <summary>This method handles the printing functionality for the maps.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>This method handles the printing functionality for the maps.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>This method handles the printing functionality for the maps.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>This method handles the printing functionality for the maps.</summary>
    public void Print() => Method();

    /// <summary>Gets or sets the projection with which the maps will be rendered to show the two-dimensional curved surface of a globe on a plane.</summary>
    public Property<FusionMapsProjectionType> ProjectionType => Property<FusionMapsProjectionType>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>This method is used to remove a layer from the maps.</summary>
    public void RemoveLayer(Arg<int> index) => Method([index]);

    /// <summary>Triggers to notify the resize of the maps when the window is resized.</summary>
    public Event<IResizeEventArgs> Resize => Event<IResizeEventArgs>();

    /// <summary>Triggers when performing the right click operation on an element in maps.</summary>
    public Event<IMouseEventArgs> RightClick => Event<IMouseEventArgs>();

    /// <summary>Triggers before the shape gets highlighted.</summary>
    public Event<IShapeSelectedEventArgs> ShapeHighlight => Event<IShapeSelectedEventArgs>();

    /// <summary>Triggers before the maps shape gets rendered.</summary>
    public Event<IShapeRenderingEventArgs> ShapeRendering => Event<IShapeRenderingEventArgs>();

    /// <summary>Triggers when a shape is selected in the maps.</summary>
    public Event<IShapeSelectedEventArgs> ShapeSelected => Event<IShapeSelectedEventArgs>();

    /// <summary>This method is used to select the geometric shape element in the maps.</summary>
    public void ShapeSelection(Arg<int> layerIndex, Arg<string> propertyName, Arg<string> name, Arg<bool> enable) => Method([layerIndex, propertyName, name, enable]);

    /// <summary>This method is used to select the geometric shape element in the maps.</summary>
    public void ShapeSelection(Arg<int> layerIndex, Arg<IReadOnlyList<string>> propertyName, Arg<string> name, Arg<bool> enable) => Method([layerIndex, propertyName, name, enable]);

    /// <summary>This method is used to select the geometric shape element in the maps.</summary>
    public void ShapeSelection(Arg<int> layerIndex, Arg<string> propertyName, Arg<string> name) => Method([layerIndex, propertyName, name]);

    /// <summary>This method is used to select the geometric shape element in the maps.</summary>
    public void ShapeSelection(Arg<int> layerIndex, Arg<IReadOnlyList<string>> propertyName, Arg<string> name) => Method([layerIndex, propertyName, name]);

    /// <summary>Gets or sets the tab index value for the maps.</summary>
    public Property<int> TabIndex => Property<int>();

    /// <summary>Gets or sets the theme styles supported for maps.</summary>
    public Property<FusionMapsMapsTheme> Theme => Property<FusionMapsMapsTheme>();

    /// <summary>Gets or sets the options to customize the title of the maps.</summary>
    public TitleSettingsModel TitleSettings => LiveObject<TitleSettingsModel>();

    /// <summary>Gets or sets the mode in which the tooltip is to be displayed.</summary>
    public Property<FusionMapsTooltipGesture> TooltipDisplayMode => Property<FusionMapsTooltipGesture>();

    /// <summary>Triggers before the maps tooltip gets rendered.</summary>
    public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

    /// <summary>Triggers after the maps tooltip gets rendered.</summary>
    public Event<ITooltipRenderCompleteEventArgs> TooltipRenderComplete => Event<ITooltipRenderCompleteEventArgs>();

    /// <summary>Mirrors EJ2's translatePoint.</summary>
    public Point TranslatePoint => LiveObject<Point>();

    /// <summary>Enables or disables the visibility state of the separator for grouping.</summary>
    public Property<bool> UseGroupingSeparator => Property<bool>();

    /// <summary>Gets or sets the width in which the maps is to be rendered.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Triggers before the zoom operations such as zoom in and zoom out in the maps.</summary>
    public Event<IMapZoomEventArgs> Zoom => Event<IMapZoomEventArgs>();

    /// <summary>This event is triggered after the zooming operation is completed.</summary>
    public Event<IMapPanEventArgs> ZoomComplete => Event<IMapPanEventArgs>();

    /// <summary>Gets or sets the options to customize the zooming operations in maps.</summary>
    public ZoomSettingsModel ZoomSettings => LiveObject<ZoomSettingsModel>();

    /// <summary>Mirrors EJ2's zoomShapeCollection.</summary>
    public Property<IReadOnlyList<string>> ZoomShapeCollection => Property<IReadOnlyList<string>>();

    /// <summary>This method is used to zoom the maps based on the provided coordinates.</summary>
    public void ZoomToCoordinates(Arg<double> minLatitude, Arg<double> minLongitude, Arg<double> maxLatitude, Arg<double> maxLongitude) => Method([minLatitude, minLongitude, maxLatitude, maxLongitude]);

    /// <summary>Mirrors EJ2's zoomTranslatePoint.</summary>
    public Point ZoomTranslatePoint => LiveObject<Point>();

    /// <summary>Specifies the event arguments for animation complete event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IAnimationCompleteEventArgs")]
    public sealed class IAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the type of animation element in event argument.</summary>
        public Property<string> Element => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for annotation rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IAnnotationRenderingEventArgs")]
    public sealed class IAnnotationRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the annotation instance.</summary>
        public Annotation Annotation => LiveObject<Annotation>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the content of the annotation which is being rendered.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Annotation.</summary>
    [Mirrors("@syncfusion/ej2-maps", "AnnotationModel")]
    public sealed class AnnotationModel : JsObject
    {
        /// <summary>Gets or sets the content for the annotation in maps.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the type of the placement when the annotation is to be aligned horizontally.</summary>
        public Property<FusionMapsAnnotationAlignment> HorizontalAlignment => Property<FusionMapsAnnotationAlignment>(optional: true);

        /// <summary>Gets or sets the type of the placement when the annotation is to be aligned vertically.</summary>
        public Property<FusionMapsAnnotationAlignment> VerticalAlignment => Property<FusionMapsAnnotationAlignment>(optional: true);

        /// <summary>Gets or sets the x position of the annotation in pixel or percentage format.</summary>
        public Property<string> X => Property<string>(optional: true);

        /// <summary>Gets or sets the y position of the annotation in pixel or percentage format.</summary>
        public Property<string> Y => Property<string>(optional: true);

        /// <summary>Gets or sets the z-index of the annotation in maps.</summary>
        public Property<string> ZIndex => Property<string>(optional: true);
    }

    /// <summary>Specifies the event arguments for print event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IPrintEventArgs")]
    public sealed class IPrintEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the HTML content that is printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the HTML content that is printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-maps", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Gets or sets the color of the border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the border of the maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the width of the border of the maps.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the event argument for bubble click event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IBubbleClickEventArgs")]
    public sealed class IBubbleClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IBubbleClickEventArgsData Data => LiveObject<IBubbleClickEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event argument for bubble mouse move event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IBubbleMoveEventArgs")]
    public sealed class IBubbleMoveEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IBubbleMoveEventArgsData Data => LiveObject<IBubbleMoveEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for bubble rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IBubbleRenderingEventArgs")]
    public sealed class IBubbleRenderingEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border of the bubble in event argument.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the center x position of the current bubble.</summary>
        public Property<double> Cx => Property<double>(optional: true);

        /// <summary>Defines the center Y position of the current bubble.</summary>
        public Property<double> Cy => Property<double>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IBubbleRenderingEventArgsData Data => LiveObject<IBubbleRenderingEventArgsData>(optional: true);

        /// <summary>Defines the color of the bubble in event argument.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the radius of the current bubble.</summary>
        public Property<double> Radius => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CenterPosition.</summary>
    [Mirrors("@syncfusion/ej2-maps", "CenterPositionModel")]
    public sealed class CenterPositionModel : JsObject
    {
        /// <summary>Gets or sets the latitude of the center position of maps.</summary>
        public Property<double?> Latitude => Property<double?>(optional: true);

        /// <summary>Gets or sets the longitude of the center position of maps.</summary>
        public Property<double?> Longitude => Property<double?>(optional: true);
    }

    /// <summary>Specifies the event arguments for mouse event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public ReadOnly<bool?> IsShapeSelected => ReadOnly<bool?>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public ReadOnly<double?> Latitude => ReadOnly<double?>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public ReadOnly<double?> Longitude => ReadOnly<double?>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>DataLabel Module used to render the maps datalabel.</summary>
    [Mirrors("@syncfusion/ej2-maps", "DataLabel")]
    public sealed class DataLabelObject : JsObject
    {
    }

    /// <summary>Specifies the event argument for label rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ILabelRenderingEventArgs")]
    public sealed class ILabelRenderingEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border of the data-label.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the instance of the data-label.</summary>
        public DataLabelSettingsModel Datalabel => LiveObject<DataLabelSettingsModel>(optional: true);

        /// <summary>Defines the color of the data-label.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the right and left position of text for the data-label.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Defines the top and bottom position of text for the data-label.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Defines the template for the data-label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the text of the data-label which is being currently rendered.</summary>
        public Property<string> Text => Property<string>();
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

    /// <summary>Specifies the event arguments for item selection event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ISelectionEventArgs")]
    public sealed class ISelectionEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border for the selected shape in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ISelectionEventArgsData Data => LiveObject<ISelectionEventArgsData>(optional: true);

        /// <summary>Defines the color while selecting the shape in maps.</summary>
        public ReadOnly<string?> Fill => ReadOnly<string?>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the opacity for the selected shape.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets shapeData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ISelectionEventArgsShapeData ShapeData => LiveObject<ISelectionEventArgsShapeData>(optional: true);

        /// <summary>Defines target id of current mouse event.</summary>
        public Property<string> Target => Property<string>(optional: true);
    }

    /// <summary>Specifies the event arguments for layer rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ILayerRenderingEventArgs")]
    public sealed class ILayerRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the layer index in event argument.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the options to customize the layers in event argument.</summary>
        public LayerSettingsModel Layer => LiveObject<LayerSettingsModel>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Enables or disables the visibility of layer in event argument.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class LayerSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "LayerSettingsModel")]
    public sealed class LayerSettingsModel : JsObject
    {
        /// <summary>Gets or sets the duration of the animation of layers when the zooming is performed in maps.</summary>
        public Property<double> AnimationDuration => Property<double>(optional: true);

        /// <summary>Gets or sets the options for customizing the bubbles in maps.</summary>
        public LiveObjects<BubbleSettingsModel> BubbleSettings => LiveObjects<BubbleSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the data labels in maps.</summary>
        public DataLabelSettingsModel DataLabelSettings => LiveObject<DataLabelSettingsModel>(optional: true);

        /// <summary>Gets or sets the data source for the layer.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets or sets the geometry type for the layer in maps.</summary>
        public Property<FusionMapsGeometryType> GeometryType => Property<FusionMapsGeometryType>(optional: true);

        /// <summary>Gets or sets the options for customizing the shapes when the mouse hovers over maps.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Gets or sets the settings for the shapes to be selected when the maps rendering initially.</summary>
        public LiveObjects<InitialShapeSelectionSettingsModel> InitialShapeSelection => LiveObjects<InitialShapeSelectionSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the cluster of markers in maps.</summary>
        public MarkerClusterSettingsModel MarkerClusterSettings => LiveObject<MarkerClusterSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the markers in maps.</summary>
        public LiveObjects<MarkerSettingsModel> MarkerSettings => LiveObjects<MarkerSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the navigation lines in maps.</summary>
        public LiveObjects<NavigationLineSettingsModel> NavigationLineSettings => LiveObjects<NavigationLineSettingsModel>(optional: true);

        /// <summary>Gets or sets the properties of the polygon shapes that will be rendered on a map layer.</summary>
        public PolygonSettingsModel PolygonSettings => LiveObject<PolygonSettingsModel>(optional: true);

        /// <summary>Gets or sets the query to select particular data from the layer data source.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Gets or sets the options for customizing the shapes when clicking on the shapes in maps.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Gets or sets the field name from the GeoJSON data to map the shape to the data defined in the layer data source.</summary>
        public Property<string> ShapeDataPath => Property<string>(optional: true);

        /// <summary>Gets or sets the field name from the data source to map the shape to the data defined in the layer data source.</summary>
        public Property<string> ShapePropertyPath => Property<string>(optional: true);

        /// <summary>Gets or sets the field name from the data source to map the shape to the data defined in the layer data source.</summary>
        public WriteOnly<IReadOnlyList<string>> ShapePropertyPathList => WriteOnly<IReadOnlyList<string>>(name: "shapePropertyPath", optional: true);

        /// <summary>Gets or sets the options to customize the shape of the maps.</summary>
        public ShapeSettingsModel ShapeSettings => LiveObject<ShapeSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the toggle state of shapes when selecting the legend in maps.</summary>
        public ToggleLegendSettingsModel ToggleLegendSettings => LiveObject<ToggleLegendSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the tooltip of the layers in maps.</summary>
        public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>(optional: true);

        /// <summary>Gets or sets the type of the layer in maps.</summary>
        public Property<FusionMapsType> Type => Property<FusionMapsType>(optional: true);

        /// <summary>Gets or sets the URL of the online map providers.</summary>
        public Property<string> UrlTemplate => Property<string>(optional: true);

        /// <summary>Enables or disables the visibility of the layers in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Specifies the event arguments for the legend rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ILegendRenderingEventArgs")]
    public sealed class ILegendRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the color for the shape of legend in event argument.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the shape of the current legend item in maps.</summary>
        public Property<FusionMapsLegendShape> Shape => Property<FusionMapsLegendShape>(optional: true);

        /// <summary>Defines the options for customizing the border of the shape in legend.</summary>
        public BorderModel ShapeBorder => LiveObject<BorderModel>(optional: true);

        /// <summary>Defines the text of the current legend item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the text of the current legend item.</summary>
        public WriteOnly<IReadOnlyList<string>> TextList => WriteOnly<IReadOnlyList<string>>(name: "text", optional: true);
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Gets or sets the alignment of the legend in maps.</summary>
        public Property<FusionMapsAlignment> Alignment => Property<FusionMapsAlignment>(optional: true);

        /// <summary>Gets or sets the background color for the legend in maps.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the legend border.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the color of the legend in maps.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Gets or sets the height of the legend in maps.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Enables or disables the visibility of the inverted pointer in interactive legend in maps.</summary>
        public Property<bool> InvertedPointer => Property<bool>(optional: true);

        /// <summary>Gets or sets the action to perform when the legend item text intersects with others.</summary>
        public Property<FusionMapsIntersectAction> LabelDisplayMode => Property<FusionMapsIntersectAction>(optional: true);

        /// <summary>Gets or sets the position of the label in legend.</summary>
        public Property<FusionMapsLabelPosition> LabelPosition => Property<FusionMapsLabelPosition>(optional: true);

        /// <summary>Gets or sets the mode of the legend in maps.</summary>
        public Property<FusionMapsLegendMode> Mode => Property<FusionMapsLegendMode>(optional: true);

        /// <summary>Gets or sets the opacity for the legend in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the orientation of the legend in maps.</summary>
        public Property<FusionMapsLegendArrangement> Orientation => Property<FusionMapsLegendArrangement>(optional: true);

        /// <summary>Gets or sets the position of the legend in maps.</summary>
        public Property<FusionMapsLegendPosition> Position => Property<FusionMapsLegendPosition>(optional: true);

        /// <summary>Enables or disables the ability to remove the duplicate legend item.</summary>
        public Property<bool> RemoveDuplicateLegend => Property<bool>(optional: true);

        /// <summary>Gets or sets the shape of the legend in maps.</summary>
        public Property<FusionMapsLegendShape> Shape => Property<FusionMapsLegendShape>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border of the shapes of the legend items.</summary>
        public BorderModel ShapeBorder => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the height of the shapes in legend.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Gets or sets the padding for the shapes in legend.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Gets or sets the width of the shapes in legend.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>Gets or sets the field name from the data source which is used to provide visibility state for each legend item.</summary>
        public Property<string?> ShowLegendPath => Property<string?>(optional: true);

        /// <summary>Gets or sets the options for customizing the text styles of the legend item text in maps.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Gets or sets the title for the legend in maps.</summary>
        public CommonTitleSettingsModel Title => LiveObject<CommonTitleSettingsModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the style of the title of the legend in maps.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the color and border width of the shape related to the legend when selecting the legend.</summary>
        public ToggleLegendSettingsModel ToggleLegendSettings => LiveObject<ToggleLegendSettingsModel>(optional: true);

        /// <summary>Enables or disables the toggle visibility of the legend in maps.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>Gets or sets the type of the legend in maps.</summary>
        public Property<FusionMapsLegendType> Type => Property<FusionMapsLegendType>(optional: true);

        /// <summary>Enables or disables to render the legend item based on the shapes from the data source of markers.</summary>
        public Property<bool> UseMarkerShape => Property<bool>(optional: true);

        /// <summary>Set and gets the field name from the data source to display the legend item text.</summary>
        public Property<string?> ValuePath => Property<string?>(optional: true);

        /// <summary>Enables or disables the visibility of the legend in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets or sets the width of the legend in maps.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Specifies the event argument of the load event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ILoadEventArgs")]
    public sealed class ILoadEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for the loaded event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines whether the maps is resized or not.</summary>
        public Property<bool> IsResized => Property<bool>();

        /// <summary>Gets the maximum latitude value from the visible map area.</summary>
        public Property<double> MaxLatitude => Property<double>();

        /// <summary>Gets the maximum longitude value from the visible map area.</summary>
        public Property<double> MaxLongitude => Property<double>();

        /// <summary>Gets the minimum latitude value from the visible map area.</summary>
        public Property<double> MinLatitude => Property<double>();

        /// <summary>Gets the minimum longitude value from the visible map area.</summary>
        public Property<double> MinLongitude => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class MapsAreaSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "MapsAreaSettingsModel")]
    public sealed class MapsAreaSettingsModel : JsObject
    {
        /// <summary>Gets or sets the background color for the map area.</summary>
        public Property<string?> Background => Property<string?>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border of maps area.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);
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

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-maps", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Gets or sets the bottom margin of maps.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Gets or sets the left margin of maps.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Gets or sets the right margin of maps.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Gets or sets the top margin of maps.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for marker click event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerClickEventArgs")]
    public sealed class IMarkerClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerClickEventArgsData Data => LiveObject<IMarkerClickEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the marker instance in event argument.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the name for a marker.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for the cluster click event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerClusterClickEventArgs")]
    public sealed class IMarkerClusterClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerClusterClickEventArgsData Data => LiveObject<IMarkerClusterClickEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for marker cluster move event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerClusterMoveEventArgs")]
    public sealed class IMarkerClusterMoveEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerClusterMoveEventArgsData Data => LiveObject<IMarkerClusterMoveEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for marker cluster rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerClusterRenderingEventArgs")]
    public sealed class IMarkerClusterRenderingEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border of the marker cluster.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the marker cluster instance.</summary>
        public MarkerClusterSettingsModel Cluster => LiveObject<MarkerClusterSettingsModel>(optional: true);

        /// <summary>Defines the color of the marker cluster.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the height of the marker cluster.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the URL path for rendering image as marker cluster.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the shape of the marker cluster.</summary>
        public Property<FusionMapsMarkerType> Shape => Property<FusionMapsMarkerType>(optional: true);

        /// <summary>Defines the width of the marker cluster.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for marker click event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerDragEventArgs")]
    public sealed class IMarkerDragEventArgs : JsObject
    {
        /// <summary>Defines the index of the current marker data from the entire data source.</summary>
        public Property<int> DataIndex => Property<int>();

        /// <summary>Defines the current latitude number of the marker with which the dragging operation is performed.</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Defines the index of the layer in which the current marker is associated.</summary>
        public Property<int> LayerIndex => Property<int>();

        /// <summary>Defines the current longitude number of the marker with which the dragging operation is performed.</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Defines the index of the marker settings in which the current marker is associated.</summary>
        public Property<int> MarkerIndex => Property<int>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current x position of the mouse pointer when dragging is performed.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current y position of the mouse pointer when dragging is performed.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for marker move event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerMoveEventArgs")]
    public sealed class IMarkerMoveEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerMoveEventArgsData Data => LiveObject<IMarkerMoveEventArgsData>(optional: true);

        /// <summary>Specifies whether the shape is selected or not in the maps.</summary>
        public Property<bool> IsShapeSelected => Property<bool>(optional: true);

        /// <summary>Defines the current latitude value of maps location.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the current longitude value of maps location.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the current mouse x location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current mouse y location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments in marker rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMarkerRenderingEventArgs")]
    public sealed class IMarkerRenderingEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border for the marker.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the field name from the marker data source to set the color from the marker data source.</summary>
        public ReadOnly<string?> ColorValuePath => ReadOnly<string?>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerRenderingEventArgsData Data => LiveObject<IMarkerRenderingEventArgsData>(optional: true);

        /// <summary>Defines the color of the marker which is currently rendered.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the height of the marker which is currently rendered.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the URL path for the marker when rendered as image.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Defines the field name from the marker data source to set the marker image from the marker data source.</summary>
        public ReadOnly<string?> ImageUrlValuePath => ReadOnly<string?>(optional: true);

        /// <summary>Defines the marker instance.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the shape of the marker which is currently rendered.</summary>
        public Property<FusionMapsMarkerType> Shape => Property<FusionMapsMarkerType>(optional: true);

        /// <summary>Defines the field name from the marker data source to set the marker shape from the marker data source.</summary>
        public ReadOnly<string?> ShapeValuePath => ReadOnly<string?>(optional: true);

        /// <summary>Defines the template of the marker.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the width of the marker which is currently rendered.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for mouseMove event in the Maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMouseMoveEventArgs")]
    public sealed class IMouseMoveEventArgs : JsObject
    {
        /// <summary>Gets the current latitude value of the location over which the mouse pointer is moved.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Gets the current longitude value of the location over which the mouse pointer is moved.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Gets the current target element over which the mouse is positioned on the Maps.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets the current horizontal position value of the location over which the mouse pointer is moved.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets the current vertical position value of the location over which the mouse pointer is moved.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets the current target element over which the mouse is positioned on the Maps.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Specifies the event arguments for the pan event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMapPanEventArgs")]
    public sealed class IMapPanEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the latitude value of the maps on pan event.</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Defines the longitude value of the maps on pan event.</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Gets the maximum latitude value from the visible map area.</summary>
        public Property<double> MaxLatitude => Property<double>();

        /// <summary>Gets the maximum longitude value from the visible map area.</summary>
        public Property<double> MaxLongitude => Property<double>();

        /// <summary>Gets the minimum latitude value from the visible map area.</summary>
        public Property<double> MinLatitude => Property<double>();

        /// <summary>Gets the minimum longitude value from the visible map area.</summary>
        public Property<double> MinLongitude => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the scale value of the geometry maps.</summary>
        public Property<double> Scale => Property<double>(optional: true);

        /// <summary>Gets tileTranslatePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapPanEventArgsTileTranslatePoint TileTranslatePoint => LiveObject<IMapPanEventArgsTileTranslatePoint>(optional: true);

        /// <summary>Gets tileZoomLevel, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapPanEventArgsTileZoomLevel TileZoomLevel => LiveObject<IMapPanEventArgsTileZoomLevel>(optional: true, nullable: true);

        /// <summary>Gets translatePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapPanEventArgsTranslatePoint TranslatePoint => LiveObject<IMapPanEventArgsTranslatePoint>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);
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

    /// <summary>Specifies the event arguments for the resize event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the size of the maps after the resize event.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the size of the maps before the resize event.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Specifies the event arguments for shape selected event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IShapeSelectedEventArgs")]
    public sealed class IShapeSelectedEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border for the selected shape in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IShapeSelectedEventArgsData Data => LiveObject<IShapeSelectedEventArgsData>(optional: true);

        /// <summary>Defines the color for the selected shape in maps.</summary>
        public ReadOnly<string?> Fill => ReadOnly<string?>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the opacity for the selected shape in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets shapeData, which EJ2 passes here at run time (seen by the probe).</summary>
        public IShapeSelectedEventArgsShapeData ShapeData => LiveObject<IShapeSelectedEventArgsShapeData>(optional: true);

        /// <summary>Defines the id string of the target of the current mouse event.</summary>
        public Property<string> Target => Property<string>(optional: true);
    }

    /// <summary>Specifies the event arguments in shape rendering event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IShapeRenderingEventArgs")]
    public sealed class IShapeRenderingEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border for the current shape.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IShapeRenderingEventArgsData Data => LiveObject<IShapeRenderingEventArgsData>(optional: true, nullable: true);

        /// <summary>Defines the color for the current shape.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the index value of the shape rendering in the maps.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current shape settings.</summary>
        public ShapeSettingsModel Shape => LiveObject<ShapeSettingsModel>(optional: true);
    }

    /// <summary>Interface for a class TitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "TitleSettingsModel")]
    public sealed class TitleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the alignment of the title of the maps.</summary>
        public Property<FusionMapsAlignment> Alignment => Property<FusionMapsAlignment>(optional: true);

        /// <summary>Gets or sets the description of the title in maps for assistive technology.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Gets or sets the options to customize the subtitle of the maps.</summary>
        public SubTitleSettingsModel SubtitleSettings => LiveObject<SubTitleSettingsModel>(optional: true);

        /// <summary>Gets or sets the text for the title in maps.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Gets or sets the options for customizing the text of the title in maps.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Specifies the event arguments for tooltip render event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ITooltipRenderEventArgs")]
    public sealed class ITooltipRenderEventArgs : JsObject
    {
        /// <summary>Defines the settings of the border for the tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the content of the tooltip.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the data in tooltip.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current tooltip element.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public PointerEvent EventArgs => LiveObject<PointerEvent>(optional: true);

        /// <summary>Defines the color of the tooltip.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the latitude value of the position of the mouse pointer.</summary>
        public Property<double> Latitude => Property<double>(optional: true);

        /// <summary>Defines the longitude value of the position of the mouse pointer.</summary>
        public Property<double> Longitude => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsOptions Options => LiveObject<ITooltipRenderEventArgsOptions>(optional: true);

        /// <summary>Defines the style of text for the tooltip.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the current tooltip element.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>Specifies the event arguments for tooltip render event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ITooltipRenderCompleteEventArgs")]
    public sealed class ITooltipRenderCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current tooltip element.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderCompleteEventArgsOptions Options => LiveObject<ITooltipRenderCompleteEventArgsOptions>();

        /// <summary>Defines the current tooltip element.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>Specifies the information of the position of the point in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Point")]
    public sealed class Point : JsObject
    {
        /// <summary>Defines the x position in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the y position in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the event arguments for zoom event in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "IMapZoomEventArgs")]
    public sealed class IMapZoomEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets the maximum latitude value from the visible map area.</summary>
        public Property<double> MaxLatitude => Property<double>();

        /// <summary>Gets the maximum longitude value from the visible map area.</summary>
        public Property<double> MaxLongitude => Property<double>();

        /// <summary>Gets the minimum latitude value from the visible map area.</summary>
        public Property<double> MinLatitude => Property<double>();

        /// <summary>Gets the minimum longitude value from the visible map area.</summary>
        public Property<double> MinLongitude => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets scale, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsScale Scale => LiveObject<IMapZoomEventArgsScale>(optional: true);

        /// <summary>Gets tileTranslatePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsTileTranslatePoint TileTranslatePoint => LiveObject<IMapZoomEventArgsTileTranslatePoint>(optional: true);

        /// <summary>Gets tileZoomLevel, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsTileZoomLevel TileZoomLevel => LiveObject<IMapZoomEventArgsTileZoomLevel>(optional: true);

        /// <summary>Gets translatePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsTranslatePoint TranslatePoint => LiveObject<IMapZoomEventArgsTranslatePoint>(optional: true);

        /// <summary>Defines the type of zoom interaction.</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class ZoomSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ZoomSettingsModel")]
    public sealed class ZoomSettingsModel : JsObject
    {
        /// <summary>Enables or disables the double click zooming in maps.</summary>
        public Property<bool> DoubleClickZoom => Property<bool>(optional: true);

        /// <summary>Enables or disables the zooming operation in the maps.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Enables or disables the panning operation in the maps.</summary>
        public Property<bool> EnablePanning => Property<bool>(optional: true);

        /// <summary>Enables or disables the selection zooming operation in the maps.</summary>
        public Property<bool> EnableSelectionZooming => Property<bool>(optional: true);

        /// <summary>Gets or sets the maximum zooming value in maps.</summary>
        public Property<double> MaxZoom => Property<double>(optional: true);

        /// <summary>Gets or sets the minimum zooming value in maps.</summary>
        public Property<double> MinZoom => Property<double>(optional: true);

        /// <summary>Enables or disables the mouse wheel zooming in maps.</summary>
        public Property<bool> MouseWheelZoom => Property<bool>(optional: true);

        /// <summary>Enables or disables the pinch zooming in maps.</summary>
        public Property<bool> PinchZooming => Property<bool>(optional: true);

        /// <summary>Enables or disables the zoom to set to the initial State.</summary>
        public Property<bool> ResetToInitial => Property<bool>(optional: true);

        /// <summary>Enables or disables the ability to zoom based on the marker position while rendering the maps.</summary>
        public Property<bool> ShouldZoomInitially => Property<bool>(optional: true);

        /// <summary>Gets or sets the detailed options to customize the entire zoom toolbar.</summary>
        public ZoomToolbarSettingsModel ToolbarSettings => LiveObject<ZoomToolbarSettingsModel>(optional: true);

        /// <summary>Gets or sets the factor of zoom to be displayed while rendering the maps.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Enables or disables the zooming on clicking the shapes in maps.</summary>
        public Property<bool> ZoomOnClick => Property<bool>(optional: true);
    }

    /// <summary>Gets or sets the options for customizing the annotation element in maps.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Annotation")]
    public sealed class Annotation : JsObject
    {
        /// <summary>Gets or sets the content for the annotation in maps.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Gets or sets the type of the placement when the annotation is to be aligned horizontally.</summary>
        public Property<FusionMapsAnnotationAlignment> HorizontalAlignment => Property<FusionMapsAnnotationAlignment>();

        /// <summary>Gets or sets the type of the placement when the annotation is to be aligned vertically.</summary>
        public Property<FusionMapsAnnotationAlignment> VerticalAlignment => Property<FusionMapsAnnotationAlignment>();

        /// <summary>Gets or sets the x position of the annotation in pixel or percentage format.</summary>
        public Property<string> X => Property<string>();

        /// <summary>Gets or sets the y position of the annotation in pixel or percentage format.</summary>
        public Property<string> Y => Property<string>();

        /// <summary>Gets or sets the z-index of the annotation in maps.</summary>
        public Property<string> ZIndex => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IBubbleClickEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IBubbleClickEventArgs.data")]
    public sealed class IBubbleClickEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IBubbleMoveEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IBubbleMoveEventArgs.data")]
    public sealed class IBubbleMoveEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IBubbleRenderingEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IBubbleRenderingEventArgs.data")]
    public sealed class IBubbleRenderingEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>Interface for a class DataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "DataLabelSettingsModel")]
    public sealed class DataLabelSettingsModel : JsObject
    {
        /// <summary>Gets and sets the duration time for animating the data label.</summary>
        public Property<double> AnimationDuration => Property<double>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border of the data labels.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the background color for the data labels in maps.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the action to be performed when a data-label intersect with other data labels in maps.</summary>
        public Property<FusionMapsIntersectAction> IntersectionAction => Property<FusionMapsIntersectAction>(optional: true);

        /// <summary>Gets or sets the field name from the data source based on which the data labels gets rendered.</summary>
        public Property<string> LabelPath => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the data labels in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the x position for the data labels.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Gets or sets the y position for the data labels in maps.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>Gets or sets the action to be performed when the data labels exceeds the shape over which it is rendered.</summary>
        public Property<FusionMapsIntersectAction> SmartLabelMode => Property<FusionMapsIntersectAction>(optional: true);

        /// <summary>Gets or sets the template for the data labels to render custom elements.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the options for customizing the styles of the text in data labels.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Enables or disables the visibility of data labels in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Maps.ISelectionEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ISelectionEventArgs.data")]
    public sealed class ISelectionEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.ISelectionEventArgs.shapeData.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ISelectionEventArgs.shapeData")]
    public sealed class ISelectionEventArgsShapeData : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class BubbleSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "BubbleSettingsModel")]
    public sealed class BubbleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the delay in animation for the bubbles in maps.</summary>
        public Property<double> AnimationDelay => Property<double>(optional: true);

        /// <summary>Gets or sets the duration for the animation of the bubbles in maps.</summary>
        public Property<double> AnimationDuration => Property<double>(optional: true);

        /// <summary>Gets or sets the options to customize the style properties of the border for the bubbles in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the type of the bubble in maps.</summary>
        public Property<FusionMapsBubbleType> BubbleType => Property<FusionMapsBubbleType>(optional: true);

        /// <summary>Gets or sets the color-mapping for the bubbles in maps.</summary>
        public LiveObjects<ColorMappingSettingsModel> ColorMapping => LiveObjects<ColorMappingSettingsModel>(optional: true);

        /// <summary>Gets or sets the field name from the data source of bubble settings to set the color for each bubble in maps.</summary>
        public Property<string?> ColorValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the data source for the bubble.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets or sets the color for the bubbles in maps.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the options to customize the highlight of the bubbles in maps.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Gets or sets the maximum radius for the bubbles in maps.</summary>
        public Property<double> MaxRadius => Property<double>(optional: true);

        /// <summary>Gets or sets the minimum radius for the bubbles in maps.</summary>
        public Property<double> MinRadius => Property<double>(optional: true);

        /// <summary>Gets or sets the opacity of the bubbles in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the query to select particular data from the bubble data source.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Gets or sets the options to customize the selection of the bubbles in maps.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Gets or sets the options to customize the tooltip of the bubbles in maps.</summary>
        public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>(optional: true);

        /// <summary>Gets or sets the field name from the data source of bubble settings based on which the bubbles are rendered on the maps.</summary>
        public Property<string?> ValuePath => Property<string?>(optional: true);

        /// <summary>Enables or disables the visibility of the bubbles in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class HighlightSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "HighlightSettingsModel")]
    public sealed class HighlightSettingsModel : JsObject
    {
        /// <summary>Gets or sets the options for customizing the style properties of the border of the highlighted shapes in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the highlight functionality of the layers in maps.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Gets or sets the color for the shapes on which the mouse has hovered in maps.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Gets or sets the opacity for the highlighted shapes in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class InitialShapeSelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "InitialShapeSelectionSettingsModel")]
    public sealed class InitialShapeSelectionSettingsModel : JsObject
    {
        /// <summary>Gets or sets the property name from the data source in maps.</summary>
        public Property<string?> ShapePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the value from the data source which is bound to the shape in maps.</summary>
        public Property<string?> ShapeValue => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class MarkerClusterSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "MarkerClusterSettingsModel")]
    public sealed class MarkerClusterSettingsModel : JsObject
    {
        /// <summary>Enables or disables the expanding of the clusters when many markers are in same location.</summary>
        public Property<bool> AllowClusterExpand => Property<bool>(optional: true);

        /// <summary>Enables or disables the visibility of the cluster of markers in the maps.</summary>
        public Property<bool> AllowClustering => Property<bool>(optional: true);

        /// <summary>Enables or disables intense marker clustering for improved accuracy.</summary>
        public Property<bool> AllowDeepClustering => Property<bool>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border of the clusters in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the options to customize the connector line which is visible on cluster expand.</summary>
        public ConnectorLineSettingsModel ConnectorLineSettings => LiveObject<ConnectorLineSettingsModel>(optional: true);

        /// <summary>Gets or sets the dash array for the marker cluster in maps.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Gets or sets the fill color of the cluster.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the height of the marker cluster in maps.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets or sets the URL path for the marker cluster when the cluster shape is set as image in maps.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Gets or sets the options to customize the label text in marker cluster.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Gets or sets the offset value to position the marker cluster from the intended position in maps.</summary>
        public Point Offset => LiveObject<Point>(optional: true);

        /// <summary>Gets or sets the opacity of the marker cluster.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets shape of the marker cluster.</summary>
        public Property<FusionMapsMarkerType> Shape => Property<FusionMapsMarkerType>(optional: true);

        /// <summary>Gets or sets the width of the marker cluster in maps.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MarkerSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "MarkerSettingsModel")]
    public sealed class MarkerSettingsModel : JsObject
    {
        /// <summary>Gets or sets the delay time for the animation in marker.</summary>
        public Property<double> AnimationDelay => Property<double>(optional: true);

        /// <summary>Gets or sets the duration time for animating the marker.</summary>
        public Property<double> AnimationDuration => Property<double>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border of the marker in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the options for customizing the clustering of markers on the map.</summary>
        public MarkerClusterSettingsModel ClusterSettings => LiveObject<MarkerClusterSettingsModel>(optional: true);

        /// <summary>Gets or sets the field name from the marker data source based on which the color is applied for the marker.</summary>
        public Property<string?> ColorValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the dash-array for the marker.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Gets or sets the data source for the marker.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Enables or disables marker drag and drop functionality at any location on the map.</summary>
        public Property<bool> EnableDrag => Property<bool>(optional: true);

        /// <summary>Gets or sets the color for the marker in maps.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the height of the marker in maps.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets or sets the field name from the data source that determines the marker height.</summary>
        public Property<string?> HeightValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the options to customize the marker when the mouse hovers over the markers in maps.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Gets or sets the URL for rendering the marker as image.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Gets or sets the field name from the marker data source based on which the image source for the image type marker is got individually.</summary>
        public Property<string?> ImageUrlValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the options to select the markers at the initial rendering time of the maps.</summary>
        public LiveObjects<InitialMarkerSelectionSettingsModel> InitialMarkerSelection => LiveObjects<InitialMarkerSelectionSettingsModel>(optional: true);

        /// <summary>Defines the field name from the marker data source for setting latitude for a set of markers.</summary>
        public Property<string> LatitudeValuePath => Property<string>(optional: true);

        /// <summary>Gets or sets the field name from the marker data source to render legend item text for the marker legend.</summary>
        public Property<string> LegendText => Property<string>(optional: true);

        /// <summary>Defines the field name from the marker data source for setting longitude for a set of markers.</summary>
        public Property<string> LongitudeValuePath => Property<string>(optional: true);

        /// <summary>Gets or sets the offset value from which the marker must be rendered from the intended position.</summary>
        public Point Offset => LiveObject<Point>(optional: true);

        /// <summary>Gets or sets the opacity for the marker in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the query to select particular data from the marker data source.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Gets or sets the options to customize the marker while selecting the marker in maps.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Gets or sets the shape of the marker in maps.</summary>
        public Property<FusionMapsMarkerType> Shape => Property<FusionMapsMarkerType>(optional: true);

        /// <summary>Gets or sets the field name from the marker data source based on which the shape for individual markers are set.</summary>
        public Property<string?> ShapeValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the template for the marker to render custom elements.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the options to customize the tooltip of the marker in maps.</summary>
        public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>(optional: true);

        /// <summary>Enables or disables the visibility of the markers in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets or sets the width of the marker in maps.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Gets or sets the field name from the data source that determines the marker width.</summary>
        public Property<string?> WidthValuePath => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class NavigationLineSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "NavigationLineSettingsModel")]
    public sealed class NavigationLineSettingsModel : JsObject
    {
        /// <summary>Gets or sets the angle of the curve connecting different locations in maps.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Gets or sets the options to customize the arrow for the navigation line in maps.</summary>
        public ArrowModel ArrowSettings => LiveObject<ArrowModel>(optional: true);

        /// <summary>Gets or sets the color for the navigation lines in maps.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets or sets the dash-array for the navigation lines drawn in maps.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Gets or sets the highlight settings of the navigation line in maps.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Gets or sets the latitude value for the navigation lines to be drawn in maps.</summary>
        public Property<IReadOnlyList<double>> Latitude => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Gets or sets the longitude for the navigation lines to be drawn in maps.</summary>
        public Property<IReadOnlyList<double>> Longitude => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Gets or sets the selection settings of the navigation line in maps.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Enables or disables the navigation lines to be drawn in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets or sets the width of the navigation lines in maps.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PolygonSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "PolygonSettingsModel")]
    public sealed class PolygonSettingsModel : JsObject
    {
        /// <summary>Gets or sets the properties for highlighting polygon shapes in a map layer.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Gets or sets the properties of all the polygon shapes that will be displayed in a layer.</summary>
        public LiveObjects<PolygonSettingModel> Polygons => LiveObjects<PolygonSettingModel>(optional: true);

        /// <summary>Gets or sets the properties for selecting polygon shapes in a map layer.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Specifies the properties such as visibility, fill, border and text style to customize the tooltip.</summary>
        public PolygonTooltipSettingsModel TooltipSettings => LiveObject<PolygonTooltipSettingsModel>(optional: true);
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class Query : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<Query> AddParams(Arg<string> key, Arg<string?> value) => Method<Query>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<Query> Aggregate(Arg<string> type, Arg<Field> field) => Method<Query>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public Query Clone() => ReturnedObject<Query>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<Query> Expand(Arg<string> tables) => Method<Query>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<Query> ForeignKey(Arg<string> key) => Method<Query>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<Query> From(Arg<string> tableName) => Method<Query>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<Query> Group(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<Query> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<Query>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<Query> Range(Arg<double> start, Arg<double> end) => Method<Query>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<Query> RequiresCount() => Method<Query>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey) => Method<Query>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<Query> Select(Arg<Field> fieldNames) => Method<Query>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<Query> SetKey(Arg<Field> field) => Method<Query>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<Query> Skip(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<Query> SortByDesc(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<Query>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<Query>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<Query> Take(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<Query>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<Query>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName) => Method<Query>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName) => Method<Query>([fieldName]);
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Gets or sets the options for customizing the color and width of the border of selected shapes in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the selection for the layers, markers and bubbles in maps.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Enables or disables the selection of multiple shapes in maps.</summary>
        public Property<bool> EnableMultiSelect => Property<bool>(optional: true);

        /// <summary>Gets or sets the color for the shape that is selected.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Gets or sets the opacity for the shape that is selected.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ShapeSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ShapeSettingsModel")]
    public sealed class ShapeSettingsModel : JsObject
    {
        /// <summary>Enables or disables the filling of color, based on the palette, for the shapes automatically.</summary>
        public Property<bool> Autofill => Property<bool>(optional: true);

        /// <summary>Gets or sets the options for customizing the style properties of the border for the shapes in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Gets or sets the field name from the data source to set the color for the border of a particular shape in maps.</summary>
        public Property<string?> BorderColorValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the field name from the data source to set the width for the border of a particular shape in maps.</summary>
        public Property<string?> BorderWidthValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the radius of the "Point" and "MultiPoint" geometry shapes.</summary>
        public Property<double> CircleRadius => Property<double>(optional: true);

        /// <summary>Gets or sets the options to map the color for some set of the shapes in maps.</summary>
        public LiveObjects<ColorMappingSettingsModel> ColorMapping => LiveObjects<ColorMappingSettingsModel>(optional: true);

        /// <summary>Gets or sets the field name from the data source to set the color for the shapes in maps.</summary>
        public Property<string?> ColorValuePath => Property<string?>(optional: true);

        /// <summary>Gets or sets the dash-array for the shapes in maps.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Gets or sets the color of the shapes in maps.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Gets or sets the opacity for the shapes in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets a set of colors for the shapes in maps.</summary>
        public Property<IReadOnlyList<string>> Palette => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets or sets the value from the data source based on which the shape gets rendered.</summary>
        public Property<string?> ValuePath => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class ToggleLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ToggleLegendSettingsModel")]
    public sealed class ToggleLegendSettingsModel : JsObject
    {
        /// <summary>Specifies whether the property of the shape settings is to be set while toggling the legend item.</summary>
        public Property<bool> ApplyShapeSettings => Property<bool>(optional: true);

        /// <summary>Gets or sets the options to customize the style properties of the border for the shape in maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the legend to be toggled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Gets or sets the color of the shape of the legend item which is toggled.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity for the shape of the legend item which is toggled.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Gets or sets the options for customizing the style properties of the border of the tooltip in layers, markers, and bubbles of maps.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the value within which the tooltip will be removed on a mobile device.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Gets or sets the color of the tooltip in layers, markers, and bubbles of maps.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the format of the tooltip in layers, markers, and bubbles of maps.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Gets or sets the tooltip template of layers, markers, and bubbles in maps to display custom elements as tooltip.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the options for customizing the style of the text in tooltip for layers, markers, and bubbles of maps.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Gets or sets the field name from the data source based on which the tooltip is visible on layers, markers, and bubbles of maps.</summary>
        public Property<string?> ValuePath => Property<string?>(optional: true);

        /// <summary>Enables or disables the tooltip visibility of layers, markers, and bubbles in maps.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-maps", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Gets or sets the color for the text in data label, legend and other texts in maps.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets or sets the font family of the text in data label, legend and other texts in maps.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Gets or sets the style of the text in data label, legend and other texts in maps.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Gets or sets the font weight of the text in data label, legend and other texts in maps.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity for the text in data label, legend and other texts in maps.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the size for the text in data label, legend and other texts.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CommonTitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "CommonTitleSettingsModel")]
    public sealed class CommonTitleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the description of the title in maps for assistive technology.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Gets or sets the text for the title in maps.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerClickEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerClickEventArgs.data")]
    public sealed class IMarkerClickEventArgsData : JsObject
    {
        /// <summary>Gets latitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Gets longitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerClusterClickEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerClusterClickEventArgs.data")]
    public sealed class IMarkerClusterClickEventArgsData : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerClusterClickEventArgsDataData Data => LiveObject<IMarkerClusterClickEventArgsDataData>();

        /// <summary>Gets marker, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMarkerClusterClickEventArgsDataMarker Marker => LiveObject<IMarkerClusterClickEventArgsDataMarker>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerClusterMoveEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerClusterMoveEventArgs.data")]
    public sealed class IMarkerClusterMoveEventArgsData : JsObject
    {
        /// <summary>Gets latitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Gets longitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerMoveEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerMoveEventArgs.data")]
    public sealed class IMarkerMoveEventArgsData : JsObject
    {
        /// <summary>Gets latitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Gets longitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerRenderingEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerRenderingEventArgs.data")]
    public sealed class IMarkerRenderingEventArgsData : JsObject
    {
        /// <summary>Gets latitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Gets longitude, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Longitude => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapPanEventArgs.tileTranslatePoint.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapPanEventArgs.tileTranslatePoint")]
    public sealed class IMapPanEventArgsTileTranslatePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapPanEventArgs.tileZoomLevel.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapPanEventArgs.tileZoomLevel")]
    public sealed class IMapPanEventArgsTileZoomLevel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapPanEventArgs.translatePoint.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapPanEventArgs.translatePoint")]
    public sealed class IMapPanEventArgsTranslatePoint : JsObject
    {
        /// <summary>Gets current, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapPanEventArgsTranslatePointCurrent Current => LiveObject<IMapPanEventArgsTranslatePointCurrent>();

        /// <summary>Gets previous, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapPanEventArgsTranslatePointPrevious Previous => LiveObject<IMapPanEventArgsTranslatePointPrevious>();
    }

    /// <summary>Specifies the size information of an element.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Specifies the height of an element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Specifies the width of an element.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IShapeSelectedEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IShapeSelectedEventArgs.data")]
    public sealed class IShapeSelectedEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IShapeSelectedEventArgs.shapeData.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IShapeSelectedEventArgs.shapeData")]
    public sealed class IShapeSelectedEventArgsShapeData : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IShapeRenderingEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IShapeRenderingEventArgs.data")]
    public sealed class IShapeRenderingEventArgsData : JsObject
    {
        /// <summary>Gets taken, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Taken => Property<double>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>Interface for a class SubTitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "SubTitleSettingsModel")]
    public sealed class SubTitleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the alignment of the subtitle of the maps.</summary>
        public Property<FusionMapsAlignment> Alignment => Property<FusionMapsAlignment>(optional: true);

        /// <summary>Gets or sets the description of the title in maps for assistive technology.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Gets or sets the text for the title in maps.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Gets or sets the options for customizing the text in the subtitle of the maps.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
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

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderEventArgs.options.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderEventArgs.options")]
    public sealed class ITooltipRenderEventArgsOptions : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsOptionsData Data => LiveObject<ITooltipRenderEventArgsOptionsData>();

        /// <summary>Gets location, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsOptionsLocation Location => LiveObject<ITooltipRenderEventArgsOptionsLocation>();

        /// <summary>Gets template, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Template => Property<string>();

        /// <summary>Gets textStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsOptionsTextStyle TextStyle => LiveObject<ITooltipRenderEventArgsOptionsTextStyle>();
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderCompleteEventArgs.options.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderCompleteEventArgs.options")]
    public sealed class ITooltipRenderCompleteEventArgsOptions : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderCompleteEventArgsOptionsData Data => LiveObject<ITooltipRenderCompleteEventArgsOptionsData>();

        /// <summary>Gets location, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderCompleteEventArgsOptionsLocation Location => LiveObject<ITooltipRenderCompleteEventArgsOptionsLocation>();

        /// <summary>Gets template, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Template => Property<string>();

        /// <summary>Gets textStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderCompleteEventArgsOptionsTextStyle TextStyle => LiveObject<ITooltipRenderCompleteEventArgsOptionsTextStyle>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.scale.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.scale")]
    public sealed class IMapZoomEventArgsScale : JsObject
    {
        /// <summary>Gets current, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Current => Property<double>();

        /// <summary>Gets previous, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Previous => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.tileTranslatePoint.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.tileTranslatePoint")]
    public sealed class IMapZoomEventArgsTileTranslatePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.tileZoomLevel.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.tileZoomLevel")]
    public sealed class IMapZoomEventArgsTileZoomLevel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.translatePoint.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.translatePoint")]
    public sealed class IMapZoomEventArgsTranslatePoint : JsObject
    {
        /// <summary>Gets current, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsTranslatePointCurrent Current => LiveObject<IMapZoomEventArgsTranslatePointCurrent>();

        /// <summary>Gets previous, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMapZoomEventArgsTranslatePointPrevious Previous => LiveObject<IMapZoomEventArgsTranslatePointPrevious>();
    }

    /// <summary>Interface for a class ZoomToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ZoomToolbarSettingsModel")]
    public sealed class ZoomToolbarSettingsModel : JsObject
    {
        /// <summary>Gets or sets the background color of the zoom toolbar.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets or sets the color of the border of the zoom toolbar.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the border of the zoom toolbar.</summary>
        public Property<double> BorderOpacity => Property<double>(optional: true);

        /// <summary>Gets or sets the thickness of the border of the zoom toolbar.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Specifies the options to customize the buttons in the zoom toolbar.</summary>
        public ZoomToolbarButtonSettingsModel ButtonSettings => LiveObject<ZoomToolbarButtonSettingsModel>(optional: true);

        /// <summary>Gets or sets the placement of the zoom toolbar when it is placed horizontally.</summary>
        public Property<FusionMapsAlignment> HorizontalAlignment => Property<FusionMapsAlignment>(optional: true);

        /// <summary>Gets or sets the orientation of the zoom toolbar.</summary>
        public Property<FusionMapsOrientation> Orientation => Property<FusionMapsOrientation>(optional: true);

        /// <summary>Specifies the options to customize the tooltip in the zoom toolbar.</summary>
        public ZoomToolbarTooltipSettingsModel TooltipSettings => LiveObject<ZoomToolbarTooltipSettingsModel>(optional: true);

        /// <summary>Gets or sets the placement of the zoom toolbar when it is placed vertically.</summary>
        public Property<FusionMapsAlignment> VerticalAlignment => Property<FusionMapsAlignment>(optional: true);
    }

    /// <summary>Interface for a class ColorMappingSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ColorMappingSettingsModel")]
    public sealed class ColorMappingSettingsModel : JsObject
    {
        /// <summary>Gets or sets the color for the color-mapping in maps.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Gets or sets the color for the color-mapping in maps.</summary>
        public Property<IReadOnlyList<string>?> ColorList => Property<IReadOnlyList<string>?>(name: "color", optional: true);

        /// <summary>Gets or sets the value from where the range for the color-mapping starts.</summary>
        public Property<double?> From => Property<double?>(optional: true);

        /// <summary>Gets or sets the label for the color-mapping to display in the legend item text.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Gets or sets the maximum opacity for the color-mapping in maps.</summary>
        public Property<double?> MaxOpacity => Property<double?>(optional: true);

        /// <summary>Gets or sets the minimum opacity for the color-mapping in maps.</summary>
        public Property<double?> MinOpacity => Property<double?>(optional: true);

        /// <summary>Enables or disables the visibility of legend for the corresponding color-mapped shapes in maps.</summary>
        public Property<bool> ShowLegend => Property<bool>(optional: true);

        /// <summary>Gets or sets the value to where the range for the color-mapping ends.</summary>
        public Property<double?> To => Property<double?>(optional: true);

        /// <summary>Gets or sets the value from the data source to map the corresponding colors to the shapes.</summary>
        public Property<string?> Value => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class ConnectorLineSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ConnectorLineSettingsModel")]
    public sealed class ConnectorLineSettingsModel : JsObject
    {
        /// <summary>Gets or sets the color for connector line between the markers in marker cluster.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity for connector line between the markers in marker cluster.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the line width for connector line between the markers in marker cluster.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class InitialMarkerSelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "InitialMarkerSelectionSettingsModel")]
    public sealed class InitialMarkerSelectionSettingsModel : JsObject
    {
        /// <summary>Specifies the latitude of the marker to be selected.</summary>
        public Property<double?> Latitude => Property<double?>(optional: true);

        /// <summary>Specifies the longitude of the marker to be selected.</summary>
        public Property<double?> Longitude => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class Arrow.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ArrowModel")]
    public sealed class ArrowModel : JsObject
    {
        /// <summary>Gets or sets the color for the arrow in navigation line.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets or sets the offset value to position the arrow from the navigation line.</summary>
        public Property<double> OffSet => Property<double>(optional: true);

        /// <summary>Gets or sets the type of the position to place the arrow in navigation lines.</summary>
        public Property<string> Position => Property<string>(optional: true);

        /// <summary>Enables or disables the visibility of the arrow in navigation line.</summary>
        public Property<bool> ShowArrow => Property<bool>(optional: true);

        /// <summary>Gets or sets the size of the arrow in navigation line in maps.</summary>
        public Property<double> Size => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PolygonSetting.</summary>
    [Mirrors("@syncfusion/ej2-maps", "PolygonSettingModel")]
    public sealed class PolygonSettingModel : JsObject
    {
        /// <summary>Gets or sets the color to be used in the border of the polygon shape.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the border of the polygon shape.</summary>
        public Property<double> BorderOpacity => Property<double>(optional: true);

        /// <summary>Gets or sets the width of the border of the polygon shape.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets or sets the color to be filled in the polygon shape.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the polygon shape.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the points that define the polygon shape.</summary>
        public LiveObjects<Coordinate> Points => LiveObjects<Coordinate>(optional: true);

        /// <summary>Specifies any HTML content as a tooltip on the polygon shape.</summary>
        public WriteOnly<string> TooltipTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the tooltip text to be displayed for the polygon shape.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PolygonTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "PolygonTooltipSettingsModel")]
    public sealed class PolygonTooltipSettingsModel : JsObject
    {
        /// <summary>Gets or sets the attributes such as width, color and opacity of the border of the tooltip element of the polygon shape.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the value within which the tooltip will be removed on a mobile device.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Gets or sets the fill color for the tooltip of the polygon shape.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the font properties of the text content of the tooltip element of the polygon shape.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Shows or hides the tooltip of the polygon shapes.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Predicate class is used to generate complex filter criteria.</summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate : JsObject
    {
        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Converts predicates to plain JavaScript.</summary>
        public MethodResult<TRow?> ToJson<TRow>() => Method<TRow?>();

        /// <summary>Validate the record based on the predicates.</summary>
        public MethodResult<bool> Validate<TRow>(Arg<TRow> record) => Method<bool>([record]);
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerClusterClickEventArgs.data.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerClusterClickEventArgs.data.data")]
    public sealed class IMarkerClusterClickEventArgsDataData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMarkerClusterClickEventArgs.data.marker.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMarkerClusterClickEventArgs.data.marker")]
    public sealed class IMarkerClusterClickEventArgsDataMarker : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapPanEventArgs.translatePoint.current.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapPanEventArgs.translatePoint.current")]
    public sealed class IMapPanEventArgsTranslatePointCurrent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapPanEventArgs.translatePoint.previous.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapPanEventArgs.translatePoint.previous")]
    public sealed class IMapPanEventArgsTranslatePointPrevious : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderEventArgs.options.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderEventArgs.options.data")]
    public sealed class ITooltipRenderEventArgsOptionsData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderEventArgs.options.location.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderEventArgs.options.location")]
    public sealed class ITooltipRenderEventArgsOptionsLocation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderEventArgs.options.textStyle.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderEventArgs.options.textStyle")]
    public sealed class ITooltipRenderEventArgsOptionsTextStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderCompleteEventArgs.options.data.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderCompleteEventArgs.options.data")]
    public sealed class ITooltipRenderCompleteEventArgsOptionsData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderCompleteEventArgs.options.location.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderCompleteEventArgs.options.location")]
    public sealed class ITooltipRenderCompleteEventArgsOptionsLocation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.ITooltipRenderCompleteEventArgs.options.textStyle.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.ITooltipRenderCompleteEventArgs.options.textStyle")]
    public sealed class ITooltipRenderCompleteEventArgsOptionsTextStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.translatePoint.current.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.translatePoint.current")]
    public sealed class IMapZoomEventArgsTranslatePointCurrent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Maps.IMapZoomEventArgs.translatePoint.previous.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Maps.IMapZoomEventArgs.translatePoint.previous")]
    public sealed class IMapZoomEventArgsTranslatePointPrevious : JsObject
    {
    }

    /// <summary>Interface for a class ZoomToolbarButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ZoomToolbarButtonSettingsModel")]
    public sealed class ZoomToolbarButtonSettingsModel : JsObject
    {
        /// <summary>Gets or sets the color of the border of the button in the zoom toolbar.</summary>
        public Property<string?> BorderColor => Property<string?>(optional: true);

        /// <summary>Gets or sets the opacity of the border of the button in the zoom toolbar.</summary>
        public Property<double> BorderOpacity => Property<double>(optional: true);

        /// <summary>Gets or sets the width of the border of the button in the zoom toolbar.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets or sets the color of the icons inside the button.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Gets or sets the fill color of the button.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the color for the button when the mouse has hovered on the same.</summary>
        public Property<string?> HighlightColor => Property<string?>(optional: true);

        /// <summary>Gets or sets the opacity of the button.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the padding space between each button.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Gets or sets the radius of the button.</summary>
        public Property<double?> Radius => Property<double?>(optional: true);

        /// <summary>Gets or sets the color of the icons inside the button when selection is performed.</summary>
        public Property<string?> SelectionColor => Property<string?>(optional: true);

        /// <summary>Gets or sets the items that should be displayed in the Maps zoom toolbar.</summary>
        public Property<IReadOnlyList<FusionMapsToolbarItems>> ToolbarItems => Property<IReadOnlyList<FusionMapsToolbarItems>>(optional: true);
    }

    /// <summary>Interface for a class ZoomToolbarTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-maps", "ZoomToolbarTooltipSettingsModel")]
    public sealed class ZoomToolbarTooltipSettingsModel : JsObject
    {
        /// <summary>Gets or sets the color of the border of the tooltip of the zoom toolbar.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the border of the tooltip of the zoom toolbar.</summary>
        public Property<double> BorderOpacity => Property<double>(optional: true);

        /// <summary>Gets or sets the width of the border of the tooltip of the zoom toolbar.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets or sets the background color of the tooltip of the zoom toolbar.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets or sets the color of the text in the tooltip of the zoom toolbar.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Gets or sets the font family of the text in the tooltip of the zoom toolbar.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Gets or sets the font opacity of the text in the tooltip of the zoom toolbar.</summary>
        public Property<double> FontOpacity => Property<double>(optional: true);

        /// <summary>Gets or sets the size of the text in the tooltip of the zoom toolbar.</summary>
        public Property<string> FontSize => Property<string>(optional: true);

        /// <summary>Gets or sets the font style of the text in the tooltip of the zoom toolbar.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Gets or sets the font weight of the text in the tooltip of the zoom toolbar.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Enables or disables the tooltip of the zoom toolbar.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Defines the latitude and longitude values that define a map location.</summary>
    [Mirrors("@syncfusion/ej2-maps", "Coordinate")]
    public sealed class Coordinate : JsObject
    {
        /// <summary>Gets or sets the latitude of a coordinate on a map.</summary>
        public Property<double> Latitude => Property<double>();

        /// <summary>Gets or sets the longitude of a coordinate on a map.</summary>
        public Property<double> Longitude => Property<double>();
    }
}

/// <summary>Interface for a class Border.</summary>
[Mirrors("@syncfusion/ej2-maps", "BorderModel")]
public sealed class FusionMapsBorderModel
{
    /// <summary>Gets or sets the color of the border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Gets or sets the opacity of the border of the maps.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Gets or sets the width of the border of the maps.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class ConnectorLineSettings.</summary>
[Mirrors("@syncfusion/ej2-maps", "ConnectorLineSettingsModel")]
public sealed class FusionMapsConnectorLineSettingsModel
{
    /// <summary>Gets or sets the color for connector line between the markers in marker cluster.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Gets or sets the opacity for connector line between the markers in marker cluster.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Gets or sets the line width for connector line between the markers in marker cluster.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionMapsDateFormatOptions
{
    /// <summary>Specifies the calendar mode other than gregorian.</summary>
    [JsonPropertyName("calendar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Calendar { get; init; }

    /// <summary>Specifies custom date formatting to be used.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Enable server side date formating.</summary>
    [JsonPropertyName("isServerRendered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsServerRendered { get; init; }

    /// <summary>Specifies the skeleton for date formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for a class Font.</summary>
[Mirrors("@syncfusion/ej2-maps", "FontModel")]
public sealed class FusionMapsFontModel
{
    /// <summary>Gets or sets the color for the text in data label, legend and other texts in maps.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Gets or sets the font family of the text in data label, legend and other texts in maps.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Gets or sets the style of the text in data label, legend and other texts in maps.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontStyle { get; init; }

    /// <summary>Gets or sets the font weight of the text in data label, legend and other texts in maps.</summary>
    [JsonPropertyName("fontWeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontWeight { get; init; }

    /// <summary>Gets or sets the opacity for the text in data label, legend and other texts in maps.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Gets or sets the size for the text in data label, legend and other texts.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }
}

/// <summary>Specifies the location using geographical coordinates in maps.</summary>
[Mirrors("@syncfusion/ej2-maps", "GeoPosition")]
public sealed class FusionMapsGeoPosition
{
    /// <summary>Specifies the latitude value for the maps location.</summary>
    [JsonPropertyName("latitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Latitude { get; init; }

    /// <summary>Specifies the longitude value for the maps location.</summary>
    [JsonPropertyName("longitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Longitude { get; init; }
}

/// <summary>Interface for a class HighlightSettings.</summary>
[Mirrors("@syncfusion/ej2-maps", "HighlightSettingsModel")]
public sealed class FusionMapsHighlightSettingsModel
{
    /// <summary>Gets or sets the options for customizing the style properties of the border of the highlighted shapes in maps.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsBorderModel? Border { get; init; }

    /// <summary>Enables or disables the highlight functionality of the layers in maps.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }

    /// <summary>Gets or sets the color for the shapes on which the mouse has hovered in maps.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Gets or sets the opacity for the highlighted shapes in maps.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }
}

/// <summary>Interface for a class InitialMarkerSelectionSettings.</summary>
[Mirrors("@syncfusion/ej2-maps", "InitialMarkerSelectionSettingsModel")]
public sealed class FusionMapsInitialMarkerSelectionSettingsModel
{
    /// <summary>Specifies the latitude of the marker to be selected.</summary>
    [JsonPropertyName("latitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Latitude { get; init; }

    /// <summary>Specifies the longitude of the marker to be selected.</summary>
    [JsonPropertyName("longitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Longitude { get; init; }
}

/// <summary>Interface for a class MarkerClusterSettings.</summary>
[Mirrors("@syncfusion/ej2-maps", "MarkerClusterSettingsModel")]
public sealed class FusionMapsMarkerClusterSettingsModel
{
    /// <summary>Enables or disables the expanding of the clusters when many markers are in same location.</summary>
    [JsonPropertyName("allowClusterExpand")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowClusterExpand { get; init; }

    /// <summary>Enables or disables the visibility of the cluster of markers in the maps.</summary>
    [JsonPropertyName("allowClustering")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowClustering { get; init; }

    /// <summary>Enables or disables intense marker clustering for improved accuracy.</summary>
    [JsonPropertyName("allowDeepClustering")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowDeepClustering { get; init; }

    /// <summary>Gets or sets the options for customizing the style properties of the border of the clusters in maps.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsBorderModel? Border { get; init; }

    /// <summary>Gets or sets the options to customize the connector line which is visible on cluster expand.</summary>
    [JsonPropertyName("connectorLineSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsConnectorLineSettingsModel? ConnectorLineSettings { get; init; }

    /// <summary>Gets or sets the dash array for the marker cluster in maps.</summary>
    [JsonPropertyName("dashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DashArray { get; init; }

    /// <summary>Gets or sets the fill color of the cluster.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Gets or sets the height of the marker cluster in maps.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Gets or sets the URL path for the marker cluster when the cluster shape is set as image in maps.</summary>
    [JsonPropertyName("imageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }

    /// <summary>Gets or sets the options to customize the label text in marker cluster.</summary>
    [JsonPropertyName("labelStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsFontModel? LabelStyle { get; init; }

    /// <summary>Gets or sets the opacity of the marker cluster.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Gets or sets shape of the marker cluster.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsMarkerType? Shape { get; init; }

    /// <summary>Gets or sets the width of the marker cluster in maps.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>This class contains the minimum and maximum latitude and longitude coordinates of the map's visible area.</summary>
[Mirrors("@syncfusion/ej2-maps", "IMinMaxLatitudeLongitude")]
public sealed class FusionMapsMinMaxLatitudeLongitude
{
    /// <summary>Gets the maximum latitude value from the visible map area.</summary>
    [JsonPropertyName("maxLatitude")]
    public required double MaxLatitude { get; init; }

    /// <summary>Gets the maximum longitude value from the visible map area.</summary>
    [JsonPropertyName("maxLongitude")]
    public required double MaxLongitude { get; init; }

    /// <summary>Gets the minimum latitude value from the visible map area.</summary>
    [JsonPropertyName("minLatitude")]
    public required double MinLatitude { get; init; }

    /// <summary>Gets the minimum longitude value from the visible map area.</summary>
    [JsonPropertyName("minLongitude")]
    public required double MinLongitude { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionMapsNumberFormatOptions
{
    /// <summary>Species which currency symbol to consider.</summary>
    [JsonPropertyName("altSymbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltSymbol { get; init; }

    /// <summary>Specifies the currency code to be used for formatting.</summary>
    [JsonPropertyName("currency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Specifies custom number format for formatting.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
    [JsonPropertyName("ignoreCurrency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreCurrency { get; init; }

    /// <summary>Specifies maximum fraction digits in formatted value.</summary>
    [JsonPropertyName("maximumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumFractionDigits { get; init; }

    /// <summary>Specifies maximum significant digits in formatted value.</summary>
    [JsonPropertyName("maximumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumSignificantDigits { get; init; }

    /// <summary>Specifies minimum fraction digits in formatted value.</summary>
    [JsonPropertyName("minimumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumFractionDigits { get; init; }

    /// <summary>Specifies minimum integer digits in formatted value.</summary>
    [JsonPropertyName("minimumIntegerDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumIntegerDigits { get; init; }

    /// <summary>Specifies minimum significant digits in formatted value.</summary>
    [JsonPropertyName("minimumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumSignificantDigits { get; init; }

    /// <summary>Specifies the skeleton for perform formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
    [JsonPropertyName("useGrouping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseGrouping { get; init; }
}

/// <summary>Interface for a class SelectionSettings.</summary>
[Mirrors("@syncfusion/ej2-maps", "SelectionSettingsModel")]
public sealed class FusionMapsSelectionSettingsModel
{
    /// <summary>Gets or sets the options for customizing the color and width of the border of selected shapes in maps.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionMapsBorderModel? Border { get; init; }

    /// <summary>Enables or disables the selection for the layers, markers and bubbles in maps.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }

    /// <summary>Enables or disables the selection of multiple shapes in maps.</summary>
    [JsonPropertyName("enableMultiSelect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableMultiSelect { get; init; }

    /// <summary>Gets or sets the color for the shape that is selected.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Gets or sets the opacity for the shape that is selected.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsAlignment>))]
public enum FusionMapsAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsAnnotationAlignment>))]
public enum FusionMapsAnnotationAlignment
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

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsBubbleType>))]
public enum FusionMapsBubbleType
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsExportType>))]
public enum FusionMapsExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsGeometryType>))]
public enum FusionMapsGeometryType
{
    /// <summary>EJ2's Geographic.</summary>
    [JsonStringEnumMemberName("Geographic")]
    Geographic,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsIntersectAction>))]
public enum FusionMapsIntersectAction
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLabelPosition>))]
public enum FusionMapsLabelPosition
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLegendArrangement>))]
public enum FusionMapsLegendArrangement
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLegendMode>))]
public enum FusionMapsLegendMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Interactive.</summary>
    [JsonStringEnumMemberName("Interactive")]
    Interactive,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLegendPosition>))]
public enum FusionMapsLegendPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Float.</summary>
    [JsonStringEnumMemberName("Float")]
    Float,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLegendShape>))]
public enum FusionMapsLegendShape
{
    /// <summary>EJ2's Balloon.</summary>
    [JsonStringEnumMemberName("Balloon")]
    Balloon,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's HorizontalLine.</summary>
    [JsonStringEnumMemberName("HorizontalLine")]
    HorizontalLine,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's Pentagon.</summary>
    [JsonStringEnumMemberName("Pentagon")]
    Pentagon,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Star.</summary>
    [JsonStringEnumMemberName("Star")]
    Star,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's VerticalLine.</summary>
    [JsonStringEnumMemberName("VerticalLine")]
    VerticalLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsLegendType>))]
public enum FusionMapsLegendType
{
    /// <summary>EJ2's Bubbles.</summary>
    [JsonStringEnumMemberName("Bubbles")]
    Bubbles,

    /// <summary>EJ2's Layers.</summary>
    [JsonStringEnumMemberName("Layers")]
    Layers,

    /// <summary>EJ2's Markers.</summary>
    [JsonStringEnumMemberName("Markers")]
    Markers,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsMapsTheme>))]
public enum FusionMapsMapsTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsMarkerType>))]
public enum FusionMapsMarkerType
{
    /// <summary>EJ2's Balloon.</summary>
    [JsonStringEnumMemberName("Balloon")]
    Balloon,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's HorizontalLine.</summary>
    [JsonStringEnumMemberName("HorizontalLine")]
    HorizontalLine,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's Pentagon.</summary>
    [JsonStringEnumMemberName("Pentagon")]
    Pentagon,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Star.</summary>
    [JsonStringEnumMemberName("Star")]
    Star,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's VerticalLine.</summary>
    [JsonStringEnumMemberName("VerticalLine")]
    VerticalLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsOrientation>))]
public enum FusionMapsOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsPanDirection>))]
public enum FusionMapsPanDirection
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionMapsPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsProjectionType>))]
public enum FusionMapsProjectionType
{
    /// <summary>EJ2's AitOff.</summary>
    [JsonStringEnumMemberName("AitOff")]
    AitOff,

    /// <summary>EJ2's Eckert3.</summary>
    [JsonStringEnumMemberName("Eckert3")]
    Eckert3,

    /// <summary>EJ2's Eckert5.</summary>
    [JsonStringEnumMemberName("Eckert5")]
    Eckert5,

    /// <summary>EJ2's Eckert6.</summary>
    [JsonStringEnumMemberName("Eckert6")]
    Eckert6,

    /// <summary>EJ2's Equirectangular.</summary>
    [JsonStringEnumMemberName("Equirectangular")]
    Equirectangular,

    /// <summary>EJ2's Mercator.</summary>
    [JsonStringEnumMemberName("Mercator")]
    Mercator,

    /// <summary>EJ2's Miller.</summary>
    [JsonStringEnumMemberName("Miller")]
    Miller,

    /// <summary>EJ2's Winkel3.</summary>
    [JsonStringEnumMemberName("Winkel3")]
    Winkel3,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsToolbarItems>))]
public enum FusionMapsToolbarItems
{
    /// <summary>EJ2's Pan.</summary>
    [JsonStringEnumMemberName("Pan")]
    Pan,

    /// <summary>EJ2's Reset.</summary>
    [JsonStringEnumMemberName("Reset")]
    Reset,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsTooltipGesture>))]
public enum FusionMapsTooltipGesture
{
    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's DoubleClick.</summary>
    [JsonStringEnumMemberName("DoubleClick")]
    DoubleClick,

    /// <summary>EJ2's MouseMove.</summary>
    [JsonStringEnumMemberName("MouseMove")]
    MouseMove,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMapsType>))]
public enum FusionMapsType
{
    /// <summary>EJ2's Layer.</summary>
    [JsonStringEnumMemberName("Layer")]
    Layer,

    /// <summary>EJ2's SubLayer.</summary>
    [JsonStringEnumMemberName("SubLayer")]
    SubLayer,
}
