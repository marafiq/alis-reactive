using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A diagram: EJ2's Diagram, shapes joined by connectors that a person selects, moves, resizes, links and labels.
/// </summary>
[Mirrors("@syncfusion/ej2-diagrams", "Diagram")]
public sealed class FusionDiagram : FusionComponent
{
    /// <summary>Adds the specified diagram object to the specified group node.</summary>
    public void AddChildToGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<FusionDiagramConnectorModel> child) => Method([group, child]);

    /// <summary>Adds the specified diagram object to the specified group node.</summary>
    public void AddChildToGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<FusionDiagramNodeModel<TRow>> child) => Method([group, child]);

    /// <summary>Adds the specified diagram object to the specified group node.</summary>
    public void AddChildToGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<string> child) => Method([group, child]);

    /// <summary>addChildToUmlNode - Add methods, members and attributes into a UML class runtime.</summary>
    public void AddChildToUmlNode<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramUmlClassAttributeModel> child, Arg<FusionDiagramUmlClassChildType> umlChildType) => Method([node, child, umlChildType]);

    /// <summary>addChildToUmlNode - Add methods, members and attributes into a UML class runtime.</summary>
    public void AddChildToUmlNode<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramUmlClassMethodModel> child, Arg<FusionDiagramUmlClassChildType> umlChildType) => Method([node, child, umlChildType]);

    /// <summary>addChildToUmlNode - Add methods, members and attributes into a UML class runtime.</summary>
    public void AddChildToUmlNode<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramUmlEnumerationMemberModel> child, Arg<FusionDiagramUmlClassChildType> umlChildType) => Method([node, child, umlChildType]);

    /// <summary>Adds the given connector to diagram control.</summary>
    public Connector AddConnector(Arg<FusionDiagramConnectorModel> obj) => ReturnedObject<Connector>([obj]);

    /// <summary>Adds constraints at run time.</summary>
    public MethodResult<double> AddConstraints(Arg<double> constraintsType, Arg<double> constraintsValue) => Method<double>([constraintsType, constraintsValue]);

    /// <summary>Adds the given custom change in the diagram control to the track.</summary>
    public void AddCustomHistoryEntry(Arg<FusionDiagramHistoryEntry> entry) => Method([entry]);

    /// <summary>AddElements method allows us to add diagram elements such as nodes and connectors as a collection into the diagram canvas.</summary>
    public void AddElements(Arg<IReadOnlyList<FusionDiagramConnectorModel>> obj) => Method([obj]);

    /// <summary>AddElements method allows us to add diagram elements such as nodes and connectors as a collection into the diagram canvas.</summary>
    public void AddElements<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> obj) => Method([obj]);

    /// <summary>Adds a history entry for a change in the diagram control to the track.</summary>
    public void AddHistoryEntry(Arg<FusionDiagramHistoryEntry> entry, Arg<IReadOnlyList<string>> sourceId) => Method([entry, sourceId]);

    /// <summary>Adds a history entry for a change in the diagram control to the track.</summary>
    public void AddHistoryEntry(Arg<FusionDiagramHistoryEntry> entry) => Method([entry]);

    /// <summary>Dynamically add lanes to a swimlane at runtime.</summary>
    public void AddLanes<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<IReadOnlyList<FusionDiagramLaneModel<TRow>>> lane, Arg<int> index) => Method([node, lane, index]);

    /// <summary>Dynamically add lanes to a swimlane at runtime.</summary>
    public void AddLanes<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<IReadOnlyList<FusionDiagramLaneModel<TRow>>> lane) => Method([node, lane]);

    /// <summary>add the layer into diagram\.</summary>
    public void AddLayer(Arg<FusionDiagramLayerModel> layer) => Method([layer]);

    /// <summary>Adds the specified node to the diagram control.</summary>
    public Node AddNode<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<bool> group) => ReturnedObject<Node>([obj, group]);

    /// <summary>Adds the specified node to the diagram control.</summary>
    public Node AddNode<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj) => ReturnedObject<Node>([obj]);

    /// <summary>Adds the specified node to a lane within a swimlane.</summary>
    public void AddNodeToLane<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<string> swimLane, Arg<string> lane) => Method([node, swimLane, lane]);

    /// <summary>Adds phases to a swimlane at runtime.</summary>
    public void AddPhases<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<IReadOnlyList<FusionDiagramPhaseModel>> phases) => Method([node, phases]);

    /// <summary>Adds ports to a node or connector at runtime.</summary>
    public void AddPorts(Arg<FusionDiagramConnectorModel> obj, Arg<IReadOnlyList<FusionDiagramPathPortModel>> ports) => Method([obj, ports]);

    /// <summary>Adds ports to a node or connector at runtime.</summary>
    public void AddPorts(Arg<FusionDiagramConnectorModel> obj, Arg<IReadOnlyList<FusionDiagramPointPortModel>> ports) => Method([obj, ports]);

    /// <summary>Adds ports to a node or connector at runtime.</summary>
    public void AddPorts<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<IReadOnlyList<FusionDiagramPathPortModel>> ports) => Method([obj, ports]);

    /// <summary>Adds ports to a node or connector at runtime.</summary>
    public void AddPorts<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<IReadOnlyList<FusionDiagramPointPortModel>> ports) => Method([obj, ports]);

    /// <summary>Adds a process into the sub-process.</summary>
    public void AddProcess<TRow>(Arg<FusionDiagramNodeModel<TRow>> process, Arg<string> parentId) => Method([process, parentId]);

    /// <summary>Adds the given annotation to the specified node.</summary>
    public void AddTextAnnotation<TRow>(Arg<FusionDiagramBpmnAnnotationModel> annotation, Arg<FusionDiagramNodeModel<TRow>> node) => Method([annotation, node]);

    /// <summary>Aligns a group of objects with reference to the first object in the group.</summary>
    public void Align(Arg<FusionDiagramAlignmentOptions> option, Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects, Arg<FusionDiagramAlignmentMode> type) => Method([option, objects, type]);

    /// <summary>Aligns a group of objects with reference to the first object in the group.</summary>
    public void Align<TRow>(Arg<FusionDiagramAlignmentOptions> option, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects, Arg<FusionDiagramAlignmentMode> type) => Method([option, objects, type]);

    /// <summary>Aligns a group of objects with reference to the first object in the group.</summary>
    public void Align(Arg<FusionDiagramAlignmentOptions> option, Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects) => Method([option, objects]);

    /// <summary>Aligns a group of objects with reference to the first object in the group.</summary>
    public void Align<TRow>(Arg<FusionDiagramAlignmentOptions> option, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects) => Method([option, objects]);

    /// <summary>Aligns a group of objects with reference to the first object in the group.</summary>
    public void Align(Arg<FusionDiagramAlignmentOptions> option) => Method([option]);

    /// <summary>Customizes the annotation template.</summary>
    public WriteOnly<string> AnnotationTemplate => WriteOnly<string>();

    /// <summary>Customizes the annotation template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<AnnotationTemplateArgs, string> AnnotationTemplateCallback => Callback<AnnotationTemplateArgs, string>(name: "annotationTemplate");

    /// <summary>Defines the background color of the diagram.</summary>
    public Property<string> BackgroundColor => Property<string>();

    /// <summary>Defines the direction of the bridge that is inserted when the segments are intersected Top - Defines the direction of the bridge as Top Bottom - Defines the direction of the bridge as Bottom Left - Sets the bridge direction as left Right - Sets the bridge direction as right.</summary>
    public Property<FusionDiagramBridgeDirection> BridgeDirection => Property<FusionDiagramBridgeDirection>();

    /// <summary>Brings the specified bounds into view within the diagram's viewport.</summary>
    public void BringIntoView(TypedSource<Rect> bound) => Method([(Arg<Rect>)bound]);

    /// <summary>Moves the specified layer forward in the drawing order.</summary>
    public void BringLayerForward(Arg<string> layerName) => Method([layerName]);

    /// <summary>Brings the specified bounds to the center of the viewport.</summary>
    public void BringToCenter(TypedSource<Rect> bound) => Method([(Arg<Rect>)bound]);

    /// <summary>Brings the selected nodes or connectors to the front of the drawing order.</summary>
    public void BringToFront() => Method();

    /// <summary>Mirrors EJ2's canLayout.</summary>
    public Property<bool> CanLayout => Property<bool>();

    /// <summary>Mirrors EJ2's cancelPositionChange.</summary>
    public Property<bool> CancelPositionChange => Property<bool>();

    /// <summary>Clears all nodes and objects in the diagram, effectively resetting the diagram to an empty state.</summary>
    public void Clear() => Method();

    /// <summary>Clears the history of the diagram, removing all the recorded actions from the undo and redo history.</summary>
    public void ClearHistory() => Method();

    /// <summary>Removes all elements from the selection list, clearing the current selection.\.</summary>
    public void ClearSelection() => Method();

    /// <summary>Triggers when a node, connector or diagram is clicked.</summary>
    public Event<IClickEventArgs> Click => Event<IClickEventArgs>();

    /// <summary>Clones a layer along with its objects.\.</summary>
    public void CloneLayer(Arg<string> layerName) => Method([layerName]);

    /// <summary>Triggers when a node/connector is added/removed to/from the diagram.</summary>
    public Event<ICollectionChangeEventArgs> CollectionChange => Event<ICollectionChangeEventArgs>();

    /// <summary>Triggers when a command executed.</summary>
    public Event<ICommandExecuteEventArgs> CommandExecute => Event<ICommandExecuteEventArgs>();

    /// <summary>Defines a set of custom commands and binds them with a set of desired key gestures.</summary>
    public CommandManagerModel CommandManager => LiveObject<CommandManagerModel>();

    /// <summary>Triggers when the connection is changed.</summary>
    public Event<IConnectionChangeEventArgs> ConnectionChange => Event<IConnectionChangeEventArgs>();

    /// <summary>Helps to assign the default properties of connector.</summary>
    public ConnectorModel ConnectorDefaults => LiveObject<ConnectorModel>();

    /// <summary>Defines a collection of objects, used to create link between two points, nodes or ports to represent the relationships between them html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
    public LiveObjects<ConnectorModel> Connectors => LiveObjects<ConnectorModel>();

    /// <summary>Constraints are used to enable/disable certain behaviors of the diagram.</summary>
    public Property<FusionDiagramDiagramConstraints> Constraints => Property<FusionDiagramDiagramConstraints>();

    /// <summary>Triggers before rendering the context menu item.</summary>
    public Event<MenuEventArgs> ContextMenuBeforeItemRender => Event<MenuEventArgs>();

    /// <summary>Triggers when a context menu item is clicked.</summary>
    public Event<MenuEventArgs> ContextMenuClick => Event<MenuEventArgs>();

    /// <summary>Triggers before opening the context menu.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> ContextMenuOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Defines type of menu that appears when you perform right-click operation An object to customize the context menu of diagram html typescript let diagram: Diagram = new Diagram({ ...</summary>
    public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>();

    /// <summary>Copies the selected nodes and connectors from the diagram to the diagram clipboard for copying.</summary>
    public MethodResult<TRow?> Copy<TRow>() => Method<TRow?>();

    /// <summary>A collection of JSON objects where each object represents a custom cursor action.</summary>
    public LiveObjects<CustomCursorActionModel> CustomCursor => LiveObjects<CustomCursorActionModel>();

    /// <summary>Removes the selected nodes and connectors from the diagram and moves them to the diagram clipboard for cutting.</summary>
    public void Cut() => Method();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers after diagram is populated from the external data source.</summary>
    public Event<IDataLoadedEventArgs> DataLoaded => Event<IDataLoadedEventArgs>();

    /// <summary>Configures the data source that is to be bound with diagram.</summary>
    public DataSourceModel DataSourceSettings => LiveObject<DataSourceModel>();

    /// <summary>Destroys the diagram, freeing up its resources.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers during the diagram exporting lifecycle.</summary>
    public Event<IExportingEventArgs> DiagramExporting => Event<IExportingEventArgs>();

    /// <summary>Triggers during the diagram importing lifecycle.</summary>
    public Event<IImportingEventArgs> DiagramImporting => Event<IImportingEventArgs>();

    /// <summary>Represents the diagram settings html typescript let diagram: Diagram = new Diagram({ ...</summary>
    public DiagramSettingsModel DiagramSettings => LiveObject<DiagramSettingsModel>();

    /// <summary>Arranges a group of objects with equal intervals within the group.</summary>
    public void Distribute(Arg<FusionDiagramDistributeOptions> option, Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects) => Method([option, objects]);

    /// <summary>Arranges a group of objects with equal intervals within the group.</summary>
    public void Distribute<TRow>(Arg<FusionDiagramDistributeOptions> option, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects) => Method([option, objects]);

    /// <summary>Arranges a group of objects with equal intervals within the group.</summary>
    public void Distribute(Arg<FusionDiagramDistributeOptions> option) => Method([option]);

    /// <summary>Evenly distributes the ports on the edges of the specified nodes.</summary>
    public void DistributePorts(Arg<IReadOnlyList<string>> nodeIds) => Method([nodeIds]);

    /// <summary>Triggers when a node, connector or diagram model is clicked twice.</summary>
    public Event<IDoubleClickEventArgs> DoubleClick => Event<IDoubleClickEventArgs>();

    /// <summary>Drags the given object (nodes, connectors, or selector) by the specified horizontal and vertical distances.</summary>
    public void Drag(Arg<FusionDiagramConnectorModel> obj, Arg<double> tx, Arg<double> ty) => Method([obj, tx, ty]);

    /// <summary>Drags the given object (nodes, connectors, or selector) by the specified horizontal and vertical distances.</summary>
    public void Drag<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<double> tx, Arg<double> ty) => Method([obj, tx, ty]);

    /// <summary>Drags the given object (nodes, connectors, or selector) by the specified horizontal and vertical distances.</summary>
    public void Drag(TypedSource<SelectorModel> obj, Arg<double> tx, Arg<double> ty) => Method([(Arg<SelectorModel>)obj, tx, ty]);

    /// <summary>Triggers when a symbol is dragged into diagram from symbol palette.</summary>
    public Event<IDragEnterEventArgs> DragEnter => Event<IDragEnterEventArgs>();

    /// <summary>Triggers when a symbol is dragged outside of the diagram.</summary>
    public Event<IDragLeaveEventArgs> DragLeave => Event<IDragLeaveEventArgs>();

    /// <summary>Triggers when a symbol is dragged over diagram.</summary>
    public Event<IDragOverEventArgs> DragOver => Event<IDragOverEventArgs>();

    /// <summary>Moves the source point of the given connector by the specified horizontal and vertical distances.</summary>
    public void DragSourceEnd(Arg<FusionDiagramConnectorModel> obj, Arg<double> tx, Arg<double> ty) => Method([obj, tx, ty]);

    /// <summary>Moves the target point of the given connector by the specified horizontal and vertical distances.</summary>
    public void DragTargetEnd(Arg<FusionDiagramConnectorModel> obj, Arg<double> tx, Arg<double> ty) => Method([obj, tx, ty]);

    /// <summary>Triggers when a symbol is dragged and dropped from symbol palette to drawing area.</summary>
    public Event<IDropEventArgs> Drop => Event<IDropEventArgs>();

    /// <summary>Used to add or remove intermediate segments to the straight connector.</summary>
    public void EditSegment(Arg<FusionDiagramEditSegmentOptions> editOptions) => Method([editOptions]);

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Triggered when an element is drawn using drawing Tool.</summary>
    public Event<IElementDrawEventArgs> ElementDraw => Event<IElementDrawEventArgs>();

    /// <summary>Enables real-time collaborative editing for this diagram.</summary>
    public Property<bool> EnableCollaborativeEditing => Property<bool>();

    /// <summary>Split the connector, when the node is dropped onto it and establish connection with that dropped node.</summary>
    public Property<bool> EnableConnectorSplit => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Closes the grouping of actions that will be undone/restored as a whole.</summary>
    public void EndGroupAction() => Method();

    /// <summary>Triggers when the state of the expand and collapse icon change for a node.</summary>
    public Event<IExpandStateChangeEventArgs> ExpandStateChange => Event<IExpandStateChangeEventArgs>();

    /// <summary>Exports a diagram as a image.</summary>
    public void ExportImage(Arg<string> image, Arg<FusionDiagramExportOptions> options) => Method([image, options]);

    /// <summary>Exports the current diagram to a Visio .vsdx file.</summary>
    public void ExportToVisio(Arg<FusionDiagramVisioExportOptions> options) => MethodAsync([options]);

    /// <summary>Exports the current diagram to a Visio .vsdx file.</summary>
    public void ExportToVisio() => MethodAsync();

    /// <summary>Finds all the objects that are under the given mouse position based on specified criteria.</summary>
    public LiveObjects<IElement> FindObjectsUnderMouse(Arg<FusionDiagramPointModel> position, TypedSource<IElement?> source) => ReturnedObjects<IElement>([position, (Arg<IElement?>)source]);

    /// <summary>Finds all the objects that are under the given mouse position based on specified criteria.</summary>
    public LiveObjects<IElement> FindObjectsUnderMouse(Arg<FusionDiagramPointModel> position) => ReturnedObjects<IElement>([position]);

    /// <summary>Fits the diagram to the page with respect to mode and region.</summary>
    public void FitToPage(Arg<FusionDiagramFitOptions> options) => Method([options]);

    /// <summary>Fits the diagram to the page with respect to mode and region.</summary>
    public void FitToPage() => Method();

    /// <summary>Triggers when a node/connector fixedUserHandle is clicked in the diagram.</summary>
    public Event<FixedUserHandleClickEventArgs> FixedUserHandleClick => Event<FixedUserHandleClickEventArgs>();

    /// <summary>This property allows us to define HTML elements for fixed user handle.</summary>
    public WriteOnly<string> FixedUserHandleTemplate => WriteOnly<string>();

    /// <summary>This property allows us to define HTML elements for fixed user handle. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<FixedUserHandleTemplateArgs, string> FixedUserHandleTemplateCallback => Callback<FixedUserHandleTemplateArgs, string>(name: "fixedUserHandleTemplate");

    /// <summary>Retrieves the active layer.</summary>
    public MethodResult<FusionDiagramLayerModel> GetActiveLayer() => Method<FusionDiagramLayerModel>();

    /// <summary>Helps to return the default properties of connector html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> GetConnectorDefaults => WriteOnly<string>();

    /// <summary>Retrieves the connector object for the given node ID.</summary>
    public MethodResult<FusionDiagramConnectorModel> GetConnectorObject(Arg<string> id) => Method<FusionDiagramConnectorModel>([id]);

    /// <summary>Defines the cursor that corresponds to the given action.</summary>
    public MethodResult<string> GetCursor(Arg<string> action, Arg<bool> active) => Method<string>([action, active]);

    /// <summary>html typescript function getCursor(action: string, active: boolean): string { let cursor: string; if (active &amp;&amp; action === 'Drag') { cursor = '-webkit-grabbing'; } else if (action === 'Drag') { cursor = '-webkit-grab' } return cursor; } let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, }]; let handle: UserHandleModel[] = [ { name: 'handle', margin: { top: 0, bottom: 0, left: 0, right: 0 }, offset: 0, pathData: 'M 376.892,225.284L 371.279,211.95L 376.892,198.617L 350.225,211.95L 376.892,225.284 Z', side: 'Top', horizontalAlignment: 'Center', verticalAlignment: 'Center', pathColor: 'yellow' }]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> GetCustomCursor => WriteOnly<string>();

    /// <summary>Allows to get the custom properties that have to be serialized html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> GetCustomProperty => WriteOnly<string>();

    /// <summary>html typescript function getTool(action: string): ToolBase { let tool: ToolBase; if (action === 'userHandle1') { tool = new CloneTool(diagram.commandHandler, true); } return tool; } class CloneTool extends ToolBase { public mouseDown(args: MouseEventArgs): void { super.mouseDown(args); diagram.copy(); diagram.paste(); } } let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, }]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let handles: UserHandleModel[] = [ { name: 'handle', margin: { top: 0, bottom: 0, left: 0, right: 0 }, offset: 0, pathData: 'M 376.892,225.284L 371.279,211.95L 376.892,198.617L 350.225,211.95L 376.892,225.284 Z', side: 'Top', horizontalAlignment: 'Center', verticalAlignment: 'Center', pathColor: 'yellow' }]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> GetCustomTool => WriteOnly<string>();

    /// <summary>html typescript let connector1: ConnectorModel = { id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 100 },targetPoint: { x: 200, y: 200 }, annotations: [{ 'content': 'label', 'offset': 0, 'alignment': 'Center' }] }; let connector2: ConnectorModel = { id: 'connector2', type: 'Straight', sourcePoint: { x: 400, y: 400 }, targetPoint: { x: 600, y: 600 }, }; let diagram: Diagram; diagram = new Diagram({ width: 1000, height: 1000, connectors: [connector1, connector2], snapSettings: { constraints: SnapConstraints.ShowLines }, getDescription: getAccessibility }); diagram.appendTo('#diagram'); function getAccessibility(obj: ConnectorModel, diagram: Diagram): string { let value: string; if (obj instanceof Connector) { value = 'clicked on Connector'; } else if (obj instanceof TextElement) { value = 'clicked on annotation'; } else if (obj instanceof Decorator) { value = 'clicked on Decorator'; } else { value = undefined; } return value; }.</summary>
    public WriteOnly<string> GetDescription => WriteOnly<string>();

    /// <summary>Returns the diagram action as a string representation.</summary>
    public MethodResult<string> GetDiagramAction(Arg<FusionDiagramDiagramAction> diagramAction) => Method<string>([diagramAction]);

    /// <summary>Retrieves the bounding rectangle that encloses the entire diagram.</summary>
    public Rect GetDiagramBounds() => ReturnedObject<Rect>();

    /// <summary>To get the html diagram content.</summary>
    public MethodResult<string> GetDiagramContent() => Method<string>();

    /// <summary>Serializes a diagram interaction (such as node drag, resize, rotate, or property change) from the IHistoryChangeArgs and passes it to the sample level.</summary>
    public MethodResult<IReadOnlyList<string>> GetDiagramUpdates(TypedSource<IHistoryChangeArgs> args) => Method<IReadOnlyList<string>>([(Arg<IHistoryChangeArgs>)args]);

    /// <summary>Retrieves the history stack values for either undo or redo actions.</summary>
    public MethodResult<IReadOnlyList<FusionDiagramHistoryEntry>> GetHistoryStack(Arg<bool> isUndoStack) => Method<IReadOnlyList<FusionDiagramHistoryEntry>>([isUndoStack]);

    /// <summary>Retrieves the module name associated with the diagram.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Helps to return the default properties of node html typescript let nodes: NodeModel[] = [{ id: 'node1', height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Ellipse' }] } ]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> GetNodeDefaults => WriteOnly<string>();

    /// <summary>Retrieves the node object for the given node ID.</summary>
    public MethodResult<FusionDiagramNodeModel<TRow>> GetNodeObject<TRow>(Arg<string> id) => Method<FusionDiagramNodeModel<TRow>>([id]);

    /// <summary>gets the node or connector having the given name \.</summary>
    public MethodResult<TRow?> GetObject<TRow>(Arg<string> name) => Method<TRow?>([name]);

    /// <summary>Returns the parent id for the node.</summary>
    public MethodResult<string> GetParentId(Arg<string> id) => Method<string>([id]);

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Returns the tool that handles the given action.</summary>
    public ToolBase GetTool(Arg<string> action) => ReturnedObject<ToolBase>([action]);

    /// <summary>Groups the selected nodes and connectors in the diagram.</summary>
    public void Group() => Method();

    /// <summary>Defines the height of the diagram model.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the diagram model.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides the tooltip for the corresponding diagram object.</summary>
    public void HideTooltip(Arg<FusionDiagramConnectorModel> obj) => Method([obj]);

    /// <summary>Hides the tooltip for the corresponding diagram object.</summary>
    public void HideTooltip<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj) => Method([obj]);

    /// <summary>Triggers when a change is reverted or restored(undo/redo).</summary>
    public Event<IHistoryChangeArgs> HistoryChange => Event<IHistoryChangeArgs>();

    /// <summary>Customizes the undo redo functionality.</summary>
    public History HistoryManager => LiveObject<History>();

    /// <summary>Triggers when a custom entry change is reverted or restored(undo/redo).</summary>
    public Event<IBlazorCustomHistoryChangeArgs> HistoryStateChange => Event<IBlazorCustomHistoryChangeArgs>();

    /// <summary>Inserts a newly added element into the database.</summary>
    public MethodResult<TRow?> InsertData<TRow>(TypedSource<Connector?> node) => Method<TRow?>([(Arg<Connector?>)node]);

    /// <summary>Inserts a newly added element into the database.</summary>
    public MethodResult<TRow?> InsertData<TRow>(TypedSource<Node?> node) => Method<TRow?>([(Arg<Node?>)node]);

    /// <summary>Inserts a newly added element into the database.</summary>
    public MethodResult<TRow?> InsertData<TRow>() => Method<TRow?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers when a user is pressing a key.</summary>
    public Event<IKeyEventArgs> KeyDown => Event<IKeyEventArgs>();

    /// <summary>Triggers when a user releases a key.</summary>
    public Event<IKeyEventArgs> KeyUp => Event<IKeyEventArgs>();

    /// <summary>A collection of JSON objects where each object represents a layer.</summary>
    public LiveObjects<LayerModel> Layers => LiveObjects<LayerModel>();

    /// <summary>Layout is used to auto-arrange the nodes in the Diagram area.</summary>
    public LayoutModel Layout => LiveObject<LayoutModel>();

    /// <summary>Triggers when the layout rendering process in the diagram has either started or completed.</summary>
    public Event<ILayoutUpdatedEventArgs> LayoutUpdated => Event<ILayoutUpdatedEventArgs>();

    /// <summary>lineDistributionModule is used to connect the node's without overlapping in automatic layout.</summary>
    public LineDistribution LineDistributionModule => LiveObject<LineDistribution>();

    /// <summary>This event triggers before the diagram load.</summary>
    public Event<ILoadEventArgs> Load => Event<ILoadEventArgs>();

    /// <summary>Converts the given string into a Diagram Control.</summary>
    public MethodResult<TRow?> LoadDiagram<TRow>(Arg<string> data, Arg<bool> isEJ1Data) => Method<TRow?>([data, isEJ1Data]);

    /// <summary>Converts the given string into a Diagram Control.</summary>
    public MethodResult<TRow?> LoadDiagram<TRow>(Arg<string> data) => Method<TRow?>([data]);

    /// <summary>Loads a diagram from a string containing Mermaid syntax.</summary>
    public void LoadDiagramFromMermaid(Arg<string> data) => Method([data]);

    /// <summary>This event triggers after the diagram elements finished loading using loadDiagram method.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>mindMapChartModule is used to arrange the nodes in a mind map like structure.</summary>
    public MindMap MindMapChartModule => LiveObject<MindMap>();

    /// <summary>Defines the diagram rendering mode.</summary>
    public Property<FusionDiagramRenderingMode> Mode => Property<FusionDiagramRenderingMode>();

    /// <summary>Defines the model for the diagram.</summary>
    public UmlSequenceDiagramModel Model => LiveObject<UmlSequenceDiagramModel>();

    /// <summary>Triggered when mouse enters a node/connector.</summary>
    public Event<IMouseEventArgs> MouseEnter => Event<IMouseEventArgs>();

    /// <summary>Triggered when mouse leaves node/connector.</summary>
    public Event<IMouseEventArgs> MouseLeave => Event<IMouseEventArgs>();

    /// <summary>Triggered when mouse hovers a node/connector.</summary>
    public Event<IMouseEventArgs> MouseOver => Event<IMouseEventArgs>();

    /// <summary>Event triggers whenever the user rotate the mouse wheel either upwards or downwards.</summary>
    public Event<IMouseWheelEventArgs> MouseWheel => Event<IMouseWheelEventArgs>();

    /// <summary>Sends the selected nodes or connectors forward in the visual order.</summary>
    public void MoveForward() => Method();

    /// <summary>Moves objects from one layer to another layer within the diagram.</summary>
    public void MoveObjects(Arg<IReadOnlyList<string>> objects, Arg<string> targetLayer) => Method([objects, targetLayer]);

    /// <summary>Moves objects from one layer to another layer within the diagram.</summary>
    public void MoveObjects(Arg<IReadOnlyList<string>> objects) => Method([objects]);

    /// <summary>Moves the node or connector forward within the given layer.</summary>
    public void MoveObjectsUp(Arg<FusionDiagramConnectorModel> node, Arg<FusionDiagramLayerModel> currentLayer) => Method([node, currentLayer]);

    /// <summary>Moves the node or connector forward within the given layer.</summary>
    public void MoveObjectsUp<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramLayerModel> currentLayer) => Method([node, currentLayer]);

    /// <summary>Helps to assign the default properties of nodes.</summary>
    public NodeModel NodeDefaults => LiveObject<NodeModel>();

    /// <summary>Customizes the node template.</summary>
    public WriteOnly<string> NodeTemplate => WriteOnly<string>();

    /// <summary>Customizes the node template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<NodeTemplateArgs, string> NodeTemplateCallback => Callback<NodeTemplateArgs, string>(name: "nodeTemplate");

    /// <summary>Defines the collection of nodes html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let diagram: Diagram = new Diagram({ ...</summary>
    public LiveObjects<NodeModel> Nodes => LiveObjects<NodeModel>();

    /// <summary>Moves the selected objects towards the given direction by a specified distance.</summary>
    public void Nudge(Arg<FusionDiagramNudgeDirection> direction, Arg<double> x, Arg<double> y, Arg<string> type) => Method([direction, x, y, type]);

    /// <summary>Moves the selected objects towards the given direction by a specified distance.</summary>
    public void Nudge(Arg<FusionDiagramNudgeDirection> direction, Arg<double> x, Arg<double> y) => Method([direction, x, y]);

    /// <summary>Moves the selected objects towards the given direction by a specified distance.</summary>
    public void Nudge(Arg<FusionDiagramNudgeDirection> direction, Arg<double> x) => Method([direction, x]);

    /// <summary>Moves the selected objects towards the given direction by a specified distance.</summary>
    public void Nudge(Arg<FusionDiagramNudgeDirection> direction) => Method([direction]);

    /// <summary>Triggers when a mouseDown on the fixed user handle.</summary>
    public Event<FixedUserHandleEventsArgs> OnFixedUserHandleMouseDown => Event<FixedUserHandleEventsArgs>();

    /// <summary>Triggers when a mouseEnter on the fixed user handle.</summary>
    public Event<FixedUserHandleEventsArgs> OnFixedUserHandleMouseEnter => Event<FixedUserHandleEventsArgs>();

    /// <summary>Triggers when a mouseLeave on the fixed user handle.</summary>
    public Event<FixedUserHandleEventsArgs> OnFixedUserHandleMouseLeave => Event<FixedUserHandleEventsArgs>();

    /// <summary>Triggers when a mouseUp on the fixed user handle.</summary>
    public Event<FixedUserHandleEventsArgs> OnFixedUserHandleMouseUp => Event<FixedUserHandleEventsArgs>();

    /// <summary>Triggers when the image node is loaded.</summary>
    public Event<IImageLoadEventArgs> OnImageLoad => Event<IImageLoadEventArgs>();

    /// <summary>Updates the diagram control when the objects are changed by comparing new and old property values.</summary>
    public void OnPropertyChanged(TypedSource<DiagramModel> newProp, TypedSource<DiagramModel> oldProp) => Method([(Arg<DiagramModel>)newProp, (Arg<DiagramModel>)oldProp]);

    /// <summary>Triggers when a mouseDown on the user handle.</summary>
    public Event<UserHandleEventsArgs> OnUserHandleMouseDown => Event<UserHandleEventsArgs>();

    /// <summary>Triggers when a mouseEnter on the user handle.</summary>
    public Event<UserHandleEventsArgs> OnUserHandleMouseEnter => Event<UserHandleEventsArgs>();

    /// <summary>Triggers when a mouseLeave on the user handle.</summary>
    public Event<UserHandleEventsArgs> OnUserHandleMouseLeave => Event<UserHandleEventsArgs>();

    /// <summary>Triggers when a mouseUp on the user handle.</summary>
    public Event<UserHandleEventsArgs> OnUserHandleMouseUp => Event<UserHandleEventsArgs>();

    /// <summary>Page settings enable to customize the appearance, width, and height of the Diagram page.</summary>
    public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

    /// <summary>Pans the diagram control to the given horizontal and vertical offsets.</summary>
    public void Pan(Arg<double> horizontalOffset, Arg<double> verticalOffset, Arg<FusionDiagramPointModel> focusedPoint, Arg<bool> isInteractiveZoomPan) => Method([horizontalOffset, verticalOffset, focusedPoint, isInteractiveZoomPan]);

    /// <summary>Pans the diagram control to the given horizontal and vertical offsets.</summary>
    public void Pan(Arg<double> horizontalOffset, Arg<double> verticalOffset, Arg<FusionDiagramPointModel> focusedPoint) => Method([horizontalOffset, verticalOffset, focusedPoint]);

    /// <summary>Pans the diagram control to the given horizontal and vertical offsets.</summary>
    public void Pan(Arg<double> horizontalOffset, Arg<double> verticalOffset) => Method([horizontalOffset, verticalOffset]);

    /// <summary>Adds the given objects or the objects in the diagram clipboard to the diagram control.</summary>
    public void Paste(Arg<IReadOnlyList<FusionDiagramConnectorModel>> obj) => Method([obj]);

    /// <summary>Adds the given objects or the objects in the diagram clipboard to the diagram control.</summary>
    public void Paste<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> obj) => Method([obj]);

    /// <summary>Adds the given objects or the objects in the diagram clipboard to the diagram control.</summary>
    public void Paste() => Method();

    /// <summary>Triggers while dragging the elements in diagram.</summary>
    public Event<IDraggingEventArgs> PositionChange => Event<IDraggingEventArgs>();

    /// <summary>Prints the diagram.</summary>
    public void Print(Arg<FusionDiagramPrintOptions> options) => Method([options]);

    /// <summary>Prints the native or HTML nodes of the diagram as an image.</summary>
    public void PrintImage(Arg<string> image, Arg<FusionDiagramExportOptions> options) => Method([image, options]);

    /// <summary>Triggers once the node or connector property changed.</summary>
    public Event<IPropertyChangeEventArgs> PropertyChange => Event<IPropertyChangeEventArgs>();

    /// <summary>radialTreeModule is used to arrange the nodes in a radial tree like structure.</summary>
    public RadialTree RadialTreeModule => LiveObject<RadialTree>();

    /// <summary>Reverse an undo action, essentially restoring the state of the component to a previous state after an undo operation has been performed.</summary>
    public void Redo() => Method();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Removes the specified object from the diagram.</summary>
    public void Remove(Arg<FusionDiagramConnectorModel> obj) => Method([obj]);

    /// <summary>Removes the specified object from the diagram.</summary>
    public void Remove<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj) => Method([obj]);

    /// <summary>Removes the specified object from the diagram.</summary>
    public void Remove() => Method();

    /// <summary>Removes the specified diagram object from the specified group node.</summary>
    public void RemoveChildFromGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<FusionDiagramConnectorModel> child) => Method([group, child]);

    /// <summary>Removes the specified diagram object from the specified group node.</summary>
    public void RemoveChildFromGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<FusionDiagramNodeModel<TRow>> child) => Method([group, child]);

    /// <summary>Removes the specified diagram object from the specified group node.</summary>
    public void RemoveChildFromGroup<TRow>(Arg<FusionDiagramNodeModel<TRow>> group, Arg<string> child) => Method([group, child]);

    /// <summary>Remove constraints at run time.</summary>
    public MethodResult<double> RemoveConstraints(Arg<double> constraintsType, Arg<double> constraintsValue) => Method<double>([constraintsType, constraintsValue]);

    /// <summary>Removes the user-deleted element from the existing database.\.</summary>
    public MethodResult<TRow?> RemoveData<TRow>(TypedSource<Connector?> node) => Method<TRow?>([(Arg<Connector?>)node]);

    /// <summary>Removes the user-deleted element from the existing database.\.</summary>
    public MethodResult<TRow?> RemoveData<TRow>(TypedSource<Node?> node) => Method<TRow?>([(Arg<Node?>)node]);

    /// <summary>Removes the user-deleted element from the existing database.\.</summary>
    public MethodResult<TRow?> RemoveData<TRow>() => Method<TRow?>();

    /// <summary>Removes a dynamic lane from a swimlane at runtime.</summary>
    public void RemoveLane<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramLaneModel<TRow>> lane) => Method([node, lane]);

    /// <summary>remove the layer from diagram \.</summary>
    public void RemoveLayer(Arg<string> layerId) => Method([layerId]);

    /// <summary>Removes a phase from a swimlane at runtime.\.</summary>
    public void RemovePhase<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<FusionDiagramPhaseModel> phase) => Method([node, phase]);

    /// <summary>Removes Ports at run time.</summary>
    public void RemovePorts(TypedSource<Connector> obj, Arg<IReadOnlyList<FusionDiagramPathPortModel>> ports) => Method([(Arg<Connector>)obj, ports]);

    /// <summary>Removes Ports at run time.</summary>
    public void RemovePorts(TypedSource<Connector> obj, Arg<IReadOnlyList<FusionDiagramPointPortModel>> ports) => Method([(Arg<Connector>)obj, ports]);

    /// <summary>Removes Ports at run time.</summary>
    public void RemovePorts(TypedSource<Node> obj, Arg<IReadOnlyList<FusionDiagramPathPortModel>> ports) => Method([(Arg<Node>)obj, ports]);

    /// <summary>Removes Ports at run time.</summary>
    public void RemovePorts(TypedSource<Node> obj, Arg<IReadOnlyList<FusionDiagramPointPortModel>> ports) => Method([(Arg<Node>)obj, ports]);

    /// <summary>Removes a process from the BPMN sub-process.</summary>
    public void RemoveProcess(Arg<string> id) => Method([id]);

    /// <summary>Renders the diagram control with nodes and connectors.</summary>
    public void Render() => Method();

    /// <summary>Resets the zoom and scroller offsets to their default values.</summary>
    public void Reset() => Method();

    /// <summary>Resets the segments of the connectors to their default state.</summary>
    public void ResetSegments() => Method();

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(Arg<FusionDiagramConnectorModel> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot, Arg<bool> rotateUsingHandle) => Method<bool>([obj, angle, pivot, rotateUsingHandle]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot, Arg<bool> rotateUsingHandle) => Method<bool>([obj, angle, pivot, rotateUsingHandle]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(TypedSource<SelectorModel> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot, Arg<bool> rotateUsingHandle) => Method<bool>([(Arg<SelectorModel>)obj, angle, pivot, rotateUsingHandle]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(Arg<FusionDiagramConnectorModel> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot) => Method<bool>([obj, angle, pivot]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot) => Method<bool>([obj, angle, pivot]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(TypedSource<SelectorModel> obj, Arg<double> angle, Arg<FusionDiagramPointModel> pivot) => Method<bool>([(Arg<SelectorModel>)obj, angle, pivot]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(Arg<FusionDiagramConnectorModel> obj, Arg<double> angle) => Method<bool>([obj, angle]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<double> angle) => Method<bool>([obj, angle]);

    /// <summary>Rotates the specified nodes, connectors, or selector by the given angle.</summary>
    public MethodResult<bool> Rotate(TypedSource<SelectorModel> obj, Arg<double> angle) => Method<bool>([(Arg<SelectorModel>)obj, angle]);

    /// <summary>Triggers when the diagram elements are rotated.</summary>
    public Event<IRotationEventArgs> RotateChange => Event<IRotationEventArgs>();

    /// <summary>Mirrors EJ2's routedConnectors.</summary>
    public Property<IReadOnlyList<string>> RoutedConnectors => Property<IReadOnlyList<string>>();

    /// <summary>Defines the properties of both horizontal and vertical guides/rulers to measure the diagram area.</summary>
    public RulerSettingsModel RulerSettings => LiveObject<RulerSettingsModel>();

    /// <summary>Scales the specified objects to match the size of the first object in the group.</summary>
    public void SameSize(Arg<FusionDiagramSizingOptions> option, Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects) => Method([option, objects]);

    /// <summary>Scales the specified objects to match the size of the first object in the group.</summary>
    public void SameSize<TRow>(Arg<FusionDiagramSizingOptions> option, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects) => Method([option, objects]);

    /// <summary>Scales the specified objects to match the size of the first object in the group.</summary>
    public void SameSize(Arg<FusionDiagramSizingOptions> option) => Method([option]);

    /// <summary>Serializes the diagram control as a string.</summary>
    public MethodResult<string> SaveDiagram() => Method<string>();

    /// <summary>Exports the current diagram to a string in Mermaid format.</summary>
    public MethodResult<string> SaveDiagramAsMermaid() => Method<string>();

    /// <summary>Use this method to scale one or more objects in the diagram by specifying the horizontal and vertical scaling ratios.</summary>
    public MethodResult<bool> Scale(Arg<FusionDiagramConnectorModel> obj, Arg<double> sx, Arg<double> sy, Arg<FusionDiagramPointModel> pivot) => Method<bool>([obj, sx, sy, pivot]);

    /// <summary>Use this method to scale one or more objects in the diagram by specifying the horizontal and vertical scaling ratios.</summary>
    public MethodResult<bool> Scale<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj, Arg<double> sx, Arg<double> sy, Arg<FusionDiagramPointModel> pivot) => Method<bool>([obj, sx, sy, pivot]);

    /// <summary>Use this method to scale one or more objects in the diagram by specifying the horizontal and vertical scaling ratios.</summary>
    public MethodResult<bool> Scale(TypedSource<SelectorModel> obj, Arg<double> sx, Arg<double> sy, Arg<FusionDiagramPointModel> pivot) => Method<bool>([(Arg<SelectorModel>)obj, sx, sy, pivot]);

    /// <summary>Triggers when the diagram is zoomed or panned.</summary>
    public Event<IScrollChangeEventArgs> ScrollChange => Event<IScrollChangeEventArgs>();

    /// <summary>Defines the current zoom value, zoom factor, scroll status and view port size of the diagram.</summary>
    public ScrollSettingsModel ScrollSettings => LiveObject<ScrollSettingsModel>();

    /// <summary>This event is triggered when we drag the segment thumb of Orthogonal/ Straight /Bezier connector.</summary>
    public Event<ISegmentChangeEventArgs> SegmentChange => Event<ISegmentChangeEventArgs>();

    /// <summary>Triggers when a segment is added/removed to/from the connector.</summary>
    public Event<ISegmentCollectionChangeEventArgs> SegmentCollectionChange => Event<ISegmentCollectionChangeEventArgs>();

    /// <summary>Defines the segmentThumbShape.</summary>
    public Property<FusionDiagramSegmentThumbShapes> SegmentThumbShape => Property<FusionDiagramSegmentThumbShapes>();

    /// <summary>Specifies the size of the segment thumb.</summary>
    public Property<double> SegmentThumbSize => Property<double>();

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select(Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects, Arg<bool> multipleSelection, Arg<IReadOnlyList<FusionDiagramConnectorModel>> oldValue) => Method([objects, multipleSelection, oldValue]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select<TRow>(Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects, Arg<bool> multipleSelection, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> oldValue) => Method([objects, multipleSelection, oldValue]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects, Arg<bool> multipleSelection, Arg<IReadOnlyList<FusionDiagramConnectorModel>> oldValue) => Method([objects, multipleSelection, oldValue]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects, Arg<bool> multipleSelection, Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> oldValue) => Method([objects, multipleSelection, oldValue]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select(Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects, Arg<bool> multipleSelection) => Method([objects, multipleSelection]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects, Arg<bool> multipleSelection) => Method([objects, multipleSelection]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select(Arg<IReadOnlyList<FusionDiagramConnectorModel>> objects) => Method([objects]);

    /// <summary>Select a specified collection of nodes and connectors in the diagram.</summary>
    public void Select<TRow>(Arg<IReadOnlyList<FusionDiagramNodeModel<TRow>>> objects) => Method([objects]);

    /// <summary>Select all objects, including nodes and connectors, in the diagram.</summary>
    public void SelectAll() => Method();

    /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
    public SelectorModel SelectedItems => LiveObject<SelectorModel>();

    /// <summary>Triggers when the selection is changed in diagram.</summary>
    public Event<ISelectionChangeEventArgs> SelectionChange => Event<ISelectionChangeEventArgs>();

    /// <summary>Sends the selected nodes or connectors one step backward in the z-order.\.</summary>
    public void SendBackward() => Method();

    /// <summary>Use this method to change the order of layers in the diagram.</summary>
    public void SendLayerBackward(Arg<string> layerName) => Method([layerName]);

    /// <summary>Use this method to move the currently selected nodes or connectors to the back of the drawing order.</summary>
    public void SendToBack() => Method();

    /// <summary>Defines the serialization settings of diagram.</summary>
    public SerializationSettingsModel SerializationSettings => LiveObject<SerializationSettingsModel>();

    /// <summary>Specify which layer in the diagram should be considered the active layer.</summary>
    public void SetActiveLayer(Arg<string> layerName) => Method([layerName]);

    /// <summary>Applies remote changes received from the collaboration server to the local diagram.</summary>
    public void SetDiagramUpdates(Arg<IReadOnlyList<string>> data) => Method([data]);

    /// <summary>setNodeTemplate helps to customize the content of a node html typescript let getTextElement: Function = (text: string) =&gt; { let textElement: TextElement = new TextElement(); textElement.width = 50; textElement.height = 20; textElement.content = text; return textElement; }; let nodes: NodeModel[] = [{ id: 'node1', height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100 } ]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> SetNodeTemplate => WriteOnly<string>();

    /// <summary>Define a limit on the number of history entries that the diagram's history manager can store.</summary>
    public void SetStackLimit(Arg<double> stackLimit) => Method([stackLimit]);

    /// <summary>Displays a tooltip for the specified diagram object.</summary>
    public void ShowTooltip(Arg<FusionDiagramConnectorModel> obj) => Method([obj]);

    /// <summary>Displays a tooltip for the specified diagram object.</summary>
    public void ShowTooltip<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj) => Method([obj]);

    /// <summary>Triggers when a node is resized.</summary>
    public Event<ISizeChangeEventArgs> SizeChange => Event<ISizeChangeEventArgs>();

    /// <summary>Defines the gridlines and defines how and when the objects have to be snapped html typescript let horizontalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1' }; let verticalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1'}; let diagram: Diagram = new Diagram({ ...</summary>
    public SnapSettingsModel SnapSettings => LiveObject<SnapSettingsModel>();

    /// <summary>Triggers when the connector's source point is changed.</summary>
    public Event<IEndChangeEventArgs> SourcePointChange => Event<IEndChangeEventArgs>();

    /// <summary>Use this method to start a group action, allowing multiple actions to be treated as a single unit during undo/redo operations.</summary>
    public void StartGroupAction() => Method();

    /// <summary>Initiate the editing mode for a specific annotation within a node or connector.</summary>
    public void StartTextEdit(Arg<FusionDiagramConnectorModel> node, Arg<string> id) => Method([node, id]);

    /// <summary>Initiate the editing mode for a specific annotation within a node or connector.</summary>
    public void StartTextEdit<TRow>(Arg<FusionDiagramNodeModel<TRow>> node, Arg<string> id) => Method([node, id]);

    /// <summary>Initiate the editing mode for a specific annotation within a node or connector.</summary>
    public void StartTextEdit(Arg<FusionDiagramConnectorModel> node) => Method([node]);

    /// <summary>Initiate the editing mode for a specific annotation within a node or connector.</summary>
    public void StartTextEdit<TRow>(Arg<FusionDiagramNodeModel<TRow>> node) => Method([node]);

    /// <summary>Initiate the editing mode for a specific annotation within a node or connector.</summary>
    public void StartTextEdit() => Method();

    /// <summary>Triggers when the connector's target point is changed.</summary>
    public Event<IEndChangeEventArgs> TargetPointChange => Event<IEndChangeEventArgs>();

    /// <summary>Triggers when editor got focus at the time of node’s label or text node editing.</summary>
    public Event<ITextEditEventArgs> TextEdit => Event<ITextEditEventArgs>();

    /// <summary>Defines the precedence of the interactive tools.</summary>
    public Property<FusionDiagramDiagramTools> Tool => Property<FusionDiagramDiagramTools>();

    /// <summary>Defines the tooltip that should be shown when the mouse hovers over a node or connector An object that defines the description, appearance and alignments of tooltip.</summary>
    public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>();

    /// <summary>UnGroup the selected nodes and connectors in diagram \.</summary>
    public void UnGroup() => Method();

    /// <summary>Remove a specific object from the current selection in the diagram.</summary>
    public void UnSelect(Arg<FusionDiagramConnectorModel> obj) => Method([obj]);

    /// <summary>Remove a specific object from the current selection in the diagram.</summary>
    public void UnSelect<TRow>(Arg<FusionDiagramNodeModel<TRow>> obj) => Method([obj]);

    /// <summary>Restores the last action that was performed.</summary>
    public void Undo() => Method();

    /// <summary>Updates user-defined element properties in the existing database.</summary>
    public MethodResult<TRow?> UpdateData<TRow>(TypedSource<Connector?> node) => Method<TRow?>([(Arg<Connector?>)node]);

    /// <summary>Updates user-defined element properties in the existing database.</summary>
    public MethodResult<TRow?> UpdateData<TRow>(TypedSource<Node?> node) => Method<TRow?>([(Arg<Node?>)node]);

    /// <summary>Updates user-defined element properties in the existing database.</summary>
    public MethodResult<TRow?> UpdateData<TRow>() => Method<TRow?>();

    /// <summary>Refreshes or re-renders the UML sequence diagram based on the latest model data.</summary>
    public void UpdateFromModel() => Method();

    /// <summary>Mirrors EJ2's updateGradient.</summary>
    public void UpdateGradient<TRow>(Arg<FusionDiagramNodeModel<TRow>> newProp, Arg<FusionDiagramNodeModel<TRow>> oldProp, TypedSource<Node> nodeObj) => Method([newProp, oldProp, (Arg<Node>)nodeObj]);

    /// <summary>Helps to set the undo and redo node selection html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
    public WriteOnly<string> UpdateSelection => WriteOnly<string>();

    /// <summary>Updates the dimensions of the diagram viewport.</summary>
    public void UpdateViewPort() => Method();

    /// <summary>This property represents the template content of a user handle.</summary>
    public WriteOnly<string> UserHandleTemplate => WriteOnly<string>();

    /// <summary>This property represents the template content of a user handle. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<UserHandleTemplateArgs, string> UserHandleTemplateCallback => Callback<UserHandleTemplateArgs, string>(name: "userHandleTemplate");

    /// <summary>Defines the width of the diagram model.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the diagram model.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Scales the diagram control based on the provided zoom factor.</summary>
    public void Zoom(Arg<double> factor, Arg<FusionDiagramPointModel> focusedPoint) => Method([factor, focusedPoint]);

    /// <summary>Scales the diagram control based on the provided zoom factor.</summary>
    public void Zoom(Arg<double> factor) => Method([factor]);

    /// <summary>Scales the diagram control based on the provided options, which include the desired zoom factor, focus point, and zoom type.</summary>
    public void ZoomTo(Arg<FusionDiagramZoomOptions> options) => Method([options]);

    /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
    public ReadOnly<SelectorModel> SelectedItemsSource => ReadOnly<SelectorModel>(name: "selectedItems");

    /// <summary>Connectors are used to create links between nodes.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Connector")]
    public sealed class Connector : JsObject
    {
        /// <summary>Specifies a value indicating whether to overlap the connector over with the source and target node.</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>();

        /// <summary>html typescript let connectors: ConnectorModel[] = [{ id: 'connector', type: 'Straight', sourcePoint: { x: 500, y: 100 }, targetPoint: { x: 600, y: 200 }, annotations: [{ content: 'No', offset: 0, alignment: 'After' }] ]; let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<PathAnnotationModel> Annotations => LiveObjects<PathAnnotationModel>();

        /// <summary>Sets the bezier settings of editing the segments.</summary>
        public BezierSettingsModel BezierSettings => LiveObject<BezierSettingsModel>(nullable: true);

        /// <summary>Defines the bridgeSpace of connector.</summary>
        public Property<double> BridgeSpace => Property<double>();

        /// <summary>Sets the connector padding value.</summary>
        public Property<double> ConnectionPadding => Property<double>();

        /// <summary>Sets the distance between source node and connector.</summary>
        public Property<double> ConnectorSpacing => Property<double>();

        /// <summary>Defines the constraints of connector None - Interaction of the connectors cannot be done.</summary>
        public Property<FusionDiagramConnectorConstraints> Constraints => Property<FusionDiagramConnectorConstraints>();

        /// <summary>Sets the corner radius of the connector.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolSizeModel DragSize => LiveObject<SymbolSizeModel>();

        /// <summary>Defines whether the node should be automatically positioned or not.</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>();

        /// <summary>Specifies the collection of the fixed user handle.</summary>
        public LiveObjects<ConnectorFixedUserHandleModel> FixedUserHandles => LiveObjects<ConnectorFixedUserHandleModel>();

        /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>();

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>();

        /// <summary>Sets the connector padding value.</summary>
        public Property<double> HitPadding => Property<double>();

        /// <summary>Represents the unique id of nodes/connectors.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets the maximum segment thumb for the connector.</summary>
        public Property<double?> MaxSegmentThumb => Property<double?>();

        /// <summary>Defines the behavior of connection ports.</summary>
        public LiveObjects<PathPortModel> Ports => LiveObjects<PathPortModel>();

        /// <summary>Defines the size of the symbol preview.</summary>
        public SymbolSizeModel PreviewSize => LiveObject<SymbolSizeModel>();

        /// <summary>Defines the shape for the connector segmentThumb Rhombus - Sets the segmentThumb shape as Rhombus Square - Sets the segmentThumb shape as Square Rectangle - Sets the segmentThumb shape as Rectangle Ellipse - Sets the segmentThumb shape as Ellipse Arrow - Sets the segmentThumb shape as Arrow Diamond - Sets the segmentThumb shape as Diamond OpenArrow - Sets the segmentThumb shape as OpenArrow Circle - Sets the segmentThumb shape as Circle Fletch - Sets the segmentThumb shape as Fletch OpenFetch - Sets the segmentThumb shape as OpenFetch IndentedArrow - Sets the segmentThumb shape as Indented Arrow OutdentedArrow - Sets the segmentThumb shape as Outdented Arrow DoubleArrow - Sets the segmentThumb shape as DoubleArrow.</summary>
        public Property<FusionDiagramSegmentThumbShapes> SegmentThumbShape => Property<FusionDiagramSegmentThumbShapes>();

        /// <summary>Specifies the size of the segment thumb for individual connector.</summary>
        public Property<double> SegmentThumbSize => Property<double>();

        /// <summary>Defines the source decorator of the connector.</summary>
        public DecoratorModel SourceDecorator => LiveObject<DecoratorModel>();

        /// <summary>Sets the source node/connector object of the connector.</summary>
        public Property<string?> SourceID => Property<string?>();

        /// <summary>Sets the source padding of the connector.</summary>
        public Property<double> SourcePadding => Property<double>();

        /// <summary>Sets the beginning point of the connector.</summary>
        public PointModel SourcePoint => LiveObject<PointModel>();

        /// <summary>Sets the unique id of the source port of the connector.</summary>
        public Property<string> SourcePortID => Property<string>();

        /// <summary>Defines the appearance of the connection path.</summary>
        public StrokeStyleModel Style => LiveObject<StrokeStyleModel>();

        /// <summary>Defines the symbol info of a connector.</summary>
        public SymbolPaletteInfoModel SymbolInfo => LiveObject<SymbolPaletteInfoModel>();

        /// <summary>Defines the target decorator of the connector.</summary>
        public DecoratorModel TargetDecorator => LiveObject<DecoratorModel>();

        /// <summary>Sets the target node/connector object of the connector.</summary>
        public Property<string?> TargetID => Property<string?>();

        /// <summary>Sets the target padding of the connector.</summary>
        public Property<double> TargetPadding => Property<double>();

        /// <summary>Sets the end point of the connector.</summary>
        public PointModel TargetPoint => LiveObject<PointModel>();

        /// <summary>Sets the unique id of the target port of the connector.</summary>
        public Property<string> TargetPortID => Property<string>();

        /// <summary>defines the tooltip for the connector.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>();

        /// <summary>Defines the type of the connector Straight - Sets the segment type as Straight Orthogonal - Sets the segment type as Orthogonal Bezier - Sets the segment type as Bezier.</summary>
        public Property<FusionDiagramSegments> Type => Property<FusionDiagramSegments>();

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Defines the UI of the connector.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Defines the behavior of nodes.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Node")]
    public sealed class Node : JsObject
    {
        /// <summary>Defines the collection of textual annotations of nodes/connectors.</summary>
        public LiveObjects<ShapeAnnotationModel> Annotations => LiveObjects<ShapeAnnotationModel>();

        /// <summary>Sets the background color of the shape.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Sets the border color of the node.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Sets the border width of the node.</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Set the branch for the mind map.</summary>
        public Property<FusionDiagramBranchTypes> Branch => Property<FusionDiagramBranchTypes>();

        /// <summary>Defines the children of group element.</summary>
        public Property<IReadOnlyList<string>> Children => Property<IReadOnlyList<string>>();

        /// <summary>Defines the collapsed state of a node.</summary>
        public IconShapeModel CollapseIcon => LiveObject<IconShapeModel>();

        /// <summary>Used to define a index of column in the grid.</summary>
        public Property<int> ColumnIndex => Property<int>();

        /// <summary>Merge the column use the property in the grid container.</summary>
        public Property<double> ColumnSpan => Property<double>();

        /// <summary>Used to define the column for the grid container.</summary>
        public LiveObjects<ColumnDefinition> Columns => LiveObjects<ColumnDefinition>();

        /// <summary>Enables/Disables certain features of nodes None - Disable all node Constraints Select - Enables node to be selected Drag - Enables node to be Dragged Rotate - Enables node to be Rotate Shadow - Enables node to display shadow PointerEvents - Enables node to provide pointer option Delete - Enables node to delete InConnect - Enables node to provide in connect option OutConnect - Enables node to provide out connect option Individual - Enables node to provide individual resize option Expandable - Enables node to provide Expandable option AllowDrop - Enables node to provide allow to drop option Inherit - Enables node to inherit the interaction option ResizeNorthEast - Enable ResizeNorthEast of the node ResizeEast - Enable ResizeEast of the node ResizeSouthEast - Enable ResizeSouthEast of the node ResizeSouth - Enable ResizeSouthWest of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeSouth - Enable ResizeSouth of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeWest - Enable ResizeWest of the node ResizeNorth - Enable ResizeNorth of the node Resize - Enables the Aspect ratio fo the node AspectRatio - Enables the Aspect ratio fo the node Tooltip - Enables or disables tool tip for the Nodes InheritTooltip - Enables or disables tool tip for the Nodes ReadOnly - Enables the ReadOnly support for Annotation.</summary>
        public Property<FusionDiagramNodeConstraints> Constraints => Property<FusionDiagramNodeConstraints>();

        /// <summary>Defines the type of the container.</summary>
        public ChildContainerModel Container => LiveObject<ChildContainerModel>(nullable: true);

        /// <summary>Sets the data source of the node.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolSizeModel DragSize => LiveObject<SymbolSizeModel>();

        /// <summary>Defines whether the node should be automatically positioned or not.</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>();

        /// <summary>Defines the expanded state of a node.</summary>
        public IconShapeModel ExpandIcon => LiveObject<IconShapeModel>();

        /// <summary>Specifies the collection of the fixed user handle.</summary>
        public LiveObjects<NodeFixedUserHandleModel> FixedUserHandles => LiveObjects<NodeFixedUserHandleModel>();

        /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>();

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>();

        /// <summary>Sets the height of the node.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the horizontalAlignment of the node.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>();

        /// <summary>Represents the unique id of nodes/connectors.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Defines whether the node is expanded or not.</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>Sets the layout properties using node property.</summary>
        public LayoutInfo LayoutInfo => LiveObject<LayoutInfo>();

        /// <summary>Defines the space to be left between the node and its immediate parent.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets the maximum height of the node.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>Sets the maximum width of the node.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Sets the minimum height of the node.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>Sets the minimum width of the node.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Sets the x-coordinate of the position of the node.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Sets the y-coordinate of the position of the node.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Defines the space between the group node edges and its children.</summary>
        public MarginModel Padding => LiveObject<MarginModel>();

        /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
        public PointModel Pivot => LiveObject<PointModel>();

        /// <summary>Defines the collection of connection points of nodes/connectors.</summary>
        public LiveObjects<PointPortModel> Ports => LiveObjects<PointPortModel>();

        /// <summary>Defines the size of the symbol preview.</summary>
        public SymbolSizeModel PreviewSize => LiveObject<SymbolSizeModel>();

        /// <summary>Sets the rotate angle of the node.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Used to define a index of row in the grid.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Merge the row use the property in the grid container.</summary>
        public Property<double> RowSpan => Property<double>();

        /// <summary>Used to define the rows for the grid container.</summary>
        public LiveObjects<RowDefinition> Rows => LiveObjects<RowDefinition>();

        /// <summary>Defines the shadow of a shape/path.</summary>
        public ShadowModel Shadow => LiveObject<ShadowModel>(nullable: true);

        /// <summary>Defines the symbol info of a connector.</summary>
        public SymbolPaletteInfoModel SymbolInfo => LiveObject<SymbolPaletteInfoModel>();

        /// <summary>defines the tooltip for the node.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>();

        /// <summary>Sets the verticalAlignment of the node.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>();

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets the width of the node.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Sets or gets the UI of a node.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.annotationTemplate.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.annotationTemplate")]
    public sealed class AnnotationTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets annotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationType => Property<string>();

        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();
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

    /// <summary>IClickEventArgs - IClickEventArgs notifies while click on the objects or diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IClickEventArgs")]
    public sealed class IClickEventArgs : JsObject
    {
        /// <summary>Gets actualObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObject ActualObject => LiveObject<IClickEventArgsActualObject>(nullable: true);

        /// <summary>returns the button clicked.</summary>
        public Property<FusionDiagramMouseButtons> Button => Property<FusionDiagramMouseButtons>(optional: true);

        /// <summary>returns the number of times clicked.</summary>
        public Property<int> Count => Property<int>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElement Element => LiveObject<IClickEventArgsElement>();

        /// <summary>returns the object position that is actually clicked.</summary>
        public PointModel Position => LiveObject<PointModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>ICollectionChangeEventArgs notifies while the node/connector are added or removed.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ICollectionChangeEventArgs")]
    public sealed class ICollectionChangeEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the action of diagram.</summary>
        public Property<FusionDiagramDiagramAction> Cause => Property<FusionDiagramDiagramAction>();

        /// <summary>returns a actions to enable proper notification of the operations.</summary>
        public Property<string> DiagramAction => Property<string>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElement Element => LiveObject<ICollectionChangeEventArgsElement>();

        /// <summary>returns a parent node of the target node.</summary>
        public Property<string> ParentId => Property<string>(optional: true);

        /// <summary>returns the state of collection change event (Changing, Changed, Canceled).</summary>
        public Property<FusionDiagramEventState> State => Property<FusionDiagramEventState>();

        /// <summary>returns the type of the collection change.</summary>
        public Property<FusionDiagramChangeType> Type => Property<FusionDiagramChangeType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for command ICommandExecuteEventArgs – ICommandExecuteEventArgs notifies when custom command executed in the diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ICommandExecuteEventArgs")]
    public sealed class ICommandExecuteEventArgs : JsObject
    {
        /// <summary>Sets the key value, on recognition of which the command will be executed.</summary>
        public KeyGestureModel Gesture => LiveObject<KeyGestureModel>();
    }

    /// <summary>Interface for a class CommandManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "CommandManagerModel")]
    public sealed class CommandManagerModel : JsObject
    {
        /// <summary>Stores the multiple command names with the corresponding command objects.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(optional: true);
    }

    /// <summary>IConnectionChangeEventArgs notifies when the connector is connected or disconnect from the node.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IConnectionChangeEventArgs")]
    public sealed class IConnectionChangeEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the selected connector.</summary>
        public ConnectorModel Connector => LiveObject<ConnectorModel>();

        /// <summary>returns the connector end.</summary>
        public Property<string> ConnectorEnd => Property<string>();

        /// <summary>Gets newValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public IConnectionChangeEventArgsNewValue NewValue => LiveObject<IConnectionChangeEventArgsNewValue>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public IConnectionChangeEventArgsOldValue OldValue => LiveObject<IConnectionChangeEventArgsOldValue>();

        /// <summary>returns the state of connection end point dragging (starting, dragging, completed).</summary>
        public Property<FusionDiagramEventState> State => Property<FusionDiagramEventState>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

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
        public Property<FusionDiagramConnectorConstraints> Constraints => Property<FusionDiagramConnectorConstraints>(optional: true);

        /// <summary>Sets the corner radius of the connector.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Defines the size of a drop symbol.</summary>
        public SymbolSizeModel DragSize => LiveObject<SymbolSizeModel>(optional: true);

        /// <summary>Defines whether the node should be automatically positioned or not.</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>(optional: true);

        /// <summary>Specifies the collection of the fixed user handle.</summary>
        public LiveObjects<ConnectorFixedUserHandleModel> FixedUserHandles => LiveObjects<ConnectorFixedUserHandleModel>(optional: true);

        /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>(optional: true);

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>(optional: true);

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
        public Property<FusionDiagramSegmentThumbShapes> SegmentThumbShape => Property<FusionDiagramSegmentThumbShapes>(optional: true);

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
        public Property<FusionDiagramSegments> Type => Property<FusionDiagramSegments>(optional: true);

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the UI of the connector.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(optional: true, nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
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

    /// <summary>Interface for before open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BeforeOpenCloseMenuEventArgs")]
    public sealed class BeforeOpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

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
        public Property<FusionDiagramMenuOpenType> ShowSubMenuOn => Property<FusionDiagramMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ContextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ContextMenuSettingsModel")]
    public sealed class ContextMenuSettingsModel : JsObject
    {
        /// <summary>Defines the custom context menu items html typescript let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<ContextMenuItemModel> Items => LiveObjects<ContextMenuItemModel>(optional: true);

        /// <summary>Enables/Disables the context menu items.</summary>
        public Property<bool> Show => Property<bool>(optional: true);

        /// <summary>Shows only the custom context menu items.</summary>
        public Property<bool> ShowCustomMenuOnly => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class CustomCursorAction.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "CustomCursorActionModel")]
    public sealed class CustomCursorActionModel : JsObject
    {
        /// <summary>Defines the property of a Data Map Items.</summary>
        public Property<FusionDiagramActions> Action => Property<FusionDiagramActions>(optional: true);

        /// <summary>Defines the Fields for the Data Map Items.</summary>
        public Property<string> Cursor => Property<string>(optional: true);
    }

    /// <summary>IDataLoadedEventArgs notifies after data is loaded.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDataLoadedEventArgs")]
    public sealed class IDataLoadedEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class DataSource.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DataSourceModel")]
    public sealed class DataSourceModel : JsObject
    {
        /// <summary>define connectorDataSource collection.</summary>
        public ConnectionDataSourceModel ConnectionDataSource => LiveObject<ConnectionDataSourceModel>(optional: true);

        /// <summary>Add CrudAction to data source.</summary>
        public CrudActionModel CrudAction => LiveObject<CrudActionModel>(optional: true);

        /// <summary>A collection of JSON objects where each object represents an Data Map Items.</summary>
        public LiveObjects<DataMappingItemsModel> DataMapSettings => LiveObjects<DataMappingItemsModel>(optional: true);

        /// <summary>Binds the custom data with node model.</summary>
        public WriteOnly<string> DoBinding => WriteOnly<string>(optional: true);

        /// <summary>Sets the unique id of the data source items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Sets the unique id that defines the relationship between the data source items.</summary>
        public Property<string> ParentId => Property<string>(optional: true);

        /// <summary>Sets the unique id of the root data source item.</summary>
        public Property<string> Root => Property<string>(optional: true);
    }

    /// <summary>IExportingEventArgs provides details about the diagram export process.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IExportingEventArgs")]
    public sealed class IExportingEventArgs : JsObject
    {
        /// <summary>set to true to cancel the export process.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>returns the errors or warnings collected during the process.</summary>
        public Property<IReadOnlyList<string>> Logs => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>returns the current status of the export process.</summary>
        public Property<FusionDiagramStatus> Status => Property<FusionDiagramStatus>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>IImportingEventArgs provides details about the diagram import process.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IImportingEventArgs")]
    public sealed class IImportingEventArgs : JsObject
    {
        /// <summary>set to true to cancel the import process.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>returns the errors or warnings collected during the process.</summary>
        public Property<IReadOnlyList<string>> Logs => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>returns the current status of the import process.</summary>
        public Property<FusionDiagramStatus> Status => Property<FusionDiagramStatus>();
    }

    /// <summary>Interface for a class DiagramSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DiagramSettingsModel")]
    public sealed class DiagramSettingsModel : JsObject
    {
        /// <summary>Defines the horizontal and vertical orientation behavior of nodes, ports, annotations, and more.</summary>
        public Property<bool> InversedAlignment => Property<bool>(optional: true);
    }

    /// <summary>IDoubleClickEventArgs - IDoubleClickEventArgs notifies while double click on the diagram or its objects.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDoubleClickEventArgs")]
    public sealed class IDoubleClickEventArgs : JsObject
    {
        /// <summary>returns the number of times clicked.</summary>
        public Property<int> Count => Property<int>();

        /// <summary>returns the object position that is actually clicked.</summary>
        public PointModel Position => LiveObject<PointModel>();

        /// <summary>Gets source, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSource Source => LiveObject<IDoubleClickEventArgsSource>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Selector.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SelectorModel")]
    public sealed class SelectorModel : JsObject
    {
        /// <summary>Specifies whether the selection state of the diagram element should be toggled based on a mouse click at runtime.</summary>
        public Property<bool> CanToggleSelection => Property<bool>(optional: true);

        /// <summary>Defines the collection of selected connectors.</summary>
        public LiveObjects<ConnectorModel> Connectors => LiveObjects<ConnectorModel>(optional: true);

        /// <summary>Controls the visibility of selector.</summary>
        public Property<FusionDiagramSelectorConstraints> Constraints => Property<FusionDiagramSelectorConstraints>(optional: true);

        /// <summary>Defines the size of the resize handler.</summary>
        public Property<double> HandleSize => Property<double>(optional: true);

        /// <summary>Sets/Gets the height of the container.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the collection of selected nodes.</summary>
        public LiveObjects<NodeModel> Nodes => LiveObjects<NodeModel>(optional: true);

        /// <summary>Sets the positionX of the container.</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Sets the positionY of the container.</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Sets the pivot of the selector.</summary>
        public PointModel Pivot => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the rotate angle of the container.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Defines how to pick the objects to be selected using rubber band selection CompleteIntersect - Selects the objects that are contained within the selected region PartialIntersect - Selects the objects that are partially intersected with the selected region.</summary>
        public Property<FusionDiagramRubberBandSelectionMode> RubberBandSelectionMode => Property<FusionDiagramRubberBandSelectionMode>(optional: true);

        /// <summary>setTooltipTemplate helps to customize the content of a tooltip.</summary>
        public WriteOnly<string> SetTooltipTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the collection of user handle html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let handle: UserHandleModel[] = [ { name: 'handle', margin: { top: 0, bottom: 0, left: 0, right: 0 }, offset: 0, pathData: 'M 376.892,225.284L 371.279,211.95L 376.892,198.617L 350.225,211.95L 376.892,225.284 Z', side: 'Top', horizontalAlignment: 'Center', verticalAlignment: 'Center', pathColor: 'yellow' }]; let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<UserHandleModel> UserHandles => LiveObjects<UserHandleModel>(optional: true);

        /// <summary>Sets/Gets the width of the container.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines the size and position of the container.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(optional: true, nullable: true);
    }

    /// <summary>IDragEnterEventArgs - IDragEnterEventArgs notifies when the element enters into the diagram from symbol palette.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDragEnterEventArgs")]
    public sealed class IDragEnterEventArgs : JsObject
    {
        /// <summary>returns whether to add or remove the symbol from diagram.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the instance of the diagram.</summary>
        public DiagramModel Diagram => LiveObject<DiagramModel>();

        /// <summary>returns the node or connector that been dragged into diagram from other component.</summary>
        public DropInfo DragData => LiveObject<DropInfo>();

        /// <summary>returns the instance of the diagram.</summary>
        public ReadOnly<DiagramModel> DiagramSource => ReadOnly<DiagramModel>(name: "diagram");
    }

    /// <summary>IDragLeaveEventArgs - IDragLeaveEventArgs notifies when the element leaves from the diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDragLeaveEventArgs")]
    public sealed class IDragLeaveEventArgs : JsObject
    {
        /// <summary>returns the instance of the diagram.</summary>
        public DiagramModel Diagram => LiveObject<DiagramModel>();

        /// <summary>returns the node or connector that is dragged outside of the diagram.</summary>
        public SelectorModel Element => LiveObject<SelectorModel>();

        /// <summary>returns the instance of the diagram.</summary>
        public ReadOnly<DiagramModel> DiagramSource => ReadOnly<DiagramModel>(name: "diagram");

        /// <summary>returns the node or connector that is dragged outside of the diagram.</summary>
        public ReadOnly<SelectorModel> ElementSource => ReadOnly<SelectorModel>(name: "element");
    }

    /// <summary>IDragOverEventArgs - IDragOverEventArgs notifies when an element drags over another diagram element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDragOverEventArgs")]
    public sealed class IDragOverEventArgs : JsObject
    {
        /// <summary>returns the instance of the diagram.</summary>
        public DiagramModel Diagram => LiveObject<DiagramModel>();

        /// <summary>returns the node or connector that is dragged over diagram.</summary>
        public SelectorModel Element => LiveObject<SelectorModel>();

        /// <summary>returns the mouse position of the node/connector.</summary>
        public PointModel MousePosition => LiveObject<PointModel>();

        /// <summary>returns the node/connector over which the symbol is dragged.</summary>
        public SelectorModel Target => LiveObject<SelectorModel>();

        /// <summary>returns the instance of the diagram.</summary>
        public ReadOnly<DiagramModel> DiagramSource => ReadOnly<DiagramModel>(name: "diagram");

        /// <summary>returns the node or connector that is dragged over diagram.</summary>
        public ReadOnly<SelectorModel> ElementSource => ReadOnly<SelectorModel>(name: "element");

        /// <summary>returns the node/connector over which the symbol is dragged.</summary>
        public ReadOnly<SelectorModel> TargetSource => ReadOnly<SelectorModel>(name: "target");
    }

    /// <summary>IDropEventArgs - IDropEventArgs notifies when the element is dropped in the diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDropEventArgs")]
    public sealed class IDropEventArgs : JsObject
    {
        /// <summary>returns whether or not to cancel the drop event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the position of the dropped object.</summary>
        public PointModel Position => LiveObject<PointModel>();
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

    /// <summary>elementDraw triggered when node or connector are drawn with drawing tool.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IElementDrawEventArgs")]
    public sealed class IElementDrawEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the drawing shape or connector in the start state.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the node shape name or connector type.</summary>
        public Property<string> ElementType => Property<string>();

        /// <summary>returns the node or connector about to be drawn.</summary>
        public Property<string> ObjectType => Property<string>();

        /// <summary>Gets source, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSource Source => LiveObject<IElementDrawEventArgsSource>(nullable: true);

        /// <summary>returns the state of drawing tool event.</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>IExpandStateChangeEventArgs - IExpandStateChangeEventArgs notifies when the node is expanded or collapsed.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IExpandStateChangeEventArgs")]
    public sealed class IExpandStateChangeEventArgs : JsObject
    {
        /// <summary>returns node that is being expanded or collapsed.</summary>
        public NodeModel Element => LiveObject<NodeModel>(optional: true);

        /// <summary>returns whether or not to expanded.</summary>
        public Property<bool> State => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>IElement interface defines the base of the diagram objects (node/connector).</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IElement")]
    public sealed class IElement : JsObject
    {
        /// <summary>returns the wrapper of the diagram element.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>();
    }

    /// <summary>fixedUserHandleClickEventArgs notifies when the fixed user handle gets clicked.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "FixedUserHandleClickEventArgs")]
    public sealed class FixedUserHandleClickEventArgs : JsObject
    {
        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElement Element => LiveObject<FixedUserHandleClickEventArgsElement>();

        /// <summary>Gets fixedUserHandle, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsFixedUserHandle FixedUserHandle => LiveObject<FixedUserHandleClickEventArgsFixedUserHandle>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.fixedUserHandleTemplate.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.fixedUserHandleTemplate")]
    public sealed class FixedUserHandleTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets offset, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleTemplateArgsOffset Offset => LiveObject<FixedUserHandleTemplateArgsOffset>();

        /// <summary>Gets pathData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PathData => Property<string>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>IHistoryChangeArgs - IHistoryChangeArgs notifies when the undo/redo operation perform.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IHistoryChangeArgs")]
    public sealed class IHistoryChangeArgs : JsObject
    {
        /// <summary>returns the event action.</summary>
        public Property<FusionDiagramHistoryChangeAction> Action => Property<FusionDiagramHistoryChangeAction>(optional: true);

        /// <summary>returns the cause of the event.</summary>
        public Property<string> Cause => Property<string>();

        /// <summary>returns an array of objects, where each object represents the changes made in last undo/redo.</summary>
        public SelectorModel Change => LiveObject<SelectorModel>();

        /// <summary>returns a string array of changed property of node/connector.</summary>
        public ReadOnly<IReadOnlyList<string>?> SourceId => ReadOnly<IReadOnlyList<string>?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns an array of objects, where each object represents the changes made in last undo/redo.</summary>
        public ReadOnly<SelectorModel> ChangeSource => ReadOnly<SelectorModel>(name: "change");
    }

    /// <summary>Defines the interactive tools.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ToolBase")]
    public sealed class ToolBase : JsObject
    {
        /// <summary>Mirrors EJ2's checkPropertyValue.</summary>
        public void CheckPropertyValue() => Method();

        /// <summary>Mirrors EJ2's getShapeType.</summary>
        public MethodResult<string> GetShapeType() => Method<string>();

        /// <summary>Sets/Gets the previous mouse position.</summary>
        public PointModel PrevPosition => LiveObject<PointModel>();

        /// <summary>Mirrors EJ2's triggerElementDrawEvent.</summary>
        public void TriggerElementDrawEvent(Arg<FusionDiagramConnectorModel> source, Arg<FusionDiagramState> state, Arg<string> objectType, Arg<string> elementType, Arg<bool> isMouseDownAction) => Method([source, state, objectType, elementType, isMouseDownAction]);

        /// <summary>Mirrors EJ2's triggerElementDrawEvent.</summary>
        public void TriggerElementDrawEvent<TRow>(Arg<FusionDiagramNodeModel<TRow>> source, Arg<FusionDiagramState> state, Arg<string> objectType, Arg<string> elementType, Arg<bool> isMouseDownAction) => Method([source, state, objectType, elementType, isMouseDownAction]);
    }

    /// <summary>What EJ2 passes or holds as History.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "History")]
    public sealed class History : JsObject
    {
        /// <summary>Set the history entry can be redo.</summary>
        public Property<bool> CanRedo => Property<bool>(optional: true);

        /// <summary>set the history entry can be undo.</summary>
        public Property<bool> CanUndo => Property<bool>(optional: true);

        /// <summary>Set the current entry object.</summary>
        public HistoryEntry CurrentEntry => LiveObject<HistoryEntry>(optional: true);

        /// <summary>Used to store the redostack.</summary>
        public LiveObjects<HistoryEntry> RedoStack => LiveObjects<HistoryEntry>(optional: true);

        /// <summary>Used to restrict or limits the number of history entry will be stored on the history list.</summary>
        public Property<double> StackLimit => Property<double>(optional: true);

        /// <summary>Used to store the undoStack.</summary>
        public LiveObjects<HistoryEntry> UndoStack => LiveObjects<HistoryEntry>(optional: true);
    }

    /// <summary>ICustomHistoryChangeArgs notifies when the label of an element under goes editing.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IBlazorCustomHistoryChangeArgs")]
    public sealed class IBlazorCustomHistoryChangeArgs : JsObject
    {
        /// <summary>returns the type of the entry that means undo or redo.</summary>
        public Property<string> EntryType => Property<string>();

        /// <summary>returns an array of objects, where each object represents the changes made in last undo/redo.</summary>
        public HistoryChangeEventObject NewValue => LiveObject<HistoryChangeEventObject>();

        /// <summary>returns a collection of objects that are changed in the last undo/redo.</summary>
        public HistoryChangeEventObject OldValue => LiveObject<HistoryChangeEventObject>();
    }

    /// <summary>IKeyEventArgs - IKeyEventArgs notifies while perform the key actions in the diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IKeyEventArgs")]
    public sealed class IKeyEventArgs : JsObject
    {
        /// <summary>Returns the selected element of the diagram.</summary>
        public SelectorModel Element => LiveObject<SelectorModel>(optional: true);

        /// <summary>Returns value of the key action.</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Returns a number which represents an actual key pressed.</summary>
        public Property<double> KeyCode => Property<double>(optional: true);

        /// <summary>Returns any, modifier keys were pressed when the flick gesture occurred.</summary>
        public Property<FusionDiagramKeyModifiers> KeyModifiers => Property<FusionDiagramKeyModifiers>(optional: true);

        /// <summary>Gets label, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabel Label => LiveObject<IKeyEventArgsLabel>(optional: true);

        /// <summary>Returns a value which represents an elements new position after nudge.</summary>
        public ElementOffset NewValue => LiveObject<ElementOffset>(optional: true, nullable: true);

        /// <summary>Returns a value which represents an elements old position before nudge.</summary>
        public ElementOffset OldValue => LiveObject<ElementOffset>(optional: true, nullable: true);

        /// <summary>Returns the id of the text box element in editing mode.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the text content of the label currently editing.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the selected element of the diagram.</summary>
        public ReadOnly<SelectorModel?> ElementSource => ReadOnly<SelectorModel?>(name: "element", optional: true);
    }

    /// <summary>Interface for a class Layer.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "LayerModel")]
    public sealed class LayerModel : JsObject
    {
        /// <summary>Defines the id of a diagram layer.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Enables or disables editing objects in a particular layer.</summary>
        public Property<bool> Lock => Property<bool>(optional: true);

        /// <summary>Defines the collection of the objects that are added to a particular layer.</summary>
        public Property<IReadOnlyList<string>> Objects => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Enables or disables the visibility of objects in a particular layer.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the zOrder of the layer.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class Layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "LayoutModel")]
    public sealed class LayoutModel : JsObject
    {
        /// <summary>connect the node's without overlapping in automatic layout.</summary>
        public Property<FusionDiagramChildArrangement> Arrangement => Property<FusionDiagramChildArrangement>(optional: true);

        /// <summary>Aligns the layout within the given bounds.</summary>
        public Rect Bounds => LiveObject<Rect>(optional: true);

        /// <summary>Sets how to define the connection direction (first segment direction &amp; last segment direction).</summary>
        public Property<FusionDiagramConnectionDirection> ConnectionDirection => Property<FusionDiagramConnectionDirection>(optional: true);

        /// <summary>connect the node's without overlapping in automatic layout.</summary>
        public Property<FusionDiagramConnectionPointOrigin> ConnectionPointOrigin => Property<FusionDiagramConnectionPointOrigin>(optional: true);

        /// <summary>Sets whether the segments have to be customized based on the layout or not Default - Routes the connectors like a default diagram Layout - Routes the connectors based on the type of the layout.</summary>
        public Property<FusionDiagramConnectorSegments> ConnectorSegments => Property<FusionDiagramConnectorSegments>(optional: true);

        /// <summary>Enables/Disables animation option when a node is expanded/collapsed html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ connectors: connectors, nodes: nodes, ...</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Enable / Disable connector routing for the layout.</summary>
        public Property<bool> EnableRouting => Property<bool>(optional: true);

        /// <summary>Sets the name of the node with respect to which all other nodes will be translated.</summary>
        public Property<string> FixedNode => Property<string>(optional: true);

        /// <summary>Defines the flow chart settings of the layout.</summary>
        public FlowchartLayoutSettingsModel FlowchartLayoutSettings => LiveObject<FlowchartLayoutSettingsModel>(optional: true);

        /// <summary>Defines whether an object should be at the left/right of the mind map.</summary>
        public WriteOnly<string> GetBranch => WriteOnly<string>(optional: true);

        /// <summary>getLayoutInfo is used to configure every subtree of the organizational chart html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetLayoutInfo => WriteOnly<string>(optional: true);

        /// <summary>Defines how the layout has to be horizontally aligned Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

        /// <summary>Sets the space that has to be horizontally left between the nodes.</summary>
        public Property<double> HorizontalSpacing => Property<double>(optional: true);

        /// <summary>getLayoutInfo is used to configure every subtree of the organizational chart.</summary>
        public TreeInfo LayoutInfo => LiveObject<TreeInfo>(optional: true);

        /// <summary>Defines the space between the viewport and the layout.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the Maximum no of iteration of the symmetrical layout.</summary>
        public Property<double> MaxIteration => Property<double>(optional: true);

        /// <summary>Defines the orientation of layout TopToBottom - Renders the layout from top to bottom BottomToTop - Renders the layout from bottom to top LeftToRight - Renders the layout from left to right RightToLeft - Renders the layout from right to left Horizontal - Renders only the MindMap from left to right Vertical - Renders only the MindMap from top to bottom.</summary>
        public Property<FusionDiagramLayoutOrientation> Orientation => Property<FusionDiagramLayoutOrientation>(optional: true);

        /// <summary>Defines the root of the hierarchical tree layout.</summary>
        public Property<string> Root => Property<string>(optional: true);

        /// <summary>Defines the Edge attraction and vertex repulsion forces, i.e., the more sibling nodes repel each other html typescript let diagram: Diagram = new Diagram({ ...</summary>
        public Property<double> SpringFactor => Property<double>(optional: true);

        /// <summary>Sets how long edges should be, ideally of the symmetrical layout.</summary>
        public Property<double> SpringLength => Property<double>(optional: true);

        /// <summary>Defines the type of the layout None - None of the layouts is applied HierarchicalTree - Defines the type of the layout as Hierarchical Tree OrganizationalChart - Defines the type of the layout as Organizational Chart ComplexHierarchicalTree - Defines the type of the layout as complex HierarchicalTree RadialTree - Defines the type of the layout as Radial tree MindMap - Defines the type of the layout as MindMap SymmetricalLayout - Defines the type of the layout as SymmetricalLayout Flowchart - Defines the type of the layout as Flowchart.</summary>
        public Property<FusionDiagramLayoutType> Type => Property<FusionDiagramLayoutType>(optional: true);

        /// <summary>Defines how the layout has to be vertically aligned Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

        /// <summary>Sets the space that has to be Vertically left between the nodes.</summary>
        public Property<double> VerticalSpacing => Property<double>(optional: true);

        /// <summary>Aligns the layout within the given bounds.</summary>
        public ReadOnly<Rect?> BoundsSource => ReadOnly<Rect?>(name: "bounds", optional: true);
    }

    /// <summary>ILayoutUpdatedEventArgs notifies when the layout rendering state changes.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ILayoutUpdatedEventArgs")]
    public sealed class ILayoutUpdatedEventArgs : JsObject
    {
        /// <summary>returns whether the layout rendering has started or completed.</summary>
        public Property<FusionDiagramLayoutState> State => Property<FusionDiagramLayoutState>();

        /// <summary>returns the type of layout being rendered.</summary>
        public Property<FusionDiagramLayoutType> Type => Property<FusionDiagramLayoutType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Line Distribution.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "LineDistribution")]
    public sealed class LineDistribution : JsObject
    {
    }

    /// <summary>ILoadEventArgs - ILoadEventArgs defines the event arguments when diagram rendering is initialized.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ILoadEventArgs")]
    public sealed class ILoadEventArgs : JsObject
    {
        /// <summary>Returns the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>ILoadedEventArgs - ILoadedEventArgs defines the event arguments after the diagram elements finished loading using loadDiagram method.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Returns the event name .</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Layout for mind-map tree.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "MindMap")]
    public sealed class MindMap : JsObject
    {
        /// <summary>Defines the layout animation.</summary>
        public Property<bool> IsAnimation => Property<bool>();
    }

    /// <summary>Interface for a class UmlSequenceDiagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceDiagramModel")]
    public sealed class UmlSequenceDiagramModel : JsObject
    {
        /// <summary>Defines the interaction fragments in the UML sequence diagram.</summary>
        public LiveObjects<UmlSequenceFragmentModel> Fragments => LiveObjects<UmlSequenceFragmentModel>(optional: true);

        /// <summary>Defines the list of messages exchanged between participants in the UML sequence diagram.</summary>
        public LiveObjects<UmlSequenceMessageModel> Messages => LiveObjects<UmlSequenceMessageModel>(optional: true);

        /// <summary>Defines the list of participants involved in the UML sequence diagram.</summary>
        public LiveObjects<UmlSequenceParticipantModel> Participants => LiveObjects<UmlSequenceParticipantModel>(optional: true);

        /// <summary>Defines the horizontal spacing between each participant (lifeline) in the UML sequence diagram.</summary>
        public Property<double> SpaceBetweenParticipants => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IMouseEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Gets actualObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObject ActualObject => LiveObject<IMouseEventArgsActualObject>(nullable: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElement Element => LiveObject<IMouseEventArgsElement>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>IMouseWheelEventArgs - Event triggers whenever the user rotates the mouse wheel either upwards or downwards.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IMouseWheelEventArgs")]
    public sealed class IMouseWheelEventArgs : JsObject
    {
        /// <summary>specifies whether to cancel the mouse wheel interaction in the diagram.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the DOM Object.</summary>
        public WheelEvent EventValue => LiveObject<WheelEvent>(name: "event");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Property<FusionDiagramBranchTypes> Branch => Property<FusionDiagramBranchTypes>(optional: true);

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
        public Property<FusionDiagramNodeConstraints> Constraints => Property<FusionDiagramNodeConstraints>(optional: true);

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
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>(optional: true);

        /// <summary>Allows you to flip only the node or along with port and label.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>(optional: true);

        /// <summary>Sets the height of the node.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontalAlignment of the node.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

        /// <summary>Sets the visibility of the node/connector.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Sets the width of the node.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Sets or gets the UI of a node.</summary>
        public GroupableView Wrapper => LiveObject<GroupableView>(optional: true, nullable: true);

        /// <summary>Defines the visual order of the node/connector in DOM.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate")]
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

        /// <summary>Gets isLane, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLane => Property<bool>();

        /// <summary>Gets isPhase, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPhase => Property<bool>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsMargin Margin => LiveObject<NodeTemplateArgsMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsPivot Pivot => LiveObject<NodeTemplateArgsPivot>();

        /// <summary>Gets processId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ProcessId => Property<string>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsShape Shape => LiveObject<NodeTemplateArgsShape>();

        /// <summary>Gets umlIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> UmlIndex => Property<int>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsWrapper Wrapper => LiveObject<NodeTemplateArgsWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>FixedUserHandleEventsArgs notifies while the fixed user handle gets clicked.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "FixedUserHandleEventsArgs")]
    public sealed class FixedUserHandleEventsArgs : JsObject
    {
        /// <summary>returns the fixed user handle object that is being clicked.</summary>
        public FixedUserHandleModel Element => LiveObject<FixedUserHandleModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>IImageLoadEventArgs - IImageLoadEventArgs notifies while the image node is loaded.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IImageLoadEventArgs")]
    public sealed class IImageLoadEventArgs : JsObject
    {
        /// <summary>returns the node in which image is loaded.</summary>
        public NodeModel Element => LiveObject<NodeModel>();

        /// <summary>returns the size of an image element.</summary>
        public Size Size => LiveObject<Size>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns the size of an image element.</summary>
        public ReadOnly<Size> SizeSource => ReadOnly<Size>(name: "size");
    }

    /// <summary>Interface for a class Diagram.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DiagramModel")]
    public sealed class DiagramModel : JsObject
    {
        /// <summary>Customizes the annotation template.</summary>
        public WriteOnly<string> AnnotationTemplate => WriteOnly<string>(optional: true);

        /// <summary>Customizes the annotation template. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<AnnotationTemplateArgs, string> AnnotationTemplateCallback => Callback<AnnotationTemplateArgs, string>(name: "annotationTemplate", optional: true);

        /// <summary>Defines the background color of the diagram.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the direction of the bridge that is inserted when the segments are intersected Top - Defines the direction of the bridge as Top Bottom - Defines the direction of the bridge as Bottom Left - Sets the bridge direction as left Right - Sets the bridge direction as right.</summary>
        public Property<FusionDiagramBridgeDirection> BridgeDirection => Property<FusionDiagramBridgeDirection>(optional: true);

        /// <summary>Defines a set of custom commands and binds them with a set of desired key gestures.</summary>
        public CommandManagerModel CommandManager => LiveObject<CommandManagerModel>(optional: true);

        /// <summary>Helps to assign the default properties of connector.</summary>
        public ConnectorModel ConnectorDefaults => LiveObject<ConnectorModel>(optional: true);

        /// <summary>Defines a collection of objects, used to create link between two points, nodes or ports to represent the relationships between them html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<ConnectorModel> Connectors => LiveObjects<ConnectorModel>(optional: true);

        /// <summary>Constraints are used to enable/disable certain behaviors of the diagram.</summary>
        public Property<FusionDiagramDiagramConstraints> Constraints => Property<FusionDiagramDiagramConstraints>(optional: true);

        /// <summary>Defines type of menu that appears when you perform right-click operation An object to customize the context menu of diagram html typescript let diagram: Diagram = new Diagram({ ...</summary>
        public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>(optional: true);

        /// <summary>A collection of JSON objects where each object represents a custom cursor action.</summary>
        public LiveObjects<CustomCursorActionModel> CustomCursor => LiveObjects<CustomCursorActionModel>(optional: true);

        /// <summary>Configures the data source that is to be bound with diagram.</summary>
        public DataSourceModel DataSourceSettings => LiveObject<DataSourceModel>(optional: true);

        /// <summary>Represents the diagram settings html typescript let diagram: Diagram = new Diagram({ ...</summary>
        public DiagramSettingsModel DiagramSettings => LiveObject<DiagramSettingsModel>(optional: true);

        /// <summary>Enables real-time collaborative editing for this diagram.</summary>
        public Property<bool> EnableCollaborativeEditing => Property<bool>(optional: true);

        /// <summary>Split the connector, when the node is dropped onto it and establish connection with that dropped node.</summary>
        public Property<bool> EnableConnectorSplit => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>This property allows us to define HTML elements for fixed user handle.</summary>
        public WriteOnly<string> FixedUserHandleTemplate => WriteOnly<string>(optional: true);

        /// <summary>This property allows us to define HTML elements for fixed user handle. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<FixedUserHandleTemplateArgs, string> FixedUserHandleTemplateCallback => Callback<FixedUserHandleTemplateArgs, string>(name: "fixedUserHandleTemplate", optional: true);

        /// <summary>Helps to return the default properties of connector html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetConnectorDefaults => WriteOnly<string>(optional: true);

        /// <summary>html typescript function getCursor(action: string, active: boolean): string { let cursor: string; if (active &amp;&amp; action === 'Drag') { cursor = '-webkit-grabbing'; } else if (action === 'Drag') { cursor = '-webkit-grab' } return cursor; } let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, }]; let handle: UserHandleModel[] = [ { name: 'handle', margin: { top: 0, bottom: 0, left: 0, right: 0 }, offset: 0, pathData: 'M 376.892,225.284L 371.279,211.95L 376.892,198.617L 350.225,211.95L 376.892,225.284 Z', side: 'Top', horizontalAlignment: 'Center', verticalAlignment: 'Center', pathColor: 'yellow' }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetCustomCursor => WriteOnly<string>(optional: true);

        /// <summary>Allows to get the custom properties that have to be serialized html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetCustomProperty => WriteOnly<string>(optional: true);

        /// <summary>html typescript function getTool(action: string): ToolBase { let tool: ToolBase; if (action === 'userHandle1') { tool = new CloneTool(diagram.commandHandler, true); } return tool; } class CloneTool extends ToolBase { public mouseDown(args: MouseEventArgs): void { super.mouseDown(args); diagram.copy(); diagram.paste(); } } let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, }]; let connectors: ConnectorModel[] = [{ id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let handles: UserHandleModel[] = [ { name: 'handle', margin: { top: 0, bottom: 0, left: 0, right: 0 }, offset: 0, pathData: 'M 376.892,225.284L 371.279,211.95L 376.892,198.617L 350.225,211.95L 376.892,225.284 Z', side: 'Top', horizontalAlignment: 'Center', verticalAlignment: 'Center', pathColor: 'yellow' }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetCustomTool => WriteOnly<string>(optional: true);

        /// <summary>html typescript let connector1: ConnectorModel = { id: 'connector1', type: 'Straight', sourcePoint: { x: 100, y: 100 },targetPoint: { x: 200, y: 200 }, annotations: [{ 'content': 'label', 'offset': 0, 'alignment': 'Center' }] }; let connector2: ConnectorModel = { id: 'connector2', type: 'Straight', sourcePoint: { x: 400, y: 400 }, targetPoint: { x: 600, y: 600 }, }; let diagram: Diagram; diagram = new Diagram({ width: 1000, height: 1000, connectors: [connector1, connector2], snapSettings: { constraints: SnapConstraints.ShowLines }, getDescription: getAccessibility }); diagram.appendTo('#diagram'); function getAccessibility(obj: ConnectorModel, diagram: Diagram): string { let value: string; if (obj instanceof Connector) { value = 'clicked on Connector'; } else if (obj instanceof TextElement) { value = 'clicked on annotation'; } else if (obj instanceof Decorator) { value = 'clicked on Decorator'; } else { value = undefined; } return value; }.</summary>
        public WriteOnly<string> GetDescription => WriteOnly<string>(optional: true);

        /// <summary>Helps to return the default properties of node html typescript let nodes: NodeModel[] = [{ id: 'node1', height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Ellipse' }] } ]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> GetNodeDefaults => WriteOnly<string>(optional: true);

        /// <summary>Defines the height of the diagram model.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the height of the diagram model.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Customizes the undo redo functionality.</summary>
        public History HistoryManager => LiveObject<History>(optional: true);

        /// <summary>A collection of JSON objects where each object represents a layer.</summary>
        public LiveObjects<LayerModel> Layers => LiveObjects<LayerModel>(optional: true);

        /// <summary>Layout is used to auto-arrange the nodes in the Diagram area.</summary>
        public LayoutModel Layout => LiveObject<LayoutModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Defines the diagram rendering mode.</summary>
        public Property<FusionDiagramRenderingMode> Mode => Property<FusionDiagramRenderingMode>(optional: true);

        /// <summary>Defines the model for the diagram.</summary>
        public UmlSequenceDiagramModel Model => LiveObject<UmlSequenceDiagramModel>(optional: true);

        /// <summary>Helps to assign the default properties of nodes.</summary>
        public NodeModel NodeDefaults => LiveObject<NodeModel>(optional: true);

        /// <summary>Customizes the node template.</summary>
        public WriteOnly<string> NodeTemplate => WriteOnly<string>(optional: true);

        /// <summary>Customizes the node template. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<NodeTemplateArgs, string> NodeTemplateCallback => Callback<NodeTemplateArgs, string>(name: "nodeTemplate", optional: true);

        /// <summary>Defines the collection of nodes html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100, shape: { type: 'Basic', shape: 'Ellipse' }, annotations: [{ content: 'Path Element' }] } ]; let diagram: Diagram = new Diagram({ ...</summary>
        public LiveObjects<NodeModel> Nodes => LiveObjects<NodeModel>(optional: true);

        /// <summary>Page settings enable to customize the appearance, width, and height of the Diagram page.</summary>
        public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>(optional: true);

        /// <summary>Defines the properties of both horizontal and vertical guides/rulers to measure the diagram area.</summary>
        public RulerSettingsModel RulerSettings => LiveObject<RulerSettingsModel>(optional: true);

        /// <summary>Defines the current zoom value, zoom factor, scroll status and view port size of the diagram.</summary>
        public ScrollSettingsModel ScrollSettings => LiveObject<ScrollSettingsModel>(optional: true);

        /// <summary>Defines the segmentThumbShape.</summary>
        public Property<FusionDiagramSegmentThumbShapes> SegmentThumbShape => Property<FusionDiagramSegmentThumbShapes>(optional: true);

        /// <summary>Specifies the size of the segment thumb.</summary>
        public Property<double> SegmentThumbSize => Property<double>(optional: true);

        /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
        public SelectorModel SelectedItems => LiveObject<SelectorModel>(optional: true);

        /// <summary>Defines the serialization settings of diagram.</summary>
        public SerializationSettingsModel SerializationSettings => LiveObject<SerializationSettingsModel>(optional: true);

        /// <summary>setNodeTemplate helps to customize the content of a node html typescript let getTextElement: Function = (text: string) =&gt; { let textElement: TextElement = new TextElement(); textElement.width = 50; textElement.height = 20; textElement.content = text; return textElement; }; let nodes: NodeModel[] = [{ id: 'node1', height: 100, offsetX: 100, offsetY: 100, annotations: [{ content: 'Default Shape' }] }, { id: 'node2', width: 100, height: 100, offsetX: 300, offsetY: 100 } ]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> SetNodeTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the gridlines and defines how and when the objects have to be snapped html typescript let horizontalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1' }; let verticalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1'}; let diagram: Diagram = new Diagram({ ...</summary>
        public SnapSettingsModel SnapSettings => LiveObject<SnapSettingsModel>(optional: true);

        /// <summary>Defines the precedence of the interactive tools.</summary>
        public Property<FusionDiagramDiagramTools> Tool => Property<FusionDiagramDiagramTools>(optional: true);

        /// <summary>Defines the tooltip that should be shown when the mouse hovers over a node or connector An object that defines the description, appearance and alignments of tooltip.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Helps to set the undo and redo node selection html typescript let connectors: ConnectorModel[] = [{ id: 'connector1', sourcePoint: { x: 100, y: 300 }, targetPoint: { x: 200, y: 400 }, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public WriteOnly<string> UpdateSelection => WriteOnly<string>(optional: true);

        /// <summary>This property represents the template content of a user handle.</summary>
        public WriteOnly<string> UserHandleTemplate => WriteOnly<string>(optional: true);

        /// <summary>This property represents the template content of a user handle. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<UserHandleTemplateArgs, string> UserHandleTemplateCallback => Callback<UserHandleTemplateArgs, string>(name: "userHandleTemplate", optional: true);

        /// <summary>Defines the width of the diagram model.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the diagram model.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
        public ReadOnly<SelectorModel?> SelectedItemsSource => ReadOnly<SelectorModel?>(name: "selectedItems", optional: true);
    }

    /// <summary>UserHandleEventsArgs notifies while the user handle gets clicked.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UserHandleEventsArgs")]
    public sealed class UserHandleEventsArgs : JsObject
    {
        /// <summary>returns the user handle object that is being clicked.</summary>
        public UserHandleModel Element => LiveObject<UserHandleModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class PageSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PageSettingsModel")]
    public sealed class PageSettingsModel : JsObject
    {
        /// <summary>Defines the background color and image of diagram.</summary>
        public BackgroundModel Background => LiveObject<BackgroundModel>(optional: true);

        /// <summary>Defines the editable region of the diagram Infinity - Allow the interactions to take place at the infinite height and width Diagram - Allow the interactions to take place around the diagram height and width Page - Allow the interactions to take place around the page height and width.</summary>
        public Property<FusionDiagramBoundaryConstraints> BoundaryConstraints => Property<FusionDiagramBoundaryConstraints>(optional: true);

        /// <summary>set the fit options.</summary>
        public FitOptionsModel FitOptions => LiveObject<FitOptionsModel>(optional: true);

        /// <summary>Sets the height of a diagram Page.</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>Sets the margin of a diagram page.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets whether multiple pages can be created to fit all nodes and connectors.</summary>
        public Property<bool> MultiplePage => Property<bool>(optional: true);

        /// <summary>Sets the orientation of the pages in a diagram Landscape - Display with page Width is more than the page Height.</summary>
        public Property<FusionDiagramPageOrientation> Orientation => Property<FusionDiagramPageOrientation>(optional: true);

        /// <summary>Enables or disables the page break lines.</summary>
        public Property<bool> ShowPageBreaks => Property<bool>(optional: true);

        /// <summary>Sets the width of a diagram Page.</summary>
        public Property<double?> Width => Property<double?>(optional: true);
    }

    /// <summary>IDraggingEventArgs notifies when the node/connector are dragged.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IDraggingEventArgs")]
    public sealed class IDraggingEventArgs : JsObject
    {
        /// <summary>returns the object that can be dropped over the element.</summary>
        public Property<bool> AllowDrop => Property<bool>();

        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the current node or connector that is being dragged.</summary>
        public SelectorModel NewValue => LiveObject<SelectorModel>();

        /// <summary>returns the previous node or connector that is dragged.</summary>
        public SelectorModel OldValue => LiveObject<SelectorModel>();

        /// <summary>returns the node or connector that is being dragged.</summary>
        public SelectorModel Source => LiveObject<SelectorModel>();

        /// <summary>returns the state of drag event (Starting, dragging, completed).</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>returns the offset of the selected items.</summary>
        public PointModel TargetPosition => LiveObject<PointModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns the current node or connector that is being dragged.</summary>
        public ReadOnly<SelectorModel> NewValueSource => ReadOnly<SelectorModel>(name: "newValue");

        /// <summary>returns the previous node or connector that is dragged.</summary>
        public ReadOnly<SelectorModel> OldValueSource => ReadOnly<SelectorModel>(name: "oldValue");

        /// <summary>returns the node or connector that is being dragged.</summary>
        public ReadOnly<SelectorModel> SourceSource => ReadOnly<SelectorModel>(name: "source");
    }

    /// <summary>IPropertyChangeEventArgs notifies when the node/connector property changed.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IPropertyChangeEventArgs")]
    public sealed class IPropertyChangeEventArgs : JsObject
    {
        /// <summary>returns the action of diagram.</summary>
        public Property<FusionDiagramDiagramAction> Cause => Property<FusionDiagramDiagramAction>();

        /// <summary>returns the string of the DiagramAction.</summary>
        public Property<string> DiagramAction => Property<string>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElement Element => LiveObject<IPropertyChangeEventArgsElement>();

        /// <summary>Gets newValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValue NewValue => LiveObject<IPropertyChangeEventArgsNewValue>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValue OldValue => LiveObject<IPropertyChangeEventArgsOldValue>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Radial Tree.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "RadialTree")]
    public sealed class RadialTree : JsObject
    {
    }

    /// <summary>IRotationEventArgs notifies when the node/connector are rotated.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IRotationEventArgs")]
    public sealed class IRotationEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the new rotation angle.</summary>
        public SelectorModel NewValue => LiveObject<SelectorModel>();

        /// <summary>returns the previous rotation angle.</summary>
        public SelectorModel OldValue => LiveObject<SelectorModel>();

        /// <summary>returns the node that is selected for rotation.</summary>
        public SelectorModel Source => LiveObject<SelectorModel>(optional: true);

        /// <summary>returns the state of rotate event (Start, Progress, Completed).</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns the new rotation angle.</summary>
        public ReadOnly<SelectorModel> NewValueSource => ReadOnly<SelectorModel>(name: "newValue");

        /// <summary>returns the previous rotation angle.</summary>
        public ReadOnly<SelectorModel> OldValueSource => ReadOnly<SelectorModel>(name: "oldValue");

        /// <summary>returns the node that is selected for rotation.</summary>
        public ReadOnly<SelectorModel?> SourceSource => ReadOnly<SelectorModel?>(name: "source", optional: true);
    }

    /// <summary>Interface for a class RulerSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "RulerSettingsModel")]
    public sealed class RulerSettingsModel : JsObject
    {
        /// <summary>Updates the gridlines relative to the ruler ticks.</summary>
        public Property<bool> DynamicGrid => Property<bool>(optional: true);

        /// <summary>Defines the appearance of horizontal ruler.</summary>
        public DiagramRulerModel HorizontalRuler => LiveObject<DiagramRulerModel>(optional: true);

        /// <summary>Enables or disables both horizontal and vertical ruler.</summary>
        public Property<bool> ShowRulers => Property<bool>(optional: true);

        /// <summary>Defines the appearance of vertical ruler.</summary>
        public DiagramRulerModel VerticalRuler => LiveObject<DiagramRulerModel>(optional: true);
    }

    /// <summary>IScrollChangeEventArgs - IScrollChangeEventArgs notifies when the scroller has changed.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IScrollChangeEventArgs")]
    public sealed class IScrollChangeEventArgs : JsObject
    {
        /// <summary>returns the new delay value between subsequent auto scrolls.</summary>
        public ScrollValues NewValue => LiveObject<ScrollValues>();

        /// <summary>returns the previous delay value between subsequent auto scrolls.</summary>
        public ScrollValues OldValue => LiveObject<ScrollValues>();

        /// <summary>returns the pan state of scroll change event (Start, Progress, Completed).</summary>
        public Property<FusionDiagramState> PanState => Property<FusionDiagramState>();

        /// <summary>Gets source, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSource Source => LiveObject<IScrollChangeEventArgsSource>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ScrollSettingsModel")]
    public sealed class ScrollSettingsModel : JsObject
    {
        /// <summary>Defines the maximum distance to be left between the object and the scroll bar to trigger auto scrolling.</summary>
        public MarginModel AutoScrollBorder => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the interval (in milliseconds) between scroll triggers.</summary>
        public Property<double> AutoScrollFrequency => Property<double>(optional: true);

        /// <summary>Enables or Disables the auto scroll option.</summary>
        public Property<bool> CanAutoScroll => Property<bool>(optional: true);

        /// <summary>Defines the currentZoom value of diagram.</summary>
        public Property<double> CurrentZoom => Property<double>(optional: true);

        /// <summary>Defines horizontal offset of the scroller.</summary>
        public Property<double> HorizontalOffset => Property<double>(optional: true);

        /// <summary>Defines the maximum zoom value of the scroller.</summary>
        public Property<double> MaxZoom => Property<double>(optional: true);

        /// <summary>Defines the minimum zoom value of the diagram.</summary>
        public Property<double> MinZoom => Property<double>(optional: true);

        /// <summary>Defines the maximum distance to be left between the object and the edge of the page.</summary>
        public MarginModel Padding => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the scrollable region of diagram.</summary>
        public Property<FusionDiagramScrollLimit> ScrollLimit => Property<FusionDiagramScrollLimit>(optional: true);

        /// <summary>Defines the scrollable area of diagram.</summary>
        public Rect ScrollableArea => LiveObject<Rect>(optional: true);

        /// <summary>Defines vertical offset of the scroller.</summary>
        public Property<double> VerticalOffset => Property<double>(optional: true);

        /// <summary>Allows to read the viewport height of the diagram.</summary>
        public Property<double> ViewPortHeight => Property<double>(optional: true);

        /// <summary>Allows to read the viewport width of the diagram.</summary>
        public Property<double> ViewPortWidth => Property<double>(optional: true);

        /// <summary>Specifies the percentage of scale value for each ZoomIn or ZoomOut functionality.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Defines the scrollable area of diagram.</summary>
        public ReadOnly<Rect?> ScrollableAreaSource => ReadOnly<Rect?>(name: "scrollableArea", optional: true);
    }

    /// <summary>ISegmentChangeEventArgs - ISegmentChangeEventArgs triggered when we drag the segment thumb of Orthogonal/ Straight /Bezier connector.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ISegmentChangeEventArgs")]
    public sealed class ISegmentChangeEventArgs : JsObject
    {
        /// <summary>Returns whether to cancel the change or not when the event state is Start.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets newValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public ISegmentChangeEventArgsNewValue NewValue => LiveObject<ISegmentChangeEventArgsNewValue>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public ISegmentChangeEventArgsOldValue OldValue => LiveObject<ISegmentChangeEventArgsOldValue>();

        /// <summary>Gets segment, which EJ2 passes here at run time (seen by the probe).</summary>
        public ISegmentChangeEventArgsSegment Segment => LiveObject<ISegmentChangeEventArgsSegment>();

        /// <summary>Returns the connector, the segment of which is being dragged.</summary>
        public ConnectorModel Source => LiveObject<ConnectorModel>();

        /// <summary>Returns the current state of segment change event (Start, Progress, Completed).</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>ISegmentCollectionChangeEventArgs notifies while the segments are added or removed from the connector.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ISegmentCollectionChangeEventArgs")]
    public sealed class ISegmentCollectionChangeEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the selected element.</summary>
        public ConnectorModel Element => LiveObject<ConnectorModel>();

        /// <summary>returns the type of the collection change.</summary>
        public Property<FusionDiagramChangeType> Type => Property<FusionDiagramChangeType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>ISelectionChangeEventArgs notifies when the node/connector are select.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ISelectionChangeEventArgs")]
    public sealed class ISelectionChangeEventArgs : JsObject
    {
        /// <summary>returns whether or not to cancel the selection change event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the actual cause of the event.</summary>
        public Property<FusionDiagramDiagramAction> Cause => Property<FusionDiagramDiagramAction>();

        /// <summary>Triggers before and after adding the selection to the object.</summary>
        public Property<FusionDiagramEventState> State => Property<FusionDiagramEventState>();

        /// <summary>returns whether the item is added or removed from the selection list.</summary>
        public Property<FusionDiagramChangeType> Type => Property<FusionDiagramChangeType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SerializationSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SerializationSettingsModel")]
    public sealed class SerializationSettingsModel : JsObject
    {
        /// <summary>Enables or Disables serialization of default values.</summary>
        public Property<bool> PreventDefaults => Property<bool>(optional: true);
    }

    /// <summary>ISizeChangeEventArgs notifies when the node are resized.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ISizeChangeEventArgs")]
    public sealed class ISizeChangeEventArgs : JsObject
    {
        /// <summary>specify whether or not to cancel the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the new width, height, offsetX and offsetY values of the element that is being resized.</summary>
        public SelectorModel NewValue => LiveObject<SelectorModel>();

        /// <summary>returns the previous width, height, offsetX and offsetY values of the element that is being resized.</summary>
        public SelectorModel OldValue => LiveObject<SelectorModel>();

        /// <summary>returns the node that is selected for resizing.</summary>
        public SelectorModel Source => LiveObject<SelectorModel>(optional: true);

        /// <summary>returns the state of size change event (Start, Progress, Completed).</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>returns the new width, height, offsetX and offsetY values of the element that is being resized.</summary>
        public ReadOnly<SelectorModel> NewValueSource => ReadOnly<SelectorModel>(name: "newValue");

        /// <summary>returns the previous width, height, offsetX and offsetY values of the element that is being resized.</summary>
        public ReadOnly<SelectorModel> OldValueSource => ReadOnly<SelectorModel>(name: "oldValue");

        /// <summary>returns the node that is selected for resizing.</summary>
        public ReadOnly<SelectorModel?> SourceSource => ReadOnly<SelectorModel?>(name: "source", optional: true);
    }

    /// <summary>Interface for a class SnapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "SnapSettingsModel")]
    public sealed class SnapSettingsModel : JsObject
    {
        /// <summary>Constraints for gridlines and snapping None - Snapping does not happen ShowHorizontalLines - Displays only the horizontal gridlines in diagram.</summary>
        public Property<FusionDiagramSnapConstraints> Constraints => Property<FusionDiagramSnapConstraints>(optional: true);

        /// <summary>Defines the diagram Grid pattern.</summary>
        public Property<FusionDiagramGridType> GridType => Property<FusionDiagramGridType>(optional: true);

        /// <summary>Defines the horizontal gridlines html typescript let horizontalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1' }; let verticalGridlines: GridlinesModel = {lineColor: 'black', lineDashArray: '1,1'}; let diagram: Diagram = new Diagram({ ...</summary>
        public GridlinesModel HorizontalGridlines => LiveObject<GridlinesModel>(optional: true);

        /// <summary>Defines the angle by which the object needs to be snapped.</summary>
        public Property<double> SnapAngle => Property<double>(optional: true);

        /// <summary>Defines the color of snapping lines.</summary>
        public Property<string> SnapLineColor => Property<string>(optional: true);

        /// <summary>Sets the minimum distance between the selected object and the nearest object.</summary>
        public Property<double> SnapObjectDistance => Property<double>(optional: true);

        /// <summary>Defines the vertical gridlines.</summary>
        public GridlinesModel VerticalGridlines => LiveObject<GridlinesModel>(optional: true);
    }

    /// <summary>IEndChangeEventArgs notifies when the connector end point is resized.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "IEndChangeEventArgs")]
    public sealed class IEndChangeEventArgs : JsObject
    {
        /// <summary>returns whether to cancel the change or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>returns the connector, the source / target point which is being dragged.</summary>
        public ConnectorModel Connector => LiveObject<ConnectorModel>();

        /// <summary>returns the current point of the connector.</summary>
        public PointModel NewValue => LiveObject<PointModel>();

        /// <summary>returns the previous point of the connector.</summary>
        public PointModel OldValue => LiveObject<PointModel>();

        /// <summary>returns the source node of the element.</summary>
        public Property<string> SourceNode => Property<string>(optional: true);

        /// <summary>returns the source port of the element.</summary>
        public Property<string> SourcePort => Property<string>(optional: true);

        /// <summary>returns the state of connection end point dragging (starting, dragging, completed).</summary>
        public Property<FusionDiagramState> State => Property<FusionDiagramState>();

        /// <summary>returns the target node of the element.</summary>
        public ReadOnly<string?> TargetNode => ReadOnly<string?>();

        /// <summary>returns the target port of the element.</summary>
        public ReadOnly<string?> TargetPort => ReadOnly<string?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>ITextEditEventArgs - ITextEditEventArgs notifies when the label of an element undergoes editing.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ITextEditEventArgs")]
    public sealed class ITextEditEventArgs : JsObject
    {
        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotation Annotation => LiveObject<ITextEditEventArgsAnnotation>();

        /// <summary>returns whether to cancel the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElement Element => LiveObject<ITextEditEventArgsElement>();

        /// <summary>returns the new text value of the element.</summary>
        public Property<string> NewValue => Property<string>();

        /// <summary>returns the old text value of the element.</summary>
        public Property<string> OldValue => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Property<FusionDiagramTooltipMode> OpenOn => Property<FusionDiagramTooltipMode>(optional: true);

        /// <summary>Defines the position of the Tooltip.</summary>
        public Property<FusionDiagramPosition> Position => Property<FusionDiagramPosition>(optional: true);

        /// <summary>Defines the relative mode of the Tooltip Object - sets the tooltip position relative to the node Mouse - sets the tooltip position relative to the mouse.</summary>
        public Property<FusionDiagramTooltipRelativeMode> RelativeMode => Property<FusionDiagramTooltipRelativeMode>(optional: true);

        /// <summary>Defines if the Tooltip has tip pointer or not.</summary>
        public Property<bool> ShowTipPointer => Property<bool>(optional: true);

        /// <summary>Sets the width of the Tooltip.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Sets the width of the Tooltip.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.userHandleTemplate.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.userHandleTemplate")]
    public sealed class UserHandleTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public UserHandleTemplateArgsMargin Margin => LiveObject<UserHandleTemplateArgsMargin>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets offset, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Offset => Property<double>();

        /// <summary>Gets pathData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PathData => Property<string>();

        /// <summary>Gets side, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Side => Property<string>();
    }

    /// <summary>Interface for a class PathAnnotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PathAnnotationModel")]
    public sealed class PathAnnotationModel : JsObject
    {
        /// <summary>Sets the segment alignment of annotation Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
        public Property<FusionDiagramAnnotationAlignment> Alignment => Property<FusionDiagramAnnotationAlignment>(optional: true);

        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionDiagramAnnotationType> AnnotationType => Property<FusionDiagramAnnotationType>(optional: true);

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionDiagramAnnotationConstraints> Constraints => Property<FusionDiagramAnnotationConstraints>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Sets the displacement of an annotation from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramRotationReference> RotationReference => Property<FusionDiagramRotationReference>(optional: true);

        /// <summary>Enable/Disable the angle based on the connector segment.</summary>
        public Property<bool> SegmentAngle => Property<bool>(optional: true);

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionDiagramAnnotationTypes> Type => Property<FusionDiagramAnnotationTypes>(optional: true);

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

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
        public Property<FusionDiagramControlPointsVisibility> ControlPointsVisibility => Property<FusionDiagramControlPointsVisibility>(optional: true);

        /// <summary>Defines the editing mode of intermediate point of two bezier curve.</summary>
        public Property<FusionDiagramBezierSegmentEditOrientation> SegmentEditOrientation => Property<FusionDiagramBezierSegmentEditOrientation>(optional: true);

        /// <summary>Defines the value to maintain the smoothness between the neighboring bezier curves.</summary>
        public Property<FusionDiagramBezierSmoothness> Smoothness => Property<FusionDiagramBezierSmoothness>(optional: true);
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
        public Property<FusionDiagramAnnotationAlignment> Alignment => Property<FusionDiagramAnnotationAlignment>(optional: true);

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

    /// <summary>Interface for a class PathPort.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PathPortModel")]
    public sealed class PathPortModel : JsObject
    {
        /// <summary>Sets the segment alignment of ports Center - Aligns the ports at the center of a connector segment Before - Aligns the ports before a connector segment After - Aligns the ports after a connector segment.</summary>
        public Property<FusionDiagramAnnotationAlignment> Alignment => Property<FusionDiagramAnnotationAlignment>(optional: true);

        /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
        public Property<FusionDiagramPortConnectionDirection> ConnectionDirection => Property<FusionDiagramPortConnectionDirection>(optional: true);

        /// <summary>Defines the constraints of port.</summary>
        public Property<FusionDiagramPortConstraints> Constraints => Property<FusionDiagramPortConstraints>(optional: true);

        /// <summary>Sets the displacement of an ports from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the height of the port.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramPortShapes> Shape => Property<FusionDiagramPortShapes>(optional: true);

        /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);

        /// <summary>defines the tooltip for the Ports.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

        /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
        public Property<FusionDiagramPortVisibility> Visibility => Property<FusionDiagramPortVisibility>(optional: true);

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
        public Property<FusionDiagramDecoratorShapes> Shape => Property<FusionDiagramDecoratorShapes>(optional: true);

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
        public Property<FusionDiagramPortConnectionDirection> ConnectionDirection => Property<FusionDiagramPortConnectionDirection>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets/Sets the corners of the rectangular bounds.</summary>
        public Corners Corners => LiveObject<Corners>();

        /// <summary>Defines the description of the diagram element.</summary>
        public Property<string> Description => Property<string>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Sets/Gets the mirror image of diagram element in both horizontal and vertical directions FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent.</summary>
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>();

        /// <summary>Sets/Gets the element that is to be flipped in assigned flip direction along with the node.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>();

        /// <summary>returns whether the container has child elements or not.</summary>
        public MethodResult<bool> HasChildren() => Method<bool>();

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>();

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
        public Property<FusionDiagramRelativeMode> RelativeMode => Property<FusionDiagramRelativeMode>();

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
        public Property<FusionDiagramTransform> Transform => Property<FusionDiagramTransform>();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public ReadOnly<Rect> BoundsSource => ReadOnly<Rect>(name: "bounds");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
    }

    /// <summary>Interface for a class ShapeAnnotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ShapeAnnotationModel")]
    public sealed class ShapeAnnotationModel : JsObject
    {
        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionDiagramAnnotationType> AnnotationType => Property<FusionDiagramAnnotationType>(optional: true);

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionDiagramAnnotationConstraints> Constraints => Property<FusionDiagramAnnotationConstraints>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramRotationReference> RotationReference => Property<FusionDiagramRotationReference>(optional: true);

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionDiagramAnnotationTypes> Type => Property<FusionDiagramAnnotationTypes>(optional: true);

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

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
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramIconShapes> Shape => Property<FusionDiagramIconShapes>(optional: true);

        /// <summary>Defines how the Icon has to be Vertically aligned.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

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
        public Property<FusionDiagramOrientation> Orientation => Property<FusionDiagramOrientation>(optional: true);

        /// <summary>Defines the type of the container.</summary>
        public Property<FusionDiagramContainerTypes> Type => Property<FusionDiagramContainerTypes>(optional: true);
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
        public Property<FusionDiagramOrientation> Assistants => Property<FusionDiagramOrientation>();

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
        public Property<FusionDiagramOrientation> Orientation => Property<FusionDiagramOrientation>();

        /// <summary>Defines the row for the layout.</summary>
        public Property<double> Rows => Property<double>();

        /// <summary>Defines the type for the subtree.</summary>
        public Property<FusionDiagramSubTreeAlignments> Type => Property<FusionDiagramSubTreeAlignments>();
    }

    /// <summary>Interface for a class PointPort.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PointPortModel")]
    public sealed class PointPortModel : JsObject
    {
        /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
        public Property<FusionDiagramPortConnectionDirection> ConnectionDirection => Property<FusionDiagramPortConnectionDirection>(optional: true);

        /// <summary>Defines the constraints of port.</summary>
        public Property<FusionDiagramPortConstraints> Constraints => Property<FusionDiagramPortConstraints>(optional: true);

        /// <summary>Sets the height of the port.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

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
        public Property<FusionDiagramPortShapes> Shape => Property<FusionDiagramPortShapes>(optional: true);

        /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);

        /// <summary>defines the tooltip for the Ports.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

        /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
        public Property<FusionDiagramPortVisibility> Visibility => Property<FusionDiagramPortVisibility>(optional: true);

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

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject")]
    public sealed class IClickEventArgsActualObject : JsObject
    {
        /// <summary>Gets allowNodeOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets connectionPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectExpandIcon ExpandIcon => LiveObject<IClickEventArgsActualObjectExpandIcon>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectMargin Margin => LiveObject<IClickEventArgsActualObjectMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectPivot Pivot => LiveObject<IClickEventArgsActualObjectPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectShape Shape => LiveObject<IClickEventArgsActualObjectShape>();

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectSourceDecorator SourceDecorator => LiveObject<IClickEventArgsActualObjectSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectSourcePoint SourcePoint => LiveObject<IClickEventArgsActualObjectSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectStyle Style => LiveObject<IClickEventArgsActualObjectStyle>();

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectTargetDecorator TargetDecorator => LiveObject<IClickEventArgsActualObjectTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectTargetPoint TargetPoint => LiveObject<IClickEventArgsActualObjectTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectTooltip Tooltip => LiveObject<IClickEventArgsActualObjectTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Width => Property<double?>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsActualObjectWrapper Wrapper => LiveObject<IClickEventArgsActualObjectWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element")]
    public sealed class IClickEventArgsElement : JsObject
    {
        /// <summary>Gets allowNodeOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets collapseIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementCollapseIcon CollapseIcon => LiveObject<IClickEventArgsElementCollapseIcon>(optional: true);

        /// <summary>Gets commandManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementCommandManager CommandManager => LiveObject<IClickEventArgsElementCommandManager>(optional: true);

        /// <summary>Gets connectionPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>(optional: true);

        /// <summary>Gets contextMenuSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementContextMenuSettings ContextMenuSettings => LiveObject<IClickEventArgsElementContextMenuSettings>(optional: true);

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets dataSourceSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementDataSourceSettings DataSourceSettings => LiveObject<IClickEventArgsElementDataSourceSettings>(optional: true);

        /// <summary>Gets diagramSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementDiagramSettings DiagramSettings => LiveObject<IClickEventArgsElementDiagramSettings>(optional: true);

        /// <summary>Gets disableConnectors, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableConnectors => Property<bool>(optional: true);

        /// <summary>Gets disableNodes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableNodes => Property<bool>(optional: true);

        /// <summary>Gets enableCollaborativeEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableCollaborativeEditing => Property<bool>(optional: true);

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementExpandIcon ExpandIcon => LiveObject<IClickEventArgsElementExpandIcon>(optional: true);

        /// <summary>Gets fill, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>(optional: true);

        /// <summary>Gets handleStrokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HandleStrokeColor => Property<string>(optional: true);

        /// <summary>Gets handleStrokeWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HandleStrokeWidth => Property<double>(optional: true);

        /// <summary>Gets historyManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementHistoryManager HistoryManager => LiveObject<IClickEventArgsElementHistoryManager>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets iconStrokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IconStrokeColor => Property<string>(optional: true);

        /// <summary>Gets iconStrokeWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> IconStrokeWidth => Property<double>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets layout, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementLayout Layout => LiveObject<IClickEventArgsElementLayout>(optional: true);

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementMargin Margin => LiveObject<IClickEventArgsElementMargin>(optional: true);

        /// <summary>Gets mode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Mode => Property<string>(optional: true);

        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementModel Model => LiveObject<IClickEventArgsElementModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets padding, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementPadding Padding => LiveObject<IClickEventArgsElementPadding>(optional: true);

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementPageSettings PageSettings => LiveObject<IClickEventArgsElementPageSettings>(optional: true);

        /// <summary>Gets pathColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PathColor => Property<string>(optional: true);

        /// <summary>Gets pathData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementPivot Pivot => LiveObject<IClickEventArgsElementPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets rulerSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementRulerSettings RulerSettings => LiveObject<IClickEventArgsElementRulerSettings>(optional: true);

        /// <summary>Gets scrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementScrollSettings ScrollSettings => LiveObject<IClickEventArgsElementScrollSettings>(optional: true);

        /// <summary>Gets selectedItems, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementSelectedItems SelectedItems => LiveObject<IClickEventArgsElementSelectedItems>(optional: true);

        /// <summary>Gets serializationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementSerializationSettings SerializationSettings => LiveObject<IClickEventArgsElementSerializationSettings>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementShape Shape => LiveObject<IClickEventArgsElementShape>(optional: true);

        /// <summary>Gets side, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Side => Property<string>(optional: true);

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>Gets snapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementSnapSettings SnapSettings => LiveObject<IClickEventArgsElementSnapSettings>(optional: true);

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementSourceDecorator SourceDecorator => LiveObject<IClickEventArgsElementSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementSourcePoint SourcePoint => LiveObject<IClickEventArgsElementSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementStyle Style => LiveObject<IClickEventArgsElementStyle>(optional: true);

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementTargetDecorator TargetDecorator => LiveObject<IClickEventArgsElementTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementTargetPoint TargetPoint => LiveObject<IClickEventArgsElementTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tool, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Tool => Property<double>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementTooltip Tooltip => LiveObject<IClickEventArgsElementTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visibility => Property<bool>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IClickEventArgsElementWrapper Wrapper => LiveObject<IClickEventArgsElementWrapper>(optional: true);

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element")]
    public sealed class ICollectionChangeEventArgsElement : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementExpandIcon ExpandIcon => LiveObject<ICollectionChangeEventArgsElementExpandIcon>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementMargin Margin => LiveObject<ICollectionChangeEventArgsElementMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementPivot Pivot => LiveObject<ICollectionChangeEventArgsElementPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementShape Shape => LiveObject<ICollectionChangeEventArgsElementShape>();

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementSourceDecorator SourceDecorator => LiveObject<ICollectionChangeEventArgsElementSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementSourcePoint SourcePoint => LiveObject<ICollectionChangeEventArgsElementSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementStyle Style => LiveObject<ICollectionChangeEventArgsElementStyle>();

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementTargetDecorator TargetDecorator => LiveObject<ICollectionChangeEventArgsElementTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementTargetPoint TargetPoint => LiveObject<ICollectionChangeEventArgsElementTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementTooltip Tooltip => LiveObject<ICollectionChangeEventArgsElementTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public ICollectionChangeEventArgsElementWrapper Wrapper => LiveObject<ICollectionChangeEventArgsElementWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Interface for a class KeyGesture.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "KeyGestureModel")]
    public sealed class KeyGestureModel : JsObject
    {
        /// <summary>Sets a combination of key modifiers, on recognition of which the command will be executed.</summary>
        public Property<FusionDiagramKeyModifiers> KeyModifiers => Property<FusionDiagramKeyModifiers>(optional: true);
    }

    /// <summary>Interface for a class Command.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "CommandModel")]
    public sealed class CommandModel : JsObject
    {
        /// <summary>Check the command is executable at the moment or not.</summary>
        public WriteOnly<string> CanExecute => WriteOnly<string>(optional: true);

        /// <summary>Defines what to be executed when the key combination is recognized.</summary>
        public WriteOnly<string> Execute => WriteOnly<string>(optional: true);

        /// <summary>Defines a combination of keys and key modifiers, on recognition of which the command will be executed html typescript let node: NodeModel; node = { ...</summary>
        public KeyGestureModel Gesture => LiveObject<KeyGestureModel>(optional: true);

        /// <summary>Defines the name of the command.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines any additional parameters that are required at runtime.</summary>
        public Property<string> Parameter => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IConnectionChangeEventArgs.newValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IConnectionChangeEventArgs.newValue")]
    public sealed class IConnectionChangeEventArgsNewValue : JsObject
    {
        /// <summary>Gets nodeId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> NodeId => Property<string>();

        /// <summary>Gets portId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> PortId => Property<string?>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.IConnectionChangeEventArgs.oldValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IConnectionChangeEventArgs.oldValue")]
    public sealed class IConnectionChangeEventArgsOldValue : JsObject
    {
        /// <summary>Gets nodeId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> NodeId => Property<string>();

        /// <summary>Gets portId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> PortId => Property<string?>();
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

    /// <summary>Defines the context menu item model.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ContextMenuItemModel")]
    public sealed class ContextMenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Define the target to show the menu item.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ConnectionDataSource.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ConnectionDataSourceModel")]
    public sealed class ConnectionDataSourceModel : JsObject
    {
        /// <summary>Add CrudAction to connector data source.</summary>
        public CrudActionModel CrudAction => LiveObject<CrudActionModel>(optional: true);

        /// <summary>set an id for connector dataSource.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>define sourceID to connect with connector.</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>define sourcePoint to render connector startPoint.</summary>
        public Property<double?> SourcePointX => Property<double?>(optional: true);

        /// <summary>define sourcePoint to render connector startPoint.</summary>
        public Property<double?> SourcePointY => Property<double?>(optional: true);

        /// <summary>define targetID to connect with connector.</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>define targetPoint to render connector targetPoint.</summary>
        public Property<double?> TargetPointX => Property<double?>(optional: true);

        /// <summary>define targetPoint to render connector targetPoint.</summary>
        public Property<double?> TargetPointY => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class CrudAction.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "CrudActionModel")]
    public sealed class CrudActionModel : JsObject
    {
        /// <summary>set an URL to add a data into database.</summary>
        public Property<string> Create => Property<string>(optional: true);

        /// <summary>set an URL to remove an data in database.</summary>
        public Property<string> Destroy => Property<string>(optional: true);

        /// <summary>set an URL to get a data from database.</summary>
        public Property<string> Read => Property<string>(optional: true);

        /// <summary>set an URL to update the existing data in database.</summary>
        public Property<string> Update => Property<string>(optional: true);
    }

    /// <summary>Interface for a class DataMappingItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DataMappingItemsModel")]
    public sealed class DataMappingItemsModel : JsObject
    {
        /// <summary>Defines the Fields for the Data Map Items.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Defines the property of a Data Map Items.</summary>
        public Property<string> PropertyValue => Property<string>(name: "property", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source")]
    public sealed class IDoubleClickEventArgsSource : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceExpandIcon ExpandIcon => LiveObject<IDoubleClickEventArgsSourceExpandIcon>();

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

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceMargin Margin => LiveObject<IDoubleClickEventArgsSourceMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourcePivot Pivot => LiveObject<IDoubleClickEventArgsSourcePivot>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceShape Shape => LiveObject<IDoubleClickEventArgsSourceShape>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceStyle Style => LiveObject<IDoubleClickEventArgsSourceStyle>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceTooltip Tooltip => LiveObject<IDoubleClickEventArgsSourceTooltip>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDoubleClickEventArgsSourceWrapper Wrapper => LiveObject<IDoubleClickEventArgsSourceWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Interface for a class UserHandle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UserHandleModel")]
    public sealed class UserHandleModel : JsObject
    {
        /// <summary>Defines the background color of user Handle.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the borderColor of user Handle.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Defines the borderWidth of user Handle.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Defines the custom content of the user handle.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the visible of user Handle.</summary>
        public Property<bool> DisableConnectors => Property<bool>(optional: true);

        /// <summary>Defines the visible of user Handle.</summary>
        public Property<bool> DisableNodes => Property<bool>(optional: true);

        /// <summary>Defines the displacement of user Handle.</summary>
        public Property<double> Displacement => Property<double>(optional: true);

        /// <summary>Defines the horizontal alignment of the user handle Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>(optional: true);

        /// <summary>Defines the margin of the user handle.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines the name of user Handle.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the offset of user Handle.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Defines the path color of user Handle.</summary>
        public Property<string> PathColor => Property<string>(optional: true);

        /// <summary>Defines the path data of user Handle.</summary>
        public Property<string> PathData => Property<string>(optional: true);

        /// <summary>Defines the position of user Handle Top - Aligns the user handles at the top of an object Bottom - Aligns the user handles at the bottom of an object Left - Aligns the user handles at the left of an object Right - Aligns the user handles at the right of an object.</summary>
        public Property<FusionDiagramBridgeDirection> Side => Property<FusionDiagramBridgeDirection>(optional: true);

        /// <summary>Defines the size of user Handle.</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>Defines the image source of the user handle.</summary>
        public Property<string> Source => Property<string>(optional: true);

        /// <summary>Used to show tooltip for user handle on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>(optional: true);

        /// <summary>Defines the vertical alignment of the user handle Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>(optional: true);

        /// <summary>Defines the visible of user Handle.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface to specify the drag data in the droppable.</summary>
    [Mirrors("@syncfusion/ej2-base", "DropInfo")]
    public sealed class DropInfo : JsObject
    {
        /// <summary>Specifies the current draggable element.</summary>
        public HTMLElement Draggable => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies the drag target element.</summary>
        public HTMLElement DraggedElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies the current helper element.</summary>
        public HTMLElement Helper => LiveObject<HTMLElement>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source")]
    public sealed class IElementDrawEventArgsSource : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourceExpandIcon ExpandIcon => LiveObject<IElementDrawEventArgsSourceExpandIcon>();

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

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourceMargin Margin => LiveObject<IElementDrawEventArgsSourceMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourcePivot Pivot => LiveObject<IElementDrawEventArgsSourcePivot>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourceShape Shape => LiveObject<IElementDrawEventArgsSourceShape>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourceStyle Style => LiveObject<IElementDrawEventArgsSourceStyle>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IElementDrawEventArgsSourceWrapper Wrapper => LiveObject<IElementDrawEventArgsSourceWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element")]
    public sealed class FixedUserHandleClickEventArgsElement : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementExpandIcon ExpandIcon => LiveObject<FixedUserHandleClickEventArgsElementExpandIcon>();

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

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementMargin Margin => LiveObject<FixedUserHandleClickEventArgsElementMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementPivot Pivot => LiveObject<FixedUserHandleClickEventArgsElementPivot>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementShape Shape => LiveObject<FixedUserHandleClickEventArgsElementShape>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementStyle Style => LiveObject<FixedUserHandleClickEventArgsElementStyle>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementTooltip Tooltip => LiveObject<FixedUserHandleClickEventArgsElementTooltip>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsElementWrapper Wrapper => LiveObject<FixedUserHandleClickEventArgsElementWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.fixedUserHandle")]
    public sealed class FixedUserHandleClickEventArgsFixedUserHandle : JsObject
    {
        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets fill, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Gets handleStrokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HandleStrokeColor => Property<string>();

        /// <summary>Gets handleStrokeWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HandleStrokeWidth => Property<double>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets iconStrokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IconStrokeColor => Property<string>();

        /// <summary>Gets iconStrokeWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> IconStrokeWidth => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsFixedUserHandleMargin Margin => LiveObject<FixedUserHandleClickEventArgsFixedUserHandleMargin>();

        /// <summary>Gets offset, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsFixedUserHandleOffset Offset => LiveObject<FixedUserHandleClickEventArgsFixedUserHandleOffset>();

        /// <summary>Gets padding, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsFixedUserHandlePadding Padding => LiveObject<FixedUserHandleClickEventArgsFixedUserHandlePadding>();

        /// <summary>Gets pathData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PathData => Property<string>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public FixedUserHandleClickEventArgsFixedUserHandleTooltip Tooltip => LiveObject<FixedUserHandleClickEventArgsFixedUserHandleTooltip>();

        /// <summary>Gets visibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visibility => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.fixedUserHandleTemplate.offset.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.fixedUserHandleTemplate.offset")]
    public sealed class FixedUserHandleTemplateArgsOffset : JsObject
    {
        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class HistoryEntry.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "HistoryEntry")]
    public sealed class HistoryEntry : JsObject
    {
        /// <summary>Used to define the object type that is to be added into the entry.</summary>
        public Property<FusionDiagramHistoryEntryType> BlazorHistoryEntryType => Property<FusionDiagramHistoryEntryType>(optional: true);

        /// <summary>Used to stored the entry or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Sets the category for the entry.</summary>
        public Property<FusionDiagramEntryCategory> Category => Property<FusionDiagramEntryCategory>(optional: true);

        /// <summary>Sets the type of the object is added or remove.</summary>
        public Property<FusionDiagramEntryChangeType> ChangeType => Property<FusionDiagramEntryChangeType>(optional: true);

        /// <summary>Used to stored the added node cause.</summary>
        public Property<string> HistoryAction => Property<string>(optional: true);

        /// <summary>Used to indicate last phase to be changed.</summary>
        public Property<bool> IsLastPhase => Property<bool>(optional: true);

        /// <summary>Set the value for undo action is activated.</summary>
        public Property<bool> IsUndo => Property<bool>(optional: true);

        /// <summary>Sets the next the current object.</summary>
        public HistoryEntry Next => LiveObject<HistoryEntry>(optional: true);

        /// <summary>Used to stored the which annotation or port to be changed.</summary>
        public Property<string> ObjectId => Property<string>(optional: true);

        /// <summary>Sets the previous of the current object.</summary>
        public HistoryEntry Previous => LiveObject<HistoryEntry>(optional: true);

        /// <summary>Used to stored the previous phase.</summary>
        public PhaseModel PreviousPhase => LiveObject<PhaseModel>(optional: true);

        /// <summary>Sets the type of the entry to be stored.</summary>
        public Property<FusionDiagramEntryType> Type => Property<FusionDiagramEntryType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as HistoryChangeEventObject.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "HistoryChangeEventObject")]
    public sealed class HistoryChangeEventObject : JsObject
    {
        /// <summary>returns a connector objects.</summary>
        public ConnectorModel Connector => LiveObject<ConnectorModel>(optional: true);

        /// <summary>returns a diagram objects.</summary>
        public DiagramModel Diagram => LiveObject<DiagramModel>(optional: true);

        /// <summary>returns a node objects.</summary>
        public Node Node => LiveObject<Node>(optional: true);

        /// <summary>returns a path annotation objects.</summary>
        public PathAnnotation PathAnnotation => LiveObject<PathAnnotation>(optional: true);

        /// <summary>returns port objects.</summary>
        public PointPortModel PointPortModel => LiveObject<PointPortModel>(optional: true);

        /// <summary>returns a selector objects.</summary>
        public SelectorModel Selector => LiveObject<SelectorModel>(optional: true);

        /// <summary>returns a shape annotation objects.</summary>
        public ShapeAnnotation ShapeAnnotation => LiveObject<ShapeAnnotation>(optional: true);

        /// <summary>returns a diagram objects.</summary>
        public ReadOnly<DiagramModel?> DiagramSource => ReadOnly<DiagramModel?>(name: "diagram", optional: true);

        /// <summary>returns a node objects.</summary>
        public ReadOnly<Node?> NodeSource => ReadOnly<Node?>(name: "node", optional: true);

        /// <summary>returns a selector objects.</summary>
        public ReadOnly<SelectorModel?> SelectorSource => ReadOnly<SelectorModel?>(name: "selector", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label")]
    public sealed class IKeyEventArgsLabel : JsObject
    {
        /// <summary>Gets annotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationType => Property<string>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>();

        /// <summary>Gets hyperlink, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabelHyperlink Hyperlink => LiveObject<IKeyEventArgsLabelHyperlink>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabelMargin Margin => LiveObject<IKeyEventArgsLabelMargin>();

        /// <summary>Gets offset, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabelOffset Offset => LiveObject<IKeyEventArgsLabelOffset>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets rotationReference, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RotationReference => Property<string>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabelStyle Style => LiveObject<IKeyEventArgsLabelStyle>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IKeyEventArgsLabelTooltip Tooltip => LiveObject<IKeyEventArgsLabelTooltip>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visibility => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as ElementOffset.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ElementOffset")]
    public sealed class ElementOffset : JsObject
    {
        /// <summary>returns a object's offset x.</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>returns a object's offset y.</summary>
        public Property<double> OffsetY => Property<double>(optional: true);
    }

    /// <summary>Interface for a class FlowchartLayoutSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "FlowchartLayoutSettingsModel")]
    public sealed class FlowchartLayoutSettingsModel : JsObject
    {
        /// <summary>Specifies the No branch flow direction (when there are two outputs from the flow shape) in the flowchart layout.</summary>
        public Property<FusionDiagramBranchDirection> NoBranchDirection => Property<FusionDiagramBranchDirection>(optional: true);

        /// <summary>Specifies the set of connector’s label text which should be considered as No branch connector in the flowchart layout.</summary>
        public Property<IReadOnlyList<string>> NoBranchValues => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the Yes branch flow direction (when there are two outputs from the flow shape) in the flowchart layout.</summary>
        public Property<FusionDiagramBranchDirection> YesBranchDirection => Property<FusionDiagramBranchDirection>(optional: true);

        /// <summary>Specifies the set of connector’s label text which should be considered as Yes branch connector in the flowchart layout.</summary>
        public Property<IReadOnlyList<string>> YesBranchValues => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Defines the tree information for the layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "TreeInfo")]
    public sealed class TreeInfo : JsObject
    {
        /// <summary>Mirrors EJ2's assistants.</summary>
        public Property<IReadOnlyList<string>> Assistants => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's canEnableSubTree.</summary>
        public Property<bool> CanEnableSubTree => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's children.</summary>
        public Property<IReadOnlyList<string>> Children => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's enableRouting.</summary>
        public Property<bool> EnableRouting => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's getAssistantDetails.</summary>
        public AssistantsDetails GetAssistantDetails => LiveObject<AssistantsDetails>(optional: true);

        /// <summary>Mirrors EJ2's hasSubTree.</summary>
        public Property<bool> HasSubTree => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isRootInverse.</summary>
        public Property<bool> IsRootInverse => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's level.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's offset.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's orientation.</summary>
        public Property<FusionDiagramOrientation> Orientation => Property<FusionDiagramOrientation>(optional: true);

        /// <summary>Mirrors EJ2's rows.</summary>
        public Property<double> Rows => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<FusionDiagramSubTreeAlignments> Type => Property<FusionDiagramSubTreeAlignments>(optional: true);
    }

    /// <summary>Interface for a class UmlSequenceFragment.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceFragmentModel")]
    public sealed class UmlSequenceFragmentModel : JsObject
    {
        /// <summary>Defines the conditions and corresponding message/fragment references associated with this fragment.</summary>
        public LiveObjects<UmlSequenceFragmentConditionModel> Conditions => LiveObjects<UmlSequenceFragmentConditionModel>(optional: true);

        /// <summary>A unique identifier for the fragment.</summary>
        public WriteOnly<double> IdNumber => WriteOnly<double>(name: "id", optional: true);

        /// <summary>A unique identifier for the fragment.</summary>
        public WriteOnly<string> Id => WriteOnly<string>(optional: true);

        /// <summary>Specifies the type of the fragment, such as 'Alternative', 'Loop', or 'Optional'.</summary>
        public Property<FusionDiagramUmlSequenceFragmentType> Type => Property<FusionDiagramUmlSequenceFragmentType>(optional: true);
    }

    /// <summary>Interface for a class UmlSequenceMessage.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceMessageModel")]
    public sealed class UmlSequenceMessageModel : JsObject
    {
        /// <summary>Defines the text content or label displayed for the message in the sequence diagram.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>The ID of the participant that sends the message.</summary>
        public WriteOnly<double> FromParticipantIDNumber => WriteOnly<double>(name: "fromParticipantID", optional: true);

        /// <summary>The ID of the participant that sends the message.</summary>
        public WriteOnly<string> FromParticipantID => WriteOnly<string>(optional: true);

        /// <summary>A unique identifier for the message.</summary>
        public WriteOnly<double> IdNumber => WriteOnly<double>(name: "id", optional: true);

        /// <summary>A unique identifier for the message.</summary>
        public WriteOnly<string> Id => WriteOnly<string>(optional: true);

        /// <summary>The ID of the participant that receives the message.</summary>
        public WriteOnly<double> ToParticipantIDNumber => WriteOnly<double>(name: "toParticipantID", optional: true);

        /// <summary>The ID of the participant that receives the message.</summary>
        public WriteOnly<string> ToParticipantID => WriteOnly<string>(optional: true);

        /// <summary>Specifies the type of the message, such as synchronous, asynchronous, reply, etc.</summary>
        public Property<FusionDiagramUmlSequenceMessageType> Type => Property<FusionDiagramUmlSequenceMessageType>(optional: true);
    }

    /// <summary>Interface for a class UmlSequenceParticipant.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceParticipantModel")]
    public sealed class UmlSequenceParticipantModel : JsObject
    {
        /// <summary>A list of activation boxes for this participant.</summary>
        public LiveObjects<UmlSequenceActivationBoxModel> ActivationBoxes => LiveObjects<UmlSequenceActivationBoxModel>(optional: true);

        /// <summary>The display content of the participant (e.g., class name or actor label).</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>A unique identifier for the participant.</summary>
        public WriteOnly<double> IdNumber => WriteOnly<double>(name: "id", optional: true);

        /// <summary>A unique identifier for the participant.</summary>
        public WriteOnly<string> Id => WriteOnly<string>(optional: true);

        /// <summary>Indicates whether the participant is an actor.</summary>
        public Property<bool> IsActor => Property<bool>(optional: true);

        /// <summary>Specifies whether to show a destruction marker (X) at the end of the participant's lifeline.</summary>
        public Property<bool> ShowDestructionMarker => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject")]
    public sealed class IMouseEventArgsActualObject : JsObject
    {
        /// <summary>Gets allowNodeOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets connectionPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectExpandIcon ExpandIcon => LiveObject<IMouseEventArgsActualObjectExpandIcon>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectMargin Margin => LiveObject<IMouseEventArgsActualObjectMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectPivot Pivot => LiveObject<IMouseEventArgsActualObjectPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectShape Shape => LiveObject<IMouseEventArgsActualObjectShape>();

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectSourceDecorator SourceDecorator => LiveObject<IMouseEventArgsActualObjectSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectSourcePoint SourcePoint => LiveObject<IMouseEventArgsActualObjectSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectStyle Style => LiveObject<IMouseEventArgsActualObjectStyle>();

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectTargetDecorator TargetDecorator => LiveObject<IMouseEventArgsActualObjectTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectTargetPoint TargetPoint => LiveObject<IMouseEventArgsActualObjectTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectTooltip Tooltip => LiveObject<IMouseEventArgsActualObjectTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Width => Property<double?>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsActualObjectWrapper Wrapper => LiveObject<IMouseEventArgsActualObjectWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element")]
    public sealed class IMouseEventArgsElement : JsObject
    {
        /// <summary>Gets allowNodeOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets connectionPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementExpandIcon ExpandIcon => LiveObject<IMouseEventArgsElementExpandIcon>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementMargin Margin => LiveObject<IMouseEventArgsElementMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementPivot Pivot => LiveObject<IMouseEventArgsElementPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementShape Shape => LiveObject<IMouseEventArgsElementShape>();

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementSourceDecorator SourceDecorator => LiveObject<IMouseEventArgsElementSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementSourcePoint SourcePoint => LiveObject<IMouseEventArgsElementSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementStyle Style => LiveObject<IMouseEventArgsElementStyle>();

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementTargetDecorator TargetDecorator => LiveObject<IMouseEventArgsElementTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementTargetPoint TargetPoint => LiveObject<IMouseEventArgsElementTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementTooltip Tooltip => LiveObject<IMouseEventArgsElementTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseEventArgsElementWrapper Wrapper => LiveObject<IMouseEventArgsElementWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>The WheelEvent interface represents events that occur due to the user moving a mouse wheel or similar input device.</summary>
    [Mirrors("lib.dom", "WheelEvent")]
    public sealed class WheelEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate.margin")]
    public sealed class NodeTemplateArgsMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate.pivot")]
    public sealed class NodeTemplateArgsPivot : JsObject
    {
        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate.shape")]
    public sealed class NodeTemplateArgsShape : JsObject
    {
        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate.wrapper")]
    public sealed class NodeTemplateArgsWrapper : JsObject
    {
        /// <summary>Gets actualSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public NodeTemplateArgsWrapperActualSize ActualSize => LiveObject<NodeTemplateArgsWrapperActualSize>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();
    }

    /// <summary>Interface for a class FixedUserHandle.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "FixedUserHandleModel")]
    public sealed class FixedUserHandleModel : JsObject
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

    /// <summary>Size defines and processes the size(width/height) of the objects.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Sets the height of an object.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the width of an object.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class Background.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "BackgroundModel")]
    public sealed class BackgroundModel : JsObject
    {
        /// <summary>Defines how to align the background image over the diagram area.</summary>
        public Property<FusionDiagramImageAlignment> Align => Property<FusionDiagramImageAlignment>(optional: true);

        /// <summary>Defines the background color of diagram.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines how the background image should be scaled/stretched None - Scale value will be set as None for the image Meet - Scale value Meet will be set for the image Slice - Scale value Slice will be set for the image.</summary>
        public Property<FusionDiagramScale> Scale => Property<FusionDiagramScale>(optional: true);

        /// <summary>Defines the source of the background image html typescript let background: BackgroundModel = { source: 'https://www.w3schools.com/images/w3schools_green.jpg', scale: 'Slice', align: 'XMinYMin' }; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<string> Source => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FitOptions.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "FitOptionsModel")]
    public sealed class FitOptionsModel : JsObject
    {
        /// <summary>Enables/Disables fit while render.</summary>
        public Property<bool> CanFit => Property<bool>(optional: true);

        /// <summary>Enables/Disables zooming to fit the smaller content into larger viewport.</summary>
        public Property<bool> CanZoomIn => Property<bool>(optional: true);

        /// <summary>Defines the custom region that has to be fit into the viewport.</summary>
        public Rect CustomBounds => LiveObject<Rect>(optional: true);

        /// <summary>Defines the space to be left between the viewport and the content.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Defines whether the diagram has to be horizontally/vertically fit into the viewport.</summary>
        public Property<FusionDiagramFitModes> Mode => Property<FusionDiagramFitModes>(optional: true);

        /// <summary>Defines the region that has to be fit into the viewport.</summary>
        public Property<FusionDiagramDiagramRegions> Region => Property<FusionDiagramDiagramRegions>(optional: true);

        /// <summary>Defines the custom region that has to be fit into the viewport.</summary>
        public ReadOnly<Rect?> CustomBoundsSource => ReadOnly<Rect?>(name: "customBounds", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element")]
    public sealed class IPropertyChangeEventArgsElement : JsObject
    {
        /// <summary>Gets allowNodeOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowNodeOverlap => Property<bool>(optional: true);

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets bridgeDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BridgeDirection => Property<string>(optional: true);

        /// <summary>Gets collapseIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementCollapseIcon CollapseIcon => LiveObject<IPropertyChangeEventArgsElementCollapseIcon>(optional: true);

        /// <summary>Gets commandManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementCommandManager CommandManager => LiveObject<IPropertyChangeEventArgsElementCommandManager>(optional: true);

        /// <summary>Gets connectionPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectionPadding => Property<double>(optional: true);

        /// <summary>Gets connectorSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorSpacing => Property<double>(optional: true);

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets contextMenuSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementContextMenuSettings ContextMenuSettings => LiveObject<IPropertyChangeEventArgsElementContextMenuSettings>(optional: true);

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>Gets dataSourceSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementDataSourceSettings DataSourceSettings => LiveObject<IPropertyChangeEventArgsElementDataSourceSettings>(optional: true);

        /// <summary>Gets diagramSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementDiagramSettings DiagramSettings => LiveObject<IPropertyChangeEventArgsElementDiagramSettings>(optional: true);

        /// <summary>Gets drawingObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementDrawingObject DrawingObject => LiveObject<IPropertyChangeEventArgsElementDrawingObject>(optional: true, nullable: true);

        /// <summary>Gets enableCollaborativeEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool?> EnableCollaborativeEditing => Property<bool?>(optional: true);

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Gets excludeFromLayout, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ExcludeFromLayout => Property<bool>(optional: true);

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementExpandIcon ExpandIcon => LiveObject<IPropertyChangeEventArgsElementExpandIcon>(optional: true);

        /// <summary>Gets flip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Flip => Property<double>(optional: true);

        /// <summary>Gets flipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FlipMode => Property<string>(optional: true);

        /// <summary>Gets historyManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementHistoryManager HistoryManager => LiveObject<IPropertyChangeEventArgsElementHistoryManager>(optional: true);

        /// <summary>Gets hitPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> HitPadding => Property<double>(optional: true);

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets layout, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementLayout Layout => LiveObject<IPropertyChangeEventArgsElementLayout>(optional: true);

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementMargin Margin => LiveObject<IPropertyChangeEventArgsElementMargin>(optional: true);

        /// <summary>Gets mode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Mode => Property<string>(optional: true);

        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementModel Model => LiveObject<IPropertyChangeEventArgsElementModel>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementPageSettings PageSettings => LiveObject<IPropertyChangeEventArgsElementPageSettings>(optional: true);

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementPivot Pivot => LiveObject<IPropertyChangeEventArgsElementPivot>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets rulerSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementRulerSettings RulerSettings => LiveObject<IPropertyChangeEventArgsElementRulerSettings>(optional: true);

        /// <summary>Gets scrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementScrollSettings ScrollSettings => LiveObject<IPropertyChangeEventArgsElementScrollSettings>(optional: true);

        /// <summary>Gets segmentThumbShape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SegmentThumbShape => Property<string>(optional: true);

        /// <summary>Gets segmentThumbSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SegmentThumbSize => Property<double>(optional: true);

        /// <summary>Gets selectedItems, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementSelectedItems SelectedItems => LiveObject<IPropertyChangeEventArgsElementSelectedItems>(optional: true);

        /// <summary>Gets serializationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementSerializationSettings SerializationSettings => LiveObject<IPropertyChangeEventArgsElementSerializationSettings>(optional: true);

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementShape Shape => LiveObject<IPropertyChangeEventArgsElementShape>(optional: true);

        /// <summary>Gets snapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementSnapSettings SnapSettings => LiveObject<IPropertyChangeEventArgsElementSnapSettings>(optional: true);

        /// <summary>Gets sourceDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementSourceDecorator SourceDecorator => LiveObject<IPropertyChangeEventArgsElementSourceDecorator>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SourcePadding => Property<double>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementSourcePoint SourcePoint => LiveObject<IPropertyChangeEventArgsElementSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementStyle Style => LiveObject<IPropertyChangeEventArgsElementStyle>(optional: true);

        /// <summary>Gets targetDecorator, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementTargetDecorator TargetDecorator => LiveObject<IPropertyChangeEventArgsElementTargetDecorator>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPadding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TargetPadding => Property<double>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementTargetPoint TargetPoint => LiveObject<IPropertyChangeEventArgsElementTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets tool, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Tool => Property<double>(optional: true);

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementTooltip Tooltip => LiveObject<IPropertyChangeEventArgsElementTooltip>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsElementWrapper Wrapper => LiveObject<IPropertyChangeEventArgsElementWrapper>(optional: true);

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue")]
    public sealed class IPropertyChangeEventArgsNewValue : JsObject
    {
        /// <summary>Gets annotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueAnnotations Annotations => LiveObject<IPropertyChangeEventArgsNewValueAnnotations>(optional: true);

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueMargin Margin => LiveObject<IPropertyChangeEventArgsNewValueMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets scrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueScrollSettings ScrollSettings => LiveObject<IPropertyChangeEventArgsNewValueScrollSettings>(optional: true);

        /// <summary>Gets selectedItems, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueSelectedItems SelectedItems => LiveObject<IPropertyChangeEventArgsNewValueSelectedItems>(optional: true);

        /// <summary>Gets snapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueSnapSettings SnapSettings => LiveObject<IPropertyChangeEventArgsNewValueSnapSettings>(optional: true);

        /// <summary>Gets sourceID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceID => Property<string>(optional: true);

        /// <summary>Gets sourcePoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueSourcePoint SourcePoint => LiveObject<IPropertyChangeEventArgsNewValueSourcePoint>(optional: true);

        /// <summary>Gets sourcePortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourcePortID => Property<string>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueStyle Style => LiveObject<IPropertyChangeEventArgsNewValueStyle>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsNewValueTargetPoint TargetPoint => LiveObject<IPropertyChangeEventArgsNewValueTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue")]
    public sealed class IPropertyChangeEventArgsOldValue : JsObject
    {
        /// <summary>Gets annotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueAnnotations Annotations => LiveObject<IPropertyChangeEventArgsOldValueAnnotations>(optional: true);

        /// <summary>Gets enableCollaborativeEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableCollaborativeEditing => Property<bool>(optional: true);

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueMargin Margin => LiveObject<IPropertyChangeEventArgsOldValueMargin>(optional: true);

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets scrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueScrollSettings ScrollSettings => LiveObject<IPropertyChangeEventArgsOldValueScrollSettings>(optional: true);

        /// <summary>Gets selectedItems, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueSelectedItems SelectedItems => LiveObject<IPropertyChangeEventArgsOldValueSelectedItems>(optional: true);

        /// <summary>Gets snapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueSnapSettings SnapSettings => LiveObject<IPropertyChangeEventArgsOldValueSnapSettings>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueStyle Style => LiveObject<IPropertyChangeEventArgsOldValueStyle>(optional: true);

        /// <summary>Gets targetID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetID => Property<string>(optional: true);

        /// <summary>Gets targetPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public IPropertyChangeEventArgsOldValueTargetPoint TargetPoint => LiveObject<IPropertyChangeEventArgsOldValueTargetPoint>(optional: true);

        /// <summary>Gets targetPortID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetPortID => Property<string>(optional: true);

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class DiagramRuler.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "DiagramRulerModel")]
    public sealed class DiagramRulerModel : JsObject
    {
        /// <summary>Defines the method which is used to position and arrange the tick elements of the ruler.</summary>
        public WriteOnly<string> ArrangeTick => WriteOnly<string>(optional: true);

        /// <summary>Defines the number of intervals to be present on each segment of the ruler.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Defines the color of the ruler marker brush.</summary>
        public Property<string> MarkerColor => Property<string>(optional: true);

        /// <summary>Defines the orientation of the ruler.</summary>
        public Property<FusionDiagramOrientation> Orientation => Property<FusionDiagramOrientation>(optional: true);

        /// <summary>Defines the textual description of the ruler segment, and the appearance of the ruler ticks of the ruler.</summary>
        public Property<double> SegmentWidth => Property<double>(optional: true);

        /// <summary>Defines the height of the ruler.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Defines and sets the tick alignment of the ruler scale.</summary>
        public Property<FusionDiagramTickAlignment> TickAlignment => Property<FusionDiagramTickAlignment>(optional: true);
    }

    /// <summary>scrollArgs notifies when the scroller had updated.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ScrollValues")]
    public sealed class ScrollValues : JsObject
    {
        /// <summary>returns the CurrentZoom of the scroller.</summary>
        public Property<double> CurrentZoom => Property<double>(name: "CurrentZoom");

        /// <summary>returns the horizontaloffset of the scroller.</summary>
        public Property<double> HorizontalOffset => Property<double>(name: "HorizontalOffset");

        /// <summary>returns the verticalOffset of the scroller.</summary>
        public Property<double> VerticalOffset => Property<double>(name: "VerticalOffset");

        /// <summary>returns the ViewportHeight of the scroller.</summary>
        public Property<double> ViewportHeight => Property<double>(name: "ViewportHeight");

        /// <summary>returns the ViewportWidth of the scroller.</summary>
        public Property<double> ViewportWidth => Property<double>(name: "ViewportWidth");
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source")]
    public sealed class IScrollChangeEventArgsSource : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets bridgeDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BridgeDirection => Property<string>(optional: true);

        /// <summary>Gets commandManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceCommandManager CommandManager => LiveObject<IScrollChangeEventArgsSourceCommandManager>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets contextMenuSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceContextMenuSettings ContextMenuSettings => LiveObject<IScrollChangeEventArgsSourceContextMenuSettings>();

        /// <summary>Gets dataSourceSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceDataSourceSettings DataSourceSettings => LiveObject<IScrollChangeEventArgsSourceDataSourceSettings>();

        /// <summary>Gets diagramSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceDiagramSettings DiagramSettings => LiveObject<IScrollChangeEventArgsSourceDiagramSettings>();

        /// <summary>Gets enableCollaborativeEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool?> EnableCollaborativeEditing => Property<bool?>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets historyManager, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceHistoryManager HistoryManager => LiveObject<IScrollChangeEventArgsSourceHistoryManager>();

        /// <summary>Gets layout, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceLayout Layout => LiveObject<IScrollChangeEventArgsSourceLayout>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets mode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Mode => Property<string>();

        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceModel Model => LiveObject<IScrollChangeEventArgsSourceModel>();

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourcePageSettings PageSettings => LiveObject<IScrollChangeEventArgsSourcePageSettings>();

        /// <summary>Gets rulerSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceRulerSettings RulerSettings => LiveObject<IScrollChangeEventArgsSourceRulerSettings>();

        /// <summary>Gets scrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceScrollSettings ScrollSettings => LiveObject<IScrollChangeEventArgsSourceScrollSettings>();

        /// <summary>Gets selectedItems, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceSelectedItems SelectedItems => LiveObject<IScrollChangeEventArgsSourceSelectedItems>();

        /// <summary>Gets serializationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceSerializationSettings SerializationSettings => LiveObject<IScrollChangeEventArgsSourceSerializationSettings>();

        /// <summary>Gets snapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceSnapSettings SnapSettings => LiveObject<IScrollChangeEventArgsSourceSnapSettings>();

        /// <summary>Gets tool, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Tool => Property<double>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public IScrollChangeEventArgsSourceTooltip Tooltip => LiveObject<IScrollChangeEventArgsSourceTooltip>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.ISegmentChangeEventArgs.newValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ISegmentChangeEventArgs.newValue")]
    public sealed class ISegmentChangeEventArgsNewValue : JsObject
    {
        /// <summary>Gets allowDrag, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDrag => Property<bool>();

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>();

        /// <summary>Gets length, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Length => Property<int>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.ISegmentChangeEventArgs.oldValue.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ISegmentChangeEventArgs.oldValue")]
    public sealed class ISegmentChangeEventArgsOldValue : JsObject
    {
        /// <summary>Gets allowDrag, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDrag => Property<bool>();

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>();

        /// <summary>Gets length, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Length => Property<int>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.ISegmentChangeEventArgs.segment.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ISegmentChangeEventArgs.segment")]
    public sealed class ISegmentChangeEventArgsSegment : JsObject
    {
        /// <summary>Gets allowDrag, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDrag => Property<bool>();

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>();

        /// <summary>Gets length, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Length => Property<int>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class Gridlines.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "GridlinesModel")]
    public sealed class GridlinesModel : JsObject
    {
        /// <summary>A pattern of gaps that defines a set of horizontal/vertical grid dots.</summary>
        public Property<IReadOnlyList<double>> DotIntervals => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Sets the line color of gridlines.</summary>
        public Property<string> LineColor => Property<string>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps used to stroke horizontal grid lines.</summary>
        public Property<string> LineDashArray => Property<string>(optional: true);

        /// <summary>A pattern of lines and gaps that defines a set of horizontal/vertical gridlines.</summary>
        public Property<IReadOnlyList<double>> LineIntervals => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Specifies a set of intervals to snap the objects html typescript let diagram: Diagram = new Diagram({ ...</summary>
        public Property<IReadOnlyList<double>> SnapIntervals => Property<IReadOnlyList<double>>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation")]
    public sealed class ITextEditEventArgsAnnotation : JsObject
    {
        /// <summary>Gets annotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationType => Property<string>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets horizontalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HorizontalAlignment => Property<string>();

        /// <summary>Gets hyperlink, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotationHyperlink Hyperlink => LiveObject<ITextEditEventArgsAnnotationHyperlink>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotationMargin Margin => LiveObject<ITextEditEventArgsAnnotationMargin>();

        /// <summary>Gets offset, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotationOffset Offset => LiveObject<ITextEditEventArgsAnnotationOffset>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets rotationReference, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RotationReference => Property<string>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotationStyle Style => LiveObject<ITextEditEventArgsAnnotationStyle>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsAnnotationTooltip Tooltip => LiveObject<ITextEditEventArgsAnnotationTooltip>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visibility => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element")]
    public sealed class ITextEditEventArgsElement : JsObject
    {
        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>Gets constraints, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Constraints => Property<double>();

        /// <summary>Gets expandIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementExpandIcon ExpandIcon => LiveObject<ITextEditEventArgsElementExpandIcon>();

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

        /// <summary>Gets isExpanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExpanded => Property<bool>();

        /// <summary>Gets margin, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementMargin Margin => LiveObject<ITextEditEventArgsElementMargin>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets pivot, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementPivot Pivot => LiveObject<ITextEditEventArgsElementPivot>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shape, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementShape Shape => LiveObject<ITextEditEventArgsElementShape>();

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementStyle Style => LiveObject<ITextEditEventArgsElementStyle>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementTooltip Tooltip => LiveObject<ITextEditEventArgsElementTooltip>();

        /// <summary>Gets verticalAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> VerticalAlignment => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITextEditEventArgsElementWrapper Wrapper => LiveObject<ITextEditEventArgsElementWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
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

    /// <summary>What EJ2 passes or holds as Diagram.userHandleTemplate.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.userHandleTemplate.margin")]
    public sealed class UserHandleTemplateArgsMargin : JsObject
    {
        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();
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
        public Property<FusionDiagramLinkTarget> HyperlinkOpenState => Property<FusionDiagramLinkTarget>(optional: true);

        /// <summary>Defines the link for hyperlink.</summary>
        public Property<string> Link => Property<string>(optional: true);

        /// <summary>Defines how the link should be decorated.</summary>
        public Property<FusionDiagramTextDecoration> TextDecoration => Property<FusionDiagramTextDecoration>(optional: true);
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
        public Property<FusionDiagramTextAlign> TextAlign => Property<FusionDiagramTextAlign>(optional: true);

        /// <summary>Defines how the text should be decorated.</summary>
        public Property<FusionDiagramTextDecoration> TextDecoration => Property<FusionDiagramTextDecoration>(optional: true);

        /// <summary>Defines how to handle the text when it exceeds the given size.</summary>
        public Property<FusionDiagramTextOverflow> TextOverflow => Property<FusionDiagramTextOverflow>(optional: true);

        /// <summary>Defines how the text should be wrapped, when the text size exceeds some specific bounds WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
        public Property<FusionDiagramTextWrap> TextWrapping => Property<FusionDiagramTextWrap>(optional: true);

        /// <summary>Defines how the white space and new line characters have to be handled PreserveAll - Preserves all empty spaces and empty lines CollapseSpace - Collapses the consequent spaces into one CollapseAll - Collapses all consequent empty spaces and empty lines.</summary>
        public Property<FusionDiagramWhiteSpace> WhiteSpace => Property<FusionDiagramWhiteSpace>(optional: true);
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
        public Property<FusionDiagramTextOverflow> Overflow => Property<FusionDiagramTextOverflow>(optional: true);

        /// <summary>Defines the symbol description.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines how the text should be decorated.</summary>
        public Property<FusionDiagramTextDecoration> TextDecoration => Property<FusionDiagramTextDecoration>(optional: true);

        /// <summary>Defines how to wrap the text WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
        public Property<FusionDiagramTextWrap> Wrap => Property<FusionDiagramTextWrap>(optional: true);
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
        public Property<FusionDiagramPortConnectionDirection> ConnectionDirection => Property<FusionDiagramPortConnectionDirection>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets/Sets the corners of the rectangular bounds.</summary>
        public Corners Corners => LiveObject<Corners>();

        /// <summary>Defines the description of the diagram element.</summary>
        public Property<string> Description => Property<string>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Sets/Gets the mirror image of diagram element in both horizontal and vertical directions FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent.</summary>
        public Property<FusionDiagramFlipDirection> Flip => Property<FusionDiagramFlipDirection>();

        /// <summary>Sets/Gets the element that is to be flipped in assigned flip direction along with the node.</summary>
        public Property<FusionDiagramFlipMode> FlipMode => Property<FusionDiagramFlipMode>();

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>();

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
        public Property<FusionDiagramRelativeMode> RelativeMode => Property<FusionDiagramRelativeMode>();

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
        public Property<FusionDiagramTransform> Transform => Property<FusionDiagramTransform>();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public ReadOnly<Rect> BoundsSource => ReadOnly<Rect>(name: "bounds");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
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

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.expandIcon")]
    public sealed class IClickEventArgsActualObjectExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.margin")]
    public sealed class IClickEventArgsActualObjectMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.pivot")]
    public sealed class IClickEventArgsActualObjectPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.shape")]
    public sealed class IClickEventArgsActualObjectShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.sourceDecorator")]
    public sealed class IClickEventArgsActualObjectSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.sourcePoint")]
    public sealed class IClickEventArgsActualObjectSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.style")]
    public sealed class IClickEventArgsActualObjectStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.targetDecorator")]
    public sealed class IClickEventArgsActualObjectTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.targetPoint")]
    public sealed class IClickEventArgsActualObjectTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.tooltip")]
    public sealed class IClickEventArgsActualObjectTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.actualObject.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.actualObject.wrapper")]
    public sealed class IClickEventArgsActualObjectWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.collapseIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.collapseIcon")]
    public sealed class IClickEventArgsElementCollapseIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.commandManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.commandManager")]
    public sealed class IClickEventArgsElementCommandManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.contextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.contextMenuSettings")]
    public sealed class IClickEventArgsElementContextMenuSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.dataSourceSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.dataSourceSettings")]
    public sealed class IClickEventArgsElementDataSourceSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.diagramSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.diagramSettings")]
    public sealed class IClickEventArgsElementDiagramSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.expandIcon")]
    public sealed class IClickEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.historyManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.historyManager")]
    public sealed class IClickEventArgsElementHistoryManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.layout")]
    public sealed class IClickEventArgsElementLayout : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.margin")]
    public sealed class IClickEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.model.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.model")]
    public sealed class IClickEventArgsElementModel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.padding.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.padding")]
    public sealed class IClickEventArgsElementPadding : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.pageSettings")]
    public sealed class IClickEventArgsElementPageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.pivot")]
    public sealed class IClickEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.rulerSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.rulerSettings")]
    public sealed class IClickEventArgsElementRulerSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.scrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.scrollSettings")]
    public sealed class IClickEventArgsElementScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.selectedItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.selectedItems")]
    public sealed class IClickEventArgsElementSelectedItems : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.serializationSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.serializationSettings")]
    public sealed class IClickEventArgsElementSerializationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.shape")]
    public sealed class IClickEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.snapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.snapSettings")]
    public sealed class IClickEventArgsElementSnapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.sourceDecorator")]
    public sealed class IClickEventArgsElementSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.sourcePoint")]
    public sealed class IClickEventArgsElementSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.style")]
    public sealed class IClickEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.targetDecorator")]
    public sealed class IClickEventArgsElementTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.targetPoint")]
    public sealed class IClickEventArgsElementTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.tooltip")]
    public sealed class IClickEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IClickEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IClickEventArgs.element.wrapper")]
    public sealed class IClickEventArgsElementWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.expandIcon")]
    public sealed class ICollectionChangeEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.margin")]
    public sealed class ICollectionChangeEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.pivot")]
    public sealed class ICollectionChangeEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.shape")]
    public sealed class ICollectionChangeEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.sourceDecorator")]
    public sealed class ICollectionChangeEventArgsElementSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.sourcePoint")]
    public sealed class ICollectionChangeEventArgsElementSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.style")]
    public sealed class ICollectionChangeEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.targetDecorator")]
    public sealed class ICollectionChangeEventArgsElementTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.targetPoint")]
    public sealed class ICollectionChangeEventArgsElementTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.tooltip")]
    public sealed class ICollectionChangeEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ICollectionChangeEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ICollectionChangeEventArgs.element.wrapper")]
    public sealed class ICollectionChangeEventArgsElementWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.expandIcon")]
    public sealed class IDoubleClickEventArgsSourceExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.margin")]
    public sealed class IDoubleClickEventArgsSourceMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.pivot")]
    public sealed class IDoubleClickEventArgsSourcePivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.shape")]
    public sealed class IDoubleClickEventArgsSourceShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.style")]
    public sealed class IDoubleClickEventArgsSourceStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.tooltip")]
    public sealed class IDoubleClickEventArgsSourceTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IDoubleClickEventArgs.source.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IDoubleClickEventArgs.source.wrapper")]
    public sealed class IDoubleClickEventArgsSourceWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.expandIcon")]
    public sealed class IElementDrawEventArgsSourceExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.margin")]
    public sealed class IElementDrawEventArgsSourceMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.pivot")]
    public sealed class IElementDrawEventArgsSourcePivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.shape")]
    public sealed class IElementDrawEventArgsSourceShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.style")]
    public sealed class IElementDrawEventArgsSourceStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IElementDrawEventArgs.source.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IElementDrawEventArgs.source.wrapper")]
    public sealed class IElementDrawEventArgsSourceWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.expandIcon")]
    public sealed class FixedUserHandleClickEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.margin")]
    public sealed class FixedUserHandleClickEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.pivot")]
    public sealed class FixedUserHandleClickEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.shape")]
    public sealed class FixedUserHandleClickEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.style")]
    public sealed class FixedUserHandleClickEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.tooltip")]
    public sealed class FixedUserHandleClickEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.element.wrapper")]
    public sealed class FixedUserHandleClickEventArgsElementWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.margin")]
    public sealed class FixedUserHandleClickEventArgsFixedUserHandleMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.offset.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.offset")]
    public sealed class FixedUserHandleClickEventArgsFixedUserHandleOffset : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.padding.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.padding")]
    public sealed class FixedUserHandleClickEventArgsFixedUserHandlePadding : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.FixedUserHandleClickEventArgs.fixedUserHandle.tooltip")]
    public sealed class FixedUserHandleClickEventArgsFixedUserHandleTooltip : JsObject
    {
    }

    /// <summary>Interface for a class Phase.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PhaseModel")]
    public sealed class PhaseModel : JsObject
    {
        /// <summary>Sets the header collection of the phase.</summary>
        public HeaderModel Header => LiveObject<HeaderModel>(optional: true);

        /// <summary>Sets the id of the phase.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Sets the offset of the phase.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets the style of the phase.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>(optional: true);
    }

    /// <summary>Defines the connector annotation.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "PathAnnotation")]
    public sealed class PathAnnotation : JsObject
    {
        /// <summary>Sets the segment alignment of annotation Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
        public Property<FusionDiagramAnnotationAlignment> Alignment => Property<FusionDiagramAnnotationAlignment>();

        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionDiagramAnnotationType> AnnotationType => Property<FusionDiagramAnnotationType>();

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionDiagramAnnotationConstraints> Constraints => Property<FusionDiagramAnnotationConstraints>();

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Sets the displacement of an annotation from its actual position.</summary>
        public PointModel Displacement => LiveObject<PointModel>();

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>();

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>();

        /// <summary>Sets the hyperlink of the label html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ id: 'label1', content: 'Default Shape', style: { color: 'red' }, hyperlink: { link: 'https://www.google.com', color : 'blue', textDecoration : 'Overline', content : 'google' } }, {content: 'text', constraints: ~AnnotationConstraints.InheritReadOnly }], }]; let diagram: Diagram = new Diagram({ ...</summary>
        public HyperlinkModel Hyperlink => LiveObject<HyperlinkModel>();

        /// <summary>Defines the unique id of the annotation.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets the segment offset of annotation.</summary>
        public Property<double> Offset => Property<double>();

        /// <summary>Sets the rotate angle of the text.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets or sets the reference mode for annotation rotation.</summary>
        public Property<FusionDiagramRotationReference> RotationReference => Property<FusionDiagramRotationReference>();

        /// <summary>Enable/Disable the angle based on the connector segment.</summary>
        public Property<bool> SegmentAngle => Property<bool>();

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>();

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>();

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionDiagramAnnotationTypes> Type => Property<FusionDiagramAnnotationTypes>();

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>();

        /// <summary>Defines the visibility of the label.</summary>
        public Property<bool> Visibility => Property<bool>();

        /// <summary>Sets the width of the text.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Defines the textual description of nodes/connectors with respect to bounds.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "ShapeAnnotation")]
    public sealed class ShapeAnnotation : JsObject
    {
        /// <summary>Defines the type of annotation template String - Defines annotation template to be in string Template - Defines annotation template to be in html content.</summary>
        public Property<FusionDiagramAnnotationType> AnnotationType => Property<FusionDiagramAnnotationType>();

        /// <summary>Enables or disables the default behaviors of the label.</summary>
        public Property<FusionDiagramAnnotationConstraints> Constraints => Property<FusionDiagramAnnotationConstraints>();

        /// <summary>Sets the textual description of the node/connector.</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel DragLimit => LiveObject<MarginModel>();

        /// <summary>Sets the height of the text.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the horizontal alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramHorizontalAlignment> HorizontalAlignment => Property<FusionDiagramHorizontalAlignment>();

        /// <summary>Sets the hyperlink of the label html typescript let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, annotations: [{ id: 'label1', content: 'Default Shape', style: { color: 'red' }, hyperlink: { link: 'https://www.google.com', color : 'blue', textDecoration : 'Overline', content : 'google' } }, {content: 'text', constraints: ~AnnotationConstraints.InheritReadOnly }], }]; let diagram: Diagram = new Diagram({ ...</summary>
        public HyperlinkModel Hyperlink => LiveObject<HyperlinkModel>();

        /// <summary>Defines the unique id of the annotation.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Sets the space to be left between an annotation and its parent node/connector.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets the position of the annotation with respect to its parent bounds.</summary>
        public PointModel Offset => LiveObject<PointModel>();

        /// <summary>Sets the rotate angle of the text.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets or sets the reference mode for annotation rotation.</summary>
        public Property<FusionDiagramRotationReference> RotationReference => Property<FusionDiagramRotationReference>();

        /// <summary>Defines the appearance of the text.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>();

        /// <summary>Sets the textual description of the node/connector.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>This property is used to show tooltip for annotation on mouse over.</summary>
        public DiagramTooltipModel Tooltip => LiveObject<DiagramTooltipModel>();

        /// <summary>Sets the type of the annotation Shape - Sets the annotation type as Shape Path - Sets the annotation type as Path.</summary>
        public Property<FusionDiagramAnnotationTypes> Type => Property<FusionDiagramAnnotationTypes>();

        /// <summary>Sets the vertical alignment of the text with respect to the parent node/connector Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionDiagramVerticalAlignment> VerticalAlignment => Property<FusionDiagramVerticalAlignment>();

        /// <summary>Defines the visibility of the label.</summary>
        public Property<bool> Visibility => Property<bool>();

        /// <summary>Sets the width of the text.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label.hyperlink")]
    public sealed class IKeyEventArgsLabelHyperlink : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label.margin")]
    public sealed class IKeyEventArgsLabelMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.offset.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label.offset")]
    public sealed class IKeyEventArgsLabelOffset : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label.style")]
    public sealed class IKeyEventArgsLabelStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IKeyEventArgs.label.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IKeyEventArgs.label.tooltip")]
    public sealed class IKeyEventArgsLabelTooltip : JsObject
    {
    }

    /// <summary>Defines the assistant details for the layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "AssistantsDetails")]
    public sealed class AssistantsDetails : JsObject
    {
        /// <summary>returns the assistant in the string collection.</summary>
        public Property<IReadOnlyList<string>> Assistants => Property<IReadOnlyList<string>>();

        /// <summary>returns the root value.</summary>
        public Property<string> Root => Property<string>();
    }

    /// <summary>Interface for a class UmlSequenceFragmentCondition.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceFragmentConditionModel")]
    public sealed class UmlSequenceFragmentConditionModel : JsObject
    {
        /// <summary>The textual description of the condition (e.g., a Boolean expression or case label).</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>The IDs of nested fragments that are included under this condition.</summary>
        public Property<IReadOnlyList<string>> FragmentIds => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Interface for a class UmlSequenceActivationBox.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "UmlSequenceActivationBoxModel")]
    public sealed class UmlSequenceActivationBoxModel : JsObject
    {
        /// <summary>The ID of the message that marks the end of the activation.</summary>
        public WriteOnly<double> EndMessageIDNumber => WriteOnly<double>(name: "endMessageID", optional: true);

        /// <summary>The ID of the message that marks the end of the activation.</summary>
        public WriteOnly<string> EndMessageID => WriteOnly<string>(optional: true);

        /// <summary>A unique identifier for the activation box.</summary>
        public WriteOnly<double> IdNumber => WriteOnly<double>(name: "id", optional: true);

        /// <summary>A unique identifier for the activation box.</summary>
        public WriteOnly<string> Id => WriteOnly<string>(optional: true);

        /// <summary>The ID of the message that marks the start of the activation.</summary>
        public WriteOnly<double> StartMessageIDNumber => WriteOnly<double>(name: "startMessageID", optional: true);

        /// <summary>The ID of the message that marks the start of the activation.</summary>
        public WriteOnly<string> StartMessageID => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.expandIcon")]
    public sealed class IMouseEventArgsActualObjectExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.margin")]
    public sealed class IMouseEventArgsActualObjectMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.pivot")]
    public sealed class IMouseEventArgsActualObjectPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.shape")]
    public sealed class IMouseEventArgsActualObjectShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.sourceDecorator")]
    public sealed class IMouseEventArgsActualObjectSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.sourcePoint")]
    public sealed class IMouseEventArgsActualObjectSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.style")]
    public sealed class IMouseEventArgsActualObjectStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.targetDecorator")]
    public sealed class IMouseEventArgsActualObjectTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.targetPoint")]
    public sealed class IMouseEventArgsActualObjectTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.tooltip")]
    public sealed class IMouseEventArgsActualObjectTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.actualObject.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.actualObject.wrapper")]
    public sealed class IMouseEventArgsActualObjectWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.expandIcon")]
    public sealed class IMouseEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.margin")]
    public sealed class IMouseEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.pivot")]
    public sealed class IMouseEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.shape")]
    public sealed class IMouseEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.sourceDecorator")]
    public sealed class IMouseEventArgsElementSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.sourcePoint")]
    public sealed class IMouseEventArgsElementSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.style")]
    public sealed class IMouseEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.targetDecorator")]
    public sealed class IMouseEventArgsElementTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.targetPoint")]
    public sealed class IMouseEventArgsElementTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.tooltip")]
    public sealed class IMouseEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IMouseEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IMouseEventArgs.element.wrapper")]
    public sealed class IMouseEventArgsElementWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.nodeTemplate.wrapper.actualSize.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.nodeTemplate.wrapper.actualSize")]
    public sealed class NodeTemplateArgsWrapperActualSize : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.collapseIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.collapseIcon")]
    public sealed class IPropertyChangeEventArgsElementCollapseIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.commandManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.commandManager")]
    public sealed class IPropertyChangeEventArgsElementCommandManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.contextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.contextMenuSettings")]
    public sealed class IPropertyChangeEventArgsElementContextMenuSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.dataSourceSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.dataSourceSettings")]
    public sealed class IPropertyChangeEventArgsElementDataSourceSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.diagramSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.diagramSettings")]
    public sealed class IPropertyChangeEventArgsElementDiagramSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.drawingObject.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.drawingObject")]
    public sealed class IPropertyChangeEventArgsElementDrawingObject : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.expandIcon")]
    public sealed class IPropertyChangeEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.historyManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.historyManager")]
    public sealed class IPropertyChangeEventArgsElementHistoryManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.layout")]
    public sealed class IPropertyChangeEventArgsElementLayout : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.margin")]
    public sealed class IPropertyChangeEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.model.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.model")]
    public sealed class IPropertyChangeEventArgsElementModel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.pageSettings")]
    public sealed class IPropertyChangeEventArgsElementPageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.pivot")]
    public sealed class IPropertyChangeEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.rulerSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.rulerSettings")]
    public sealed class IPropertyChangeEventArgsElementRulerSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.scrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.scrollSettings")]
    public sealed class IPropertyChangeEventArgsElementScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.selectedItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.selectedItems")]
    public sealed class IPropertyChangeEventArgsElementSelectedItems : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.serializationSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.serializationSettings")]
    public sealed class IPropertyChangeEventArgsElementSerializationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.shape")]
    public sealed class IPropertyChangeEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.snapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.snapSettings")]
    public sealed class IPropertyChangeEventArgsElementSnapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.sourceDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.sourceDecorator")]
    public sealed class IPropertyChangeEventArgsElementSourceDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.sourcePoint")]
    public sealed class IPropertyChangeEventArgsElementSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.style")]
    public sealed class IPropertyChangeEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.targetDecorator.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.targetDecorator")]
    public sealed class IPropertyChangeEventArgsElementTargetDecorator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.targetPoint")]
    public sealed class IPropertyChangeEventArgsElementTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.tooltip")]
    public sealed class IPropertyChangeEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.element.wrapper")]
    public sealed class IPropertyChangeEventArgsElementWrapper : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.annotations.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.annotations")]
    public sealed class IPropertyChangeEventArgsNewValueAnnotations : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.margin")]
    public sealed class IPropertyChangeEventArgsNewValueMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.scrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.scrollSettings")]
    public sealed class IPropertyChangeEventArgsNewValueScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.selectedItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.selectedItems")]
    public sealed class IPropertyChangeEventArgsNewValueSelectedItems : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.snapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.snapSettings")]
    public sealed class IPropertyChangeEventArgsNewValueSnapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.sourcePoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.sourcePoint")]
    public sealed class IPropertyChangeEventArgsNewValueSourcePoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.style")]
    public sealed class IPropertyChangeEventArgsNewValueStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.newValue.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.newValue.targetPoint")]
    public sealed class IPropertyChangeEventArgsNewValueTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.annotations.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.annotations")]
    public sealed class IPropertyChangeEventArgsOldValueAnnotations : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.margin")]
    public sealed class IPropertyChangeEventArgsOldValueMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.scrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.scrollSettings")]
    public sealed class IPropertyChangeEventArgsOldValueScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.selectedItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.selectedItems")]
    public sealed class IPropertyChangeEventArgsOldValueSelectedItems : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.snapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.snapSettings")]
    public sealed class IPropertyChangeEventArgsOldValueSnapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.style")]
    public sealed class IPropertyChangeEventArgsOldValueStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IPropertyChangeEventArgs.oldValue.targetPoint.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IPropertyChangeEventArgs.oldValue.targetPoint")]
    public sealed class IPropertyChangeEventArgsOldValueTargetPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.commandManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.commandManager")]
    public sealed class IScrollChangeEventArgsSourceCommandManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.contextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.contextMenuSettings")]
    public sealed class IScrollChangeEventArgsSourceContextMenuSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.dataSourceSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.dataSourceSettings")]
    public sealed class IScrollChangeEventArgsSourceDataSourceSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.diagramSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.diagramSettings")]
    public sealed class IScrollChangeEventArgsSourceDiagramSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.historyManager.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.historyManager")]
    public sealed class IScrollChangeEventArgsSourceHistoryManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.layout.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.layout")]
    public sealed class IScrollChangeEventArgsSourceLayout : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.model.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.model")]
    public sealed class IScrollChangeEventArgsSourceModel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.pageSettings")]
    public sealed class IScrollChangeEventArgsSourcePageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.rulerSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.rulerSettings")]
    public sealed class IScrollChangeEventArgsSourceRulerSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.scrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.scrollSettings")]
    public sealed class IScrollChangeEventArgsSourceScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.selectedItems.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.selectedItems")]
    public sealed class IScrollChangeEventArgsSourceSelectedItems : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.serializationSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.serializationSettings")]
    public sealed class IScrollChangeEventArgsSourceSerializationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.snapSettings.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.snapSettings")]
    public sealed class IScrollChangeEventArgsSourceSnapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.IScrollChangeEventArgs.source.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.IScrollChangeEventArgs.source.tooltip")]
    public sealed class IScrollChangeEventArgsSourceTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation.hyperlink")]
    public sealed class ITextEditEventArgsAnnotationHyperlink : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation.margin")]
    public sealed class ITextEditEventArgsAnnotationMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.offset.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation.offset")]
    public sealed class ITextEditEventArgsAnnotationOffset : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation.style")]
    public sealed class ITextEditEventArgsAnnotationStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.annotation.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.annotation.tooltip")]
    public sealed class ITextEditEventArgsAnnotationTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.expandIcon.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.expandIcon")]
    public sealed class ITextEditEventArgsElementExpandIcon : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.margin.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.margin")]
    public sealed class ITextEditEventArgsElementMargin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.pivot.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.pivot")]
    public sealed class ITextEditEventArgsElementPivot : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.shape.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.shape")]
    public sealed class ITextEditEventArgsElementShape : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.style.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.style")]
    public sealed class ITextEditEventArgsElementStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.tooltip.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.tooltip")]
    public sealed class ITextEditEventArgsElementTooltip : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Diagram.ITextEditEventArgs.element.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "Diagram.ITextEditEventArgs.element.wrapper")]
    public sealed class ITextEditEventArgsElementWrapper : JsObject
    {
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
        public Property<FusionDiagramEffect> Effect => Property<FusionDiagramEffect>(optional: true);
    }

    /// <summary>Interface for a class Header.</summary>
    [Mirrors("@syncfusion/ej2-diagrams", "HeaderModel")]
    public sealed class HeaderModel : JsObject
    {
        /// <summary>Sets the content of the header.</summary>
        public ShapeAnnotationModel Annotation => LiveObject<ShapeAnnotationModel>(optional: true);

        /// <summary>Sets the height of the header.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the id of the header.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Sets the style of the header.</summary>
        public TextStyleModel Style => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets the width of the header.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }
}

/// <summary>Interface for a class Animation.</summary>
[Mirrors("@syncfusion/ej2-popups", "AnimationModel")]
public sealed class FusionDiagramAnimationModel
{
    /// <summary>Animation settings to be applied on the Tooltip, when it is closed.</summary>
    [JsonPropertyName("close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTooltipAnimationSettings? Close { get; init; }

    /// <summary>Animation settings to be applied on the Tooltip, while it is being shown over the target.</summary>
    [JsonPropertyName("open")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTooltipAnimationSettings? Open { get; init; }
}

/// <summary>Interface for a class BezierSettings.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "BezierSettingsModel")]
public sealed class FusionDiagramBezierSettingsModel
{
    /// <summary>Specifies whether to reset the current segment collections in response to a change in the connector's source and target ends.</summary>
    [JsonPropertyName("allowSegmentsReset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowSegmentsReset { get; init; }

    /// <summary>Defines the visibility of the control points in the Bezier connector.</summary>
    [JsonPropertyName("controlPointsVisibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramControlPointsVisibility? ControlPointsVisibility { get; init; }

    /// <summary>Defines the editing mode of intermediate point of two bezier curve.</summary>
    [JsonPropertyName("segmentEditOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramBezierSegmentEditOrientation? SegmentEditOrientation { get; init; }

    /// <summary>Defines the value to maintain the smoothness between the neighboring bezier curves.</summary>
    [JsonPropertyName("smoothness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramBezierSmoothness? Smoothness { get; init; }
}

/// <summary>Interface for a class BpmnAnnotation.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "BpmnAnnotationModel")]
public sealed class FusionDiagramBpmnAnnotationModel
{
    /// <summary>Sets the angle between the bpmn shape and the annotation.</summary>
    [JsonPropertyName("angle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Angle { get; init; }

    /// <summary>Sets the height of the text.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the id of the BPMN sub event.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Sets the distance between the bpmn shape and the annotation.</summary>
    [JsonPropertyName("length")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Length { get; init; }

    /// <summary>Sets the text to annotate the bpmn shape.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Sets the width of the text.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class ChildContainer.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ChildContainerModel")]
public sealed class FusionDiagramChildContainerModel
{
    /// <summary>Defines the type of the swimLane orientation.</summary>
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramOrientation? Orientation { get; init; }

    /// <summary>Defines the type of the container.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramContainerTypes? Type { get; init; }
}

/// <summary>Interface for a class ConnectorFixedUserHandle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ConnectorFixedUserHandleModel")]
public sealed class FusionDiagramConnectorFixedUserHandleModel
{
    /// <summary>Specifies the segment alignment of the fixed user handle Center - Aligns the annotation at the center of a connector segment Before - Aligns the annotation before a connector segment After - Aligns the annotation after a connector segment.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramAnnotationAlignment? Alignment { get; init; }

    /// <summary>Specifies the cornerRadius for fixed user handle container.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Specifies the displacement of an fixed user handle from its actual position.</summary>
    [JsonPropertyName("displacement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Displacement { get; init; }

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
    public FusionDiagramMarginModel? Padding { get; init; }

    /// <summary>Specifies the shape information for fixed user handle.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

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
public sealed class FusionDiagramConnectorModel
{
    /// <summary>Specifies a value indicating whether to overlap the connector over with the source and target node.</summary>
    [JsonPropertyName("allowNodeOverlap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowNodeOverlap { get; init; }

    /// <summary>Sets the bezier settings of editing the segments.</summary>
    [JsonPropertyName("bezierSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramBezierSettingsModel? BezierSettings { get; init; }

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
    public FusionDiagramConnectorConstraints? Constraints { get; init; }

    /// <summary>Sets the corner radius of the connector.</summary>
    [JsonPropertyName("cornerRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CornerRadius { get; init; }

    /// <summary>Defines the size of a drop symbol.</summary>
    [JsonPropertyName("dragSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolSizeModel? DragSize { get; init; }

    /// <summary>Defines whether the node should be automatically positioned or not.</summary>
    [JsonPropertyName("excludeFromLayout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeFromLayout { get; init; }

    /// <summary>Specifies the collection of the fixed user handle.</summary>
    [JsonPropertyName("fixedUserHandles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramConnectorFixedUserHandleModel>? FixedUserHandles { get; init; }

    /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
    [JsonPropertyName("flip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFlipDirection? Flip { get; init; }

    /// <summary>Allows you to flip only the node or along with port and label.</summary>
    [JsonPropertyName("flipMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFlipMode? FlipMode { get; init; }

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
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Sets the maximum segment thumb for the connector.</summary>
    [JsonPropertyName("maxSegmentThumb")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxSegmentThumb { get; init; }

    /// <summary>Defines the behavior of connection ports.</summary>
    [JsonPropertyName("ports")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramPathPortModel>? Ports { get; init; }

    /// <summary>Defines the size of the symbol preview.</summary>
    [JsonPropertyName("previewSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolSizeModel? PreviewSize { get; init; }

    /// <summary>Defines the shape for the connector segmentThumb Rhombus - Sets the segmentThumb shape as Rhombus Square - Sets the segmentThumb shape as Square Rectangle - Sets the segmentThumb shape as Rectangle Ellipse - Sets the segmentThumb shape as Ellipse Arrow - Sets the segmentThumb shape as Arrow Diamond - Sets the segmentThumb shape as Diamond OpenArrow - Sets the segmentThumb shape as OpenArrow Circle - Sets the segmentThumb shape as Circle Fletch - Sets the segmentThumb shape as Fletch OpenFetch - Sets the segmentThumb shape as OpenFetch IndentedArrow - Sets the segmentThumb shape as Indented Arrow OutdentedArrow - Sets the segmentThumb shape as Outdented Arrow DoubleArrow - Sets the segmentThumb shape as DoubleArrow.</summary>
    [JsonPropertyName("segmentThumbShape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSegmentThumbShapes? SegmentThumbShape { get; init; }

    /// <summary>Specifies the size of the segment thumb for individual connector.</summary>
    [JsonPropertyName("segmentThumbSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? SegmentThumbSize { get; init; }

    /// <summary>Defines the source decorator of the connector.</summary>
    [JsonPropertyName("sourceDecorator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDecoratorModel? SourceDecorator { get; init; }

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
    public FusionDiagramPointModel? SourcePoint { get; init; }

    /// <summary>Sets the unique id of the source port of the connector.</summary>
    [JsonPropertyName("sourcePortID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SourcePortID { get; init; }

    /// <summary>Defines the appearance of the connection path.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramStrokeStyleModel? Style { get; init; }

    /// <summary>Defines the symbol info of a connector.</summary>
    [JsonPropertyName("symbolInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolPaletteInfoModel? SymbolInfo { get; init; }

    /// <summary>Defines the target decorator of the connector.</summary>
    [JsonPropertyName("targetDecorator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDecoratorModel? TargetDecorator { get; init; }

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
    public FusionDiagramPointModel? TargetPoint { get; init; }

    /// <summary>Sets the unique id of the target port of the connector.</summary>
    [JsonPropertyName("targetPortID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TargetPortID { get; init; }

    /// <summary>defines the tooltip for the connector.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Defines the type of the connector Straight - Sets the segment type as Straight Orthogonal - Sets the segment type as Orthogonal Bezier - Sets the segment type as Bezier.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSegments? Type { get; init; }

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
public sealed class FusionDiagramDecoratorModel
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
    public FusionDiagramPointModel? Pivot { get; init; }

    /// <summary>html typescript let connectors: ConnectorModel[] = [{ id: 'connector', type: 'Straight', sourcePoint: { x: 500, y: 100 }, targetPoint: { x: 600, y: 200 }, sourceDecorator: { style: { fill: 'black' }, shape: 'Arrow', pivot: { x: 0, y: 0.5 }}, targetDecorator: { shape: 'Diamond', style: { fill: 'blue' }, pivot: { x: 0, y: 0.5 }} },]; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDecoratorShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the decorator.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? Style { get; init; }

    /// <summary>Sets the width of the decorator.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class DiagramTooltip.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "DiagramTooltipModel")]
public sealed class FusionDiagramDiagramTooltipModel
{
    /// <summary>Allows to set the same or different animation option for the Tooltip, when it is opened or closed.</summary>
    [JsonPropertyName("animation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramAnimationModel? Animation { get; init; }

    /// <summary>Specifies whether the tooltip remains visible even when the mouse moves away from the target element.</summary>
    [JsonPropertyName("isSticky")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSticky { get; init; }

    /// <summary>Sets how to open the Tooltip.</summary>
    [JsonPropertyName("openOn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTooltipMode? OpenOn { get; init; }

    /// <summary>Defines the position of the Tooltip.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPosition? Position { get; init; }

    /// <summary>Defines the relative mode of the Tooltip Object - sets the tooltip position relative to the node Mouse - sets the tooltip position relative to the mouse.</summary>
    [JsonPropertyName("relativeMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTooltipRelativeMode? RelativeMode { get; init; }

    /// <summary>Defines if the Tooltip has tip pointer or not.</summary>
    [JsonPropertyName("showTipPointer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowTipPointer { get; init; }
}

/// <summary>Defines the options to add / remove the intermediate segment points for straight connector.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IEditSegmentOptions")]
public sealed class FusionDiagramEditSegmentOptions
{
    /// <summary>Specify a value that defines whether to add or remove or toggle the segment editing operation.</summary>
    [JsonPropertyName("SegmentEditing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSegmentEditing? SegmentEditing { get; init; }

    /// <summary>Defines the connector in which segment to be add/remove.</summary>
    [JsonPropertyName("connector")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramConnectorModel? Connector { get; init; }

    /// <summary>Specify the range of the intersection point selection.</summary>
    [JsonPropertyName("hitPadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HitPadding { get; init; }

    /// <summary>Specify a value used as an intersection point on the segment.</summary>
    [JsonPropertyName("point")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Point { get; init; }
}

/// <summary>Defines the options to export diagrams.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IExportOptions")]
public sealed class FusionDiagramExportOptions
{
    /// <summary>Sets the file name of the exported image.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Sets the file format to save the file JPG - Save the file in JPG Format PNG - Saves the file in PNG Format BMP - Save the file in BMP Format SVG - save the file in SVG format.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFileFormats? Format { get; init; }

    /// <summary>Sets the margin of the page to be printed.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Sets the Mode for the file to be downloaded Download - Downloads the diagram as image Data - Sends the diagram as ImageUrl.</summary>
    [JsonPropertyName("mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramExportModes? Mode { get; init; }

    /// <summary>Defines whether the diagram has to be exported as single or multiple images.</summary>
    [JsonPropertyName("multiplePage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MultiplePage { get; init; }

    /// <summary>Sets the height of the page to be printed.</summary>
    [JsonPropertyName("pageHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageHeight { get; init; }

    /// <summary>Sets the orientation of the page to be printed Landscape - Display with page Width is more than the page Height.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPageOrientation? PageOrientation { get; init; }

    /// <summary>Sets the width of the page to be printed.</summary>
    [JsonPropertyName("pageWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageWidth { get; init; }

    /// <summary>Sets the printOptions that has to be printed.</summary>
    [JsonPropertyName("printOptions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? PrintOptions { get; init; }

    /// <summary>Sets the region for the print settings PageSettings - The region to be exported/printed will be based on the given page settings Content - Only the content of the diagram control will be exported CustomBounds - The region to be exported will be explicitly defined.</summary>
    [JsonPropertyName("region")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramRegions? Region { get; init; }

    /// <summary>Sets the aspect ratio of the exported image None - Sets the stretch type for diagram as None Stretch - Sets the stretch type for diagram as Stretch Meet - Sets the stretch type for diagram as Meet Slice - Sets the stretch type for diagram as Slice.</summary>
    [JsonPropertyName("stretch")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramStretch? Stretch { get; init; }
}

/// <summary>Defines how the diagram has to be fit into the viewport.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IFitOptions")]
public sealed class FusionDiagramFitOptions
{
    /// <summary>Enables/Disables zooming to fit the smaller content into larger viewport.</summary>
    [JsonPropertyName("canZoomIn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CanZoomIn { get; init; }

    /// <summary>Enables/Disables zooming to fit the larger content into current viewport regardless of scrollSettings.minZoom property value.</summary>
    [JsonPropertyName("canZoomOut")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CanZoomOut { get; init; }

    /// <summary>Defines the space to be left between the viewport and the content.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Defines whether the diagram has to be horizontally/vertically fit into the viewport.</summary>
    [JsonPropertyName("mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFitModes? Mode { get; init; }

    /// <summary>Defines the region that has to be fit into the viewport.</summary>
    [JsonPropertyName("region")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramRegions? Region { get; init; }
}

/// <summary>Interface for a class Header.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "HeaderModel")]
public sealed class FusionDiagramHeaderModel
{
    /// <summary>Sets the height of the header.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the id of the header.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Sets the style of the header.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextStyleModel? Style { get; init; }

    /// <summary>Sets the width of the header.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class HistoryEntry.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "HistoryEntry")]
public sealed class FusionDiagramHistoryEntry
{
    /// <summary>Used to define the object type that is to be added into the entry.</summary>
    [JsonPropertyName("blazorHistoryEntryType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHistoryEntryType? BlazorHistoryEntryType { get; init; }

    /// <summary>Used to stored the entry or not.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>Sets the category for the entry.</summary>
    [JsonPropertyName("category")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramEntryCategory? Category { get; init; }

    /// <summary>Sets the type of the object is added or remove.</summary>
    [JsonPropertyName("changeType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramEntryChangeType? ChangeType { get; init; }

    /// <summary>Used to stored the added node cause.</summary>
    [JsonPropertyName("historyAction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HistoryAction { get; init; }

    /// <summary>Used to indicate last phase to be changed.</summary>
    [JsonPropertyName("isLastPhase")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLastPhase { get; init; }

    /// <summary>Set the value for undo action is activated.</summary>
    [JsonPropertyName("isUndo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsUndo { get; init; }

    /// <summary>Used to stored the which annotation or port to be changed.</summary>
    [JsonPropertyName("objectId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ObjectId { get; init; }

    /// <summary>Used to stored the previous phase.</summary>
    [JsonPropertyName("previousPhase")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPhaseModel? PreviousPhase { get; init; }

    /// <summary>Sets the type of the entry to be stored.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramEntryType? Type { get; init; }
}

/// <summary>Interface for a class Hyperlink.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "HyperlinkModel")]
public sealed class FusionDiagramHyperlinkModel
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
    public FusionDiagramLinkTarget? HyperlinkOpenState { get; init; }

    /// <summary>Defines the link for hyperlink.</summary>
    [JsonPropertyName("link")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Link { get; init; }

    /// <summary>Defines how the link should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextDecoration? TextDecoration { get; init; }
}

/// <summary>Interface for a class IconShape.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IconShapeModel")]
public sealed class FusionDiagramIconShapeModel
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
    public FusionDiagramHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>Sets the Path color of an icon.</summary>
    [JsonPropertyName("iconColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconColor { get; init; }

    /// <summary>Defines the space that the icon has to be moved from its actual position.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Defines the offset of the icon.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Offset { get; init; }

    /// <summary>Defines the space that the icon has to be moved from the icon border.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Padding { get; init; }

    /// <summary>Defines the geometry of a path.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Defines the shape of the icon.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramIconShapes? Shape { get; init; }

    /// <summary>Defines how the Icon has to be Vertically aligned.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the width of the icon.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Lane.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-diagrams", "LaneModel")]
public sealed class FusionDiagramLaneModel<TRow>
{
    /// <summary>Defines when the lane to be interchanged or not.</summary>
    [JsonPropertyName("canMove")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CanMove { get; init; }

    /// <summary>Defines the collection of child nodes.</summary>
    [JsonPropertyName("children")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramNodeModel<TRow>>? Children { get; init; }

    /// <summary>Defines the collection of header in the lane.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHeaderModel? Header { get; init; }

    /// <summary>Defines the height of the lane.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the id of the lane.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Sets style of the lane.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? Style { get; init; }

    /// <summary>Defines the height of the lane.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Layer.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "LayerModel")]
public sealed class FusionDiagramLayerModel
{
    /// <summary>Defines the id of a diagram layer.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Enables or disables editing objects in a particular layer.</summary>
    [JsonPropertyName("lock")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Lock { get; init; }

    /// <summary>Defines the collection of the objects that are added to a particular layer.</summary>
    [JsonPropertyName("objects")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Objects { get; init; }

    /// <summary>Enables or disables the visibility of objects in a particular layer.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>Defines the zOrder of the layer.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Interface for a class Margin.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "MarginModel")]
public sealed class FusionDiagramMarginModel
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

/// <summary>Interface for a class MethodArguments.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "MethodArgumentsModel")]
public sealed class FusionDiagramMethodArgumentsModel
{
    /// <summary>Defines the name of the attributes.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Defines the type of the attributes.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for a class NodeFixedUserHandle.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "NodeFixedUserHandleModel")]
public sealed class FusionDiagramNodeFixedUserHandleModel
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
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Specifies the position of the node fixed user handle.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Offset { get; init; }

    /// <summary>Specifies the space between the fixed user handle and container.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Padding { get; init; }

    /// <summary>Specifies the shape information for fixed user handle.</summary>
    [JsonPropertyName("pathData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PathData { get; init; }

    /// <summary>Used to show tooltip for fixed user handle on mouse over.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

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
public sealed class FusionDiagramNodeModel<TRow>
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
    public FusionDiagramBranchTypes? Branch { get; init; }

    /// <summary>Defines the children of group element.</summary>
    [JsonPropertyName("children")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Children { get; init; }

    /// <summary>Defines the collapsed state of a node.</summary>
    [JsonPropertyName("collapseIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramIconShapeModel? CollapseIcon { get; init; }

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
    public FusionDiagramNodeConstraints? Constraints { get; init; }

    /// <summary>Defines the type of the container.</summary>
    [JsonPropertyName("container")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramChildContainerModel? Container { get; init; }

    /// <summary>Sets the data source of the node.</summary>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TRow? Data { get; init; }

    /// <summary>Defines the size of a drop symbol.</summary>
    [JsonPropertyName("dragSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolSizeModel? DragSize { get; init; }

    /// <summary>Defines whether the node should be automatically positioned or not.</summary>
    [JsonPropertyName("excludeFromLayout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeFromLayout { get; init; }

    /// <summary>Defines the expanded state of a node.</summary>
    [JsonPropertyName("expandIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramIconShapeModel? ExpandIcon { get; init; }

    /// <summary>Specifies the collection of the fixed user handle.</summary>
    [JsonPropertyName("fixedUserHandles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramNodeFixedUserHandleModel>? FixedUserHandles { get; init; }

    /// <summary>Flip the element in Horizontal/Vertical directions.</summary>
    [JsonPropertyName("flip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFlipDirection? Flip { get; init; }

    /// <summary>Allows you to flip only the node or along with port and label.</summary>
    [JsonPropertyName("flipMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramFlipMode? FlipMode { get; init; }

    /// <summary>Sets the height of the node.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontalAlignment of the node.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHorizontalAlignment? HorizontalAlignment { get; init; }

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
    public FusionDiagramMarginModel? Margin { get; init; }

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
    public FusionDiagramMarginModel? Padding { get; init; }

    /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
    [JsonPropertyName("pivot")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Pivot { get; init; }

    /// <summary>Defines the collection of connection points of nodes/connectors.</summary>
    [JsonPropertyName("ports")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramPointPortModel>? Ports { get; init; }

    /// <summary>Defines the size of the symbol preview.</summary>
    [JsonPropertyName("previewSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolSizeModel? PreviewSize { get; init; }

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
    public FusionDiagramShadowModel? Shadow { get; init; }

    /// <summary>Defines the symbol info of a connector.</summary>
    [JsonPropertyName("symbolInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolPaletteInfoModel? SymbolInfo { get; init; }

    /// <summary>defines the tooltip for the node.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the verticalAlignment of the node.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramVerticalAlignment? VerticalAlignment { get; init; }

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

/// <summary>Interface for a class PathPort.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PathPortModel")]
public sealed class FusionDiagramPathPortModel
{
    /// <summary>Sets the segment alignment of ports Center - Aligns the ports at the center of a connector segment Before - Aligns the ports before a connector segment After - Aligns the ports after a connector segment.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramAnnotationAlignment? Alignment { get; init; }

    /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
    [JsonPropertyName("connectionDirection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortConnectionDirection? ConnectionDirection { get; init; }

    /// <summary>Defines the constraints of port.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortConstraints? Constraints { get; init; }

    /// <summary>Sets the displacement of an ports from its actual position.</summary>
    [JsonPropertyName("displacement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Displacement { get; init; }

    /// <summary>Sets the height of the port.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHorizontalAlignment? HorizontalAlignment { get; init; }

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
    public FusionDiagramMarginModel? Margin { get; init; }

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
    public FusionDiagramPortShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? Style { get; init; }

    /// <summary>defines the tooltip for the Ports.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortVisibility? Visibility { get; init; }

    /// <summary>Sets the width of the port.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Phase.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PhaseModel")]
public sealed class FusionDiagramPhaseModel
{
    /// <summary>Sets the header collection of the phase.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHeaderModel? Header { get; init; }

    /// <summary>Sets the id of the phase.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Sets the offset of the phase.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Offset { get; init; }

    /// <summary>Sets the style of the phase.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? Style { get; init; }
}

/// <summary>Interface for a class Point.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "PointModel")]
public sealed class FusionDiagramPointModel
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
public sealed class FusionDiagramPointPortModel
{
    /// <summary>Defines the allowed direction for connections to the port Auto - Maintains the default behavior of automatic direction calculation.</summary>
    [JsonPropertyName("connectionDirection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortConnectionDirection? ConnectionDirection { get; init; }

    /// <summary>Defines the constraints of port.</summary>
    [JsonPropertyName("constraints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortConstraints? Constraints { get; init; }

    /// <summary>Sets the height of the port.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Sets the horizontal alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("horizontalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramHorizontalAlignment? HorizontalAlignment { get; init; }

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
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Defines the position of the port with respect to the boundaries of nodes/connector.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? Offset { get; init; }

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
    public FusionDiagramPortShapes? Shape { get; init; }

    /// <summary>Defines the appearance of the port html typescript let port: PointPortModel[] = [{ id: 'port1', visibility: PortVisibility.Visible, shape: 'Circle', offset: { x: 0, y: 0 } },]; let nodes: NodeModel[] = [{ id: 'node1', width: 100, height: 100, offsetX: 100, offsetY: 100, }]; nodes.ports = port; let diagram: Diagram = new Diagram({ ...</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? Style { get; init; }

    /// <summary>defines the tooltip for the Ports.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramTooltipModel? Tooltip { get; init; }

    /// <summary>Sets the vertical alignment of the port with respect to its immediate parent(node/connector) Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
    [JsonPropertyName("verticalAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramVerticalAlignment? VerticalAlignment { get; init; }

    /// <summary>Defines the type of the port visibility Visible - Always shows the port Hidden - Always hides the port Hover - Shows the port when the mouse hovers over a node Connect - Shows the port when a connection end point is dragged over a node.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPortVisibility? Visibility { get; init; }

    /// <summary>Sets the width of the port.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Defines the options to export diagrams.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "IPrintOptions")]
public sealed class FusionDiagramPrintOptions
{
    /// <summary>Sets the margin of the page to be printed.</summary>
    [JsonPropertyName("margin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Defines whether the diagram has to be exported as single or multiple images.</summary>
    [JsonPropertyName("multiplePage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MultiplePage { get; init; }

    /// <summary>Sets the height of the page to be printed.</summary>
    [JsonPropertyName("pageHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageHeight { get; init; }

    /// <summary>Sets the orientation of the page to be printed Landscape - Display with page Width is more than the page Height.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPageOrientation? PageOrientation { get; init; }

    /// <summary>Sets the width of the page to be printed.</summary>
    [JsonPropertyName("pageWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageWidth { get; init; }

    /// <summary>Sets the region for the print settings PageSettings - The region to be exported/printed will be based on the given page settings Content - Only the content of the diagram control will be exported CustomBounds - The region to be exported will be explicitly defined.</summary>
    [JsonPropertyName("region")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramDiagramRegions? Region { get; init; }

    /// <summary>Sets the aspect ratio of the exported image None - Sets the stretch type for diagram as None Stretch - Sets the stretch type for diagram as Stretch Meet - Sets the stretch type for diagram as Meet Slice - Sets the stretch type for diagram as Slice.</summary>
    [JsonPropertyName("stretch")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramStretch? Stretch { get; init; }
}

/// <summary>Interface for a class Shadow.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ShadowModel")]
public sealed class FusionDiagramShadowModel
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
public sealed class FusionDiagramShapeStyleModel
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
public sealed class FusionDiagramStrokeStyleModel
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
public sealed class FusionDiagramSymbolDescription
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
    public FusionDiagramMarginModel? Margin { get; init; }

    /// <summary>Defines how to handle the text when its size exceeds the given symbol size Wrap - Wraps the text to next line, when it exceeds its bounds Ellipsis - It truncates the overflown text and represents the clipping with an ellipsis Clip - It clips the overflow text.</summary>
    [JsonPropertyName("overflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextOverflow? Overflow { get; init; }

    /// <summary>Defines the symbol description.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Defines how the text should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextDecoration? TextDecoration { get; init; }

    /// <summary>Defines how to wrap the text WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
    [JsonPropertyName("wrap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextWrap? Wrap { get; init; }
}

/// <summary>Interface for a class SymbolPaletteInfo.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "SymbolPaletteInfoModel")]
public sealed class FusionDiagramSymbolPaletteInfoModel
{
    /// <summary>Define the text to be displayed and how that is to be handled.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramSymbolDescription? Description { get; init; }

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
public sealed class FusionDiagramSymbolSizeModel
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
public sealed class FusionDiagramTextStyleModel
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
    public FusionDiagramTextAlign? TextAlign { get; init; }

    /// <summary>Defines how the text should be decorated.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextDecoration? TextDecoration { get; init; }

    /// <summary>Defines how to handle the text when it exceeds the given size.</summary>
    [JsonPropertyName("textOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextOverflow? TextOverflow { get; init; }

    /// <summary>Defines how the text should be wrapped, when the text size exceeds some specific bounds WrapWithOverflow - Wraps the text so that no word is broken Wrap - Wraps the text and breaks the word, if necessary NoWrap - Text will no be wrapped.</summary>
    [JsonPropertyName("textWrapping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramTextWrap? TextWrapping { get; init; }

    /// <summary>Defines how the white space and new line characters have to be handled PreserveAll - Preserves all empty spaces and empty lines CollapseSpace - Collapses the consequent spaces into one CollapseAll - Collapses all consequent empty spaces and empty lines.</summary>
    [JsonPropertyName("whiteSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramWhiteSpace? WhiteSpace { get; init; }
}

/// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
[Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
public sealed class FusionDiagramTooltipAnimationSettings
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
    public FusionDiagramEffect? Effect { get; init; }
}

/// <summary>Interface for a class UmlClassAttribute.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "UmlClassAttributeModel")]
public sealed class FusionDiagramUmlClassAttributeModel
{
    /// <summary>Defines the separator of the attributes.</summary>
    [JsonPropertyName("isSeparator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSeparator { get; init; }

    /// <summary>Defines the name of the attributes.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Defines the type of the attributes.</summary>
    [JsonPropertyName("scope")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramUmlScope? Scope { get; init; }

    /// <summary>Specify the style attributes such as strokeWidth, strokeColor, and fill for the separator.</summary>
    [JsonPropertyName("separatorStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? SeparatorStyle { get; init; }

    /// <summary>Defines the type of the attributes.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for a class UmlClassMethod.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "UmlClassMethodModel")]
public sealed class FusionDiagramUmlClassMethodModel
{
    /// <summary>Defines the separator of the attributes.</summary>
    [JsonPropertyName("isSeparator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSeparator { get; init; }

    /// <summary>Defines the name of the attributes.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Defines the type of the arguments.</summary>
    [JsonPropertyName("parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDiagramMethodArgumentsModel>? Parameters { get; init; }

    /// <summary>Defines the type of the attributes.</summary>
    [JsonPropertyName("scope")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramUmlScope? Scope { get; init; }

    /// <summary>Specify the style attributes such as strokeWidth, strokeColor, and fill for the separator.</summary>
    [JsonPropertyName("separatorStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? SeparatorStyle { get; init; }

    /// <summary>Defines the type of the attributes.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for a class UmlEnumerationMember.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "UmlEnumerationMemberModel")]
public sealed class FusionDiagramUmlEnumerationMemberModel
{
    /// <summary>Defines the separator of the attributes.</summary>
    [JsonPropertyName("isSeparator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSeparator { get; init; }

    /// <summary>Defines the value of the member.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Specify the style attributes such as strokeWidth, strokeColor, and fill for the separator.</summary>
    [JsonPropertyName("separatorStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramShapeStyleModel? SeparatorStyle { get; init; }

    /// <summary>Defines the value of the member.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }
}

/// <summary>Defines options to customize Visio export behavior.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "VisioExportOptions")]
public sealed class FusionDiagramVisioExportOptions
{
    /// <summary>The name of the exported .vsdx file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>The name of the Visio page to create during export.</summary>
    [JsonPropertyName("pageName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PageName { get; init; }
}

/// <summary>Defines options to customize Visio import behavior.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "VisioImportOptions")]
public sealed class FusionDiagramVisioImportOptions
{
    /// <summary>The zero-based index of the Visio page to import.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }
}

/// <summary>A value EJ2 takes or answers as ZoomOptions, built in C#.</summary>
[Mirrors("@syncfusion/ej2-diagrams", "ZoomOptions")]
public sealed class FusionDiagramZoomOptions
{
    /// <summary>Allows to read the focus value of diagram.</summary>
    [JsonPropertyName("focusPoint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramPointModel? FocusPoint { get; init; }

    /// <summary>Defines the zoom type as zoomIn or ZoomOut.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDiagramZoomTypes? Type { get; init; }

    /// <summary>Sets the factor by which we can zoom in or zoom out.</summary>
    [JsonPropertyName("zoomFactor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ZoomFactor { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramActions>))]
public enum FusionDiagramActions
{
    /// <summary>EJ2's BezierSourceThumb.</summary>
    [JsonStringEnumMemberName("BezierSourceThumb")]
    BezierSourceThumb,

    /// <summary>EJ2's BezierTargetThumb.</summary>
    [JsonStringEnumMemberName("BezierTargetThumb")]
    BezierTargetThumb,

    /// <summary>EJ2's ConnectorEnd.</summary>
    [JsonStringEnumMemberName("ConnectorEnd")]
    ConnectorEnd,

    /// <summary>EJ2's ConnectorSourceEnd.</summary>
    [JsonStringEnumMemberName("ConnectorSourceEnd")]
    ConnectorSourceEnd,

    /// <summary>EJ2's ConnectorTargetEnd.</summary>
    [JsonStringEnumMemberName("ConnectorTargetEnd")]
    ConnectorTargetEnd,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Drag.</summary>
    [JsonStringEnumMemberName("Drag")]
    Drag,

    /// <summary>EJ2's Draw.</summary>
    [JsonStringEnumMemberName("Draw")]
    Draw,

    /// <summary>EJ2's FixedUserHandle.</summary>
    [JsonStringEnumMemberName("FixedUserHandle")]
    FixedUserHandle,

    /// <summary>EJ2's Hyperlink.</summary>
    [JsonStringEnumMemberName("Hyperlink")]
    Hyperlink,

    /// <summary>EJ2's LabelDrag.</summary>
    [JsonStringEnumMemberName("LabelDrag")]
    LabelDrag,

    /// <summary>EJ2's LabelResizeEast.</summary>
    [JsonStringEnumMemberName("LabelResizeEast")]
    LabelResizeEast,

    /// <summary>EJ2's LabelResizeNorth.</summary>
    [JsonStringEnumMemberName("LabelResizeNorth")]
    LabelResizeNorth,

    /// <summary>EJ2's LabelResizeNorthEast.</summary>
    [JsonStringEnumMemberName("LabelResizeNorthEast")]
    LabelResizeNorthEast,

    /// <summary>EJ2's LabelResizeNorthWest.</summary>
    [JsonStringEnumMemberName("LabelResizeNorthWest")]
    LabelResizeNorthWest,

    /// <summary>EJ2's LabelResizeSouth.</summary>
    [JsonStringEnumMemberName("LabelResizeSouth")]
    LabelResizeSouth,

    /// <summary>EJ2's LabelResizeSouthEast.</summary>
    [JsonStringEnumMemberName("LabelResizeSouthEast")]
    LabelResizeSouthEast,

    /// <summary>EJ2's LabelResizeSouthWest.</summary>
    [JsonStringEnumMemberName("LabelResizeSouthWest")]
    LabelResizeSouthWest,

    /// <summary>EJ2's LabelResizeWest.</summary>
    [JsonStringEnumMemberName("LabelResizeWest")]
    LabelResizeWest,

    /// <summary>EJ2's LabelRotate.</summary>
    [JsonStringEnumMemberName("LabelRotate")]
    LabelRotate,

    /// <summary>EJ2's LabelSelect.</summary>
    [JsonStringEnumMemberName("LabelSelect")]
    LabelSelect,

    /// <summary>EJ2's LayoutAnimation.</summary>
    [JsonStringEnumMemberName("LayoutAnimation")]
    LayoutAnimation,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's OrthoThumb.</summary>
    [JsonStringEnumMemberName("OrthoThumb")]
    OrthoThumb,

    /// <summary>EJ2's Pan.</summary>
    [JsonStringEnumMemberName("Pan")]
    Pan,

    /// <summary>EJ2's PinchZoom.</summary>
    [JsonStringEnumMemberName("PinchZoom")]
    PinchZoom,

    /// <summary>EJ2's PortDrag.</summary>
    [JsonStringEnumMemberName("PortDrag")]
    PortDrag,

    /// <summary>EJ2's PortDraw.</summary>
    [JsonStringEnumMemberName("PortDraw")]
    PortDraw,

    /// <summary>EJ2's ResizeEast.</summary>
    [JsonStringEnumMemberName("ResizeEast")]
    ResizeEast,

    /// <summary>EJ2's ResizeNorth.</summary>
    [JsonStringEnumMemberName("ResizeNorth")]
    ResizeNorth,

    /// <summary>EJ2's ResizeNorthEast.</summary>
    [JsonStringEnumMemberName("ResizeNorthEast")]
    ResizeNorthEast,

    /// <summary>EJ2's ResizeNorthWest.</summary>
    [JsonStringEnumMemberName("ResizeNorthWest")]
    ResizeNorthWest,

    /// <summary>EJ2's ResizeSouth.</summary>
    [JsonStringEnumMemberName("ResizeSouth")]
    ResizeSouth,

    /// <summary>EJ2's ResizeSouthEast.</summary>
    [JsonStringEnumMemberName("ResizeSouthEast")]
    ResizeSouthEast,

    /// <summary>EJ2's ResizeSouthWest.</summary>
    [JsonStringEnumMemberName("ResizeSouthWest")]
    ResizeSouthWest,

    /// <summary>EJ2's ResizeWest.</summary>
    [JsonStringEnumMemberName("ResizeWest")]
    ResizeWest,

    /// <summary>EJ2's Rotate.</summary>
    [JsonStringEnumMemberName("Rotate")]
    Rotate,

    /// <summary>EJ2's SegmentEnd.</summary>
    [JsonStringEnumMemberName("SegmentEnd")]
    SegmentEnd,

    /// <summary>EJ2's Select.</summary>
    [JsonStringEnumMemberName("Select")]
    Select,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramAlignmentMode>))]
public enum FusionDiagramAlignmentMode
{
    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,

    /// <summary>EJ2's Selector.</summary>
    [JsonStringEnumMemberName("Selector")]
    Selector,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramAlignmentOptions>))]
public enum FusionDiagramAlignmentOptions
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramAnnotationAlignment>))]
public enum FusionDiagramAnnotationAlignment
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
public enum FusionDiagramAnnotationConstraints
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramAnnotationType>))]
public enum FusionDiagramAnnotationType
{
    /// <summary>EJ2's String.</summary>
    [JsonStringEnumMemberName("String")]
    String,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramAnnotationTypes>))]
public enum FusionDiagramAnnotationTypes
{
    /// <summary>EJ2's Path.</summary>
    [JsonStringEnumMemberName("Path")]
    Path,

    /// <summary>EJ2's Shape.</summary>
    [JsonStringEnumMemberName("Shape")]
    Shape,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramBezierSegmentEditOrientation>))]
public enum FusionDiagramBezierSegmentEditOrientation
{
    /// <summary>EJ2's BiDirectional.</summary>
    [JsonStringEnumMemberName("BiDirectional")]
    BiDirectional,

    /// <summary>EJ2's FreeForm.</summary>
    [JsonStringEnumMemberName("FreeForm")]
    FreeForm,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
public enum FusionDiagramBezierSmoothness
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramBoundaryConstraints>))]
public enum FusionDiagramBoundaryConstraints
{
    /// <summary>EJ2's Diagram.</summary>
    [JsonStringEnumMemberName("Diagram")]
    Diagram,

    /// <summary>EJ2's Infinity.</summary>
    [JsonStringEnumMemberName("Infinity")]
    Infinity,

    /// <summary>EJ2's Page.</summary>
    [JsonStringEnumMemberName("Page")]
    Page,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramBranchDirection>))]
public enum FusionDiagramBranchDirection
{
    /// <summary>EJ2's LeftInFlow.</summary>
    [JsonStringEnumMemberName("LeftInFlow")]
    LeftInFlow,

    /// <summary>EJ2's RightInFlow.</summary>
    [JsonStringEnumMemberName("RightInFlow")]
    RightInFlow,

    /// <summary>EJ2's SameAsFlow.</summary>
    [JsonStringEnumMemberName("SameAsFlow")]
    SameAsFlow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramBranchTypes>))]
public enum FusionDiagramBranchTypes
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramBridgeDirection>))]
public enum FusionDiagramBridgeDirection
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramChangeType>))]
public enum FusionDiagramChangeType
{
    /// <summary>EJ2's Addition.</summary>
    [JsonStringEnumMemberName("Addition")]
    Addition,

    /// <summary>EJ2's Removal.</summary>
    [JsonStringEnumMemberName("Removal")]
    Removal,
}

/// <summary>Defines the child nodes need to arranged in linear manner in layout Linear - Child nodes will be arranged in linear manner Nonlinear - Child nodes will be arranged in not linear manner.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramChildArrangement>))]
public enum FusionDiagramChildArrangement
{
    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Nonlinear.</summary>
    [JsonStringEnumMemberName("Nonlinear")]
    Nonlinear,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramConnectionDirection>))]
public enum FusionDiagramConnectionDirection
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Orientation.</summary>
    [JsonStringEnumMemberName("Orientation")]
    Orientation,
}

/// <summary>Defines the connection point of the connectors in the layout SamePoint - Connectors will connect with same point in the layout DifferentPoint - Connectors will connect with different points in the layout.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramConnectionPointOrigin>))]
public enum FusionDiagramConnectionPointOrigin
{
    /// <summary>EJ2's DifferentPoint.</summary>
    [JsonStringEnumMemberName("DifferentPoint")]
    DifferentPoint,

    /// <summary>EJ2's SamePoint.</summary>
    [JsonStringEnumMemberName("SamePoint")]
    SamePoint,
}

/// <summary>Defines the constraints to enable/disable certain features of connector.</summary>
public enum FusionDiagramConnectorConstraints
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramConnectorSegments>))]
public enum FusionDiagramConnectorSegments
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Layout.</summary>
    [JsonStringEnumMemberName("Layout")]
    Layout,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramContainerTypes>))]
public enum FusionDiagramContainerTypes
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
public enum FusionDiagramControlPointsVisibility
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramDecoratorShapes>))]
public enum FusionDiagramDecoratorShapes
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

/// <summary>Enables/Disables certain actions of diagram Render - Indicates the diagram is in render state.</summary>
public enum FusionDiagramDiagramAction
{
    /// <summary>EJ2's 128.</summary>
    Clear = 128,

    /// <summary>EJ2's 65536.</summary>
    DecoratorPropertyChange = 65536,

    /// <summary>EJ2's 32768.</summary>
    DragUsingMouse = 32768,

    /// <summary>EJ2's 64.</summary>
    Group = 64,

    /// <summary>EJ2's 512.</summary>
    Interactions = 512,

    /// <summary>EJ2's 256.</summary>
    PreventClearSelection = 256,

    /// <summary>EJ2's 4096.</summary>
    PreventCollectionChangeOnDragOver = 4096,

    /// <summary>EJ2's 1024.</summary>
    PreventHistory = 1024,

    /// <summary>EJ2's 2048.</summary>
    PreventIconsUpdate = 2048,

    /// <summary>EJ2's 131072.</summary>
    PreventLaneContainerUpdate = 131072,

    /// <summary>EJ2's 8192.</summary>
    PreventZIndexOnDragging = 8192,

    /// <summary>EJ2's 4.</summary>
    PublicMethod = 4,

    /// <summary>EJ2's 2.</summary>
    Render = 2,

    /// <summary>EJ2's 32.</summary>
    TextEdit = 32,

    /// <summary>EJ2's 8.</summary>
    ToolAction = 8,

    /// <summary>EJ2's 16.</summary>
    UndoRedo = 16,

    /// <summary>EJ2's 16384.</summary>
    IsGroupDragging = 16384,
}

/// <summary>Enables/Disables certain features of diagram None - Disable DiagramConstraints constraints Bridging - Enables/Disable Bridging support for connector UndoRedo - Enables/Disable the Undo/Redo support Tooltip - Enables/Disable Tooltip support UserInteraction - Enables/Disable UserInteraction support for the diagram ApiUpdate - Enables/Disable ApiUpdate support for the diagram PageEditable - Enables/Disable PageEditable support for the diagram Zoom - Enables/Disable Zoom support for the diagram PanX - Enables/Disable PanX support for the diagram PanY - Enables/Disable PanY support for the diagram Pan - Enables/Disable Pan support the diagram ZoomTextEdit - Enables/Disables zooming the text box while editing the text Virtualization - Enables/Disable Virtualization support the diagram LineRouting - Enables/ Disable the line routing AvoidLineOverlapping - Enables/Disables the line overlapping resolution globally in the diagram Default - Enables/Disable all constraints.</summary>
public enum FusionDiagramDiagramConstraints
{
    /// <summary>EJ2's 32.</summary>
    ApiUpdate = 32,

    /// <summary>EJ2's 16384.</summary>
    AutomaticPortCreation = 16384,

    /// <summary>EJ2's 4096.</summary>
    AvoidLineOverlapping = 4096,

    /// <summary>EJ2's 2.</summary>
    Bridging = 2,

    /// <summary>EJ2's 500.</summary>
    Default = 500,

    /// <summary>EJ2's 2048.</summary>
    LineRouting = 2048,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 48.</summary>
    PageEditable = 48,

    /// <summary>EJ2's 384.</summary>
    Pan = 384,

    /// <summary>EJ2's 128.</summary>
    PanX = 128,

    /// <summary>EJ2's 256.</summary>
    PanY = 256,

    /// <summary>EJ2's 8192.</summary>
    RestrictNegativeAxisDragDrop = 8192,

    /// <summary>EJ2's 8.</summary>
    Tooltip = 8,

    /// <summary>EJ2's 4.</summary>
    UndoRedo = 4,

    /// <summary>EJ2's 16.</summary>
    UserInteraction = 16,

    /// <summary>EJ2's 1024.</summary>
    Virtualization = 1024,

    /// <summary>EJ2's 64.</summary>
    Zoom = 64,

    /// <summary>EJ2's 512.</summary>
    ZoomTextEdit = 512,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramDiagramRegions>))]
public enum FusionDiagramDiagramRegions
{
    /// <summary>EJ2's Content.</summary>
    [JsonStringEnumMemberName("Content")]
    Content,

    /// <summary>EJ2's CustomBounds.</summary>
    [JsonStringEnumMemberName("CustomBounds")]
    CustomBounds,

    /// <summary>EJ2's PageSettings.</summary>
    [JsonStringEnumMemberName("PageSettings")]
    PageSettings,
}

/// <summary>Activates the diagram tools None - Enables/Disable single select support for the diagram SingleSelect - Enables/Disable single select support for the diagram MultipleSelect - Enables/Disable MultipleSelect select support for the diagram ZoomPan - Enables/Disable ZoomPan support for the diagram DrawOnce - Enables/Disable continuousDraw support for the diagram ContinuousDraw - Enables/Disable continuousDraw support for the diagram Default - Enables/Disable all constraints.</summary>
public enum FusionDiagramDiagramTools
{
    /// <summary>EJ2's 16.</summary>
    ContinuousDraw = 16,

    /// <summary>EJ2's 3.</summary>
    Default = 3,

    /// <summary>EJ2's 8.</summary>
    DrawOnce = 8,

    /// <summary>EJ2's 2.</summary>
    MultipleSelect = 2,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 1.</summary>
    SingleSelect = 1,

    /// <summary>EJ2's 4.</summary>
    ZoomPan = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramDistributeOptions>))]
public enum FusionDiagramDistributeOptions
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's BottomToTop.</summary>
    [JsonStringEnumMemberName("BottomToTop")]
    BottomToTop,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's RightToLeft.</summary>
    [JsonStringEnumMemberName("RightToLeft")]
    RightToLeft,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramEffect>))]
public enum FusionDiagramEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramEntryCategory>))]
public enum FusionDiagramEntryCategory
{
    /// <summary>EJ2's External.</summary>
    [JsonStringEnumMemberName("External")]
    External,

    /// <summary>EJ2's Internal.</summary>
    [JsonStringEnumMemberName("Internal")]
    Internal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramEntryChangeType>))]
public enum FusionDiagramEntryChangeType
{
    /// <summary>EJ2's Insert.</summary>
    [JsonStringEnumMemberName("Insert")]
    Insert,

    /// <summary>EJ2's Remove.</summary>
    [JsonStringEnumMemberName("Remove")]
    Remove,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramEntryType>))]
public enum FusionDiagramEntryType
{
    /// <summary>EJ2's AddChildToGroupNode.</summary>
    [JsonStringEnumMemberName("AddChildToGroupNode")]
    AddChildToGroupNode,

    /// <summary>EJ2's Align.</summary>
    [JsonStringEnumMemberName("Align")]
    Align,

    /// <summary>EJ2's AnnotationPropertyChanged.</summary>
    [JsonStringEnumMemberName("AnnotationPropertyChanged")]
    AnnotationPropertyChanged,

    /// <summary>EJ2's BringToFront.</summary>
    [JsonStringEnumMemberName("BringToFront")]
    BringToFront,

    /// <summary>EJ2's ChildCollectionChanged.</summary>
    [JsonStringEnumMemberName("ChildCollectionChanged")]
    ChildCollectionChanged,

    /// <summary>EJ2's CollectionChanged.</summary>
    [JsonStringEnumMemberName("CollectionChanged")]
    CollectionChanged,

    /// <summary>EJ2's ColumnWidthChanged.</summary>
    [JsonStringEnumMemberName("ColumnWidthChanged")]
    ColumnWidthChanged,

    /// <summary>EJ2's ConnectionChanged.</summary>
    [JsonStringEnumMemberName("ConnectionChanged")]
    ConnectionChanged,

    /// <summary>EJ2's Distribute.</summary>
    [JsonStringEnumMemberName("Distribute")]
    Distribute,

    /// <summary>EJ2's EndGroup.</summary>
    [JsonStringEnumMemberName("EndGroup")]
    EndGroup,

    /// <summary>EJ2's ExternalEntry.</summary>
    [JsonStringEnumMemberName("ExternalEntry")]
    ExternalEntry,

    /// <summary>EJ2's Group.</summary>
    [JsonStringEnumMemberName("Group")]
    Group,

    /// <summary>EJ2's LabelCollectionChanged.</summary>
    [JsonStringEnumMemberName("LabelCollectionChanged")]
    LabelCollectionChanged,

    /// <summary>EJ2's LaneCollectionChanged.</summary>
    [JsonStringEnumMemberName("LaneCollectionChanged")]
    LaneCollectionChanged,

    /// <summary>EJ2's LanePositionChanged.</summary>
    [JsonStringEnumMemberName("LanePositionChanged")]
    LanePositionChanged,

    /// <summary>EJ2's PhaseCollectionChanged.</summary>
    [JsonStringEnumMemberName("PhaseCollectionChanged")]
    PhaseCollectionChanged,

    /// <summary>EJ2's PortCollectionChanged.</summary>
    [JsonStringEnumMemberName("PortCollectionChanged")]
    PortCollectionChanged,

    /// <summary>EJ2's PortPositionChanged.</summary>
    [JsonStringEnumMemberName("PortPositionChanged")]
    PortPositionChanged,

    /// <summary>EJ2's PositionChanged.</summary>
    [JsonStringEnumMemberName("PositionChanged")]
    PositionChanged,

    /// <summary>EJ2's PropertyChanged.</summary>
    [JsonStringEnumMemberName("PropertyChanged")]
    PropertyChanged,

    /// <summary>EJ2's RemoveChildFromGroupNode.</summary>
    [JsonStringEnumMemberName("RemoveChildFromGroupNode")]
    RemoveChildFromGroupNode,

    /// <summary>EJ2's RotationChanged.</summary>
    [JsonStringEnumMemberName("RotationChanged")]
    RotationChanged,

    /// <summary>EJ2's RowHeightChanged.</summary>
    [JsonStringEnumMemberName("RowHeightChanged")]
    RowHeightChanged,

    /// <summary>EJ2's SegmentChanged.</summary>
    [JsonStringEnumMemberName("SegmentChanged")]
    SegmentChanged,

    /// <summary>EJ2's SendBackward.</summary>
    [JsonStringEnumMemberName("SendBackward")]
    SendBackward,

    /// <summary>EJ2's SendForward.</summary>
    [JsonStringEnumMemberName("SendForward")]
    SendForward,

    /// <summary>EJ2's SendToBack.</summary>
    [JsonStringEnumMemberName("SendToBack")]
    SendToBack,

    /// <summary>EJ2's SizeChanged.</summary>
    [JsonStringEnumMemberName("SizeChanged")]
    SizeChanged,

    /// <summary>EJ2's Sizing.</summary>
    [JsonStringEnumMemberName("Sizing")]
    Sizing,

    /// <summary>EJ2's StackChildPositionChanged.</summary>
    [JsonStringEnumMemberName("StackChildPositionChanged")]
    StackChildPositionChanged,

    /// <summary>EJ2's StartGroup.</summary>
    [JsonStringEnumMemberName("StartGroup")]
    StartGroup,

    /// <summary>EJ2's UnGroup.</summary>
    [JsonStringEnumMemberName("UnGroup")]
    UnGroup,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramEventState>))]
public enum FusionDiagramEventState
{
    /// <summary>EJ2's Cancelled.</summary>
    [JsonStringEnumMemberName("Cancelled")]
    Cancelled,

    /// <summary>EJ2's Changed.</summary>
    [JsonStringEnumMemberName("Changed")]
    Changed,

    /// <summary>EJ2's Changing.</summary>
    [JsonStringEnumMemberName("Changing")]
    Changing,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramExportModes>))]
public enum FusionDiagramExportModes
{
    /// <summary>EJ2's Data.</summary>
    [JsonStringEnumMemberName("Data")]
    Data,

    /// <summary>EJ2's Download.</summary>
    [JsonStringEnumMemberName("Download")]
    Download,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramFileFormats>))]
public enum FusionDiagramFileFormats
{
    /// <summary>EJ2's BMP.</summary>
    [JsonStringEnumMemberName("BMP")]
    BMP,

    /// <summary>EJ2's JPG.</summary>
    [JsonStringEnumMemberName("JPG")]
    JPG,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramFitModes>))]
public enum FusionDiagramFitModes
{
    /// <summary>EJ2's Height.</summary>
    [JsonStringEnumMemberName("Height")]
    Height,

    /// <summary>EJ2's Page.</summary>
    [JsonStringEnumMemberName("Page")]
    Page,

    /// <summary>EJ2's Width.</summary>
    [JsonStringEnumMemberName("Width")]
    Width,
}

/// <summary>Defines how the diagram elements have to be flipped with respect to its immediate parent FlipHorizontal - Translate the diagram element throughout its immediate parent FlipVertical - Rotate the diagram element throughout its immediate parent Both - Rotate and Translate the diagram element throughout its immediate parent None - Set the flip Direction as None.</summary>
public enum FusionDiagramFlipDirection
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramFlipMode>))]
public enum FusionDiagramFlipMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramGridType>))]
public enum FusionDiagramGridType
{
    /// <summary>EJ2's Dots.</summary>
    [JsonStringEnumMemberName("Dots")]
    Dots,

    /// <summary>EJ2's Lines.</summary>
    [JsonStringEnumMemberName("Lines")]
    Lines,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramHistoryChangeAction>))]
public enum FusionDiagramHistoryChangeAction
{
    /// <summary>EJ2's CustomAction.</summary>
    [JsonStringEnumMemberName("CustomAction")]
    CustomAction,

    /// <summary>EJ2's Redo.</summary>
    [JsonStringEnumMemberName("Redo")]
    Redo,

    /// <summary>EJ2's Undo.</summary>
    [JsonStringEnumMemberName("Undo")]
    Undo,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramHistoryEntryType>))]
public enum FusionDiagramHistoryEntryType
{
    /// <summary>EJ2's Connector.</summary>
    [JsonStringEnumMemberName("Connector")]
    Connector,

    /// <summary>EJ2's Diagram.</summary>
    [JsonStringEnumMemberName("Diagram")]
    Diagram,

    /// <summary>EJ2's Node.</summary>
    [JsonStringEnumMemberName("Node")]
    Node,

    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,

    /// <summary>EJ2's PathAnnotation.</summary>
    [JsonStringEnumMemberName("PathAnnotation")]
    PathAnnotation,

    /// <summary>EJ2's PortObject.</summary>
    [JsonStringEnumMemberName("PortObject")]
    PortObject,

    /// <summary>EJ2's Selector.</summary>
    [JsonStringEnumMemberName("Selector")]
    Selector,

    /// <summary>EJ2's ShapeAnnotation.</summary>
    [JsonStringEnumMemberName("ShapeAnnotation")]
    ShapeAnnotation,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramHorizontalAlignment>))]
public enum FusionDiagramHorizontalAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramIconShapes>))]
public enum FusionDiagramIconShapes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramImageAlignment>))]
public enum FusionDiagramImageAlignment
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's XMaxYMax.</summary>
    [JsonStringEnumMemberName("XMaxYMax")]
    XMaxYMax,

    /// <summary>EJ2's XMaxYMid.</summary>
    [JsonStringEnumMemberName("XMaxYMid")]
    XMaxYMid,

    /// <summary>EJ2's XMaxYMin.</summary>
    [JsonStringEnumMemberName("XMaxYMin")]
    XMaxYMin,

    /// <summary>EJ2's XMidYMax.</summary>
    [JsonStringEnumMemberName("XMidYMax")]
    XMidYMax,

    /// <summary>EJ2's XMidYMid.</summary>
    [JsonStringEnumMemberName("XMidYMid")]
    XMidYMid,

    /// <summary>EJ2's XMidYMin.</summary>
    [JsonStringEnumMemberName("XMidYMin")]
    XMidYMin,

    /// <summary>EJ2's XMinYMax.</summary>
    [JsonStringEnumMemberName("XMinYMax")]
    XMinYMax,

    /// <summary>EJ2's XMinYMid.</summary>
    [JsonStringEnumMemberName("XMinYMid")]
    XMinYMid,

    /// <summary>EJ2's XMinYMin.</summary>
    [JsonStringEnumMemberName("XMinYMin")]
    XMinYMin,
}

/// <summary>Sets a combination of key modifiers, on recognition of which the command will be executed.They are None - no modifiers are pressed Control - ctrl key Meta - meta key im mac Alt - alt key Shift - shift key.</summary>
public enum FusionDiagramKeyModifiers
{
    /// <summary>EJ2's 2.</summary>
    Alt = 2,

    /// <summary>EJ2's 1.</summary>
    Control = 1,

    /// <summary>EJ2's 1.</summary>
    Meta = 1,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 4.</summary>
    Shift = 4,
}

/// <summary>Sets the key value, on recognition of which the command will be executed.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramKeys>))]
public enum FusionDiagramKeys
{
    /// <summary>EJ2's 65.</summary>
    [JsonStringEnumMemberName("65")]
    A,

    /// <summary>EJ2's 66.</summary>
    [JsonStringEnumMemberName("66")]
    B,

    /// <summary>EJ2's 8.</summary>
    [JsonStringEnumMemberName("8")]
    BackSpace,

    /// <summary>EJ2's 219.</summary>
    [JsonStringEnumMemberName("219")]
    BracketLeft,

    /// <summary>EJ2's 221.</summary>
    [JsonStringEnumMemberName("221")]
    BracketRight,

    /// <summary>EJ2's 67.</summary>
    [JsonStringEnumMemberName("67")]
    C,

    /// <summary>EJ2's 68.</summary>
    [JsonStringEnumMemberName("68")]
    D,

    /// <summary>EJ2's 46.</summary>
    [JsonStringEnumMemberName("46")]
    Delete,

    /// <summary>EJ2's 40.</summary>
    [JsonStringEnumMemberName("40")]
    Down,

    /// <summary>EJ2's 69.</summary>
    [JsonStringEnumMemberName("69")]
    E,

    /// <summary>EJ2's 35.</summary>
    [JsonStringEnumMemberName("35")]
    End,

    /// <summary>EJ2's 13.</summary>
    [JsonStringEnumMemberName("13")]
    Enter,

    /// <summary>EJ2's 27.</summary>
    [JsonStringEnumMemberName("27")]
    Escape,

    /// <summary>EJ2's 70.</summary>
    [JsonStringEnumMemberName("70")]
    F,

    /// <summary>EJ2's 112.</summary>
    [JsonStringEnumMemberName("112")]
    F1,

    /// <summary>EJ2's 121.</summary>
    [JsonStringEnumMemberName("121")]
    F10,

    /// <summary>EJ2's 122.</summary>
    [JsonStringEnumMemberName("122")]
    F11,

    /// <summary>EJ2's 123.</summary>
    [JsonStringEnumMemberName("123")]
    F12,

    /// <summary>EJ2's 113.</summary>
    [JsonStringEnumMemberName("113")]
    F2,

    /// <summary>EJ2's 114.</summary>
    [JsonStringEnumMemberName("114")]
    F3,

    /// <summary>EJ2's 115.</summary>
    [JsonStringEnumMemberName("115")]
    F4,

    /// <summary>EJ2's 116.</summary>
    [JsonStringEnumMemberName("116")]
    F5,

    /// <summary>EJ2's 117.</summary>
    [JsonStringEnumMemberName("117")]
    F6,

    /// <summary>EJ2's 118.</summary>
    [JsonStringEnumMemberName("118")]
    F7,

    /// <summary>EJ2's 119.</summary>
    [JsonStringEnumMemberName("119")]
    F8,

    /// <summary>EJ2's 120.</summary>
    [JsonStringEnumMemberName("120")]
    F9,

    /// <summary>EJ2's 71.</summary>
    [JsonStringEnumMemberName("71")]
    G,

    /// <summary>EJ2's 72.</summary>
    [JsonStringEnumMemberName("72")]
    H,

    /// <summary>EJ2's 36.</summary>
    [JsonStringEnumMemberName("36")]
    Home,

    /// <summary>EJ2's 73.</summary>
    [JsonStringEnumMemberName("73")]
    I,

    /// <summary>EJ2's 74.</summary>
    [JsonStringEnumMemberName("74")]
    J,

    /// <summary>EJ2's 75.</summary>
    [JsonStringEnumMemberName("75")]
    K,

    /// <summary>EJ2's 76.</summary>
    [JsonStringEnumMemberName("76")]
    L,

    /// <summary>EJ2's 37.</summary>
    [JsonStringEnumMemberName("37")]
    Left,

    /// <summary>EJ2's 77.</summary>
    [JsonStringEnumMemberName("77")]
    M,

    /// <summary>EJ2's 189.</summary>
    [JsonStringEnumMemberName("189")]
    Minus,

    /// <summary>EJ2's 78.</summary>
    [JsonStringEnumMemberName("78")]
    N,

    /// <summary>EJ2's .</summary>
    [JsonStringEnumMemberName("")]
    None,

    /// <summary>EJ2's 0.</summary>
    [JsonStringEnumMemberName("0")]
    Number0,

    /// <summary>EJ2's 1.</summary>
    [JsonStringEnumMemberName("1")]
    Number1,

    /// <summary>EJ2's 2.</summary>
    [JsonStringEnumMemberName("2")]
    Number2,

    /// <summary>EJ2's 3.</summary>
    [JsonStringEnumMemberName("3")]
    Number3,

    /// <summary>EJ2's 4.</summary>
    [JsonStringEnumMemberName("4")]
    Number4,

    /// <summary>EJ2's 5.</summary>
    [JsonStringEnumMemberName("5")]
    Number5,

    /// <summary>EJ2's 6.</summary>
    [JsonStringEnumMemberName("6")]
    Number6,

    /// <summary>EJ2's 7.</summary>
    [JsonStringEnumMemberName("7")]
    Number7,

    /// <summary>EJ2's 8.</summary>
    [JsonStringEnumMemberName("8")]
    Number8,

    /// <summary>EJ2's 9.</summary>
    [JsonStringEnumMemberName("9")]
    Number9,

    /// <summary>EJ2's 79.</summary>
    [JsonStringEnumMemberName("79")]
    O,

    /// <summary>EJ2's 80.</summary>
    [JsonStringEnumMemberName("80")]
    P,

    /// <summary>EJ2's 34.</summary>
    [JsonStringEnumMemberName("34")]
    PageDown,

    /// <summary>EJ2's 33.</summary>
    [JsonStringEnumMemberName("33")]
    PageUp,

    /// <summary>EJ2's 187.</summary>
    [JsonStringEnumMemberName("187")]
    Plus,

    /// <summary>EJ2's 81.</summary>
    [JsonStringEnumMemberName("81")]
    Q,

    /// <summary>EJ2's 82.</summary>
    [JsonStringEnumMemberName("82")]
    R,

    /// <summary>EJ2's 39.</summary>
    [JsonStringEnumMemberName("39")]
    Right,

    /// <summary>EJ2's 83.</summary>
    [JsonStringEnumMemberName("83")]
    S,

    /// <summary>EJ2's 32.</summary>
    [JsonStringEnumMemberName("32")]
    Space,

    /// <summary>EJ2's 56.</summary>
    [JsonStringEnumMemberName("56")]
    Star,

    /// <summary>EJ2's 84.</summary>
    [JsonStringEnumMemberName("84")]
    T,

    /// <summary>EJ2's 9.</summary>
    [JsonStringEnumMemberName("9")]
    Tab,

    /// <summary>EJ2's 85.</summary>
    [JsonStringEnumMemberName("85")]
    U,

    /// <summary>EJ2's 38.</summary>
    [JsonStringEnumMemberName("38")]
    Up,

    /// <summary>EJ2's 86.</summary>
    [JsonStringEnumMemberName("86")]
    V,

    /// <summary>EJ2's 87.</summary>
    [JsonStringEnumMemberName("87")]
    W,

    /// <summary>EJ2's 88.</summary>
    [JsonStringEnumMemberName("88")]
    X,

    /// <summary>EJ2's 89.</summary>
    [JsonStringEnumMemberName("89")]
    Y,

    /// <summary>EJ2's 90.</summary>
    [JsonStringEnumMemberName("90")]
    Z,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramLayoutOrientation>))]
public enum FusionDiagramLayoutOrientation
{
    /// <summary>EJ2's BottomToTop.</summary>
    [JsonStringEnumMemberName("BottomToTop")]
    BottomToTop,

    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's LeftToRight.</summary>
    [JsonStringEnumMemberName("LeftToRight")]
    LeftToRight,

    /// <summary>EJ2's RightToLeft.</summary>
    [JsonStringEnumMemberName("RightToLeft")]
    RightToLeft,

    /// <summary>EJ2's TopToBottom.</summary>
    [JsonStringEnumMemberName("TopToBottom")]
    TopToBottom,

    /// <summary>EJ2's vertical.</summary>
    [JsonStringEnumMemberName("vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramLayoutState>))]
public enum FusionDiagramLayoutState
{
    /// <summary>EJ2's Completed.</summary>
    [JsonStringEnumMemberName("Completed")]
    Completed,

    /// <summary>EJ2's Started.</summary>
    [JsonStringEnumMemberName("Started")]
    Started,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramLayoutType>))]
public enum FusionDiagramLayoutType
{
    /// <summary>EJ2's ComplexHierarchicalTree.</summary>
    [JsonStringEnumMemberName("ComplexHierarchicalTree")]
    ComplexHierarchicalTree,

    /// <summary>EJ2's Flowchart.</summary>
    [JsonStringEnumMemberName("Flowchart")]
    Flowchart,

    /// <summary>EJ2's HierarchicalTree.</summary>
    [JsonStringEnumMemberName("HierarchicalTree")]
    HierarchicalTree,

    /// <summary>EJ2's MindMap.</summary>
    [JsonStringEnumMemberName("MindMap")]
    MindMap,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's OrganizationalChart.</summary>
    [JsonStringEnumMemberName("OrganizationalChart")]
    OrganizationalChart,

    /// <summary>EJ2's RadialTree.</summary>
    [JsonStringEnumMemberName("RadialTree")]
    RadialTree,

    /// <summary>EJ2's SymmetricalLayout.</summary>
    [JsonStringEnumMemberName("SymmetricalLayout")]
    SymmetricalLayout,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramLinkTarget>))]
public enum FusionDiagramLinkTarget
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramMenuOpenType>))]
public enum FusionDiagramMenuOpenType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramMouseButtons>))]
public enum FusionDiagramMouseButtons
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>Enables/Disables certain features of node None - Disable all node Constraints Select - Enables node to be selected Drag - Enables node to be Dragged Rotate - Enables node to be Rotate Shadow - Enables node to display shadow PointerEvents - Enables node to provide pointer option Delete - Enables node to delete InConnect - Enables node to provide in connect option OutConnect - Enables node to provide out connect option Individual - Enables node to provide individual resize option Expandable - Enables node to provide Expandable option AllowDrop - Enables node to provide allow to drop option Inherit - Enables node to inherit the interaction option ResizeNorthEast - Enable ResizeNorthEast of the node ResizeEast - Enable ResizeEast of the node ResizeSouthEast - Enable ResizeSouthEast of the node ResizeSouth - Enable ResizeSouthWest of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeSouth - Enable ResizeSouth of the node ResizeSouthWest - Enable ResizeSouthWest of the node ResizeWest - Enable ResizeWest of the node ResizeNorth - Enable ResizeNorth of the node Resize - Enables the Aspect ratio fo the node AspectRatio - Enables the Aspect ratio fo the node Tooltip - Enables or disables tool tip for the Nodes InheritTooltip - Enables or disables tool tip for the Nodes ReadOnly - Enables the ReadOnly support for Annotation Default - Enables all constraints.</summary>
public enum FusionDiagramNodeConstraints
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramNudgeDirection>))]
public enum FusionDiagramNudgeDirection
{
    /// <summary>EJ2's Down.</summary>
    [JsonStringEnumMemberName("Down")]
    Down,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Up.</summary>
    [JsonStringEnumMemberName("Up")]
    Up,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramOrientation>))]
public enum FusionDiagramOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramPageOrientation>))]
public enum FusionDiagramPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramPortConnectionDirection>))]
public enum FusionDiagramPortConnectionDirection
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
public enum FusionDiagramPortConstraints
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramPortShapes>))]
public enum FusionDiagramPortShapes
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
public enum FusionDiagramPortVisibility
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramPosition>))]
public enum FusionDiagramPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramRelativeMode>))]
public enum FusionDiagramRelativeMode
{
    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramRenderingMode>))]
public enum FusionDiagramRenderingMode
{
    /// <summary>EJ2's Canvas.</summary>
    [JsonStringEnumMemberName("Canvas")]
    Canvas,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramRotationReference>))]
public enum FusionDiagramRotationReference
{
    /// <summary>EJ2's Page.</summary>
    [JsonStringEnumMemberName("Page")]
    Page,

    /// <summary>EJ2's Parent.</summary>
    [JsonStringEnumMemberName("Parent")]
    Parent,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramRubberBandSelectionMode>))]
public enum FusionDiagramRubberBandSelectionMode
{
    /// <summary>EJ2's CompleteIntersect.</summary>
    [JsonStringEnumMemberName("CompleteIntersect")]
    CompleteIntersect,

    /// <summary>EJ2's PartialIntersect.</summary>
    [JsonStringEnumMemberName("PartialIntersect")]
    PartialIntersect,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramScale>))]
public enum FusionDiagramScale
{
    /// <summary>EJ2's Meet.</summary>
    [JsonStringEnumMemberName("Meet")]
    Meet,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Slice.</summary>
    [JsonStringEnumMemberName("Slice")]
    Slice,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramScrollLimit>))]
public enum FusionDiagramScrollLimit
{
    /// <summary>EJ2's Diagram.</summary>
    [JsonStringEnumMemberName("Diagram")]
    Diagram,

    /// <summary>EJ2's Infinity.</summary>
    [JsonStringEnumMemberName("Infinity")]
    Infinity,

    /// <summary>EJ2's Limited.</summary>
    [JsonStringEnumMemberName("Limited")]
    Limited,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramSegmentEditing>))]
public enum FusionDiagramSegmentEditing
{
    /// <summary>EJ2's Add.</summary>
    [JsonStringEnumMemberName("Add")]
    Add,

    /// <summary>EJ2's Remove.</summary>
    [JsonStringEnumMemberName("Remove")]
    Remove,

    /// <summary>EJ2's Toggle.</summary>
    [JsonStringEnumMemberName("Toggle")]
    Toggle,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramSegmentThumbShapes>))]
public enum FusionDiagramSegmentThumbShapes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramSegments>))]
public enum FusionDiagramSegments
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

/// <summary>Defines the visibility of the selector handles None - Hides all the selector elements ConnectorSourceThumb - Shows/hides the source thumb of the connector ConnectorTargetThumb - Shows/hides the target thumb of the connector ResizeSouthEast - Shows/hides the bottom right resize handle of the selector ResizeSouthWest - Shows/hides the bottom left resize handle of the selector ResizeNorthEast - Shows/hides the top right resize handle of the selector ResizeNorthWest - Shows/hides the top left resize handle of the selector ResizeEast - Shows/hides the middle right resize handle of the selector ResizeWest - Shows/hides the middle left resize handle of the selector ResizeSouth - Shows/hides the bottom center resize handle of the selector ResizeNorth - Shows/hides the top center resize handle of the selector Rotate - Shows/hides the rotate handle of the selector UserHandles - Shows/hides the user handles of the selector Resize - Shows/hides all resize handles of the selector.</summary>
public enum FusionDiagramSelectorConstraints
{
    /// <summary>EJ2's 16382.</summary>
    All = 16382,

    /// <summary>EJ2's 2.</summary>
    ConnectorSourceThumb = 2,

    /// <summary>EJ2's 4.</summary>
    ConnectorTargetThumb = 4,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 2046.</summary>
    ResizeAll = 2046,

    /// <summary>EJ2's 128.</summary>
    ResizeEast = 128,

    /// <summary>EJ2's 1024.</summary>
    ResizeNorth = 1024,

    /// <summary>EJ2's 32.</summary>
    ResizeNorthEast = 32,

    /// <summary>EJ2's 64.</summary>
    ResizeNorthWest = 64,

    /// <summary>EJ2's 512.</summary>
    ResizeSouth = 512,

    /// <summary>EJ2's 8.</summary>
    ResizeSouthEast = 8,

    /// <summary>EJ2's 16.</summary>
    ResizeSouthWest = 16,

    /// <summary>EJ2's 256.</summary>
    ResizeWest = 256,

    /// <summary>EJ2's 2048.</summary>
    Rotate = 2048,

    /// <summary>EJ2's 8192.</summary>
    ToolTip = 8192,

    /// <summary>EJ2's 4096.</summary>
    UserHandle = 4096,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramSizingOptions>))]
public enum FusionDiagramSizingOptions
{
    /// <summary>EJ2's Height.</summary>
    [JsonStringEnumMemberName("Height")]
    Height,

    /// <summary>EJ2's Size.</summary>
    [JsonStringEnumMemberName("Size")]
    Size,

    /// <summary>EJ2's Width.</summary>
    [JsonStringEnumMemberName("Width")]
    Width,
}

/// <summary>Defines the constraints to Enables / Disables some features of Snapping.</summary>
public enum FusionDiagramSnapConstraints
{
    /// <summary>EJ2's 31.</summary>
    All = 31,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 1.</summary>
    ShowHorizontalLines = 1,

    /// <summary>EJ2's 3.</summary>
    ShowLines = 3,

    /// <summary>EJ2's 2.</summary>
    ShowVerticalLines = 2,

    /// <summary>EJ2's 4.</summary>
    SnapToHorizontalLines = 4,

    /// <summary>EJ2's 12.</summary>
    SnapToLines = 12,

    /// <summary>EJ2's 16.</summary>
    SnapToObject = 16,

    /// <summary>EJ2's 8.</summary>
    SnapToVerticalLines = 8,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramState>))]
public enum FusionDiagramState
{
    /// <summary>EJ2's Completed.</summary>
    [JsonStringEnumMemberName("Completed")]
    Completed,

    /// <summary>EJ2's Progress.</summary>
    [JsonStringEnumMemberName("Progress")]
    Progress,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramStatus>))]
public enum FusionDiagramStatus
{
    /// <summary>EJ2's completed.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>EJ2's failed.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>EJ2's started.</summary>
    [JsonStringEnumMemberName("started")]
    Started,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramStretch>))]
public enum FusionDiagramStretch
{
    /// <summary>EJ2's Meet.</summary>
    [JsonStringEnumMemberName("Meet")]
    Meet,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Slice.</summary>
    [JsonStringEnumMemberName("Slice")]
    Slice,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramSubTreeAlignments>))]
public enum FusionDiagramSubTreeAlignments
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTextAlign>))]
public enum FusionDiagramTextAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTextDecoration>))]
public enum FusionDiagramTextDecoration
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTextOverflow>))]
public enum FusionDiagramTextOverflow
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTextWrap>))]
public enum FusionDiagramTextWrap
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTickAlignment>))]
public enum FusionDiagramTickAlignment
{
    /// <summary>EJ2's LeftOrTop.</summary>
    [JsonStringEnumMemberName("LeftOrTop")]
    LeftOrTop,

    /// <summary>EJ2's RightOrBottom.</summary>
    [JsonStringEnumMemberName("RightOrBottom")]
    RightOrBottom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTooltipMode>))]
public enum FusionDiagramTooltipMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramTooltipRelativeMode>))]
public enum FusionDiagramTooltipRelativeMode
{
    /// <summary>EJ2's Mouse.</summary>
    [JsonStringEnumMemberName("Mouse")]
    Mouse,

    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,
}

/// <summary>Defines the container/canvas transform Self - Sets the transform type as Self Parent - Sets the transform type as Parent.</summary>
public enum FusionDiagramTransform
{
    /// <summary>EJ2's 2.</summary>
    Parent = 2,

    /// <summary>EJ2's 1.</summary>
    Self = 1,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramUmlClassChildType>))]
public enum FusionDiagramUmlClassChildType
{
    /// <summary>EJ2's Attribute.</summary>
    [JsonStringEnumMemberName("Attribute")]
    Attribute,

    /// <summary>EJ2's Member.</summary>
    [JsonStringEnumMemberName("Member")]
    Member,

    /// <summary>EJ2's Method.</summary>
    [JsonStringEnumMemberName("Method")]
    Method,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramUmlScope>))]
public enum FusionDiagramUmlScope
{
    /// <summary>EJ2's Package.</summary>
    [JsonStringEnumMemberName("Package")]
    Package,

    /// <summary>EJ2's Private.</summary>
    [JsonStringEnumMemberName("Private")]
    Private,

    /// <summary>EJ2's Protected.</summary>
    [JsonStringEnumMemberName("Protected")]
    Protected,

    /// <summary>EJ2's Public.</summary>
    [JsonStringEnumMemberName("Public")]
    Public,
}

/// <summary>Defines the types of fragments supported in a UML sequence diagram.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramUmlSequenceFragmentType>))]
public enum FusionDiagramUmlSequenceFragmentType
{
    /// <summary>EJ2's Alternative.</summary>
    [JsonStringEnumMemberName("Alternative")]
    Alternative,

    /// <summary>EJ2's Loop.</summary>
    [JsonStringEnumMemberName("Loop")]
    Loop,

    /// <summary>EJ2's Optional.</summary>
    [JsonStringEnumMemberName("Optional")]
    Optional,
}

/// <summary>Defines the types of messages used in UML sequence diagrams.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramUmlSequenceMessageType>))]
public enum FusionDiagramUmlSequenceMessageType
{
    /// <summary>EJ2's Asynchronous.</summary>
    [JsonStringEnumMemberName("Asynchronous")]
    Asynchronous,

    /// <summary>EJ2's Create.</summary>
    [JsonStringEnumMemberName("Create")]
    Create,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Reply.</summary>
    [JsonStringEnumMemberName("Reply")]
    Reply,

    /// <summary>EJ2's Self.</summary>
    [JsonStringEnumMemberName("Self")]
    Self,

    /// <summary>EJ2's Synchronous.</summary>
    [JsonStringEnumMemberName("Synchronous")]
    Synchronous,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramVerticalAlignment>))]
public enum FusionDiagramVerticalAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramWhiteSpace>))]
public enum FusionDiagramWhiteSpace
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDiagramZoomTypes>))]
public enum FusionDiagramZoomTypes
{
    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}
