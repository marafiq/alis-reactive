using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A symbol palette: EJ2's SymbolPalette, groups of shapes a person picks or drags onto a diagram.
/// </summary>
[Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette")]
public sealed class FusionSymbolPalette : FusionComponent
{
    /// <summary>Configures the key, when it pressed the symbol palette will be focused.</summary>
    public Property<string> AccessKey => Property<string>();

    /// <summary>Used to add the palette item as nodes or connectors in palettes \.</summary>
    public void AddPaletteItem(Arg<string> paletteName, Arg<FusionSymbolPaletteConnectorModel> paletteSymbol, Arg<bool> isChild) => Method([paletteName, paletteSymbol, isChild]);

    /// <summary>Used to add the palette item as nodes or connectors in palettes \.</summary>
    public void AddPaletteItem<TRow>(Arg<string> paletteName, Arg<FusionSymbolPaletteNodeModel<TRow>> paletteSymbol, Arg<bool> isChild) => Method([paletteName, paletteSymbol, isChild]);

    /// <summary>Used to add the palette item as nodes or connectors in palettes \.</summary>
    public void AddPaletteItem(Arg<string> paletteName, Arg<FusionSymbolPaletteConnectorModel> paletteSymbol) => Method([paletteName, paletteSymbol]);

    /// <summary>Used to add the palette item as nodes or connectors in palettes \.</summary>
    public void AddPaletteItem<TRow>(Arg<string> paletteName, Arg<FusionSymbolPaletteNodeModel<TRow>> paletteSymbol) => Method([paletteName, paletteSymbol]);

    /// <summary>Add particular palettes to symbol palette at runtime.\.</summary>
    public void AddPalettes(Arg<IReadOnlyList<FusionSymbolPalettePaletteModel>> palettes) => Method([palettes]);

    /// <summary>Defines whether the symbols can be dragged from palette or not.</summary>
    public Property<bool> AllowDrag => Property<bool>();

    /// <summary>Helps to return the default properties of connectors.</summary>
    public ConnectorModel ConnectorDefaults => LiveObject<ConnectorModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>To destroy the ruler.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enables/Disables animation when the palette header is expanded/collapsed.</summary>
    public Property<bool> EnableAnimation => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables/Disables search option in symbol palette.</summary>
    public Property<bool> EnableSearch => Property<bool>();

    /// <summary>Defines how many palettes can be at expanded mode at a time.</summary>
    public Property<FusionSymbolPaletteExpandMode> ExpandMode => Property<FusionSymbolPaletteExpandMode>();

    /// <summary>Defines the symbols to be added in search palette.</summary>
    public WriteOnly<string> FilterSymbols => WriteOnly<string>();

    /// <summary>Helps to return the default properties of connector.</summary>
    public WriteOnly<string> GetConnectorDefaults => WriteOnly<string>();

    /// <summary>Helps to return the default properties of node.</summary>
    public WriteOnly<string> GetNodeDefaults => WriteOnly<string>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>html typescript let palette: SymbolPalette = new SymbolPalette({ expandMode: 'Multiple', palettes: [ { id: 'flow', expanded: false, symbols: getFlowShapes(), title: 'Flow Shapes' }, ], width: '100%', height: '100%', symbolHeight: 50, symbolWidth: 50, symbolPreview: { height: 100, width: 100 }, enableSearch: true, getNodeDefaults: setPaletteNodeDefaults, symbolMargin: { left: 12, right: 12, top: 12, bottom: 12 }, getSymbolInfo: (symbol: NodeModel): SymbolInfo =&gt; { return { fit: true }; } }); palette.appendTo('#symbolpalette'); export function getFlowShapes(): NodeModel[] { let flowShapes: NodeModel[] = [ { id: 'Terminator', shape: { type: 'Flow', shape: 'Terminator' }, style: { strokeWidth: 2 } }, { id: 'Process', shape: { type: 'Flow', shape: 'Process' }, style: { strokeWidth: 2 } }, { id: 'Decision', shape: { type: 'Flow', shape: 'Decision' }, style: { strokeWidth: 2 } } ]; return flowShapes; } function setPaletteNodeDefaults(node: NodeModel): void { if (node.id === 'Terminator' || node.id === 'Process') { node.width = 130; node.height = 65; } else { node.width = 50; node.height = 50; } node.style.strokeColor = '#3A3A3A'; }.</summary>
    public WriteOnly<string> GetSymbolInfo => WriteOnly<string>();

    /// <summary>Defines the content of a symbol.</summary>
    public WriteOnly<string> GetSymbolTemplate => WriteOnly<string>();

    /// <summary>Defines the height of the symbol palette.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the symbol palette.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Defines the symbols to be added in search palette.</summary>
    public Property<IReadOnlyList<string>> IgnoreSymbolsOnSearch => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Helps to return the default properties of node.</summary>
    public NodeModel NodeDefaults => LiveObject<NodeModel>();

    /// <summary>Helps to Customizes the node template.</summary>
    public WriteOnly<string> NodeTemplate => WriteOnly<string>();

    /// <summary>Helps to Customizes the node template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<NodeTemplateArgs, string> NodeTemplateCallback => Callback<NodeTemplateArgs, string>(name: "nodeTemplate");

    /// <summary>Refreshes the panel when the symbol palette properties are updated\.</summary>
    public void OnPropertyChanged(TypedSource<SymbolPaletteModel> newProp, TypedSource<SymbolPaletteModel> oldProp) => Method([(Arg<SymbolPaletteModel>)newProp, (Arg<SymbolPaletteModel>)oldProp]);

    /// <summary>Triggers when the icon is expanded.</summary>
    public Event<IPaletteExpandArgs> PaletteExpanding => Event<IPaletteExpandArgs>();

    /// <summary>Triggers after the selection changes in the symbol palette.</summary>
    public Event<IPaletteSelectionChangeArgs> PaletteSelectionChange => Event<IPaletteSelectionChangeArgs>();

    /// <summary>Defines the collection of symbol groups.</summary>
    public LiveObjects<PaletteModel> Palettes => LiveObjects<PaletteModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Used to remove the palette item as nodes or connectors in palettes \.</summary>
    public void RemovePaletteItem(Arg<string> paletteName, Arg<string> symbolId) => Method([paletteName, symbolId]);

    /// <summary>Remove particular palettes to symbol palette at runtime \.</summary>
    public void RemovePalettes(Arg<IReadOnlyList<string>> palettes) => Method([palettes]);

    /// <summary>Defines the size of a drop symbol.</summary>
    public SymbolDragSizeModel SymbolDragSize => LiveObject<SymbolDragSizeModel>();

    /// <summary>Defines the height of the symbol.</summary>
    public Property<double> SymbolHeight => Property<double>();

    /// <summary>Defines the size, appearance and description of a symbol.</summary>
    public SymbolInfoObject SymbolInfo => LiveObject<SymbolInfoObject>();

    /// <summary>Defines the space to be left around a symbol.</summary>
    public MarginModel SymbolMargin => LiveObject<MarginModel>();

    /// <summary>Defines the size and position of the symbol preview.</summary>
    public SymbolPreviewModel SymbolPreview => LiveObject<SymbolPreviewModel>();

    /// <summary>Mirrors EJ2's symbolTooltipObject.</summary>
    public Tooltip SymbolTooltipObject => LiveObject<Tooltip>();

    /// <summary>Defines the width of the symbol.</summary>
    public Property<double> SymbolWidth => Property<double>();

    /// <summary>Defines the width of the symbol palette.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the symbol palette.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class Connector.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ConnectorModel")]
    public sealed class ConnectorModel : JsObject
    {
        /// <summary>Specifies a value indicating whether to overlap the connector over with the source and target node.</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>html typescript let connectors: ConnectorModel[] = [{ id: 'connector', type: 'Straight', sourcePoint: { x: 500, y: 100 }, targetPoint: { x: 600, y: 200 }, annotations: [{ content: 'No', offset: 0, alignment: 'After' }] ]; let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<PathAnnotationModel> Annotations => LiveObjects<PathAnnotationModel>(optional: true);

        /// <summary>Sets the bezier settings of editing the segments.</summary>
        public BezierSettingsModel BezierSettings => LiveObject<BezierSettingsModel>(optional: true, nullable: true);

        /// <summary>Defines the bridgeSpace of connector.</summary>
        public Property<double> BridgeSpace => Property<double>(optional: true);

        /// <summary>Sets the connector padding value.</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Sets the distance between source node and connector.</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Defines the constraints of connector None - Interaction of the connectors cannot be done.</summary>
        public Property<FusionSymbolPaletteConnectorConstraints> Constraints => Property<FusionSymbolPaletteConnectorConstraints>(optional: true);

        /// <summary>Sets the corner radius of the connector.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolSizeModel DragSize => LiveObject<SymbolSizeModel>(optional: true);

        /// <summary>Defines whether the node should be automatically positioned or not.</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>(optional: true);

        /// <summary>Specifies the collection of the fixed user handle.</summary>
        public LiveObjects<ConnectorFixedUserHandleModel> FixedUserHandles => LiveObjects<ConnectorFixedUserHandleModel>(optional: true);

        /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
        public Property<FusionSymbolPaletteFlipDirection> Flip => Property<FusionSymbolPaletteFlipDirection>(optional: true);

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionSymbolPaletteFlipMode> FlipMode => Property<FusionSymbolPaletteFlipMode>(optional: true);

        /// <summary>Sets the connector padding value.</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Represents the unique id of nodes/connectors.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the maximum segment thumb for the connector.</summary>
        public Property<double?> MaxSegmentThumb => Property<double?>(optional: true);

        /// <summary>Defines the behavior of connection ports.</summary>
        public LiveObjects<PathPortModel> Ports => LiveObjects<PathPortModel>(optional: true);

        /// <summary>Defines the size of the symbol preview.</summary>
        public SymbolSizeModel PreviewSize => LiveObject<SymbolSizeModel>(optional: true);

        /// <summary>Defines the shape for the connector segmentThumb Rhombus - Sets the segmentThumb shape as Rhombus Square - Sets the segmentThumb shape as Square Rectangle - Sets the segmentThumb shape as Rectangle Ellipse - Sets the segmentThumb shape as Ellipse Arrow - Sets the segmentThumb shape as Arrow Diamond - Sets the segmentThumb shape as Diamond OpenArrow - Sets the segmentThumb shape as OpenArrow Circle - Sets the segmentThumb shape as Circle Fletch - Sets the segmentThumb shape as Fletch OpenFetch - Sets the segmentThumb shape as OpenFetch IndentedArrow - Sets the segmentThumb shape as Indented Arrow OutdentedArrow - Sets the segmentThumb shape as Outdented Arrow DoubleArrow - Sets the segmentThumb shape as DoubleArrow.</summary>
        public Property<FusionSymbolPaletteSegmentThumbShapes> SegmentThumbShape => Property<FusionSymbolPaletteSegmentThumbShapes>(optional: true);

        /// <summary>Specifies the size of the segment thumb for individual connector.</summary>
        public Property<double> SegmentThumbSize => Property<double>(optional: true);

        /// <summary>Defines the source decorator of the connector.</summary>
        public DecoratorModel SourceDecorator => LiveObject<DecoratorModel>(optional: true);

        /// <summary>Sets the source node/connector object of the connector.</summary>
        public Property<string?> SourceID => Property<string?>(optional: true);

        /// <summary>Sets the source padding of the connector.</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Sets the beginning point of the connector.</summary>
        public PointModel SourcePoint => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the unique id of the source port of the connector.</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Defines the appearance of the connection path.</summary>
        public StrokeStyleModel Style => LiveObject<StrokeStyleModel>(optional: true);

        /// <summary>Defines the symbol info of a connector.</summary>
        public SymbolPaletteInfoModel SymbolInfo => LiveObject<SymbolPaletteInfoModel>(optional: true);

        /// <summary>Defines the target decorator of the connector.</summary>
        public DecoratorModel TargetDecorator => LiveObject<DecoratorModel>(optional: true);

        /// <summary>Sets the target node/connector object of the connector.</summary>
        public Property<string?> TargetID => Property<string?>(optional: true);

        /// <summary>Sets the target padding of the connector.</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Sets the end point of the connector.</summary>
        public PointModel TargetPoint => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the unique id of the target port of the connector.</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>defines the tooltip for the connector.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Defines the type of the connector Straight - Sets the segment type as Straight Orthogonal - Sets the segment type as Orthogonal Bezier - Sets the segment type as Bezier.</summary>
        public Property<FusionSymbolPaletteSegments> Type => Property<FusionSymbolPaletteSegments>(optional: true);

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the UI of the connector.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(optional: true, nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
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

    /// <summary>Interface for a class Node.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "NodeModel")]
    public sealed class NodeModel : JsObject
    {
        /// <summary>Defines the collection of textual annotations of nodes/connectors.</summary>
        public LiveObjects<ShapeAnnotationModel> Annotations => LiveObjects<ShapeAnnotationModel>(optional: true);

        /// <summary>Sets the background color of the shape.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Sets the border color of the node.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Sets the border width of the node.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Set the branch for the mind map.</summary>
        public Property<FusionSymbolPaletteBranchTypes> Branch => Property<FusionSymbolPaletteBranchTypes>(optional: true);

        /// <summary>Defines the children of group element.</summary>
        public Property<IReadOnlyList<string>> Children => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the collapsed state of a node.</summary>
        public IconShapeModel CollapseIcon => LiveObject<IconShapeModel>(optional: true);

        /// <summary>Used to define a index of column in the grid.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Merge the column use the property in the grid container.</summary>
        public Property<double> ColumnSpan => Property<double>(optional: true);

        /// <summary>Used to define the column for the grid container.</summary>
        public LiveObjects<ColumnDefinition> Columns => LiveObjects<ColumnDefinition>(optional: true);

        /// <summary>Enables/Disables certain features of nodes None - Disable all node Constraints Select - Enables node to be selected Drag - Enables node to be Dragged Rotate - Enables node to be Rotate Shadow - Enables node to display shadow PointerEvents - Enables node to provide pointer option Delete - Enables node to delete InConnect - Enables node to provide in connect option OutConnect - Enables node to provide out connect option Individual - Enables node to provide individual resize option Expandable - Enables node to provide Expandable option AllowDrop - Enables node to provide allow to drop option Inherit - Enables node to inherit the interaction option ResizeNorthEast - Enable ResizeNorthEast of the node ResizeEast - Enable ResizeEast of the node ResizeSouthEast - Enable ResizeSouthEast of the node ResizeSouth - Enable ResizeSouthWest of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeSouth - Enable ResizeSouth of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeWest - Enable ResizeWest of the node ResizeNorth - Enable ResizeNorth of the node Resize - Enables the Aspect ratio fo the node AspectRatio - Enables the Aspect ratio fo the node Tooltip - Enables or disables tool tip for the Nodes InheritTooltip - Enables or disables tool tip for the Nodes ReadOnly - Enables the ReadOnly support for Annotation.</summary>
        public Property<FusionSymbolPaletteNodeConstraints> Constraints => Property<FusionSymbolPaletteNodeConstraints>(optional: true);

        /// <summary>Defines the type of the container.</summary>
        public ChildContainerModel Container => LiveObject<ChildContainerModel>(optional: true, nullable: true);

        /// <summary>Sets the data source of the node.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolSizeModel DragSize => LiveObject<SymbolSizeModel>(optional: true);

        /// <summary>Defines whether the node should be automatically positioned or not.</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>(optional: true);

        /// <summary>Defines the expanded state of a node.</summary>
        public IconShapeModel ExpandIcon => LiveObject<IconShapeModel>(optional: true);

        /// <summary>Specifies the collection of the fixed user handle.</summary>
        public LiveObjects<NodeFixedUserHandleModel> FixedUserHandles => LiveObjects<NodeFixedUserHandleModel>(optional: true);

        /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
        public Property<FusionSymbolPaletteFlipDirection> Flip => Property<FusionSymbolPaletteFlipDirection>(optional: true);

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionSymbolPaletteFlipMode> FlipMode => Property<FusionSymbolPaletteFlipMode>(optional: true);

        /// <summary>Sets the height of the node.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontalAlignment of the node.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Represents the unique id of nodes/connectors.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines whether the node is expanded or not.</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Sets the layout properties using node property.</summary>
        public LayoutInfo LayoutInfo => LiveObject<LayoutInfo>(optional: true);

        /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the maximum height of the node.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>Sets the maximum width of the node.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>Sets the minimum height of the node.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>Sets the minimum width of the node.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Sets the x-coordinate of the position of the node.</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Sets the y-coordinate of the position of the node.</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Defines the space between the group node edges and its children.</summary>
        public MarginModel Padding => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
        public PointModel Pivot => LiveObject<PointModel>(optional: true);

        /// <summary>Defines the collection of connection points of nodes/connectors.</summary>
        public LiveObjects<PointPortModel> Ports => LiveObjects<PointPortModel>(optional: true);

        /// <summary>Defines the size of the symbol preview.</summary>
        public SymbolSizeModel PreviewSize => LiveObject<SymbolSizeModel>(optional: true);

        /// <summary>Sets the rotate angle of the node.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Used to define a index of row in the grid.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Merge the row use the property in the grid container.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Used to define the rows for the grid container.</summary>
        public LiveObjects<RowDefinition> Rows => LiveObjects<RowDefinition>(optional: true);

        /// <summary>Defines the shadow of a shape/path.</summary>
        public ShadowModel Shadow => LiveObject<ShadowModel>(optional: true, nullable: true);

        /// <summary>Defines the symbol info of a connector.</summary>
        public SymbolPaletteInfoModel SymbolInfo => LiveObject<SymbolPaletteInfoModel>(optional: true);

        /// <summary>defines the tooltip for the node.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the verticalAlignment of the node.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Sets the width of the node.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Sets or gets the UI of a node.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(optional: true, nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate")]
    public sealed class NodeTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>();

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsMargin Margin => LiveObject<NodeTemplateArgsMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsPivot Pivot => LiveObject<NodeTemplateArgsPivot>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsShape Shape => LiveObject<NodeTemplateArgsShape>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsWrapper Wrapper => LiveObject<NodeTemplateArgsWrapper>();
    }

    /// <summary>Interface for a class SymbolPalette.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPaletteModel")]
    public sealed class SymbolPaletteModel : JsObject
    {
        /// <summary>Configures the key, when it pressed the symbol palette will be focused.</summary>
        public Property<string> AccessKey => Property<string>(optional: true);

        /// <summary>Defines whether the symbols can be dragged from palette or not.</summary>
        public Property<bool> AllowDrag => Property<bool>(optional: true);

        /// <summary>Helps to return the default properties of connectors.</summary>
        public ConnectorModel ConnectorDefaults => LiveObject<ConnectorModel>(optional: true);

        /// <summary>Enables/Disables animation when the palette header is expanded/collapsed.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Enables/Disables search option in symbol palette.</summary>
        public Property<bool> EnableSearch => Property<bool>(optional: true);

        /// <summary>Defines how many palettes can be at expanded mode at a time.</summary>
        public Property<FusionSymbolPaletteExpandMode> ExpandMode => Property<FusionSymbolPaletteExpandMode>(optional: true);

        /// <summary>Defines the symbols to be added in search palette.</summary>
        public WriteOnly<string> FilterSymbols => WriteOnly<string>(optional: true);

        /// <summary>Helps to return the default properties of connector.</summary>
        public WriteOnly<string> GetConnectorDefaults => WriteOnly<string>(optional: true);

        /// <summary>Helps to return the default properties of node.</summary>
        public WriteOnly<string> GetNodeDefaults => WriteOnly<string>(optional: true);

        /// <summary>html typescript let palette: SymbolPalette = new SymbolPalette({ expandMode: 'Multiple', palettes: [ { id: 'flow', expanded: false, symbols: getFlowShapes(), title: 'Flow Shapes' }, ], width: '100%', height: '100%', symbolHeight: 50, symbolWidth: 50, symbolPreview: { height: 100, width: 100 }, enableSearch: true, getNodeDefaults: setPaletteNodeDefaults, symbolMargin: { left: 12, right: 12, top: 12, bottom: 12 }, getSymbolInfo: (symbol: NodeModel): SymbolInfo =&gt; { return { fit: true }; } }); palette.appendTo('#symbolpalette'); export function getFlowShapes(): NodeModel[] { let flowShapes: NodeModel[] = [ { id: 'Terminator', shape: { type: 'Flow', shape: 'Terminator' }, style: { strokeWidth: 2 } }, { id: 'Process', shape: { type: 'Flow', shape: 'Process' }, style: { strokeWidth: 2 } }, { id: 'Decision', shape: { type: 'Flow', shape: 'Decision' }, style: { strokeWidth: 2 } } ]; return flowShapes; } function setPaletteNodeDefaults(node: NodeModel): void { if (node.id === 'Terminator' || node.id === 'Process') { node.width = 130; node.height = 65; } else { node.width = 50; node.height = 50; } node.style.strokeColor = '#3A3A3A'; }.</summary>
        public WriteOnly<string> GetSymbolInfo => WriteOnly<string>(optional: true);

        /// <summary>Defines the content of a symbol.</summary>
        public WriteOnly<string> GetSymbolTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the height of the symbol palette.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the height of the symbol palette.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Defines the symbols to be added in search palette.</summary>
        public Property<IReadOnlyList<string>> IgnoreSymbolsOnSearch => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Helps to return the default properties of node.</summary>
        public NodeModel NodeDefaults => LiveObject<NodeModel>(optional: true);

        /// <summary>Helps to Customizes the node template.</summary>
        public WriteOnly<string> NodeTemplate => WriteOnly<string>(optional: true);

        /// <summary>Helps to Customizes the node template. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<NodeTemplateArgs, string> NodeTemplateCallback => Callback<NodeTemplateArgs, string>(name: "nodeTemplate", optional: true);

        /// <summary>Defines the collection of symbol groups.</summary>
        public LiveObjects<PaletteModel> Palettes => LiveObjects<PaletteModel>(optional: true);

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolDragSizeModel SymbolDragSize => LiveObject<SymbolDragSizeModel>(optional: true);

        /// <summary>Defines the height of the symbol.</summary>
        public Property<double> SymbolHeight => Property<double>(optional: true);

        /// <summary>Defines the size, appearance and description of a symbol.</summary>
        public SymbolInfoObject SymbolInfo => LiveObject<SymbolInfoObject>(optional: true);

        /// <summary>Defines the space to be left around a symbol.</summary>
        public MarginModel SymbolMargin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the size and position of the symbol preview.</summary>
        public SymbolPreviewModel SymbolPreview => LiveObject<SymbolPreviewModel>(optional: true);

        /// <summary>Defines the width of the symbol.</summary>
        public Property<double> SymbolWidth => Property<double>(optional: true);

        /// <summary>Defines the width of the symbol palette.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the symbol palette.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>IPaletteExpandArgs - IPaletteExpandArgs notifies when the palette items are expanded or collapsed in the symbol palette.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IPaletteExpandArgs")]
    public sealed class IPaletteExpandArgs : JsObject
    {
        /// <summary>cancels the palette item expand or collapse.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the content of the palette item that is selected.</summary>
        public HTMLElement Content => LiveObject<HTMLElement>();

        /// <summary>returns the palette item selected.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>returns the index of the palette item selected.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>returns the value whether the palette item is expanded.</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>returns the properties of the palette item selected.</summary>
        public PaletteModel Palette => LiveObject<PaletteModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns the content of the palette item that is selected.</summary>
        public ReadOnly<HTMLElement> ContentSource => ReadOnly<HTMLElement>(name: "content");

        /// <summary>returns the palette item selected.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>IPaletteSelectionChangeArgs - IPaletteSelectionChangeArgs notifies when the selection objects change in the symbol palette.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IPaletteSelectionChangeArgs")]
    public sealed class IPaletteSelectionChangeArgs : JsObject
    {
        /// <summary>returns the new palette item that is selected.</summary>
        public Property<string> NewValue => Property<string>();

        /// <summary>returns the old palette item that is selected.</summary>
        public ReadOnly<string?> OldValue => ReadOnly<string?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Palette.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PaletteModel")]
    public sealed class PaletteModel : JsObject
    {
        /// <summary>Sets whether the palette items to be expanded or not.</summary>
        public Property<bool> Expanded => Property<bool>(optional: true);

        /// <summary>Sets the height of the symbol group.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the content of the symbol group.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the unique id of a symbol group.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the title of the symbol group.</summary>
        public Property<string> Title => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SymbolDragSize.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolDragSizeModel")]
    public sealed class SymbolDragSizeModel : JsObject
    {
        /// <summary>Sets the drag height of the symbols.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the drag width of the symbols.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Defines the size and description of a symbol.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolInfo")]
    public sealed class SymbolInfoObject : JsObject
    {
        /// <summary>Define the text to be displayed and how that is to be handled.</summary>
        public SymbolDescription Description => LiveObject<SymbolDescription>(optional: true, nullable: true);

        /// <summary>Defines whether the symbol has to be fit inside the size, that is defined by the symbol palette.</summary>
        public Property<bool> Fit => Property<bool>(optional: true);

        /// <summary>Defines the height of the symbol to be drawn over the palette.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies whether the default tooltip displaying the symbol's ID should be shown for this element in the Symbol Palette.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>Define the template of the symbol that is to be drawn over the palette.</summary>
        public DiagramElement Template => LiveObject<DiagramElement>(optional: true, nullable: true);

        /// <summary>Define the text to be displayed when mouse hover on the shape.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Defines the width of the symbol to be drawn over the palette.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "MarginModel")]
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

    /// <summary>Interface for a class SymbolPreview.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPreviewModel")]
    public sealed class SymbolPreviewModel : JsObject
    {
        /// <summary>Sets the preview height of the symbols.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the distance to be left between the cursor and symbol.</summary>
        public PointModel Offset => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the preview width of the symbols.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Represents the Tooltip component that displays a piece of information about the target element on mouse hover.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Tooltip")]
    public sealed class Tooltip : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>We can trigger afterClose event when the Tooltip Component gets closed.</summary>
        public Event<TooltipEventArgs> AfterClose => Event<TooltipEventArgs>();

        /// <summary>We can trigger afterOpen event after the Tooltip Component gets opened.</summary>
        public Event<TooltipEventArgs> AfterOpen => Event<TooltipEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>We can set the same or different animation option to Tooltip while it is in open or close state.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>We can trigger beforeClose event before the Tooltip hides from the screen.</summary>
        public Event<TooltipEventArgs> BeforeClose => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeCollision event for every collision fit calculation.</summary>
        public Event<TooltipEventArgs> BeforeCollision => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeOpen event before the Tooltip is displayed over the target element.</summary>
        public Event<TooltipEventArgs> BeforeOpen => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeRender event before the Tooltip and its contents are added to the DOM.</summary>
        public Event<TooltipEventArgs> BeforeRender => Event<TooltipEventArgs>();

        /// <summary>It is used to hide the Tooltip with specific animation effect.</summary>
        public void Close(Arg<FusionSymbolPaletteTooltipAnimationSettings> animation) => Method([animation]);

        /// <summary>It is used to hide the Tooltip with specific animation effect.</summary>
        public void Close() => Method();

        /// <summary>It is used to close the Tooltip after a specified delay in milliseconds.</summary>
        public Property<double> CloseDelay => Property<double>();

        /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
        public Property<string> Container => Property<string>();

        /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
        public HTMLElement ContainerElement => LiveObject<HTMLElement>(name: "container");

        /// <summary>It is used to display the content of Tooltip which can be both string and HTML Elements.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>It is used to customize the Tooltip which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Tooltip element.</summary>
        public Property<string?> CssClass => Property<string?>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>It is used to destroy the Tooltip component.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>It enables or disables the parsing of HTML string content into HTML DOM elements for Tooltip.</summary>
        public Property<bool> EnableHtmlParse => Property<bool>();

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the Tooltip component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Allows additional HTML attributes such as tabindex, title, name, etc.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>It is used to display the Tooltip in an open state until closed by manually.</summary>
        public Property<bool> IsSticky => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>It allows the Tooltip to follow the mouse pointer movement over the specified target element.</summary>
        public Property<bool> MouseTrail => Property<bool>();

        /// <summary>It sets the space between the target and Tooltip element in X axis.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>It sets the space between the target and Tooltip element in Y axis.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
        public void Open(TypedSource<HTMLElement?> element, Arg<FusionSymbolPaletteTooltipAnimationSettings> animation) => Method([(Arg<HTMLElement?>)element, animation]);

        /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
        public void Open(TypedSource<HTMLElement?> element) => Method([(Arg<HTMLElement?>)element]);

        /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
        public void Open() => Method();

        /// <summary>It is used to open the Tooltip after the specified delay in milliseconds.</summary>
        public Property<double> OpenDelay => Property<double>();

        /// <summary>It is used to determine the device mode to display the Tooltip content.</summary>
        public Property<string> OpensOn => Property<string>();

        /// <summary>It is used to set the position of Tooltip element, with respect to Target element.</summary>
        public Property<FusionSymbolPalettePosition> Position => Property<FusionSymbolPalettePosition>();

        /// <summary>It is used to refresh the Tooltip content and its position.</summary>
        public void Refresh(TypedSource<HTMLElement?> target) => Method([(Arg<HTMLElement?>)target]);

        /// <summary>It is used to refresh the Tooltip content and its position.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>It is used to show or hide the tip pointer of Tooltip.</summary>
        public Property<bool> ShowTipPointer => Property<bool>();

        /// <summary>It is used to denote the target selector where the Tooltip need to be displayed.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>It is used to set the position of tip pointer on tooltip.</summary>
        public Property<FusionSymbolPaletteTipPointerPosition> TipPointerPosition => Property<FusionSymbolPaletteTipPointerPosition>();

        /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>It is used to set the collision target element as page viewport (window) or Tooltip element, when using the target.</summary>
        public Property<bool> WindowCollision => Property<bool>();

        /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
        public ReadOnly<HTMLElement> ContainerElementSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class PathAnnotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PathAnnotationModel")]
    public sealed class PathAnnotationModel : JsObject
    {
        /// <summary>Sets the segment alignment of annotation Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
        public Property<FusionSymbolPaletteAnnotationAlignment> Alignment => Property<FusionSymbolPaletteAnnotationAlignment>(optional: true);

        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionSymbolPaletteAnnotationType> AnnotationType => Property<FusionSymbolPaletteAnnotationType>(optional: true);

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionSymbolPaletteAnnotationConstraints> Constraints => Property<FusionSymbolPaletteAnnotationConstraints>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Sets the displacement of an annotation from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Sets the hyperlink of the label html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ id: 'label1', content: 'Default Shape', style: { color: 'red' }, hyperlink: { link: 'https://www.google.com', color : 'blue', textDecoration : 'Overline', content : 'google' } }, {content: 'text', constraints: ~AnnotationConstraints.InheritReadOnly }], }]; let diagram: Diagram = new Diagram({ ...</summary>
        public HyperlinkModel Hyperlink => LiveObject<HyperlinkModel>(optional: true);

        /// <summary>Defines the unique id of the annotation.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the segment offset of annotation.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets the rotate angle of the text.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets or sets the reference mode for annotation rotation.</summary>
        public Property<FusionSymbolPaletteRotationReference> RotationReference => Property<FusionSymbolPaletteRotationReference>(optional: true);

        /// <summary>Enable/Disable the angle based on the connector segment.</summary>
        public Property<bool> SegmentAngle => Property<bool>(optional: true);

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionSymbolPaletteAnnotationTypes> Type => Property<FusionSymbolPaletteAnnotationTypes>(optional: true);

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Defines the visibility of the label.</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);

        /// <summary>Sets the width of the text.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class BezierSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "BezierSettingsModel")]
    public sealed class BezierSettingsModel : JsObject
    {
        /// <summary>Specifies whether to reset the current segment collections in response to a change in the connector's source and target ends.</summary>
        public Property<bool> AllowSegmentsReset => Property<bool>(optional: true);

        /// <summary>Defines the visibility of the control points in the Bezier connector.</summary>
        public Property<FusionSymbolPaletteControlPointsVisibility> ControlPointsVisibility => Property<FusionSymbolPaletteControlPointsVisibility>(optional: true);

        /// <summary>Defines the editing mode of intermediate point of two bezier curve.</summary>
        public Property<FusionSymbolPaletteBezierSegmentEditOrientation> SegmentEditOrientation => Property<FusionSymbolPaletteBezierSegmentEditOrientation>(optional: true);

        /// <summary>Defines the value to maintain the smoothness between the neighboring bezier curves.</summary>
        public Property<FusionSymbolPaletteBezierSmoothness> Smoothness => Property<FusionSymbolPaletteBezierSmoothness>(optional: true);
    }

    /// <summary>Interface for a class SymbolSize.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolSizeModel")]
    public sealed class SymbolSizeModel : JsObject
    {
        /// <summary>Sets the height of the symbols.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the width of the symbols.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ConnectorFixedUserHandle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ConnectorFixedUserHandleModel")]
    public sealed class ConnectorFixedUserHandleModel : JsObject
    {
        /// <summary>Specifies the segment alignment of the fixed user handle Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
        public Property<FusionSymbolPaletteAnnotationAlignment> Alignment => Property<FusionSymbolPaletteAnnotationAlignment>(optional: true);

        /// <summary>Specifies the cornerRadius for fixed user handle container.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Specifies the displacement of an fixed user handle from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>(optional: true);

        /// <summary>Specifies the fill color of the fixed user handle.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Specifies the stroke color of the fixed user handle container.</summary>
        public Property<string> HandleStrokeColor => Property<string>(optional: true);

        /// <summary>Specifies the stroke width of the fixed user handle container.</summary>
        public Property<double> HandleStrokeWidth => Property<double>(optional: true);

        /// <summary>Specifies the height of the fixed user handle.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies the stroke color of the fixed user handle.</summary>
        public Property<string> IconStrokeColor => Property<string>(optional: true);

        /// <summary>Specifies the stroke width of the fixed user handle.</summary>
        public Property<double> IconStrokeWidth => Property<double>(optional: true);

        /// <summary>Specifies the unique id of the fixed user handle.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the position of the connector fixed user handle.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Specifies the space between the fixed user handle and container.</summary>
        public MarginModel Padding => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the shape information for fixed user handle.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Specifies the visibility of the fixed user handle.</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);

        /// <summary>Specifies the width of the fixed user handle.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PathPort.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PathPortModel")]
    public sealed class PathPortModel : JsObject
    {
        /// <summary>Sets the segment alignment of ports Center - Aligns the ports at the center of a connector segment Before - Aligns the ports before a connector segment After - Aligns the ports after a connector segment.</summary>
        public Property<FusionSymbolPaletteAnnotationAlignment> Alignment => Property<FusionSymbolPaletteAnnotationAlignment>(optional: true);

        /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
        public Property<FusionSymbolPalettePortConnectionDirection> ConnectionDirection => Property<FusionSymbolPalettePortConnectionDirection>(optional: true);

        /// <summary>Defines the constraints of port.</summary>
        public Property<FusionSymbolPalettePortConstraints> Constraints => Property<FusionSymbolPalettePortConstraints>(optional: true);

        /// <summary>Sets the displacement of an ports from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the height of the port.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Defines the unique id of the port.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
        public Property<IReadOnlyList<string>> InEdges => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the space that the port has to be moved from its actual position.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the segment offset of port.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
        public Property<IReadOnlyList<string>> OutEdges => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the geometry of the port.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Defines the type of the port shape X - Sets the decorator shape as X Circle - Sets the decorator shape as Circle Square - Sets the decorator shape as Square Custom - Sets the decorator shape as Custom.</summary>
        public Property<FusionSymbolPalettePortShapes> Shape => Property<FusionSymbolPalettePortShapes>(optional: true);

        /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);

        /// <summary>defines the tooltip for the Ports.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
        public Property<FusionSymbolPalettePortVisibility> Visibility => Property<FusionSymbolPalettePortVisibility>(optional: true);

        /// <summary>Sets the width of the port.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Decorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DecoratorModel")]
    public sealed class DecoratorModel : JsObject
    {
        /// <summary>Sets the height of the decorator.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the geometry of the decorator shape.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Defines the position of the decorator with respect to the source/target point of the connector.</summary>
        public PointModel Pivot => LiveObject<PointModel>(optional: true);

        /// <summary>html typescript let connectors: ConnectorModel[] = [{ id: 'connector', type: 'Straight', sourcePoint: { x: 500, y: 100 }, targetPoint: { x: 600, y: 200 }, sourceDecorator: { style: { fill: 'black' }, shape: 'Arrow', pivot: { x: 0, y: 0.5 }}, targetDecorator: { shape: 'Diamond', style: { fill: 'blue' }, pivot: { x: 0, y: 0.5 }} },]; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<FusionSymbolPaletteDecoratorShapes> Shape => Property<FusionSymbolPaletteDecoratorShapes>(optional: true);

        /// <summary>Defines the appearance of the decorator.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);

        /// <summary>Sets the width of the decorator.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Point.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PointModel")]
    public sealed class PointModel : JsObject
    {
        /// <summary>Sets the x-coordinate of a position.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Sets the y-coordinate of a position.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class StrokeStyle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "StrokeStyleModel")]
    public sealed class StrokeStyleModel : JsObject
    {
        /// <summary>Sets the fill color of a shape/path.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets the opacity of a shape/path.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets the stroke color of a shape/path.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<string> StrokeDashArray => Property<string>(optional: true);

        /// <summary>Defines the stroke width of the path/shape.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SymbolPaletteInfo.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPaletteInfoModel")]
    public sealed class SymbolPaletteInfoModel : JsObject
    {
        /// <summary>Define the text to be displayed and how that is to be handled.</summary>
        public SymbolDescription Description => LiveObject<SymbolDescription>(optional: true, nullable: true);

        /// <summary>Defines whether the symbol has to be fit inside the size, that is defined by the symbol palette.</summary>
        public Property<bool> Fit => Property<bool>(optional: true);

        /// <summary>Defines the height of the symbol description.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Define the template of the symbol that is to be drawn over the palette.</summary>
        public DiagramElement Template => LiveObject<DiagramElement>(optional: true, nullable: true);

        /// <summary>Define the text to be displayed when mouse hover on the shape.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Defines the width of the symbol description.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class DiagramTooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DiagramTooltipModel")]
    public sealed class DiagramTooltipModel : JsObject
    {
        /// <summary>Allows to set the same or different animation option for the Tooltip, when it is opened or closed.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Defines the content of the Tooltip.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the content of the Tooltip.</summary>
        public HTMLElement ContentElement => LiveObject<HTMLElement>(name: "content", optional: true);

        /// <summary>Sets the height of the Tooltip.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Sets the height of the Tooltip.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies whether the tooltip remains visible even when the mouse moves away from the target element.</summary>
        public Property<bool> IsSticky => Property<bool>(optional: true);

        /// <summary>Sets how to open the Tooltip.</summary>
        public Property<FusionSymbolPaletteTooltipMode> OpenOn => Property<FusionSymbolPaletteTooltipMode>(optional: true);

        /// <summary>Defines the position of the Tooltip.</summary>
        public Property<FusionSymbolPalettePosition> Position => Property<FusionSymbolPalettePosition>(optional: true);

        /// <summary>Defines the relative mode of the Tooltip Object - sets the tooltip position relative to the node Mouse - sets the tooltip position relative to the mouse.</summary>
        public Property<FusionSymbolPaletteTooltipRelativeMode> RelativeMode => Property<FusionSymbolPaletteTooltipRelativeMode>(optional: true);

        /// <summary>Defines if the Tooltip has tip pointer or not.</summary>
        public Property<bool> ShowTipPointer => Property<bool>(optional: true);

        /// <summary>Sets the width of the Tooltip.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Sets the width of the Tooltip.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Defines the content of the Tooltip.</summary>
        public ReadOnly<HTMLElement?> ContentElementSource => ReadOnly<HTMLElement?>(name: "content", optional: true);
    }

    /// <summary>Container module is used to group related objects.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "GroupableView")]
    public sealed class GroupableView : JsObject
    {
        /// <summary>Gets the size that the element will be rendered.</summary>
        public Size ActualSize => LiveObject<Size>();

        /// <summary>Arranges the container and its children.</summary>
        public Size Arrange(TypedSource<Size> desiredSize) => ReturnedObject<Size>([(Arg<Size>)desiredSize]);

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public Rect Bounds => LiveObject<Rect>();

        /// <summary>Gets/Sets the collection of child elements.</summary>
        public LiveObjects<DiagramElement> Children => LiveObjects<DiagramElement>();

        /// <summary>Sets/Gets the allowed direction for connections to the port.</summary>
        public Property<FusionSymbolPalettePortConnectionDirection> ConnectionDirection => Property<FusionSymbolPalettePortConnectionDirection>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets/Sets the corners of the rectangular bounds.</summary>
        public Corners Corners => LiveObject<Corners>();

        /// <summary>Defines the description of the diagram element.</summary>
        public Property<string> Description => Property<string>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Sets/Gets the mirror image of diagram element in both horizontal and vertical directions FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent.</summary>
        public Property<FusionSymbolPaletteFlipDirection> Flip => Property<FusionSymbolPaletteFlipDirection>();

        /// <summary>Sets/Gets the element that is to be flipped in assigned flip direction along with the node.</summary>
        public Property<FusionSymbolPaletteFlipMode> FlipMode => Property<FusionSymbolPaletteFlipMode>();

        /// <summary>returns whether the container has child elements or not.</summary>
        public MethodResult<bool> HasChildren() => Method<bool>();

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>();

        /// <summary>Sets the unique id of the element.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>check whether the element is rect or not.</summary>
        public Property<bool> IsRectElement => Property<bool>();

        /// <summary>Gets/Set the boolean value for the element.</summary>
        public Property<bool> IsSvgRender => Property<bool>();

        /// <summary>Sets/Gets the margin of the element.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets/Gets the maximum height of the element.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>Sets/Gets the maximum width of the element.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Measures the minimum space that the container requires.</summary>
        public Size Measure(TypedSource<Size> availableSize, Arg<string> id) => ReturnedObject<Size>([(Arg<Size>)availableSize, id]);

        /// <summary>Measures the minimum space that the container requires.</summary>
        public Size Measure(TypedSource<Size> availableSize) => ReturnedObject<Size>([(Arg<Size>)availableSize]);

        /// <summary>Sets/Gets the minimum height of the element.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>Sets/Gets the minimum width of the element.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Sets/Gets the x-coordinate of the element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Sets/Gets the y-coordinate of the element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets/Sets the space between the container and its immediate children.</summary>
        public Thickness Padding => LiveObject<Thickness>();

        /// <summary>Gets the parent id for the element.</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets the rotate angle that is set to the immediate parent of the element.</summary>
        public Property<double> ParentTransform => Property<double>();

        /// <summary>Sets/Gets the reference point of the element html typescript let stackPanel: StackPanel = new StackPanel(); stackPanel.offsetX = 300; stackPanel.offsetY = 200; stackPanel.width = 100; stackPanel.height = 100; stackPanel.style.fill = 'red'; stackPanel.pivot = { x: 0.5, y: 0.5 }; let diagram: Diagram = new Diagram({ ...</summary>
        public PointModel Pivot => LiveObject<PointModel>();

        /// <summary>Sets whether the element has to be aligned with respect to a point/with respect to its immediate parent Point - Diagram elements will be aligned with respect to a point Object - Diagram elements will be aligned with respect to its immediate parent.</summary>
        public Property<FusionSymbolPaletteRelativeMode> RelativeMode => Property<FusionSymbolPaletteRelativeMode>();

        /// <summary>Sets/Gets the rotate angle of the element.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Defines the appearance of the shadow of the element.</summary>
        public ShadowModel Shadow => LiveObject<ShadowModel>();

        /// <summary>Defines the shape of the diagram element.</summary>
        public Property<string> ShapeType => Property<string>();

        /// <summary>Defines whether the element has to be measured or not.</summary>
        public Property<bool> StaticSize => Property<bool>();

        /// <summary>Sets the style of the element.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>();

        /// <summary>Sets whether the element has to be transformed based on its parent or not Self - Sets the transform type as Self Parent - Sets the transform type as Parent.</summary>
        public Property<FusionSymbolPaletteTransform> Transform => Property<FusionSymbolPaletteTransform>();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
    }

    /// <summary>Interface for a class ShapeAnnotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ShapeAnnotationModel")]
    public sealed class ShapeAnnotationModel : JsObject
    {
        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionSymbolPaletteAnnotationType> AnnotationType => Property<FusionSymbolPaletteAnnotationType>(optional: true);

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionSymbolPaletteAnnotationConstraints> Constraints => Property<FusionSymbolPaletteAnnotationConstraints>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Sets the hyperlink of the label html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ id: 'label1', content: 'Default Shape', style: { color: 'red' }, hyperlink: { link: 'https://www.google.com', color : 'blue', textDecoration : 'Overline', content : 'google' } }, {content: 'text', constraints: ~AnnotationConstraints.InheritReadOnly }], }]; let diagram: Diagram = new Diagram({ ...</summary>
        public HyperlinkModel Hyperlink => LiveObject<HyperlinkModel>(optional: true);

        /// <summary>Defines the unique id of the annotation.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the position of the annotation with respect to its parent bounds.</summary>
        public PointModel Offset => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the rotate angle of the text.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets or sets the reference mode for annotation rotation.</summary>
        public Property<FusionSymbolPaletteRotationReference> RotationReference => Property<FusionSymbolPaletteRotationReference>(optional: true);

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionSymbolPaletteAnnotationTypes> Type => Property<FusionSymbolPaletteAnnotationTypes>(optional: true);

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Defines the visibility of the label.</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);

        /// <summary>Sets the width of the text.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class IconShape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IconShapeModel")]
    public sealed class IconShapeModel : JsObject
    {
        /// <summary>Sets the border color of an icon.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Defines the border width of the icon.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Defines the custom content of the icon.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the corner radius of the icon border.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Sets the fill color of an icon.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the height of the icon.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines how the Icon has to be horizontally aligned.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Sets the Path color of an icon.</summary>
        public Property<string> IconColor => Property<string>(optional: true);

        /// <summary>Defines the space that the icon has to be moved from its actual position.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the offset of the icon.</summary>
        public PointModel Offset => LiveObject<PointModel>(optional: true);

        /// <summary>Defines the space that the icon has to be moved from the icon border.</summary>
        public MarginModel Padding => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the geometry of a path.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Defines the shape of the icon.</summary>
        public Property<FusionSymbolPaletteIconShapes> Shape => Property<FusionSymbolPaletteIconShapes>(optional: true);

        /// <summary>Defines how the Icon has to be Vertically aligned.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Defines the width of the icon.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Defines the behavior of the ColumnDefinition of node.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ColumnDefinition")]
    public sealed class ColumnDefinition : JsObject
    {
        /// <summary>returns the width of node.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class ChildContainer.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ChildContainerModel")]
    public sealed class ChildContainerModel : JsObject
    {
        /// <summary>Defines the type of the swimLane orientation.</summary>
        public Property<FusionSymbolPaletteOrientation> Orientation => Property<FusionSymbolPaletteOrientation>(optional: true);

        /// <summary>Defines the type of the container.</summary>
        public Property<FusionSymbolPaletteContainerTypes> Type => Property<FusionSymbolPaletteContainerTypes>(optional: true);
    }

    /// <summary>Interface for a class NodeFixedUserHandle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "NodeFixedUserHandleModel")]
    public sealed class NodeFixedUserHandleModel : JsObject
    {
        /// <summary>Specifies the cornerRadius for fixed user handle container.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Specifies the fill color of the fixed user handle.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Specifies the stroke color of the fixed user handle container.</summary>
        public Property<string> HandleStrokeColor => Property<string>(optional: true);

        /// <summary>Specifies the stroke width of the fixed user handle container.</summary>
        public Property<double> HandleStrokeWidth => Property<double>(optional: true);

        /// <summary>Specifies the height of the fixed user handle.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies the stroke color of the fixed user handle.</summary>
        public Property<string> IconStrokeColor => Property<string>(optional: true);

        /// <summary>Specifies the stroke width of the fixed user handle.</summary>
        public Property<double> IconStrokeWidth => Property<double>(optional: true);

        /// <summary>Specifies the unique id of the fixed user handle.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the space that the fixed user handle has to be moved from its actual position.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the position of the node fixed user handle.</summary>
        public PointModel Offset => LiveObject<PointModel>(optional: true);

        /// <summary>Specifies the space between the fixed user handle and container.</summary>
        public MarginModel Padding => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the shape information for fixed user handle.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Specifies the visibility of the fixed user handle.</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);

        /// <summary>Specifies the width of the fixed user handle.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>A collection of JSON objects where each object represents a layer.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "LayoutInfo")]
    public sealed class LayoutInfo : JsObject
    {
        /// <summary>Defines assistant for the layout.</summary>
        public Property<FusionSymbolPaletteOrientation> Assistants => Property<FusionSymbolPaletteOrientation>();

        /// <summary>Defines the children for the layout.</summary>
        public Property<IReadOnlyList<string>> Children => Property<IReadOnlyList<string>>();

        /// <summary>Defines the routing for the layout.</summary>
        public Property<bool> EnableRouting => Property<bool>();

        /// <summary>Defines the subtree for the layout.</summary>
        public Property<bool> HasSubTree => Property<bool>();

        /// <summary>Defines the level for the layout.</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Defines the offset value.</summary>
        public Property<double> Offset => Property<double>();

        /// <summary>Defines the orientation of the layout.</summary>
        public Property<FusionSymbolPaletteOrientation> Orientation => Property<FusionSymbolPaletteOrientation>();

        /// <summary>Defines the row for the layout.</summary>
        public Property<double> Rows => Property<double>();

        /// <summary>Defines the type for the subtree.</summary>
        public Property<FusionSymbolPaletteSubTreeAlignments> Type => Property<FusionSymbolPaletteSubTreeAlignments>();
    }

    /// <summary>Interface for a class PointPort.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PointPortModel")]
    public sealed class PointPortModel : JsObject
    {
        /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
        public Property<FusionSymbolPalettePortConnectionDirection> ConnectionDirection => Property<FusionSymbolPalettePortConnectionDirection>(optional: true);

        /// <summary>Defines the constraints of port.</summary>
        public Property<FusionSymbolPalettePortConstraints> Constraints => Property<FusionSymbolPalettePortConstraints>(optional: true);

        /// <summary>Sets the height of the port.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>(optional: true);

        /// <summary>Defines the unique id of the port.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
        public Property<IReadOnlyList<string>> InEdges => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the space that the port has to be moved from its actual position.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the position of the port with respect to the boundaries of nodes/connector.</summary>
        public PointModel Offset => LiveObject<PointModel>(optional: true);

        /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
        public Property<IReadOnlyList<string>> OutEdges => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the geometry of the port.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Defines the type of the port shape X - Sets the decorator shape as X Circle - Sets the decorator shape as Circle Square - Sets the decorator shape as Square Custom - Sets the decorator shape as Custom.</summary>
        public Property<FusionSymbolPalettePortShapes> Shape => Property<FusionSymbolPalettePortShapes>(optional: true);

        /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);

        /// <summary>defines the tooltip for the Ports.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>(optional: true);

        /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
        public Property<FusionSymbolPalettePortVisibility> Visibility => Property<FusionSymbolPalettePortVisibility>(optional: true);

        /// <summary>Sets the width of the port.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Defines the behavior of the RowDefinition of node.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "RowDefinition")]
    public sealed class RowDefinition : JsObject
    {
        /// <summary>returns the height of node.</summary>
        public Property<double> Height => Property<double>();
    }

    /// <summary>Interface for a class Shadow.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ShadowModel")]
    public sealed class ShadowModel : JsObject
    {
        /// <summary>Defines the angle of Shadow.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Defines the color of Shadow.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the distance of Shadow.</summary>
        public Property<double> Distance => Property<double>(optional: true);

        /// <summary>Defines the opacity of Shadow.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate.margin")]
    public sealed class NodeTemplateArgsMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate.pivot")]
    public sealed class NodeTemplateArgsPivot : JsObject
    {
        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate.shape")]
    public sealed class NodeTemplateArgsShape : JsObject
    {
        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate.wrapper")]
    public sealed class NodeTemplateArgsWrapper : JsObject
    {
        /// <summary>Gets actualSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsWrapperActualSize ActualSize => LiveObject<NodeTemplateArgsWrapperActualSize>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();
    }

    /// <summary>Defines the textual description of a symbol.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolDescription")]
    public sealed class SymbolDescription : JsObject
    {
        /// <summary>Enables/disables the bold style of text.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Sets the font color of a text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets the fill color of a shape/path.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets the font type of a text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size of a text.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Enables/disables the italic style of text.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Sets/Gets the margin of the element The margin top and bottom alone works for the symbol description.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines how to handle the text when its size exceeds the given symbol size Wrap - Wraps the text to next line, when it exceeds its bounds Ellipsis - It truncates the overflown text and represents the clipping with an ellipsis Clip - It clips the overflow text.</summary>
        public Property<FusionSymbolPaletteTextOverflow> Overflow => Property<FusionSymbolPaletteTextOverflow>(optional: true);

        /// <summary>Defines the symbol description.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines how the text should be decorated.</summary>
        public Property<FusionSymbolPaletteTextDecoration> TextDecoration => Property<FusionSymbolPaletteTextDecoration>(optional: true);

        /// <summary>Defines how to wrap the text WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
        public Property<FusionSymbolPaletteTextWrap> Wrap => Property<FusionSymbolPaletteTextWrap>(optional: true);
    }

    /// <summary>DiagramElement module defines the basic unit of diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DiagramElement")]
    public sealed class DiagramElement : JsObject
    {
        /// <summary>Gets the size that the element will be rendered.</summary>
        public Size ActualSize => LiveObject<Size>();

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public Rect Bounds => LiveObject<Rect>();

        /// <summary>Sets/Gets the allowed direction for connections to the port.</summary>
        public Property<FusionSymbolPalettePortConnectionDirection> ConnectionDirection => Property<FusionSymbolPalettePortConnectionDirection>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets/Sets the corners of the rectangular bounds.</summary>
        public Corners Corners => LiveObject<Corners>();

        /// <summary>Defines the description of the diagram element.</summary>
        public Property<string> Description => Property<string>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Sets/Gets the mirror image of diagram element in both horizontal and vertical directions FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent.</summary>
        public Property<FusionSymbolPaletteFlipDirection> Flip => Property<FusionSymbolPaletteFlipDirection>();

        /// <summary>Sets/Gets the element that is to be flipped in assigned flip direction along with the node.</summary>
        public Property<FusionSymbolPaletteFlipMode> FlipMode => Property<FusionSymbolPaletteFlipMode>();

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteHorizontalAlignment> HorizontalAlignment => Property<FusionSymbolPaletteHorizontalAlignment>();

        /// <summary>Sets the unique id of the element.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>check whether the element is rect or not.</summary>
        public Property<bool> IsRectElement => Property<bool>();

        /// <summary>Gets/Set the boolean value for the element.</summary>
        public Property<bool> IsSvgRender => Property<bool>();

        /// <summary>Sets/Gets the margin of the element.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets/Gets the maximum height of the element.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>Sets/Gets the maximum width of the element.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Sets/Gets the minimum height of the element.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>Sets/Gets the minimum width of the element.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Sets/Gets the x-coordinate of the element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Sets/Gets the y-coordinate of the element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets the parent id for the element.</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets the rotate angle that is set to the immediate parent of the element.</summary>
        public Property<double> ParentTransform => Property<double>();

        /// <summary>Sets/Gets the reference point of the element html typescript let stackPanel: StackPanel = new StackPanel(); stackPanel.offsetX = 300; stackPanel.offsetY = 200; stackPanel.width = 100; stackPanel.height = 100; stackPanel.style.fill = 'red'; stackPanel.pivot = { x: 0.5, y: 0.5 }; let diagram: Diagram = new Diagram({ ...</summary>
        public PointModel Pivot => LiveObject<PointModel>();

        /// <summary>Sets whether the element has to be aligned with respect to a point/with respect to its immediate parent Point - Diagram elements will be aligned with respect to a point Object - Diagram elements will be aligned with respect to its immediate parent.</summary>
        public Property<FusionSymbolPaletteRelativeMode> RelativeMode => Property<FusionSymbolPaletteRelativeMode>();

        /// <summary>Sets/Gets the rotate angle of the element.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Defines the appearance of the shadow of the element.</summary>
        public ShadowModel Shadow => LiveObject<ShadowModel>();

        /// <summary>Defines the shape of the diagram element.</summary>
        public Property<string> ShapeType => Property<string>();

        /// <summary>Defines whether the element has to be measured or not.</summary>
        public Property<bool> StaticSize => Property<bool>();

        /// <summary>Sets the style of the element.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>();

        /// <summary>Sets whether the element has to be transformed based on its parent or not Self - Sets the transform type as Self Parent - Sets the transform type as Parent.</summary>
        public Property<FusionSymbolPaletteTransform> Transform => Property<FusionSymbolPaletteTransform>();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionSymbolPaletteVerticalAlignment> VerticalAlignment => Property<FusionSymbolPaletteVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
    }

    /// <summary>Interface for Tooltip event arguments.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipEventArgs")]
    public sealed class TooltipEventArgs : JsObject
    {
        /// <summary>It illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>It is used to denote the Collided Tooltip position.</summary>
        public Property<string> CollidedPosition => Property<string>(optional: true);

        /// <summary>It is used to denote the Tooltip element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>It is used to specify the current event object.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>It is used to denote the type of the triggered event.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>It is used to denote the Tooltip element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Animation settings to be applied on the Tooltip, when it is closed.</summary>
        public TooltipAnimationSettings Close => LiveObject<TooltipAnimationSettings>(optional: true);

        /// <summary>Animation settings to be applied on the Tooltip, while it is being shown over the target.</summary>
        public TooltipAnimationSettings Open => LiveObject<TooltipAnimationSettings>(optional: true);
    }

    /// <summary>Interface for a class Hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "HyperlinkModel")]
    public sealed class HyperlinkModel : JsObject
    {
        /// <summary>Sets the fill color of the hyperlink.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the content for hyperlink.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Allows the user to open the hyperlink in the new tab, current tab or new window.</summary>
        public Property<FusionSymbolPaletteLinkTarget> HyperlinkOpenState => Property<FusionSymbolPaletteLinkTarget>(optional: true);

        /// <summary>Defines the link for hyperlink.</summary>
        public Property<string> Link => Property<string>(optional: true);

        /// <summary>Defines how the link should be decorated.</summary>
        public Property<FusionSymbolPaletteTextDecoration> TextDecoration => Property<FusionSymbolPaletteTextDecoration>(optional: true);
    }

    /// <summary>Interface for a class TextStyle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "TextStyleModel")]
    public sealed class TextStyleModel : JsObject
    {
        /// <summary>Enables/disables the bold style of text.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Sets the font color of a text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets the fill color of a shape/path.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets the font type of a text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size of a text.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Enables/disables the italic style of text.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Sets the opacity of a shape/path.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets the stroke color of a shape/path.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<string> StrokeDashArray => Property<string>(optional: true);

        /// <summary>Defines the stroke width of the path/shape.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);

        /// <summary>Defines how the text should be aligned within its bounds Left - Aligns the text at the left of the text bounds Right - Aligns the text at the right of the text bounds Center - Aligns the text at the center of the text bounds Justify - Aligns the text in a justified manner.</summary>
        public Property<FusionSymbolPaletteTextAlign> TextAlign => Property<FusionSymbolPaletteTextAlign>(optional: true);

        /// <summary>Defines how the text should be decorated.</summary>
        public Property<FusionSymbolPaletteTextDecoration> TextDecoration => Property<FusionSymbolPaletteTextDecoration>(optional: true);

        /// <summary>Defines how to handle the text when it exceeds the given size.</summary>
        public Property<FusionSymbolPaletteTextOverflow> TextOverflow => Property<FusionSymbolPaletteTextOverflow>(optional: true);

        /// <summary>Defines how the text should be wrapped, when the text size exceeds some specific bounds WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
        public Property<FusionSymbolPaletteTextWrap> TextWrapping => Property<FusionSymbolPaletteTextWrap>(optional: true);

        /// <summary>Defines how the white space and new line characters have to be handled PreserveAll - Preserves all empty spaces and empty lines CollapseSpace - Collapses the consequent spaces into one CollapseAll - Collapses all consequent empty spaces and empty lines.</summary>
        public Property<FusionSymbolPaletteWhiteSpace> WhiteSpace => Property<FusionSymbolPaletteWhiteSpace>(optional: true);
    }

    /// <summary>Interface for a class ShapeStyle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ShapeStyleModel")]
    public sealed class ShapeStyleModel : JsObject
    {
        /// <summary>Sets the fill color of a shape/path.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets the opacity of a shape/path.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets the stroke color of a shape/path.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<string> StrokeDashArray => Property<string>(optional: true);

        /// <summary>Defines the stroke width of the path/shape.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);
    }

    /// <summary>Size defines and processes the size(width/height) of the objects.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Sets the height of an object.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the width of an object.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Rect defines and processes rectangular regions.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Rect")]
    public sealed class Rect : JsObject
    {
        /// <summary>Sets the height of a rectangular region.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the width of a rectangular region.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Sets the x-coordinate of the starting point of a rectangular region.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Sets the y-coordinate of the starting point of a rectangular region.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class corners.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Corners")]
    public sealed class Corners : JsObject
    {
        /// <summary>returns bottom position of canvas corner.</summary>
        public Property<double> Bottom => Property<double>();

        /// <summary>returns the bottom center point of canvas corner.</summary>
        public PointModel BottomCenter => LiveObject<PointModel>();

        /// <summary>returns the bottom left point of canvas corner.</summary>
        public PointModel BottomLeft => LiveObject<PointModel>();

        /// <summary>returns the bottom right point of canvas corner.</summary>
        public PointModel BottomRight => LiveObject<PointModel>();

        /// <summary>returns the center point of canvas corner.</summary>
        public PointModel Center => LiveObject<PointModel>();

        /// <summary>returns height of canvas.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>returns left position of canvas corner.</summary>
        public Property<double> Left => Property<double>();

        /// <summary>returns the middle left point of canvas corner.</summary>
        public PointModel MiddleLeft => LiveObject<PointModel>();

        /// <summary>returns the middle left point of canvas corner.</summary>
        public PointModel MiddleRight => LiveObject<PointModel>();

        /// <summary>returns right position of canvas corner.</summary>
        public Property<double> Right => Property<double>();

        /// <summary>returns top position of canvas corner.</summary>
        public Property<double> Top => Property<double>();

        /// <summary>returns the top center point of canvas corner.</summary>
        public PointModel TopCenter => LiveObject<PointModel>();

        /// <summary>returns the top left point of canvas corner.</summary>
        public PointModel TopLeft => LiveObject<PointModel>();

        /// <summary>returns the top right point of canvas corner.</summary>
        public PointModel TopRight => LiveObject<PointModel>();

        /// <summary>returns width of canvas.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Layout Model module defines the styles and types to arrange objects in containers.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Thickness")]
    public sealed class Thickness : JsObject
    {
        /// <summary>Sets the bottom value of the thickness.</summary>
        public Property<double> Bottom => Property<double>();

        /// <summary>Sets the left value of the thickness.</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Sets the right value of the thickness.</summary>
        public Property<double> Right => Property<double>();

        /// <summary>Sets the top value of the thickness.</summary>
        public Property<double> Top => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as SymbolPalette.nodeTemplate.wrapper.actualSize.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SymbolPalette.nodeTemplate.wrapper.actualSize")]
    public sealed class NodeTemplateArgsWrapperActualSize : JsObject
    {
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

    /// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
    public sealed class TooltipAnimationSettings : JsObject
    {
        /// <summary>It is used to denote the delay value in milliseconds and indicating the waiting time before animation begins.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>It is used to denote the duration of the animation that is completed per animation cycle.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>It is used to apply the Animation effect on the Tooltip, during open and close actions.</summary>
        public Property<FusionSymbolPaletteEffect> Effect => Property<FusionSymbolPaletteEffect>(optional: true);
    }
}

/// <summary>Interface for a class Animation.</summary>
[Mirrors("@syncfusion/ej2-popups", "AnimationModel")]
public sealed class FusionSymbolPaletteAnimationModel
{
    /// <summary>Animation settings to be applied on the Tooltip, when it is closed.</summary>
    [JsonPropertyName("close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTooltipAnimationSettings? Close { get; init; }

    /// <summary>Animation settings to be applied on the Tooltip, while it is being shown over the target.</summary>
    [JsonPropertyName("open")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTooltipAnimationSettings? Open { get; init; }
}

/// <summary>Interface for a class BezierSettings.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "BezierSettingsModel")]
public sealed class FusionSymbolPaletteBezierSettingsModel
{
    /// <summary>Specifies whether to reset the current segment collections in response to a change in the connector's source and target ends.</summary>
    [JsonPropertyName("allowSegmentsReset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowSegmentsReset { get; init; }

    /// <summary>Defines the visibility of the control points in the Bezier connector.</summary>
    [JsonPropertyName("controlPointsVisibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteControlPointsVisibility? ControlPointsVisibility { get; init; }

    /// <summary>Defines the editing mode of intermediate point of two bezier curve.</summary>
    [JsonPropertyName("segmentEditOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteBezierSegmentEditOrientation? SegmentEditOrientation { get; init; }

    /// <summary>Defines the value to maintain the smoothness between the neighboring bezier curves.</summary>
    [JsonPropertyName("smoothness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteBezierSmoothness? Smoothness { get; init; }
}

/// <summary>Interface for a class ChildContainer.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ChildContainerModel")]
public sealed class FusionSymbolPaletteChildContainerModel
{
    /// <summary>Defines the type of the swimLane orientation.</summary>
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteOrientation? Orientation { get; init; }

    /// <summary>Defines the type of the container.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteContainerTypes? Type { get; init; }
}

/// <summary>Interface for a class ConnectorFixedUserHandle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ConnectorFixedUserHandleModel")]
public sealed class FusionSymbolPaletteConnectorFixedUserHandleModel
{
    /// <summary>Specifies the segment alignment of the fixed user handle Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteAnnotationAlignment? Alignment { get; init; }

    /// <summary>Specifies the cornerRadius for fixed user handle container.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Specifies the displacement of an fixed user handle from its actual position.</summary>
    [JsonPropertyName("displacement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Displacement { get; init; }

    /// <summary>Specifies the fill color of the fixed user handle.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Specifies the stroke color of the fixed user handle container.</summary>
    [JsonPropertyName("handleStrokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HandleStrokeColor { get; init; }

    /// <summary>Specifies the stroke width of the fixed user handle container.</summary>
    [JsonPropertyName("handleStrokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HandleStrokeWidth { get; init; }

    /// <summary>Specifies the height of the fixed user handle.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies the stroke color of the fixed user handle.</summary>
    [JsonPropertyName("iconStrokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconStrokeColor { get; init; }

    /// <summary>Specifies the stroke width of the fixed user handle.</summary>
    [JsonPropertyName("iconStrokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? IconStrokeWidth { get; init; }

    /// <summary>Specifies the unique id of the fixed user handle.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the position of the connector fixed user handle.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Offset { get; init; }

    /// <summary>Specifies the space between the fixed user handle and container.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Padding { get; init; }

    /// <summary>Specifies the shape information for fixed user handle.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Specifies the visibility of the fixed user handle.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visibility { get; init; }

    /// <summary>Specifies the width of the fixed user handle.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Connector.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ConnectorModel")]
public sealed class FusionSymbolPaletteConnectorModel
{
    /// <summary>Specifies a value indicating whether to overlap the connector over with the source and target node.</summary>
    [JsonPropertyName("allowNodeOverlap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowNodeOverlap { get; init; }

    /// <summary>Sets the bezier settings of editing the segments.</summary>
    [JsonPropertyName("bezierSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteBezierSettingsModel? BezierSettings { get; init; }

    /// <summary>Defines the bridgeSpace of connector.</summary>
    [JsonPropertyName("bridgeSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BridgeSpace { get; init; }

    /// <summary>Sets the connector padding value.</summary>
    [JsonPropertyName("connectionPadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ConnectionPadding { get; init; }

    /// <summary>Sets the distance between source node and connector.</summary>
    [JsonPropertyName("connectorSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ConnectorSpacing { get; init; }

    /// <summary>Defines the constraints of connector None - Interaction of the connectors cannot be done.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteConnectorConstraints? Constraints { get; init; }

    /// <summary>Sets the corner radius of the connector.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Defines the size of a drop symbol.</summary>
    [JsonPropertyName("dragSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolSizeModel? DragSize { get; init; }

    /// <summary>Defines whether the node should be automatically positioned or not.</summary>
    [JsonPropertyName("excludeFromLayout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeFromLayout { get; init; }

    /// <summary>Specifies the collection of the fixed user handle.</summary>
    [JsonPropertyName("fixedUserHandles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSymbolPaletteConnectorFixedUserHandleModel>? FixedUserHandles { get; init; }

    /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
    [JsonPropertyName("flip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteFlipDirection? Flip { get; init; }

    /// <summary>Allows you to flip only the node or along with port and label.</summary>
    [JsonPropertyName("flipMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteFlipMode? FlipMode { get; init; }

    /// <summary>Sets the connector padding value.</summary>
    [JsonPropertyName("hitPadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HitPadding { get; init; }

    /// <summary>Represents the unique id of nodes/connectors.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Sets the maximum segment thumb for the connector.</summary>
    [JsonPropertyName("maxSegmentThumb")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxSegmentThumb { get; init; }

    /// <summary>Defines the behavior of connection ports.</summary>
    [JsonPropertyName("ports")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSymbolPalettePathPortModel>? Ports { get; init; }

    /// <summary>Defines the size of the symbol preview.</summary>
    [JsonPropertyName("previewSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolSizeModel? PreviewSize { get; init; }

    /// <summary>Defines the shape for the connector segmentThumb Rhombus - Sets the segmentThumb shape as Rhombus Square - Sets the segmentThumb shape as Square Rectangle - Sets the segmentThumb shape as Rectangle Ellipse - Sets the segmentThumb shape as Ellipse Arrow - Sets the segmentThumb shape as Arrow Diamond - Sets the segmentThumb shape as Diamond OpenArrow - Sets the segmentThumb shape as OpenArrow Circle - Sets the segmentThumb shape as Circle Fletch - Sets the segmentThumb shape as Fletch OpenFetch - Sets the segmentThumb shape as OpenFetch IndentedArrow - Sets the segmentThumb shape as Indented Arrow OutdentedArrow - Sets the segmentThumb shape as Outdented Arrow DoubleArrow - Sets the segmentThumb shape as DoubleArrow.</summary>
    [JsonPropertyName("segmentThumbShape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSegmentThumbShapes? SegmentThumbShape { get; init; }

    /// <summary>Specifies the size of the segment thumb for individual connector.</summary>
    [JsonPropertyName("segmentThumbSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? SegmentThumbSize { get; init; }

    /// <summary>Defines the source decorator of the connector.</summary>
    [JsonPropertyName("sourceDecorator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDecoratorModel? SourceDecorator { get; init; }

    /// <summary>Sets the source node/connector object of the connector.</summary>
    [JsonPropertyName("sourceID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SourceID { get; init; }

    /// <summary>Sets the source padding of the connector.</summary>
    [JsonPropertyName("sourcePadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? SourcePadding { get; init; }

    /// <summary>Sets the beginning point of the connector.</summary>
    [JsonPropertyName("sourcePoint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? SourcePoint { get; init; }

    /// <summary>Sets the unique id of the source port of the connector.</summary>
    [JsonPropertyName("sourcePortID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SourcePortID { get; init; }

    /// <summary>Defines the appearance of the connection path.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteStrokeStyleModel? Style { get; init; }

    /// <summary>Defines the symbol info of a connector.</summary>
    [JsonPropertyName("symbolInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolPaletteInfoModel? SymbolInfo { get; init; }

    /// <summary>Defines the target decorator of the connector.</summary>
    [JsonPropertyName("targetDecorator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDecoratorModel? TargetDecorator { get; init; }

    /// <summary>Sets the target node/connector object of the connector.</summary>
    [JsonPropertyName("targetID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TargetID { get; init; }

    /// <summary>Sets the target padding of the connector.</summary>
    [JsonPropertyName("targetPadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? TargetPadding { get; init; }

    /// <summary>Sets the end point of the connector.</summary>
    [JsonPropertyName("targetPoint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? TargetPoint { get; init; }

    /// <summary>Sets the unique id of the target port of the connector.</summary>
    [JsonPropertyName("targetPortID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TargetPortID { get; init; }

    /// <summary>defines the tooltip for the connector.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Defines the type of the connector Straight - Sets the segment type as Straight Orthogonal - Sets the segment type as Orthogonal Bezier - Sets the segment type as Bezier.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSegments? Type { get; init; }

    /// <summary>Sets the visibility of the node/connector.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>Defines the visual order of the node/connector in DOM.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Interface for a class Decorator.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "DecoratorModel")]
public sealed class FusionSymbolPaletteDecoratorModel
{
    /// <summary>Sets the height of the decorator.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Defines the geometry of the decorator shape.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Defines the position of the decorator with respect to the source/target point of the connector.</summary>
    [JsonPropertyName("pivot")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Pivot { get; init; }

    /// <summary>html typescript let connectors: ConnectorModel[] = [{ id: 'connector', type: 'Straight', sourcePoint: { x: 500, y: 100 }, targetPoint: { x: 600, y: 200 }, sourceDecorator: { style: { fill: 'black' }, shape: 'Arrow', pivot: { x: 0, y: 0.5 }}, targetDecorator: { shape: 'Diamond', style: { fill: 'blue' }, pivot: { x: 0, y: 0.5 }} },]; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDecoratorShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the decorator.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteShapeStyleModel? Style { get; init; }

    /// <summary>Sets the width of the decorator.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class DiagramTooltip.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "DiagramTooltipModel")]
public sealed class FusionSymbolPaletteDiagramTooltipModel
{
    /// <summary>Allows to set the same or different animation option for the Tooltip, when it is opened or closed.</summary>
    [JsonPropertyName("animation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteAnimationModel? Animation { get; init; }

    /// <summary>Specifies whether the tooltip remains visible even when the mouse moves away from the target element.</summary>
    [JsonPropertyName("isSticky")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSticky { get; init; }

    /// <summary>Sets how to open the Tooltip.</summary>
    [JsonPropertyName("openOn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTooltipMode? OpenOn { get; init; }

    /// <summary>Defines the position of the Tooltip.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePosition? Position { get; init; }

    /// <summary>Defines the relative mode of the Tooltip Object - sets the tooltip position relative to the node Mouse - sets the tooltip position relative to the mouse.</summary>
    [JsonPropertyName("relativeMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTooltipRelativeMode? RelativeMode { get; init; }

    /// <summary>Defines if the Tooltip has tip pointer or not.</summary>
    [JsonPropertyName("showTipPointer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowTipPointer { get; init; }
}

/// <summary>Interface for a class Hyperlink.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "HyperlinkModel")]
public sealed class FusionSymbolPaletteHyperlinkModel
{
    /// <summary>Sets the fill color of the hyperlink.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the content for hyperlink.</summary>
    [JsonPropertyName("content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Content { get; init; }

    /// <summary>Allows the user to open the hyperlink in the new tab, current tab or new window.</summary>
    [JsonPropertyName("hyperlinkOpenState")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteLinkTarget? HyperlinkOpenState { get; init; }

    /// <summary>Defines the link for hyperlink.</summary>
    [JsonPropertyName("link")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Link { get; init; }

    /// <summary>Defines how the link should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextDecoration? TextDecoration { get; init; }
}

/// <summary>Interface for a class IconShape.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IconShapeModel")]
public sealed class FusionSymbolPaletteIconShapeModel
{
    /// <summary>Sets the border color of an icon.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Defines the border width of the icon.</summary>
    [JsonPropertyName("borderWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BorderWidth { get; init; }

    /// <summary>Defines the custom content of the icon.</summary>
    [JsonPropertyName("content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Content { get; init; }

    /// <summary>Defines the corner radius of the icon border.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Sets the fill color of an icon.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Defines the height of the icon.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Defines how the Icon has to be horizontally aligned.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>Sets the Path color of an icon.</summary>
    [JsonPropertyName("iconColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconColor { get; init; }

    /// <summary>Defines the space that the icon has to be moved from its actual position.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Defines the offset of the icon.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Offset { get; init; }

    /// <summary>Defines the space that the icon has to be moved from the icon border.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Padding { get; init; }

    /// <summary>Defines the geometry of a path.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Defines the shape of the icon.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteIconShapes? Shape { get; init; }

    /// <summary>Defines how the Icon has to be Vertically aligned.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the width of the icon.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Margin.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "MarginModel")]
public sealed class FusionSymbolPaletteMarginModel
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

/// <summary>Interface for a class NodeFixedUserHandle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "NodeFixedUserHandleModel")]
public sealed class FusionSymbolPaletteNodeFixedUserHandleModel
{
    /// <summary>Specifies the cornerRadius for fixed user handle container.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Specifies the fill color of the fixed user handle.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Specifies the stroke color of the fixed user handle container.</summary>
    [JsonPropertyName("handleStrokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HandleStrokeColor { get; init; }

    /// <summary>Specifies the stroke width of the fixed user handle container.</summary>
    [JsonPropertyName("handleStrokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HandleStrokeWidth { get; init; }

    /// <summary>Specifies the height of the fixed user handle.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies the stroke color of the fixed user handle.</summary>
    [JsonPropertyName("iconStrokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconStrokeColor { get; init; }

    /// <summary>Specifies the stroke width of the fixed user handle.</summary>
    [JsonPropertyName("iconStrokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? IconStrokeWidth { get; init; }

    /// <summary>Specifies the unique id of the fixed user handle.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the space that the fixed user handle has to be moved from its actual position.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Specifies the position of the node fixed user handle.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Offset { get; init; }

    /// <summary>Specifies the space between the fixed user handle and container.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Padding { get; init; }

    /// <summary>Specifies the shape information for fixed user handle.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Specifies the visibility of the fixed user handle.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visibility { get; init; }

    /// <summary>Specifies the width of the fixed user handle.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Node.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-diagrams", "NodeModel")]
public sealed class FusionSymbolPaletteNodeModel<TRow>
{
    /// <summary>Sets the background color of the shape.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Sets the border color of the node.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Sets the border width of the node.</summary>
    [JsonPropertyName("borderWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BorderWidth { get; init; }

    /// <summary>Set the branch for the mind map.</summary>
    [JsonPropertyName("branch")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteBranchTypes? Branch { get; init; }

    /// <summary>Defines the children of group element.</summary>
    [JsonPropertyName("children")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Children { get; init; }

    /// <summary>Defines the collapsed state of a node.</summary>
    [JsonPropertyName("collapseIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteIconShapeModel? CollapseIcon { get; init; }

    /// <summary>Used to define a index of column in the grid.</summary>
    [JsonPropertyName("columnIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ColumnIndex { get; init; }

    /// <summary>Merge the column use the property in the grid container.</summary>
    [JsonPropertyName("columnSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColumnSpan { get; init; }

    /// <summary>Enables/Disables certain features of nodes None - Disable all node Constraints Select - Enables node to be selected Drag - Enables node to be Dragged Rotate - Enables node to be Rotate Shadow - Enables node to display shadow PointerEvents - Enables node to provide pointer option Delete - Enables node to delete InConnect - Enables node to provide in connect option OutConnect - Enables node to provide out connect option Individual - Enables node to provide individual resize option Expandable - Enables node to provide Expandable option AllowDrop - Enables node to provide allow to drop option Inherit - Enables node to inherit the interaction option ResizeNorthEast - Enable ResizeNorthEast of the node ResizeEast - Enable ResizeEast of the node ResizeSouthEast - Enable ResizeSouthEast of the node ResizeSouth - Enable ResizeSouthWest of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeSouth - Enable ResizeSouth of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeWest - Enable ResizeWest of the node ResizeNorth - Enable ResizeNorth of the node Resize - Enables the Aspect ratio fo the node AspectRatio - Enables the Aspect ratio fo the node Tooltip - Enables or disables tool tip for the Nodes InheritTooltip - Enables or disables tool tip for the Nodes ReadOnly - Enables the ReadOnly support for Annotation.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteNodeConstraints? Constraints { get; init; }

    /// <summary>Defines the type of the container.</summary>
    [JsonPropertyName("container")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteChildContainerModel? Container { get; init; }

    /// <summary>Sets the data source of the node.</summary>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TRow? Data { get; init; }

    /// <summary>Defines the size of a drop symbol.</summary>
    [JsonPropertyName("dragSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolSizeModel? DragSize { get; init; }

    /// <summary>Defines whether the node should be automatically positioned or not.</summary>
    [JsonPropertyName("excludeFromLayout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeFromLayout { get; init; }

    /// <summary>Defines the expanded state of a node.</summary>
    [JsonPropertyName("expandIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteIconShapeModel? ExpandIcon { get; init; }

    /// <summary>Specifies the collection of the fixed user handle.</summary>
    [JsonPropertyName("fixedUserHandles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSymbolPaletteNodeFixedUserHandleModel>? FixedUserHandles { get; init; }

    /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
    [JsonPropertyName("flip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteFlipDirection? Flip { get; init; }

    /// <summary>Allows you to flip only the node or along with port and label.</summary>
    [JsonPropertyName("flipMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteFlipMode? FlipMode { get; init; }

    /// <summary>Sets the height of the node.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontalAlignment of the node.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>Represents the unique id of nodes/connectors.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines whether the node is expanded or not.</summary>
    [JsonPropertyName("isExpanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsExpanded { get; init; }

    /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Sets the maximum height of the node.</summary>
    [JsonPropertyName("maxHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxHeight { get; init; }

    /// <summary>Sets the maximum width of the node.</summary>
    [JsonPropertyName("maxWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxWidth { get; init; }

    /// <summary>Sets the minimum height of the node.</summary>
    [JsonPropertyName("minHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinHeight { get; init; }

    /// <summary>Sets the minimum width of the node.</summary>
    [JsonPropertyName("minWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinWidth { get; init; }

    /// <summary>Sets the x-coordinate of the position of the node.</summary>
    [JsonPropertyName("offsetX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? OffsetX { get; init; }

    /// <summary>Sets the y-coordinate of the position of the node.</summary>
    [JsonPropertyName("offsetY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? OffsetY { get; init; }

    /// <summary>Defines the space between the group node edges and its children.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Padding { get; init; }

    /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
    [JsonPropertyName("pivot")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Pivot { get; init; }

    /// <summary>Defines the collection of connection points of nodes/connectors.</summary>
    [JsonPropertyName("ports")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSymbolPalettePointPortModel>? Ports { get; init; }

    /// <summary>Defines the size of the symbol preview.</summary>
    [JsonPropertyName("previewSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolSizeModel? PreviewSize { get; init; }

    /// <summary>Sets the rotate angle of the node.</summary>
    [JsonPropertyName("rotateAngle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RotateAngle { get; init; }

    /// <summary>Used to define a index of row in the grid.</summary>
    [JsonPropertyName("rowIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowIndex { get; init; }

    /// <summary>Merge the row use the property in the grid container.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>Defines the shadow of a shape/path.</summary>
    [JsonPropertyName("shadow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteShadowModel? Shadow { get; init; }

    /// <summary>Defines the symbol info of a connector.</summary>
    [JsonPropertyName("symbolInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolPaletteInfoModel? SymbolInfo { get; init; }

    /// <summary>defines the tooltip for the node.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the verticalAlignment of the node.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Sets the visibility of the node/connector.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>Sets the width of the node.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Defines the visual order of the node/connector in DOM.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Interface for a class Palette.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PaletteModel")]
public sealed class FusionSymbolPalettePaletteModel
{
    /// <summary>Sets whether the palette items to be expanded or not.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expanded { get; init; }

    /// <summary>Sets the height of the symbol group.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Defines the content of the symbol group.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Defines the unique id of a symbol group.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines the title of the symbol group.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }
}

/// <summary>Interface for a class PathPort.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PathPortModel")]
public sealed class FusionSymbolPalettePathPortModel
{
    /// <summary>Sets the segment alignment of ports Center - Aligns the ports at the center of a connector segment Before - Aligns the ports before a connector segment After - Aligns the ports after a connector segment.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteAnnotationAlignment? Alignment { get; init; }

    /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
    [JsonPropertyName("connectionDirection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortConnectionDirection? ConnectionDirection { get; init; }

    /// <summary>Defines the constraints of port.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortConstraints? Constraints { get; init; }

    /// <summary>Sets the displacement of an ports from its actual position.</summary>
    [JsonPropertyName("displacement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Displacement { get; init; }

    /// <summary>Sets the height of the port.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>Defines the unique id of the port.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
    [JsonPropertyName("inEdges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? InEdges { get; init; }

    /// <summary>Defines the space that the port has to be moved from its actual position.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Sets the segment offset of port.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Offset { get; init; }

    /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
    [JsonPropertyName("outEdges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? OutEdges { get; init; }

    /// <summary>Defines the geometry of the port.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Defines the type of the port shape X - Sets the decorator shape as X Circle - Sets the decorator shape as Circle Square - Sets the decorator shape as Square Custom - Sets the decorator shape as Custom.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteShapeStyleModel? Style { get; init; }

    /// <summary>defines the tooltip for the Ports.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortVisibility? Visibility { get; init; }

    /// <summary>Sets the width of the port.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Point.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PointModel")]
public sealed class FusionSymbolPalettePointModel
{
    /// <summary>Sets the x-coordinate of a position.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Sets the y-coordinate of a position.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>Interface for a class PointPort.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PointPortModel")]
public sealed class FusionSymbolPalettePointPortModel
{
    /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
    [JsonPropertyName("connectionDirection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortConnectionDirection? ConnectionDirection { get; init; }

    /// <summary>Defines the constraints of port.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortConstraints? Constraints { get; init; }

    /// <summary>Sets the height of the port.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>Defines the unique id of the port.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
    [JsonPropertyName("inEdges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? InEdges { get; init; }

    /// <summary>Defines the space that the port has to be moved from its actual position.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Defines the position of the port with respect to the boundaries of nodes/connector.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePointModel? Offset { get; init; }

    /// <summary>Defines the collection of the objects that are connected to a particular port.</summary>
    [JsonPropertyName("outEdges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? OutEdges { get; init; }

    /// <summary>Defines the geometry of the port.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Defines the type of the port shape X - Sets the decorator shape as X Circle - Sets the decorator shape as Circle Square - Sets the decorator shape as Square Custom - Sets the decorator shape as Custom.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteShapeStyleModel? Style { get; init; }

    /// <summary>defines the tooltip for the Ports.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPalettePortVisibility? Visibility { get; init; }

    /// <summary>Sets the width of the port.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Shadow.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ShadowModel")]
public sealed class FusionSymbolPaletteShadowModel
{
    /// <summary>Defines the angle of Shadow.</summary>
    [JsonPropertyName("angle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Angle { get; init; }

    /// <summary>Defines the color of Shadow.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the distance of Shadow.</summary>
    [JsonPropertyName("distance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Distance { get; init; }

    /// <summary>Defines the opacity of Shadow.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }
}

/// <summary>Interface for a class ShapeStyle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ShapeStyleModel")]
public sealed class FusionSymbolPaletteShapeStyleModel
{
    /// <summary>Sets the fill color of a shape/path.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Sets the opacity of a shape/path.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Sets the stroke color of a shape/path.</summary>
    [JsonPropertyName("strokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeColor { get; init; }

    /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("strokeDashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeDashArray { get; init; }

    /// <summary>Defines the stroke width of the path/shape.</summary>
    [JsonPropertyName("strokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrokeWidth { get; init; }
}

/// <summary>Interface for a class StrokeStyle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "StrokeStyleModel")]
public sealed class FusionSymbolPaletteStrokeStyleModel
{
    /// <summary>Sets the fill color of a shape/path.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Sets the opacity of a shape/path.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Sets the stroke color of a shape/path.</summary>
    [JsonPropertyName("strokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeColor { get; init; }

    /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("strokeDashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeDashArray { get; init; }

    /// <summary>Defines the stroke width of the path/shape.</summary>
    [JsonPropertyName("strokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrokeWidth { get; init; }
}

/// <summary>Defines the textual description of a symbol.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "SymbolDescription")]
public sealed class FusionSymbolPaletteSymbolDescription
{
    /// <summary>Enables/disables the bold style of text.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Sets the font color of a text.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Sets the fill color of a shape/path.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Sets the font type of a text.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Defines the font size of a text.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Enables/disables the italic style of text.</summary>
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    /// <summary>Sets/Gets the margin of the element The margin top and bottom alone works for the symbol description.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteMarginModel? Margin { get; init; }

    /// <summary>Defines how to handle the text when its size exceeds the given symbol size Wrap - Wraps the text to next line, when it exceeds its bounds Ellipsis - It truncates the overflown text and represents the clipping with an ellipsis Clip - It clips the overflow text.</summary>
    [JsonPropertyName("overflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextOverflow? Overflow { get; init; }

    /// <summary>Defines the symbol description.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Defines how the text should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextDecoration? TextDecoration { get; init; }

    /// <summary>Defines how to wrap the text WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
    [JsonPropertyName("wrap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextWrap? Wrap { get; init; }
}

/// <summary>Interface for a class SymbolPaletteInfo.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "SymbolPaletteInfoModel")]
public sealed class FusionSymbolPaletteSymbolPaletteInfoModel
{
    /// <summary>Define the text to be displayed and how that is to be handled.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteSymbolDescription? Description { get; init; }

    /// <summary>Defines whether the symbol has to be fit inside the size, that is defined by the symbol palette.</summary>
    [JsonPropertyName("fit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Fit { get; init; }

    /// <summary>Defines the height of the symbol description.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Define the text to be displayed when mouse hover on the shape.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }

    /// <summary>Defines the width of the symbol description.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class SymbolSize.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "SymbolSizeModel")]
public sealed class FusionSymbolPaletteSymbolSizeModel
{
    /// <summary>Sets the height of the symbols.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the width of the symbols.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class TextStyle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "TextStyleModel")]
public sealed class FusionSymbolPaletteTextStyleModel
{
    /// <summary>Enables/disables the bold style of text.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Sets the font color of a text.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Sets the fill color of a shape/path.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Sets the font type of a text.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Defines the font size of a text.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Enables/disables the italic style of text.</summary>
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    /// <summary>Sets the opacity of a shape/path.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Sets the stroke color of a shape/path.</summary>
    [JsonPropertyName("strokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeColor { get; init; }

    /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("strokeDashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeDashArray { get; init; }

    /// <summary>Defines the stroke width of the path/shape.</summary>
    [JsonPropertyName("strokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrokeWidth { get; init; }

    /// <summary>Defines how the text should be aligned within its bounds Left - Aligns the text at the left of the text bounds Right - Aligns the text at the right of the text bounds Center - Aligns the text at the center of the text bounds Justify - Aligns the text in a justified manner.</summary>
    [JsonPropertyName("textAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextAlign? TextAlign { get; init; }

    /// <summary>Defines how the text should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextDecoration? TextDecoration { get; init; }

    /// <summary>Defines how to handle the text when it exceeds the given size.</summary>
    [JsonPropertyName("textOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextOverflow? TextOverflow { get; init; }

    /// <summary>Defines how the text should be wrapped, when the text size exceeds some specific bounds WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
    [JsonPropertyName("textWrapping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteTextWrap? TextWrapping { get; init; }

    /// <summary>Defines how the white space and new line characters have to be handled PreserveAll - Preserves all empty spaces and empty lines CollapseSpace - Collapses the consequent spaces into one CollapseAll - Collapses all consequent empty spaces and empty lines.</summary>
    [JsonPropertyName("whiteSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteWhiteSpace? WhiteSpace { get; init; }
}

/// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
[Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
public sealed class FusionSymbolPaletteTooltipAnimationSettings
{
    /// <summary>It is used to denote the delay value in milliseconds and indicating the waiting time before animation begins.</summary>
    [JsonPropertyName("delay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Delay { get; init; }

    /// <summary>It is used to denote the duration of the animation that is completed per animation cycle.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>It is used to apply the Animation effect on the Tooltip, during open and close actions.</summary>
    [JsonPropertyName("effect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSymbolPaletteEffect? Effect { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteAnnotationAlignment>))]
public enum FusionSymbolPaletteAnnotationAlignment
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,
}

/// <summary>Enables/Disables the annotation constraints ReadOnly - Enables/Disables the ReadOnly Constraints InheritReadOnly - Enables/Disables the InheritReadOnly Constraints Select -Enables/Disable select support for the annotation Drag - Enables/Disable drag support for the annotation Resize - Enables/Disable resize support for the annotation Rotate - Enables/Disable rotate support for the annotation Interaction - Enables annotation to inherit the interaction option None - Disable all annotation constraints.</summary>
public enum FusionSymbolPaletteAnnotationConstraints
{
    /// <summary>EJ2's 16.</summary>
    Drag = 16,

    /// <summary>EJ2's 4.</summary>
    InheritReadOnly = 4,

    /// <summary>EJ2's 120.</summary>
    Interaction = 120,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 2.</summary>
    ReadOnly = 2,

    /// <summary>EJ2's 32.</summary>
    Resize = 32,

    /// <summary>EJ2's 64.</summary>
    Rotate = 64,

    /// <summary>EJ2's 8.</summary>
    Select = 8,

    /// <summary>EJ2's 128.</summary>
    Tooltip = 128,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteAnnotationType>))]
public enum FusionSymbolPaletteAnnotationType
{
    /// <summary>EJ2's String.</summary>
    [JsonStringEnumMemberName("String")]
    String,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteAnnotationTypes>))]
public enum FusionSymbolPaletteAnnotationTypes
{
    /// <summary>EJ2's Path.</summary>
    [JsonStringEnumMemberName("Path")]
    Path,

    /// <summary>EJ2's Shape.</summary>
    [JsonStringEnumMemberName("Shape")]
    Shape,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteBezierSegmentEditOrientation>))]
public enum FusionSymbolPaletteBezierSegmentEditOrientation
{
    /// <summary>EJ2's BiDirectional.</summary>
    [JsonStringEnumMemberName("BiDirectional")]
    BiDirectional,

    /// <summary>EJ2's FreeForm.</summary>
    [JsonStringEnumMemberName("FreeForm")]
    FreeForm,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
public enum FusionSymbolPaletteBezierSmoothness
{
    /// <summary>EJ2's 6.</summary>
    Default = 6,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 2.</summary>
    SymmetricAngle = 2,

    /// <summary>EJ2's 4.</summary>
    SymmetricDistance = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteBranchTypes>))]
public enum FusionSymbolPaletteBranchTypes
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Root.</summary>
    [JsonStringEnumMemberName("Root")]
    Root,

    /// <summary>EJ2's SubLeft.</summary>
    [JsonStringEnumMemberName("SubLeft")]
    SubLeft,

    /// <summary>EJ2's SubRight.</summary>
    [JsonStringEnumMemberName("SubRight")]
    SubRight,
}

/// <summary>Defines the constraints to enable/disable certain features of connector.</summary>
public enum FusionSymbolPaletteConnectorConstraints
{
    /// <summary>EJ2's 128.</summary>
    AllowDrop = 128,

    /// <summary>EJ2's 512.</summary>
    BridgeObstacle = 512,

    /// <summary>EJ2's 256.</summary>
    Bridging = 256,

    /// <summary>EJ2's 393216.</summary>
    ConnectToNearByElement = 393216,

    /// <summary>EJ2's 131072.</summary>
    ConnectToNearByNode = 131072,

    /// <summary>EJ2's 262144.</summary>
    ConnectToNearByPort = 262144,

    /// <summary>EJ2's 2043454.</summary>
    Default = 2043454,

    /// <summary>EJ2's 4.</summary>
    Delete = 4,

    /// <summary>EJ2's 8.</summary>
    Drag = 8,

    /// <summary>EJ2's 64.</summary>
    DragSegmentThumb = 64,

    /// <summary>EJ2's 16.</summary>
    DragSourceEnd = 16,

    /// <summary>EJ2's 32.</summary>
    DragTargetEnd = 32,

    /// <summary>EJ2's 1024.</summary>
    InheritBridging = 1024,

    /// <summary>EJ2's 65536.</summary>
    InheritLineRouting = 65536,

    /// <summary>EJ2's 524288.</summary>
    InheritSegmentThumbShape = 524288,

    /// <summary>EJ2's 1048576.</summary>
    InheritSegmentThumbSize = 1048576,

    /// <summary>EJ2's 8192.</summary>
    InheritTooltip = 8192,

    /// <summary>EJ2's 4218.</summary>
    Interaction = 4218,

    /// <summary>EJ2's 32768.</summary>
    LineRouting = 32768,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 2048.</summary>
    PointerEvents = 2048,

    /// <summary>EJ2's 16384.</summary>
    ReadOnly = 16384,

    /// <summary>EJ2's 2.</summary>
    Select = 2,

    /// <summary>EJ2's 4096.</summary>
    Tooltip = 4096,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteContainerTypes>))]
public enum FusionSymbolPaletteContainerTypes
{
    /// <summary>EJ2's Canvas.</summary>
    [JsonStringEnumMemberName("Canvas")]
    Canvas,

    /// <summary>EJ2's Grid.</summary>
    [JsonStringEnumMemberName("Grid")]
    Grid,

    /// <summary>EJ2's Stack.</summary>
    [JsonStringEnumMemberName("Stack")]
    Stack,
}

/// <summary>Defines the visibility of the control points in the Bezier connector.</summary>
public enum FusionSymbolPaletteControlPointsVisibility
{
    /// <summary>EJ2's 14.</summary>
    All = 14,

    /// <summary>EJ2's 8.</summary>
    Intermediate = 8,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 2.</summary>
    Source = 2,

    /// <summary>EJ2's 4.</summary>
    Target = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteDecoratorShapes>))]
public enum FusionSymbolPaletteDecoratorShapes
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's DoubleArrow.</summary>
    [JsonStringEnumMemberName("DoubleArrow")]
    DoubleArrow,

    /// <summary>EJ2's Fletch.</summary>
    [JsonStringEnumMemberName("Fletch")]
    Fletch,

    /// <summary>EJ2's IndentedArrow.</summary>
    [JsonStringEnumMemberName("IndentedArrow")]
    IndentedArrow,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's OpenArrow.</summary>
    [JsonStringEnumMemberName("OpenArrow")]
    OpenArrow,

    /// <summary>EJ2's OpenFetch.</summary>
    [JsonStringEnumMemberName("OpenFetch")]
    OpenFetch,

    /// <summary>EJ2's OutdentedArrow.</summary>
    [JsonStringEnumMemberName("OutdentedArrow")]
    OutdentedArrow,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteEffect>))]
public enum FusionSymbolPaletteEffect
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

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteExpandMode>))]
public enum FusionSymbolPaletteExpandMode
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>Defines how the diagram elements have to be flipped with respect to its immediate parent FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent Both - Rotate and Translate the diagram element throughout its immediate parent None - Set the flip Direction as None.</summary>
public enum FusionSymbolPaletteFlipDirection
{
    /// <summary>EJ2's 3.</summary>
    Both = 3,

    /// <summary>EJ2's 1.</summary>
    Horizontal = 1,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 2.</summary>
    Vertical = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteFlipMode>))]
public enum FusionSymbolPaletteFlipMode
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Label.</summary>
    [JsonStringEnumMemberName("Label")]
    Label,

    /// <summary>EJ2's LabelAndLabelText.</summary>
    [JsonStringEnumMemberName("LabelAndLabelText")]
    LabelAndLabelText,

    /// <summary>EJ2's LabelText.</summary>
    [JsonStringEnumMemberName("LabelText")]
    LabelText,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Port.</summary>
    [JsonStringEnumMemberName("Port")]
    Port,

    /// <summary>EJ2's PortAndLabel.</summary>
    [JsonStringEnumMemberName("PortAndLabel")]
    PortAndLabel,

    /// <summary>EJ2's PortAndLabelText.</summary>
    [JsonStringEnumMemberName("PortAndLabelText")]
    PortAndLabelText,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteHorizontalAlignment>))]
public enum FusionSymbolPaletteHorizontalAlignment
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteIconShapes>))]
public enum FusionSymbolPaletteIconShapes
{
    /// <summary>EJ2's ArrowDown.</summary>
    [JsonStringEnumMemberName("ArrowDown")]
    ArrowDown,

    /// <summary>EJ2's ArrowUp.</summary>
    [JsonStringEnumMemberName("ArrowUp")]
    ArrowUp,

    /// <summary>EJ2's Minus.</summary>
    [JsonStringEnumMemberName("Minus")]
    Minus,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Path.</summary>
    [JsonStringEnumMemberName("Path")]
    Path,

    /// <summary>EJ2's Plus.</summary>
    [JsonStringEnumMemberName("Plus")]
    Plus,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteLinkTarget>))]
public enum FusionSymbolPaletteLinkTarget
{
    /// <summary>EJ2's CurrentTab.</summary>
    [JsonStringEnumMemberName("CurrentTab")]
    CurrentTab,

    /// <summary>EJ2's NewTab.</summary>
    [JsonStringEnumMemberName("NewTab")]
    NewTab,

    /// <summary>EJ2's NewWindow.</summary>
    [JsonStringEnumMemberName("NewWindow")]
    NewWindow,
}

/// <summary>Enables/Disables certain features of node None - Disable all node Constraints Select - Enables node to be selected Drag - Enables node to be Dragged Rotate - Enables node to be Rotate Shadow - Enables node to display shadow PointerEvents - Enables node to provide pointer option Delete - Enables node to delete InConnect - Enables node to provide in connect option OutConnect - Enables node to provide out connect option Individual - Enables node to provide individual resize option Expandable - Enables node to provide Expandable option AllowDrop - Enables node to provide allow to drop option Inherit - Enables node to inherit the interaction option ResizeNorthEast - Enable ResizeNorthEast of the node ResizeEast - Enable ResizeEast of the node ResizeSouthEast - Enable ResizeSouthEast of the node ResizeSouth - Enable ResizeSouthWest of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeSouth - Enable ResizeSouth of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeWest - Enable ResizeWest of the node ResizeNorth - Enable ResizeNorth of the node Resize - Enables the Aspect ratio fo the node AspectRatio - Enables the Aspect ratio fo the node Tooltip - Enables or disables tool tip for the Nodes InheritTooltip - Enables or disables tool tip for the Nodes ReadOnly - Enables the ReadOnly support for Annotation Default - Enables all constraints.</summary>
public enum FusionSymbolPaletteNodeConstraints
{
    /// <summary>EJ2's 2048.</summary>
    AllowDrop = 2048,

    /// <summary>EJ2's 33554432.</summary>
    AllowMovingOutsideLane = 33554432,

    /// <summary>EJ2's 1048576.</summary>
    AspectRatio = 1048576,

    /// <summary>EJ2's 5240814.</summary>
    Default = 5240814,

    /// <summary>EJ2's 64.</summary>
    Delete = 64,

    /// <summary>EJ2's 4.</summary>
    Drag = 4,

    /// <summary>EJ2's 1024.</summary>
    Expandable = 1024,

    /// <summary>EJ2's 16777216.</summary>
    HideThumbs = 16777216,

    /// <summary>EJ2's 128.</summary>
    InConnect = 128,

    /// <summary>EJ2's 512.</summary>
    Individual = 512,

    /// <summary>EJ2's 78.</summary>
    Inherit = 78,

    /// <summary>EJ2's 4194304.</summary>
    InheritTooltip = 4194304,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 256.</summary>
    OutConnect = 256,

    /// <summary>EJ2's 32.</summary>
    PointerEvents = 32,

    /// <summary>EJ2's 8388608.</summary>
    ReadOnly = 8388608,

    /// <summary>EJ2's 1044480.</summary>
    Resize = 1044480,

    /// <summary>EJ2's 8192.</summary>
    ResizeEast = 8192,

    /// <summary>EJ2's 524288.</summary>
    ResizeNorth = 524288,

    /// <summary>EJ2's 4096.</summary>
    ResizeNorthEast = 4096,

    /// <summary>EJ2's 262144.</summary>
    ResizeNorthWest = 262144,

    /// <summary>EJ2's 32768.</summary>
    ResizeSouth = 32768,

    /// <summary>EJ2's 16384.</summary>
    ResizeSouthEast = 16384,

    /// <summary>EJ2's 65536.</summary>
    ResizeSouthWest = 65536,

    /// <summary>EJ2's 131072.</summary>
    ResizeWest = 131072,

    /// <summary>EJ2's 8.</summary>
    Rotate = 8,

    /// <summary>EJ2's 2.</summary>
    Select = 2,

    /// <summary>EJ2's 16.</summary>
    Shadow = 16,

    /// <summary>EJ2's 2097152.</summary>
    Tooltip = 2097152,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteOrientation>))]
public enum FusionSymbolPaletteOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPalettePortConnectionDirection>))]
public enum FusionSymbolPalettePortConnectionDirection
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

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

/// <summary>Enables/Disables certain features of port connection.</summary>
public enum FusionSymbolPalettePortConstraints
{
    /// <summary>EJ2's 24.</summary>
    Default = 24,

    /// <summary>EJ2's 2.</summary>
    Drag = 2,

    /// <summary>EJ2's 4.</summary>
    Draw = 4,

    /// <summary>EJ2's 8.</summary>
    InConnect = 8,

    /// <summary>EJ2's 64.</summary>
    InheritTooltip = 64,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 16.</summary>
    OutConnect = 16,

    /// <summary>EJ2's 32.</summary>
    ToolTip = 32,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPalettePortShapes>))]
public enum FusionSymbolPalettePortShapes
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,

    /// <summary>EJ2's X.</summary>
    [JsonStringEnumMemberName("X")]
    X,
}

/// <summary>Constraints to define when a port has to be visible Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node Default - By default the ports will be visible when a node is hovered and being tried to connect.</summary>
public enum FusionSymbolPalettePortVisibility
{
    /// <summary>EJ2's 8.</summary>
    Connect = 8,

    /// <summary>EJ2's 2.</summary>
    Hidden = 2,

    /// <summary>EJ2's 4.</summary>
    Hover = 4,

    /// <summary>EJ2's 1.</summary>
    Visible = 1,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPalettePosition>))]
public enum FusionSymbolPalettePosition
{
    /// <summary>EJ2's BottomCenter.</summary>
    [JsonStringEnumMemberName("BottomCenter")]
    BottomCenter,

    /// <summary>EJ2's BottomLeft.</summary>
    [JsonStringEnumMemberName("BottomLeft")]
    BottomLeft,

    /// <summary>EJ2's BottomRight.</summary>
    [JsonStringEnumMemberName("BottomRight")]
    BottomRight,

    /// <summary>EJ2's LeftBottom.</summary>
    [JsonStringEnumMemberName("LeftBottom")]
    LeftBottom,

    /// <summary>EJ2's LeftCenter.</summary>
    [JsonStringEnumMemberName("LeftCenter")]
    LeftCenter,

    /// <summary>EJ2's LeftTop.</summary>
    [JsonStringEnumMemberName("LeftTop")]
    LeftTop,

    /// <summary>EJ2's RightBottom.</summary>
    [JsonStringEnumMemberName("RightBottom")]
    RightBottom,

    /// <summary>EJ2's RightCenter.</summary>
    [JsonStringEnumMemberName("RightCenter")]
    RightCenter,

    /// <summary>EJ2's RightTop.</summary>
    [JsonStringEnumMemberName("RightTop")]
    RightTop,

    /// <summary>EJ2's TopCenter.</summary>
    [JsonStringEnumMemberName("TopCenter")]
    TopCenter,

    /// <summary>EJ2's TopLeft.</summary>
    [JsonStringEnumMemberName("TopLeft")]
    TopLeft,

    /// <summary>EJ2's TopRight.</summary>
    [JsonStringEnumMemberName("TopRight")]
    TopRight,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteRelativeMode>))]
public enum FusionSymbolPaletteRelativeMode
{
    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteRotationReference>))]
public enum FusionSymbolPaletteRotationReference
{
    /// <summary>EJ2's Page.</summary>
    [JsonStringEnumMemberName("Page")]
    Page,

    /// <summary>EJ2's Parent.</summary>
    [JsonStringEnumMemberName("Parent")]
    Parent,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteSegmentThumbShapes>))]
public enum FusionSymbolPaletteSegmentThumbShapes
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's DoubleArrow.</summary>
    [JsonStringEnumMemberName("DoubleArrow")]
    DoubleArrow,

    /// <summary>EJ2's Ellipse.</summary>
    [JsonStringEnumMemberName("Ellipse")]
    Ellipse,

    /// <summary>EJ2's Fletch.</summary>
    [JsonStringEnumMemberName("Fletch")]
    Fletch,

    /// <summary>EJ2's IndentedArrow.</summary>
    [JsonStringEnumMemberName("IndentedArrow")]
    IndentedArrow,

    /// <summary>EJ2's OpenArrow.</summary>
    [JsonStringEnumMemberName("OpenArrow")]
    OpenArrow,

    /// <summary>EJ2's OpenFetch.</summary>
    [JsonStringEnumMemberName("OpenFetch")]
    OpenFetch,

    /// <summary>EJ2's OutdentedArrow.</summary>
    [JsonStringEnumMemberName("OutdentedArrow")]
    OutdentedArrow,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Rhombus.</summary>
    [JsonStringEnumMemberName("Rhombus")]
    Rhombus,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteSegments>))]
public enum FusionSymbolPaletteSegments
{
    /// <summary>EJ2's Bezier.</summary>
    [JsonStringEnumMemberName("Bezier")]
    Bezier,

    /// <summary>EJ2's Freehand.</summary>
    [JsonStringEnumMemberName("Freehand")]
    Freehand,

    /// <summary>EJ2's Orthogonal.</summary>
    [JsonStringEnumMemberName("Orthogonal")]
    Orthogonal,

    /// <summary>EJ2's Polyline.</summary>
    [JsonStringEnumMemberName("Polyline")]
    Polyline,

    /// <summary>EJ2's Straight.</summary>
    [JsonStringEnumMemberName("Straight")]
    Straight,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteSubTreeAlignments>))]
public enum FusionSymbolPaletteSubTreeAlignments
{
    /// <summary>EJ2's Alternate.</summary>
    [JsonStringEnumMemberName("Alternate")]
    Alternate,

    /// <summary>EJ2's Balanced.</summary>
    [JsonStringEnumMemberName("Balanced")]
    Balanced,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTextAlign>))]
public enum FusionSymbolPaletteTextAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Justify.</summary>
    [JsonStringEnumMemberName("Justify")]
    Justify,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTextDecoration>))]
public enum FusionSymbolPaletteTextDecoration
{
    /// <summary>EJ2's LineThrough.</summary>
    [JsonStringEnumMemberName("LineThrough")]
    LineThrough,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Overline.</summary>
    [JsonStringEnumMemberName("Overline")]
    Overline,

    /// <summary>EJ2's Underline.</summary>
    [JsonStringEnumMemberName("Underline")]
    Underline,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTextOverflow>))]
public enum FusionSymbolPaletteTextOverflow
{
    /// <summary>EJ2's Clip.</summary>
    [JsonStringEnumMemberName("Clip")]
    Clip,

    /// <summary>EJ2's Ellipsis.</summary>
    [JsonStringEnumMemberName("Ellipsis")]
    Ellipsis,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTextWrap>))]
public enum FusionSymbolPaletteTextWrap
{
    /// <summary>EJ2's NoWrap.</summary>
    [JsonStringEnumMemberName("NoWrap")]
    NoWrap,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,

    /// <summary>EJ2's WrapWithOverflow.</summary>
    [JsonStringEnumMemberName("WrapWithOverflow")]
    WrapWithOverflow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTipPointerPosition>))]
public enum FusionSymbolPaletteTipPointerPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's End.</summary>
    [JsonStringEnumMemberName("End")]
    End,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTooltipMode>))]
public enum FusionSymbolPaletteTooltipMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteTooltipRelativeMode>))]
public enum FusionSymbolPaletteTooltipRelativeMode
{
    /// <summary>EJ2's Mouse.</summary>
    [JsonStringEnumMemberName("Mouse")]
    Mouse,

    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,
}

/// <summary>Defines the container/canvas transform Self - Sets the transform type as Self Parent - Sets the transform type as Parent.</summary>
public enum FusionSymbolPaletteTransform
{
    /// <summary>EJ2's 2.</summary>
    Parent = 2,

    /// <summary>EJ2's 1.</summary>
    Self = 1,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteVerticalAlignment>))]
public enum FusionSymbolPaletteVerticalAlignment
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSymbolPaletteWhiteSpace>))]
public enum FusionSymbolPaletteWhiteSpace
{
    /// <summary>EJ2's CollapseAll.</summary>
    [JsonStringEnumMemberName("CollapseAll")]
    CollapseAll,

    /// <summary>EJ2's CollapseSpace.</summary>
    [JsonStringEnumMemberName("CollapseSpace")]
    CollapseSpace,

    /// <summary>EJ2's PreserveAll.</summary>
    [JsonStringEnumMemberName("PreserveAll")]
    PreserveAll,
}
