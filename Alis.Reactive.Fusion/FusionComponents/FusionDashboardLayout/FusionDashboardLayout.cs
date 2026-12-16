using System.Collections.Generic;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A dashboard layout: EJ2's DashboardLayout, panels on a grid a person drags to new places and resizes.
/// </summary>
[Mirrors("@syncfusion/ej2-layouts", "DashboardLayout")]
public sealed class FusionDashboardLayout : FusionComponent
{
    /// <summary>Allows to add a panel to the Dashboardlayout.</summary>
    public void AddPanel(TypedSource<PanelModel> panel) => Method([(Arg<PanelModel>)panel]);

    /// <summary>If allowDragging is set to true, then the DashboardLayout allows you to drag and reorder the panels.</summary>
    public Property<bool> AllowDragging => Property<bool>();

    /// <summary>If allowFloating is set to true, then the DashboardLayout automatically move the panels upwards to fill the empty available cells while dragging or resizing the panels.</summary>
    public Property<bool> AllowFloating => Property<bool>();

    /// <summary>If allowResizing is set to true, then the DashboardLayout allows you to resize the panels.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>Defines the cell aspect ratio of the panel.</summary>
    public Property<double> CellAspectRatio => Property<double>();

    /// <summary>Defines the spacing between the panels.</summary>
    public Property<IReadOnlyList<double>> CellSpacing => Property<IReadOnlyList<double>>();

    /// <summary>Triggers whenever the panels positions are changed.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Defines the number of columns to be created in the DashboardLayout.</summary>
    public Property<double> Columns => Property<double>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the DashboardLayout component.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when Dashboard Layout is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Triggers while a panel is dragged continuously.</summary>
    public Event<DraggedEventArgs> Drag => Event<DraggedEventArgs>();

    /// <summary>Triggers when a panel is about to drag.</summary>
    public Event<DragStartArgs> DragStart => Event<DragStartArgs>();

    /// <summary>Triggers when a dragged panel is dropped.</summary>
    public Event<DragStopArgs> DragStop => Event<DragStopArgs>();

    /// <summary>Defines the draggable handle selector which will act as dragging handler for the panels.</summary>
    public Property<string?> DraggableHandle => Property<string?>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Defines the media query value where the dashboardlayout becomes stacked layout when the resolution meets.</summary>
    public Property<string> MediaQuery => Property<string>();

    /// <summary>Moves the panel in the DashboardLayout.</summary>
    public void MovePanel(Arg<string> id, Arg<double> row, Arg<double> col) => Method([id, row, col]);

    /// <summary>Defines the panels property of the DashboardLayout component.</summary>
    public LiveObjects<PanelModel> Panels => LiveObjects<PanelModel>(nullable: true);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Method to update the draggable handle when draggable panel elements are bound dynamically.</summary>
    public void RefreshDraggableHandle() => Method();

    /// <summary>Removes all the panels from the DashboardLayout.</summary>
    public void RemoveAll() => Method();

    /// <summary>Removes the panel from the DashboardLayout.</summary>
    public void RemovePanel(Arg<string> id) => Method([id]);

    /// <summary>Defines the resizing handles directions used for resizing the panels.</summary>
    public Property<IReadOnlyList<string>> ResizableHandles => Property<IReadOnlyList<string>>();

    /// <summary>Triggers when a panel is being resized continuously.</summary>
    public Event<ResizeArgs> Resize => Event<ResizeArgs>();

    /// <summary>Resize the panel in the DashboardLayout.</summary>
    public void ResizePanel(Arg<string> id, Arg<double> sizeX, Arg<double> sizeY) => Method([id, sizeX, sizeY]);

    /// <summary>Triggers when a panel is about to resize.</summary>
    public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

    /// <summary>Triggers when a panel resize ends.</summary>
    public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

    /// <summary>Returns the panels object of the DashboardLayout.</summary>
    public LiveObjects<PanelModel> Serialize() => ReturnedObjects<PanelModel>();

    /// <summary>Enables or disables the grid lines for the Dashboard Layout panels.</summary>
    public Property<bool> ShowGridLines => Property<bool>();

    /// <summary>Allows to update a panel in the DashboardLayout.</summary>
    public void UpdatePanel(TypedSource<PanelModel> panel) => Method([(Arg<PanelModel>)panel]);

    /// <summary>Interface for a class Panel.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "PanelModel")]
    public sealed class PanelModel : JsObject
    {
        /// <summary>Defines the column value where the panel to be placed.</summary>
        public Property<double> Col => Property<double>(optional: true);

        /// <summary>Defines the template value that should be displayed as the panel's content.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Defines the CSS class name that can be appended with each panel element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to the panel should be enabled or not.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>Defines the template value that should be displayed as the panel's header.</summary>
        public WriteOnly<string> Header => WriteOnly<string>(optional: true);

        /// <summary>Defines the id of the panel.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the maximum width of the panel in cells count.</summary>
        public Property<double?> MaxSizeX => Property<double?>(optional: true);

        /// <summary>Specifies the maximum height of the panel in cells count.</summary>
        public Property<double?> MaxSizeY => Property<double?>(optional: true);

        /// <summary>Specifies the minimum width of the panel in cells count.</summary>
        public Property<double> MinSizeX => Property<double>(optional: true);

        /// <summary>Specifies the minimum height of the panel in cells count.</summary>
        public Property<double> MinSizeY => Property<double>(optional: true);

        /// <summary>Defines a row value where the panel should be placed.</summary>
        public Property<double> Row => Property<double>(optional: true);

        /// <summary>Specifies the width of the panel in the layout in cells count.</summary>
        public Property<double> SizeX => Property<double>(optional: true);

        /// <summary>Specifies the height of the panel in the layout in cells count.</summary>
        public Property<double> SizeY => Property<double>(optional: true);

        /// <summary>Specifies the z-index of the panel.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Defines the change event arguments.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Specifies the panel added to the DashboardLayout.</summary>
        public LiveObjects<PanelModel> AddedPanels => LiveObjects<PanelModel>();

        /// <summary>Specifies the model values of the position changed panels.</summary>
        public LiveObjects<PanelModel> ChangedPanels => LiveObjects<PanelModel>();

        /// <summary>Specifies that event has triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specifies the panels removed from the DashboardLayout.</summary>
        public LiveObjects<PanelModel> RemovedPanels => LiveObjects<PanelModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DashboardLayout.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "DashboardLayout.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Defines the Drag event arguments.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "DraggedEventArgs")]
    public sealed class DraggedEventArgs : JsObject
    {
        /// <summary>Specifies the cell element being dragged.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies the element below the cell element being dragged.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Defines the dragstart event arguments.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "DragStartArgs")]
    public sealed class DragStartArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the cell element being dragged.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Gets dragElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement DragElement => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();
    }

    /// <summary>Defines the dragstop event arguments.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "DragStopArgs")]
    public sealed class DragStopArgs : JsObject
    {
        /// <summary>'true' if the drag or drop action is to be prevented; otherwise false.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the current drag element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Represents the model values of panels that have been modified.</summary>
        public LiveObjects<PanelModel> Panels => LiveObjects<PanelModel>(optional: true);

        /// <summary>Specifies the current target element.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets helper, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Helper => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Defines the resize event arguments.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizeArgs")]
    public sealed class ResizeArgs : JsObject
    {
        /// <summary>Specifies the cell element being resized.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies that event has triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Represents the model values of panels that have been modified.</summary>
        public LiveObjects<PanelModel> Panels => LiveObjects<PanelModel>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
