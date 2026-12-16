using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A tree map: EJ2's TreeMap, nested rectangles sized by their values that a person hovers, selects and drills into.
/// </summary>
[Mirrors("@syncfusion/ej2-treemap", "TreeMap")]
public sealed class FusionTreeMap : FusionComponent
{
    /// <summary>Enables and disables the export to image functionality in treemap.</summary>
    public Property<bool> AllowImageExport => Property<bool>();

    /// <summary>Enables and disables the export to pdf functionality in treemap.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>Enables and disables the print functionality in treemap.</summary>
    public Property<bool> AllowPrint => Property<bool>();

    /// <summary>Sets and gets the background color of the treemap.</summary>
    public Property<string?> Background => Property<string?>();

    /// <summary>Triggers before the print gets started.</summary>
    public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

    /// <summary>Sets and gets the options for customizing the color and width of the treemap border.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>Specifies the symbol to show connection between the two words in the header of the treemap during drill down.</summary>
    public Property<string> BreadcrumbConnector => Property<string>();

    /// <summary>Triggers after clicking on the treemap.</summary>
    public Event<IItemClickEventArgs> Click => Event<IItemClickEventArgs>();

    /// <summary>Sets and gets the value path from the data source, based on it color is filled in treemap.</summary>
    public Property<string?> ColorValuePath => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Sets and gets the data source for the treemap.</summary>
    public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

    /// <summary>Sets and gets the description for treemap.</summary>
    public Property<string?> Description => Property<string?>();

    /// <summary>This method destroys the treemap.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers after double clicking on the treemap.</summary>
    public Event<IDoubleClickEventArgs> DoubleClick => Event<IDoubleClickEventArgs>();

    /// <summary>This method handles the double click event in the treemap.</summary>
    public void DoubleClickOnTreeMap(TypedSource<PointerEvent> e) => Method([(Arg<PointerEvent>)e]);

    /// <summary>Enables or disables the initial drill in the treemap.</summary>
    public Property<bool> DrillDownView => Property<bool>();

    /// <summary>Triggers after drill down functionality gets completed in the treemap.</summary>
    public Event<IDrillEndEventArgs> DrillEnd => Event<IDrillEndEventArgs>();

    /// <summary>Triggers on performing drill down functionality in the treemap.</summary>
    public Event<IDrillStartEventArgs> DrillStart => Event<IDrillStartEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enables or disables the connection text in the header of the treemap when drill down is enabled.</summary>
    public Property<bool> EnableBreadcrumb => Property<bool>();

    /// <summary>Enables or disables the drill down functionality in treemap.</summary>
    public Property<bool> EnableDrillDown => Property<bool>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the TreeMap.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Sets and gets the value path from the data source, based on it color is filled in treemap.</summary>
    public Property<string> EqualColorValuePath => Property<string>();

    /// <summary>This method is used to perform the export functionality for the rendered treemap.</summary>
    public MethodResult<string> Export(Arg<FusionTreeMapExportType> type, Arg<string> fileName, Arg<FusionTreeMapPdfPageOrientation> orientation, Arg<bool> allowDownload) => MethodAsync<string>([type, fileName, orientation, allowDownload]);

    /// <summary>This method is used to perform the export functionality for the rendered treemap.</summary>
    public MethodResult<string> Export(Arg<FusionTreeMapExportType> type, Arg<string> fileName, Arg<FusionTreeMapPdfPageOrientation> orientation) => MethodAsync<string>([type, fileName, orientation]);

    /// <summary>This method is used to perform the export functionality for the rendered treemap.</summary>
    public MethodResult<string> Export(Arg<FusionTreeMapExportType> type, Arg<string> fileName) => MethodAsync<string>([type, fileName]);

    /// <summary>Sets and gets format for the texts in the treemap.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Sets and gets the height of the treemap.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Sets and gets the options to customize the highlight functionality of the treemap.</summary>
    public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>();

    /// <summary>Specifies the options for customizing the initial drill down in treemap.</summary>
    public InitialDrillSettingsModel InitialDrillDown => LiveObject<InitialDrillSettingsModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers after clicking an item in the treemap.</summary>
    public Event<IItemClickEventArgs> ItemClick => Event<IItemClickEventArgs>();

    /// <summary>Triggers after highlighting on the treemap item.</summary>
    public Event<IItemHighlightEventArgs> ItemHighlight => Event<IItemHighlightEventArgs>();

    /// <summary>Triggers after mouse hover on the treemap item.</summary>
    public Event<IItemMoveEventArgs> ItemMove => Event<IItemMoveEventArgs>();

    /// <summary>Triggers before item rendering in the treemap.</summary>
    public Event<IItemRenderingEventArgs> ItemRendering => Event<IItemRenderingEventArgs>();

    /// <summary>Triggers after selecting a treemap item.</summary>
    public Event<IItemSelectedEventArgs> ItemSelected => Event<IItemSelectedEventArgs>();

    /// <summary>Specifies the rendering type for the layout of the treemap.</summary>
    public Property<FusionTreeMapLayoutMode> LayoutType => Property<FusionTreeMapLayoutMode>();

    /// <summary>Sets and gets the options for customizing the leaf item of the treemap.</summary>
    public LeafItemSettingsModel LeafItemSettings => LiveObject<LeafItemSettingsModel>();

    /// <summary>Triggers before rendering each legend item in the treemap.</summary>
    public Event<ILegendItemRenderingEventArgs> LegendItemRendering => Event<ILegendItemRenderingEventArgs>();

    /// <summary>Triggers before rendering the legend items in the treemap.</summary>
    public Event<ILegendRenderingEventArgs> LegendRendering => Event<ILegendRenderingEventArgs>();

    /// <summary>Sets and gets the options for customizing the legend of the treemap.</summary>
    public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

    /// <summary>Sets and gets the options to configure and customize the levels of treemap items.</summary>
    public LiveObjects<LevelSettingsModel> Levels => LiveObjects<LevelSettingsModel>();

    /// <summary>Triggers before the treemap is rendered.</summary>
    public Event<ILoadEventArgs> Load => Event<ILoadEventArgs>();

    /// <summary>Triggers after treemap is rendered.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets and gets the options for customizing the margin in the treemap.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Triggers after mouse hover on the treemap.</summary>
    public Event<IMouseMoveEventArgs> MouseMove => Event<IMouseMoveEventArgs>();

    /// <summary>Sets and gets a set of colors to apply in the treemap items.</summary>
    public Property<IReadOnlyList<string>> Palette => Property<IReadOnlyList<string>>();

    /// <summary>This method is used to perform the print functionality in treemap.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>This method is used to perform the print functionality in treemap.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>This method is used to perform the print functionality in treemap.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>This method is used to perform the print functionality in treemap.</summary>
    public void Print() => Method();

    /// <summary>Sets and gets the query to select particular data from the shape data.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Sets and gets the value path from the data source, based on it color is filled in treemap.</summary>
    public Property<string> RangeColorValuePath => Property<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies the rendering direction of layout of the treemap items.</summary>
    public Property<FusionTreeMapRenderingMode> RenderDirection => Property<FusionTreeMapRenderingMode>();

    /// <summary>Triggers to notify the resize of the treemap when the window is resized.</summary>
    public Event<IResizeEventArgs> Resize => Event<IResizeEventArgs>();

    /// <summary>Triggers after right clicking on the treemap.</summary>
    public Event<IMouseMoveEventArgs> RightClick => Event<IMouseMoveEventArgs>();

    /// <summary>This method is used to select or remove the selection of treemap item based on the provided selection settings.</summary>
    public void SelectItem(Arg<IReadOnlyList<string>> levelOrder, Arg<bool> isSelected) => Method([levelOrder, isSelected]);

    /// <summary>This method is used to select or remove the selection of treemap item based on the provided selection settings.</summary>
    public void SelectItem(Arg<IReadOnlyList<string>> levelOrder) => Method([levelOrder]);

    /// <summary>Sets and gets the options for customizing the selection functionality of the treemap.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>Sets and gets the tab index value for treemap.</summary>
    public Property<int> TabIndex => Property<int>();

    /// <summary>Sets and gets the theme styles supported for treemap.</summary>
    public Property<FusionTreeMapTreeMapTheme> Theme => Property<FusionTreeMapTreeMapTheme>();

    /// <summary>Sets and gets the options for customizing the title of the treemap.</summary>
    public TitleSettingsModel TitleSettings => LiveObject<TitleSettingsModel>();

    /// <summary>Triggers on rendering of the tooltip in the treemap.</summary>
    public Event<ITreeMapTooltipRenderEventArgs> TooltipRendering => Event<ITreeMapTooltipRenderEventArgs>();

    /// <summary>Sets and gets the options for customizing the tooltip of the treemap.</summary>
    public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>();

    /// <summary>Enables or disables the visibility state of the separator for grouping.</summary>
    public Property<bool> UseGroupingSeparator => Property<bool>();

    /// <summary>Sets and gets the value path of the weight from the data source, based on which the treemap item is rendered.</summary>
    public Property<string?> WeightValuePath => Property<string?>();

    /// <summary>Sets and gets the width of the treemap.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Specifies the event arguments for print event in treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IPrintEventArgs")]
    public sealed class IPrintEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the html content that is printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the html content that is printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Sets and gets the color of the border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the width of the border in the treemap.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Defines the event arguments for treemap item click event.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IItemClickEventArgs")]
    public sealed class IItemClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the template of the treemap item which is added as custom element for the labels in the treemap.</summary>
        public Property<string> ContentItemTemplate => Property<string>();

        /// <summary>Defines the index of the level of the current treemap item.</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Defines the name of the parent item of the current treemap item.</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemClickEventArgsItem Item => LiveObject<IItemClickEventArgsItem>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public PointerEvent MouseEvent => LiveObject<PointerEvent>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the label of the current treemap item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public ReadOnly<PointerEvent> MouseEventSource => ReadOnly<PointerEvent>(name: "mouseEvent");
    }

    /// <summary>Specifies the event arguments available when double click action is performed on the treemap items.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IDoubleClickEventArgs")]
    public sealed class IDoubleClickEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public PointerEvent MouseEvent => LiveObject<PointerEvent>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public ReadOnly<PointerEvent> MouseEventSource => ReadOnly<PointerEvent>(name: "mouseEvent");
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

    /// <summary>Specifies the event arguments for the drill down end event of the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IDrillEndEventArgs")]
    public sealed class IDrillEndEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for the drill down start event of treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IDrillStartEventArgs")]
    public sealed class IDrillStartEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current element of drill-down.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Defines the level of the treemap item.</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Defines the parent name of the treemap item.</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public IDrillStartEventArgsItem Item => LiveObject<IDrillStartEventArgsItem>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns whether the right click is performed or not.</summary>
        public Property<bool> RightClick => Property<bool>();

        /// <summary>Defines the current element of drill-down.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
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

    /// <summary>Interface for a class HighlightSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "HighlightSettingsModel")]
    public sealed class HighlightSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options for customizing the color and width of the border of the highlighted item in the treemap.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the highlight functionality of the treemap.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Sets and gets the highlight color of the treemap.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets and gets the element in which highlight must be done in the treemap.</summary>
        public Property<FusionTreeMapHighLightMode> Mode => Property<FusionTreeMapHighLightMode>(optional: true);

        /// <summary>Sets and gets the opacity of the treemap.</summary>
        public Property<string> Opacity => Property<string>(optional: true);
    }

    /// <summary>Interface for a class InitialDrillSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "InitialDrillSettingsModel")]
    public sealed class InitialDrillSettingsModel : JsObject
    {
        /// <summary>Sets and gets the initial rendering level index in the treemap.</summary>
        public Property<int?> GroupIndex => Property<int?>(optional: true);

        /// <summary>Sets and gets the initial rendering level name in the treemap.</summary>
        public Property<string?> GroupName => Property<string?>(optional: true);
    }

    /// <summary>Specifies the event arguments available when the item is highlighted in the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IItemHighlightEventArgs")]
    public sealed class IItemHighlightEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current highlighted elements.</summary>
        public LiveObjects<ElementObject> Elements => LiveObjects<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments available when mouse move action is performed on the treemap items.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IItemMoveEventArgs")]
    public sealed class IItemMoveEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemMoveEventArgsItem Item => LiveObject<IItemMoveEventArgsItem>();

        /// <summary>Defines the original mouse event argument.</summary>
        public PointerEvent MouseEvent => LiveObject<PointerEvent>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the original mouse event argument.</summary>
        public ReadOnly<PointerEvent> MouseEventSource => ReadOnly<PointerEvent>(name: "mouseEvent");
    }

    /// <summary>Specifies the event arguments in item rendering event in treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IItemRenderingEventArgs")]
    public sealed class IItemRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets currentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsCurrentItem CurrentItem => LiveObject<IItemRenderingEventArgsCurrentItem>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsOptions Options => LiveObject<IItemRenderingEventArgsOptions>();

        /// <summary>Defines the label of the treemap item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the text color of the TreeMap item.</summary>
        public ReadOnly<string?> TextColor => ReadOnly<string?>();
    }

    /// <summary>Specifies the event arguments available when the leaf item is selected in the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IItemSelectedEventArgs")]
    public sealed class IItemSelectedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the template of the treemap item which is added as custom element for the labels in the treemap.</summary>
        public Property<string> ContentItemTemplate => Property<string>();

        /// <summary>Specifies the current selected elements.</summary>
        public LiveObjects<ElementObject> Elements => LiveObjects<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the label of the current selected item.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class LeafItemSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "LeafItemSettingsModel")]
    public sealed class LeafItemSettingsModel : JsObject
    {
        /// <summary>Enables or disables automatic filling of colors from the palette in the leaf items of the treemap.</summary>
        public Property<bool> AutoFill => Property<bool>(optional: true);

        /// <summary>Sets and gets the options for customizing the color and width of the border of the leaf item in the treemap.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the options to customize color-mapping of the treemap leaf items.</summary>
        public LiveObjects<ColorMappingModel> ColorMapping => LiveObjects<ColorMappingModel>(optional: true);

        /// <summary>Sets and gets the fill color of leaf items in the treemap.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the gap between the leaf item in the treemap.</summary>
        public Property<double> Gap => Property<double>(optional: true);

        /// <summary>Sets and gets the actions to perform when labels intersects with other labels in a treemap leaf item.</summary>
        public Property<FusionTreeMapLabelAlignment> InterSectAction => Property<FusionTreeMapLabelAlignment>(optional: true);

        /// <summary>Sets and gets the string to format the label text of leaf item in the treemap.</summary>
        public Property<string?> LabelFormat => Property<string?>(optional: true);

        /// <summary>Sets and gets the value path from the data source for label of leaf item in the treemap.</summary>
        public Property<string?> LabelPath => Property<string?>(optional: true);

        /// <summary>Sets and gets the position of the labels in the treemap.</summary>
        public Property<FusionTreeMapLabelPosition> LabelPosition => Property<FusionTreeMapLabelPosition>(optional: true);

        /// <summary>Sets and gets the options to customize the style of the labels of treemap leaf item.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the label template of leaf item in the treemap to render custom elements in the labels.</summary>
        public WriteOnly<string> LabelTemplate => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the opacity of leaf item in the treemap.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the padding of leaf item in the treemap.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Shows or hides the labels in the treemap.</summary>
        public Property<bool> ShowLabels => Property<bool>(optional: true);

        /// <summary>Sets and gets the position of the label template of treemap leaf item.</summary>
        public Property<FusionTreeMapLabelPosition> TemplatePosition => Property<FusionTreeMapLabelPosition>(optional: true);
    }

    /// <summary>Specifies the event arguments available when rendering each legend item in the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ILegendItemRenderingEventArgs")]
    public sealed class ILegendItemRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the shape color of the current legend item.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the URL of the legend if the shape is set as image.</summary>
        public ReadOnly<string?> ImageUrl => ReadOnly<string?>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the shape of the current legend item.</summary>
        public Property<FusionTreeMapLegendShape> Shape => Property<FusionTreeMapLegendShape>(optional: true);

        /// <summary>Specifies the options for customizing the color and width of the shape border.</summary>
        public BorderModel ShapeBorder => LiveObject<BorderModel>(optional: true);
    }

    /// <summary>Specifies the event arguments available when rendering the legend in the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ILegendRenderingEventArgs")]
    public sealed class ILegendRenderingEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the position of the legend in the treemap.</summary>
        public Property<FusionTreeMapLegendPosition> Position => Property<FusionTreeMapLegendPosition>(optional: true);
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Sets and gets the alignment of legend in the treemap.</summary>
        public Property<FusionTreeMapAlignment> Alignment => Property<FusionTreeMapAlignment>(optional: true);

        /// <summary>Sets and gets the background color of legend in the treemap.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Sets and gets the options for customizing the color and width of the border of the legend in the treemap.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the shape color of legend in the treemap.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the height of legend in the treemap.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Sets and gets the URL path of the legend shapes that is set as image.</summary>
        public Property<string?> ImageUrl => Property<string?>(optional: true);

        /// <summary>Enables or disables the pointer for interactive legend in the treemap.</summary>
        public Property<bool> InvertedPointer => Property<bool>(optional: true);

        /// <summary>Sets and gets the action of legend item text when they intersect with each other.</summary>
        public Property<FusionTreeMapLabelIntersectAction> LabelDisplayMode => Property<FusionTreeMapLabelIntersectAction>(optional: true);

        /// <summary>Sets and gets the label position for interactive legend in the treemap.</summary>
        public Property<FusionTreeMapLabelPlacement> LabelPosition => Property<FusionTreeMapLabelPlacement>(optional: true);

        /// <summary>Sets and gets the location to place the legend in a custom location in the treemap.</summary>
        public Location Location => LiveObject<Location>(optional: true);

        /// <summary>Sets and gets the mode of legend in the treemap.</summary>
        public Property<FusionTreeMapLegendMode> Mode => Property<FusionTreeMapLegendMode>(optional: true);

        /// <summary>Sets and gets the opacity of the legend in the treemap.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the orientation of legend in the treemap.</summary>
        public Property<FusionTreeMapLegendOrientation> Orientation => Property<FusionTreeMapLegendOrientation>(optional: true);

        /// <summary>Sets and gets the position of legend in the treemap.</summary>
        public Property<FusionTreeMapLegendPosition> Position => Property<FusionTreeMapLegendPosition>(optional: true);

        /// <summary>Enables or disables to remove the duplicate legend item.</summary>
        public Property<bool> RemoveDuplicateLegend => Property<bool>(optional: true);

        /// <summary>Sets and gets the shape of legend in the treemap.</summary>
        public Property<FusionTreeMapLegendShape> Shape => Property<FusionTreeMapLegendShape>(optional: true);

        /// <summary>Sets and gets the options for customizing the color and width of the border of the legend shape in the treemap.</summary>
        public BorderModel ShapeBorder => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the height of the shapes of legend in the treemap.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Sets and gets the shape padding of legend in the treemap.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Sets and gets the width of the shapes in legend in the treemap.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>Sets and gets the value path from the data source for the visibility state of the legend item in the treemap.</summary>
        public Property<string?> ShowLegendPath => Property<string?>(optional: true);

        /// <summary>Sets and gets the options to customize the text style of legend in the treemap.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the options to customize the title of the legend in the treemap.</summary>
        public CommonTitleSettingsModel Title => LiveObject<CommonTitleSettingsModel>(optional: true);

        /// <summary>Sets and gets the options to customize the text style of the legend item text in the treemap.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the value path from the data source to render legend in the treemap.</summary>
        public Property<string?> ValuePath => Property<string?>(optional: true);

        /// <summary>Enables or disables the visibility of legend in the treemap.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Sets and gets the width of legend in the treemap.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class LevelSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "LevelSettingsModel")]
    public sealed class LevelSettingsModel : JsObject
    {
        /// <summary>Enables or disables the automatic filling of the colors from the palette in the items of the treemap.</summary>
        public Property<bool> AutoFill => Property<bool>(optional: true);

        /// <summary>Sets and gets the options for customizing the color and width of the border of the level leaf items of the treemap.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the options for customizing the color-mapping of the level leaf items in the treemap.</summary>
        public LiveObjects<ColorMappingModel> ColorMapping => LiveObjects<ColorMappingModel>(optional: true);

        /// <summary>Sets and gets the fill color of the level leaf item in the treemap.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the gap between the level leaf items in the treemap.</summary>
        public Property<double> GroupGap => Property<double>(optional: true);

        /// <summary>Sets and gets the padding of level leaf items in the treemap.</summary>
        public Property<double> GroupPadding => Property<double>(optional: true);

        /// <summary>Sets and gets the value path from the data source in the treemap to render the item.</summary>
        public Property<string?> GroupPath => Property<string?>(optional: true);

        /// <summary>Sets and gets the alignment of the header of the treemap.</summary>
        public Property<FusionTreeMapAlignment> HeaderAlignment => Property<FusionTreeMapAlignment>(optional: true);

        /// <summary>Sets and gets the string to format the header label of the level leaf items in the treemap.</summary>
        public Property<string?> HeaderFormat => Property<string?>(optional: true);

        /// <summary>Sets and gets the height of header in the treemap.</summary>
        public Property<double> HeaderHeight => Property<double>(optional: true);

        /// <summary>Sets and gets the options for customizing the text style of header label of the level leaf item.</summary>
        public FontModel HeaderStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the template for header in the treemap.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the opacity in the level leaf item of the treemap.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Shows or hides the header in level leaf item of the treemap.</summary>
        public Property<bool> ShowHeader => Property<bool>(optional: true);

        /// <summary>Sets and gets the options for customizing the template position of the treemap.</summary>
        public Property<FusionTreeMapLabelPosition> TemplatePosition => Property<FusionTreeMapLabelPosition>(optional: true);
    }

    /// <summary>Specifies the event arguments for load event in treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ILoadEventArgs")]
    public sealed class ILoadEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for loaded event in treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies whether the treemap is resized or not.</summary>
        public Property<bool> IsResized => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Sets and gets the bottom margin for the treemap.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Sets and gets the left margin for the treemap.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Sets and gets the right margin for the treemap.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Sets and gets the top margin for the treemap.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments available when mouse action is performed on the treemap items.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IMouseMoveEventArgs")]
    public sealed class IMouseMoveEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public PointerEvent MouseEvent => LiveObject<PointerEvent>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the original mouse event arguments.</summary>
        public ReadOnly<PointerEvent> MouseEventSource => ReadOnly<PointerEvent>(name: "mouseEvent");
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

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class QueryObject : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<QueryObject> AddParams(Arg<string> key, Arg<string?> value) => Method<QueryObject>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<QueryObject> Aggregate(Arg<string> type, Arg<Field> field) => Method<QueryObject>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public QueryObject Clone() => ReturnedObject<QueryObject>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<QueryObject> Expand(Arg<string> tables) => Method<QueryObject>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<QueryObject> ForeignKey(Arg<string> key) => Method<QueryObject>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<QueryObject> From(Arg<string> tableName) => Method<QueryObject>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<QueryObject> Group(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<QueryObject> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<QueryObject>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<QueryObject> Range(Arg<double> start, Arg<double> end) => Method<QueryObject>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<QueryObject> RequiresCount() => Method<QueryObject>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<QueryObject> Select(Arg<Field> fieldNames) => Method<QueryObject>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<QueryObject> SetKey(Arg<Field> field) => Method<QueryObject>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<QueryObject> Skip(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<QueryObject> SortByDesc(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<QueryObject> Take(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<QueryObject>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName) => Method<QueryObject>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);
    }

    /// <summary>Specifies the event arguments available for resize event of the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the size of the treemap after resizing the window.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the size of the treemap before resizing the window.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the border of the selected items in the treemap.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the selection functionality in the treemap.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Sets and gets the color of the selection when the leaf item is selected in the treemap.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the type of the elements in which selection must be done in the treemap.</summary>
        public Property<FusionTreeMapHighLightMode> Mode => Property<FusionTreeMapHighLightMode>(optional: true);

        /// <summary>Sets and gets the opacity of the selection when the leaf item is selected in the treemap.</summary>
        public Property<string> Opacity => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TitleSettingsModel")]
    public sealed class TitleSettingsModel : JsObject
    {
        /// <summary>Sets and gets the text position of the title text in the treemap.</summary>
        public Property<FusionTreeMapAlignment> Alignment => Property<FusionTreeMapAlignment>(optional: true);

        /// <summary>Define the description of the title for the accessibility in the treemap.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the subtitle for the treemap.</summary>
        public SubTitleSettingsModel SubtitleSettings => LiveObject<SubTitleSettingsModel>(optional: true);

        /// <summary>Sets and gets the text for the title in the treemap.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the text style of the title of the treemap.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Specifies the event arguments available when the tooltip is rendered in the treemap.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ITreeMapTooltipRenderEventArgs")]
    public sealed class ITreeMapTooltipRenderEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the element of the current item on which tooltip is rendered.</summary>
        public ElementObject Element => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the original mouse event arguments.</summary>
        public PointerEvent EventArgs => LiveObject<PointerEvent>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsItem Item => LiveObject<ITreeMapTooltipRenderEventArgsItem>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsOptions Options => LiveObject<ITreeMapTooltipRenderEventArgsOptions>();

        /// <summary>Defines the element of the current item on which tooltip is rendered.</summary>
        public ReadOnly<ElementObject?> ElementSource => ReadOnly<ElementObject?>(name: "element", optional: true);

        /// <summary>Defines the original mouse event arguments.</summary>
        public ReadOnly<PointerEvent> EventArgsSource => ReadOnly<PointerEvent>(name: "eventArgs");
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options for customizing the color and width of the border of the tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the background color of tooltip in the treemap.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the string to format the tooltip in the treemap.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Sets and gets the opacity of tooltip in the treemap.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the template for tooltip in the treemap.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the options for customizing the text style of tooltip of the treemap.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Enables or disables the visibility of the tooltip in the treemap.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemClickEventArgs.item.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemClickEventArgs.item")]
    public sealed class IItemClickEventArgsItem : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets groupIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Gets groupName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets isDrilled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDrilled => Property<bool>();

        /// <summary>Gets isLeafItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLeafItem => Property<bool>();

        /// <summary>Gets itemArea, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ItemArea => Property<double>();

        /// <summary>Gets levelOrderName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LevelOrderName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemClickEventArgsItemOptions Options => LiveObject<IItemClickEventArgsItemOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemClickEventArgsItemParent Parent => LiveObject<IItemClickEventArgsItemParent>();

        /// <summary>Gets rect, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemClickEventArgsItemRect Rect => LiveObject<IItemClickEventArgsItemRect>();

        /// <summary>Gets weight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Weight => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IDrillStartEventArgs.item.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IDrillStartEventArgs.item")]
    public sealed class IDrillStartEventArgsItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemMoveEventArgs.item.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemMoveEventArgs.item")]
    public sealed class IItemMoveEventArgsItem : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets groupIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Gets groupName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets isDrilled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDrilled => Property<bool>();

        /// <summary>Gets isLeafItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLeafItem => Property<bool>();

        /// <summary>Gets itemArea, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ItemArea => Property<double>();

        /// <summary>Gets levelOrderName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LevelOrderName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemMoveEventArgsItemOptions Options => LiveObject<IItemMoveEventArgsItemOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemMoveEventArgsItemParent Parent => LiveObject<IItemMoveEventArgsItemParent>();

        /// <summary>Gets rect, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemMoveEventArgsItemRect Rect => LiveObject<IItemMoveEventArgsItemRect>();

        /// <summary>Gets weight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Weight => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.currentItem.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.currentItem")]
    public sealed class IItemRenderingEventArgsCurrentItem : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets groupIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Gets groupName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets isDrilled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDrilled => Property<bool>();

        /// <summary>Gets isLeafItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLeafItem => Property<bool>();

        /// <summary>Gets itemArea, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ItemArea => Property<double>();

        /// <summary>Gets levelOrderName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LevelOrderName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsCurrentItemOptions Options => LiveObject<IItemRenderingEventArgsCurrentItemOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsCurrentItemParent Parent => LiveObject<IItemRenderingEventArgsCurrentItemParent>();

        /// <summary>Gets rect, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsCurrentItemRect Rect => LiveObject<IItemRenderingEventArgsCurrentItemRect>();

        /// <summary>Gets weight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Weight => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.options")]
    public sealed class IItemRenderingEventArgsOptions : JsObject
    {
        /// <summary>Gets border, which EJ2 passes here at run time (seen by the probe).</summary>
        public IItemRenderingEventArgsOptionsBorder Border => LiveObject<IItemRenderingEventArgsOptionsBorder>();

        /// <summary>Gets fill, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Fill => Property<string>();
    }

    /// <summary>Interface for a class ColorMapping.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "ColorMappingModel")]
    public sealed class ColorMappingModel : JsObject
    {
        /// <summary>Sets and gets the color for the color-mapping in treemap.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the color for the color-mapping in treemap.</summary>
        public Property<IReadOnlyList<string>?> ColorList => Property<IReadOnlyList<string>?>(name: "color", optional: true);

        /// <summary>Sets and gets the value from which the range of color mapping starts.</summary>
        public Property<double?> From => Property<double?>(optional: true);

        /// <summary>Sets and gets the label text for the legend when it is rendered based on color mapping.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Sets and gets the maximum opacity for the color-mapping in the treemap.</summary>
        public Property<double?> MaxOpacity => Property<double?>(optional: true);

        /// <summary>Sets and gets the minimum opacity for the color-mapping in the treemap.</summary>
        public Property<double?> MinOpacity => Property<double?>(optional: true);

        /// <summary>Enables or disables the visibility of the legend for color mapping in the treemap.</summary>
        public Property<bool> ShowLegend => Property<bool>(optional: true);

        /// <summary>Sets and gets the value to which the range of color mapping ends.</summary>
        public Property<double?> To => Property<double?>(optional: true);

        /// <summary>Sets and gets the value for the color-mapping from the data source.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Sets and gets the value for the color-mapping from the data source.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Sets and gets the color for the text in the treemap.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the font family for the text in the treemap.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Sets and gets the font style for the text in the treemap.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Sets and gets the font weight for the text in the treemap.</summary>
        public Property<string?> FontWeight => Property<string?>(optional: true);

        /// <summary>Sets and gets the opacity of the text in the treemap.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the size for the text in the treemap.</summary>
        public Property<string?> Size => Property<string?>(optional: true);
    }

    /// <summary>Specifies the location parameters.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "Location")]
    public sealed class Location : JsObject
    {
        /// <summary>Defines the horizontal position.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the vertical position.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class CommonTitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "CommonTitleSettingsModel")]
    public sealed class CommonTitleSettingsModel : JsObject
    {
        /// <summary>Define the description of the title for the accessibility in the treemap.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Sets and gets the text for the title in the treemap.</summary>
        public Property<string> Text => Property<string>(optional: true);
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

    /// <summary>Specifies the size parameters.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Defines the height in the size object.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Defines the width in the size object.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class SubTitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "SubTitleSettingsModel")]
    public sealed class SubTitleSettingsModel : JsObject
    {
        /// <summary>Sets and gets the alignment of the subtitle text in the treemap.</summary>
        public Property<FusionTreeMapAlignment> Alignment => Property<FusionTreeMapAlignment>(optional: true);

        /// <summary>Define the description of the title for the accessibility in the treemap.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Sets and gets the text for the title in the treemap.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the text style for the subtitle in the treemap.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.item.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.item")]
    public sealed class ITreeMapTooltipRenderEventArgsItem : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets groupIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> GroupIndex => Property<int>();

        /// <summary>Gets groupName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets isDrilled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDrilled => Property<bool>();

        /// <summary>Gets isLeafItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLeafItem => Property<bool>();

        /// <summary>Gets itemArea, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ItemArea => Property<double>();

        /// <summary>Gets levelOrderName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LevelOrderName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsItemOptions Options => LiveObject<ITreeMapTooltipRenderEventArgsItemOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsItemParent Parent => LiveObject<ITreeMapTooltipRenderEventArgsItemParent>();

        /// <summary>Gets rect, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsItemRect Rect => LiveObject<ITreeMapTooltipRenderEventArgsItemRect>();

        /// <summary>Gets weight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Weight => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.options")]
    public sealed class ITreeMapTooltipRenderEventArgsOptions : JsObject
    {
        /// <summary>Gets border, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsOptionsBorder Border => LiveObject<ITreeMapTooltipRenderEventArgsOptionsBorder>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets location, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsOptionsLocation Location => LiveObject<ITreeMapTooltipRenderEventArgsOptionsLocation>();

        /// <summary>Gets template, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Template => Property<string>();

        /// <summary>Gets textStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITreeMapTooltipRenderEventArgsOptionsTextStyle TextStyle => LiveObject<ITreeMapTooltipRenderEventArgsOptionsTextStyle>();
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemClickEventArgs.item.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemClickEventArgs.item.options")]
    public sealed class IItemClickEventArgsItemOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemClickEventArgs.item.parent.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemClickEventArgs.item.parent")]
    public sealed class IItemClickEventArgsItemParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemClickEventArgs.item.rect.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemClickEventArgs.item.rect")]
    public sealed class IItemClickEventArgsItemRect : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemMoveEventArgs.item.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemMoveEventArgs.item.options")]
    public sealed class IItemMoveEventArgsItemOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemMoveEventArgs.item.parent.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemMoveEventArgs.item.parent")]
    public sealed class IItemMoveEventArgsItemParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemMoveEventArgs.item.rect.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemMoveEventArgs.item.rect")]
    public sealed class IItemMoveEventArgsItemRect : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.currentItem.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.currentItem.options")]
    public sealed class IItemRenderingEventArgsCurrentItemOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.currentItem.parent.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.currentItem.parent")]
    public sealed class IItemRenderingEventArgsCurrentItemParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.currentItem.rect.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.currentItem.rect")]
    public sealed class IItemRenderingEventArgsCurrentItemRect : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.IItemRenderingEventArgs.options.border.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.IItemRenderingEventArgs.options.border")]
    public sealed class IItemRenderingEventArgsOptionsBorder : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.item.options.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.item.options")]
    public sealed class ITreeMapTooltipRenderEventArgsItemOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.item.parent.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.item.parent")]
    public sealed class ITreeMapTooltipRenderEventArgsItemParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.item.rect.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.item.rect")]
    public sealed class ITreeMapTooltipRenderEventArgsItemRect : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.options.border.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.options.border")]
    public sealed class ITreeMapTooltipRenderEventArgsOptionsBorder : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.options.location.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.options.location")]
    public sealed class ITreeMapTooltipRenderEventArgsOptionsLocation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeMap.ITreeMapTooltipRenderEventArgs.options.textStyle.</summary>
    [Mirrors("@syncfusion/ej2-treemap", "TreeMap.ITreeMapTooltipRenderEventArgs.options.textStyle")]
    public sealed class ITreeMapTooltipRenderEventArgsOptionsTextStyle : JsObject
    {
    }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionTreeMapDateFormatOptions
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

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionTreeMapNumberFormatOptions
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapAlignment>))]
public enum FusionTreeMapAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapExportType>))]
public enum FusionTreeMapExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapHighLightMode>))]
public enum FusionTreeMapHighLightMode
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Child.</summary>
    [JsonStringEnumMemberName("Child")]
    Child,

    /// <summary>EJ2's Item.</summary>
    [JsonStringEnumMemberName("Item")]
    Item,

    /// <summary>EJ2's Parent.</summary>
    [JsonStringEnumMemberName("Parent")]
    Parent,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLabelAlignment>))]
public enum FusionTreeMapLabelAlignment
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,

    /// <summary>EJ2's WrapByWord.</summary>
    [JsonStringEnumMemberName("WrapByWord")]
    WrapByWord,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLabelIntersectAction>))]
public enum FusionTreeMapLabelIntersectAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLabelPlacement>))]
public enum FusionTreeMapLabelPlacement
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLabelPosition>))]
public enum FusionTreeMapLabelPosition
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

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's CenterLeft.</summary>
    [JsonStringEnumMemberName("CenterLeft")]
    CenterLeft,

    /// <summary>EJ2's CenterRight.</summary>
    [JsonStringEnumMemberName("CenterRight")]
    CenterRight,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLayoutMode>))]
public enum FusionTreeMapLayoutMode
{
    /// <summary>EJ2's SliceAndDiceAuto.</summary>
    [JsonStringEnumMemberName("SliceAndDiceAuto")]
    SliceAndDiceAuto,

    /// <summary>EJ2's SliceAndDiceHorizontal.</summary>
    [JsonStringEnumMemberName("SliceAndDiceHorizontal")]
    SliceAndDiceHorizontal,

    /// <summary>EJ2's SliceAndDiceVertical.</summary>
    [JsonStringEnumMemberName("SliceAndDiceVertical")]
    SliceAndDiceVertical,

    /// <summary>EJ2's Squarified.</summary>
    [JsonStringEnumMemberName("Squarified")]
    Squarified,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLegendMode>))]
public enum FusionTreeMapLegendMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Interactive.</summary>
    [JsonStringEnumMemberName("Interactive")]
    Interactive,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLegendOrientation>))]
public enum FusionTreeMapLegendOrientation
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLegendPosition>))]
public enum FusionTreeMapLegendPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapLegendShape>))]
public enum FusionTreeMapLegendShape
{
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

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionTreeMapPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapRenderingMode>))]
public enum FusionTreeMapRenderingMode
{
    /// <summary>EJ2's BottomLeftTopRight.</summary>
    [JsonStringEnumMemberName("BottomLeftTopRight")]
    BottomLeftTopRight,

    /// <summary>EJ2's BottomRightTopLeft.</summary>
    [JsonStringEnumMemberName("BottomRightTopLeft")]
    BottomRightTopLeft,

    /// <summary>EJ2's TopLeftBottomRight.</summary>
    [JsonStringEnumMemberName("TopLeftBottomRight")]
    TopLeftBottomRight,

    /// <summary>EJ2's TopRightBottomLeft.</summary>
    [JsonStringEnumMemberName("TopRightBottomLeft")]
    TopRightBottomLeft,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeMapTreeMapTheme>))]
public enum FusionTreeMapTreeMapTheme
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
