using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A drop-down tree: EJ2's DropDownTree, a box whose popup lists nodes in a tree, which holds the values of the chosen nodes.
/// </summary>
[Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree")]
public sealed class FusionDropDownTree : FusionComponent, IInputComponent
{
    /// <summary>Specifies the template that renders to the popup list content of the Dropdown Tree component when the data fetch request from the remote server fails.</summary>
    public WriteOnly<string> ActionFailureTemplate => WriteOnly<string>();

    /// <summary>When allowFiltering is set to true, it shows the filter bar (search text box) of the component.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>Enables or disables the multi-selection of items.</summary>
    public Property<bool> AllowMultiSelection => Property<bool>();

    /// <summary>Fires when popup opens before animation.</summary>
    public Event<DdtBeforeOpenEventArgs> BeforeOpen => Event<DdtBeforeOpenEventArgs>();

    /// <summary>Triggers when the Dropdown Tree input element gets focus-out.</summary>
    public Event<BlurEventArgs> Blur => Event<BlurEventArgs>();

    /// <summary>Triggers when an item in a popup is selected or when the model value is changed by user.</summary>
    public Event<DdtChangeEventArgs> Change => Event<DdtChangeEventArgs>();

    /// <summary>By default, the Dropdown Tree component fires the change event while focusing out the component.</summary>
    public Property<bool> ChangeOnBlur => Property<bool>();

    /// <summary>Allows you to clear the selected values from the Dropdown Tree component.</summary>
    public void Clear() => Method();

    /// <summary>Fires when popup close after animation completion.</summary>
    public Event<DdtPopupEventArgs> Close => Event<DdtPopupEventArgs>();

    /// <summary>Specifies the CSS classes to be added with the root and popup element of the Dropdown Tree component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>This property is used to customize the display text of the selected items in the Dropdown Tree.</summary>
    public WriteOnly<string> CustomTemplate => WriteOnly<string>();

    /// <summary>This property is used to customize the display text of the selected items in the Dropdown Tree.</summary>
    public Callback<CustomTemplateArgs, string> CustomTemplateCallback => Callback<CustomTemplateArgs, string>(name: "customTemplate");

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers when data source is populated in the Dropdown Tree.</summary>
    public Event<DdtDataBoundEventArgs> DataBound => Event<DdtDataBoundEventArgs>();

    /// <summary>Defines the value separator character in the input element when multi-selection or checkbox is enabled in the Dropdown Tree.</summary>
    public Property<string> DelimiterChar => Property<string>();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Specifies whether to destroy the popup or to maintain it in DOM when it is closed.</summary>
    public Property<bool> DestroyPopupOnHide => Property<bool>();

    /// <summary>Triggers when the Dropdown Tree is destroyed successfully.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Enables rendering of raw text content in the Dropdown component without HTML encoding.</summary>
    public Property<bool> DisableHtmlEncode => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the Dropdown Tree component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies a value that indicates whether the Dropdown Tree component is enabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Ensures visibility of the Dropdown Tree item by using item value or item element.</summary>
    public void EnsureVisible(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Ensures visibility of the Dropdown Tree item by using item value or item element.</summary>
    public void EnsureVisible(Arg<string> item) => Method([item]);

    /// <summary>Specifies the data source and mapping fields to render Dropdown Tree items.</summary>
    public FieldsModel Fields => LiveObject<FieldsModel>();

    /// <summary>Accepts the value to be displayed as a watermark text on the filter bar.</summary>
    public Property<string?> FilterBarPlaceholder => Property<string?>();

    /// <summary>Determines on which filter type, the component needs to be considered on search action.</summary>
    public Property<FusionDropDownTreeTreeFilterType> FilterType => Property<FusionDropDownTreeTreeFilterType>();

    /// <summary>Triggers on typing a character in the filter bar when the allowFiltering is enabled.</summary>
    public Event<DdtFilteringEventArgs> Filtering => Event<DdtFilteringEventArgs>();

    /// <summary>Specifies whether to display the floating label above the input element.</summary>
    public Property<FusionDropDownTreeFloatLabelType> FloatLabelType => Property<FusionDropDownTreeFloatLabelType>();

    /// <summary>Triggers when the Dropdown Tree input element is focused.</summary>
    public Event<DdtFocusEventArgs> Focus => Event<DdtFocusEventArgs>();

    /// <summary>Specifies the template that renders a customized footer container at the bottom of the pop-up list.</summary>
    public WriteOnly<string> FooterTemplate => WriteOnly<string>();

    /// <summary>Specifies the template that renders a customized footer container at the bottom of the pop-up list.</summary>
    public Callback<FooterTemplateArgs, string> FooterTemplateCallback => Callback<FooterTemplateArgs, string>(name: "footerTemplate");

    /// <summary>To get the updated data source of the Dropdown Tree.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetData<TRow>(TypedSource<ElementObject?> item) => Method<IReadOnlyList<TRow>>([(Arg<ElementObject?>)item]);

    /// <summary>To get the updated data source of the Dropdown Tree.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetData<TRow>(Arg<string> item) => Method<IReadOnlyList<TRow>>([item]);

    /// <summary>To get the updated data source of the Dropdown Tree.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetData<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Mirrors EJ2's getLocaleName.</summary>
    public MethodResult<string> GetLocaleName() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the template that renders a customized header container at the top of the pop-up list.</summary>
    public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

    /// <summary>Specifies the template that renders a customized header container at the top of the pop-up list.</summary>
    public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate");

    /// <summary>Close the Dropdown tree pop-up.</summary>
    public void HidePopup() => Method();

    /// <summary>Allows additional HTML attributes such as title, name, etc., and accepts n number of attributes in a key-value pair format.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>When ignoreAccent is set to true, then it ignores the diacritic characters or accents when filtering.</summary>
    public Property<bool> IgnoreAccent => Property<bool>();

    /// <summary>When set to false, consider the case-sensitive on performing the search to find suggestions.</summary>
    public Property<bool> IgnoreCase => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies a template to render customized content for all the items.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Specifies a template to render customized content for all the items.</summary>
    public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Triggers when key press is successful.</summary>
    public Event<DdtKeyPressEventArgs> KeyPress => Event<DdtKeyPressEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Configures visibility mode for component interaction when allowMultiSelection or checkbox is enabled.</summary>
    public Property<FusionDropDownTreeMode> Mode => Property<FusionDropDownTreeMode>();

    /// <summary>Specifies the template that renders a customized pop-up list content when there is no data available to be displayed within the pop-up.</summary>
    public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>();

    /// <summary>Specifies the template that renders a customized pop-up list content when there is no data available to be displayed within the pop-up.</summary>
    public Callback<NoRecordsTemplateArgs, string> NoRecordsTemplateCallback => Callback<NoRecordsTemplateArgs, string>(name: "noRecordsTemplate");

    /// <summary>Fires when popup opens after animation completion.</summary>
    public Event<DdtPopupEventArgs> Open => Event<DdtPopupEventArgs>();

    /// <summary>Specifies a short hint that describes the expected value of the Dropdown Tree component.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Specifies the height of the pop-up list.</summary>
    public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight");

    /// <summary>Specifies the height of the pop-up list.</summary>
    public WriteOnly<string> PopupHeight => WriteOnly<string>();

    /// <summary>Specifies the width of the popup list.</summary>
    public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth");

    /// <summary>Specifies the width of the popup list.</summary>
    public WriteOnly<string> PopupWidth => WriteOnly<string>();

    /// <summary>When set to true, the user interactions on the component will be disabled.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers when an item in the popup is selected by the user either with mouse/tap or with keyboard navigation.</summary>
    public Event<DdtSelectEventArgs> Select => Event<DdtSelectEventArgs>();

    /// <summary>Based on the state parameter, entire list item will be selected or deselected.</summary>
    public void SelectAll(Arg<bool> state) => Method([state]);

    /// <summary>Specifies the display text for the selectAll checkbox in the pop-up.</summary>
    public Property<string> SelectAllText => Property<string>();

    /// <summary>Enables or disables the checkbox option in the Dropdown Tree component.</summary>
    public Property<bool> ShowCheckBox => Property<bool>();

    /// <summary>Specifies whether to show or hide the clear icon in textbox.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies whether to show or hide the Dropdown button.</summary>
    public Property<bool> ShowDropDownIcon => Property<bool>();

    /// <summary>Opens the popup that displays the Dropdown Tree items.</summary>
    public void ShowPopup() => Method();

    /// <summary>Specifies whether to show or hide the selectAll checkbox in the pop-up which allows you to select all the items in the pop-up.</summary>
    public Property<bool> ShowSelectAll => Property<bool>();

    /// <summary>Specifies a value that indicates whether the items are sorted in the ascending or descending order, or not sorted at all.</summary>
    public Property<FusionDropDownTreeSortOrder> SortOrder => Property<FusionDropDownTreeSortOrder>();

    /// <summary>Gets or sets the display text of the selected item which maps the data text field in the component.</summary>
    public Property<string?> Text => Property<string?>();

    /// <summary>Configures the pop-up tree settings.</summary>
    public TreeSettingsModel TreeSettings => LiveObject<TreeSettingsModel>();

    /// <summary>Specifies the display text for the unselect all checkbox in the pop-up.</summary>
    public Property<string> UnSelectAllText => Property<string>();

    /// <summary>Gets or sets the value of selected item(s) which maps the data value field in the component.</summary>
    public Property<IReadOnlyList<string>?> Value => Property<IReadOnlyList<string>?>();

    /// <summary>Specifies the way to customize the selected values in the Dropdown Tree component based on application needs.</summary>
    public WriteOnly<string> ValueTemplate => WriteOnly<string>();

    /// <summary>Specifies the way to customize the selected values in the Dropdown Tree component based on application needs.</summary>
    public Callback<ValueTemplateArgs, string> ValueTemplateCallback => Callback<ValueTemplateArgs, string>(name: "valueTemplate");

    /// <summary>Specifies the width of the component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Defines whether to enable or disable the feature called wrap the selected items into multiple lines when the selected item's text content exceeded the input width limit.</summary>
    public Property<bool> WrapText => Property<bool>();

    /// <summary>Specifies the z-index value of the pop-up element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>What EJ2 passes or holds as DdtBeforeOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtBeforeOpenEventArgs")]
    public sealed class DdtBeforeOpenEventArgs : JsObject
    {
        /// <summary>Determines whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.blur.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.blur")]
    public sealed class BlurEventArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DdtChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtChangeEventArgs")]
    public sealed class DdtChangeEventArgs : JsObject
    {
        /// <summary>Specifies the original event.</summary>
        public EventObject E => LiveObject<EventObject>(nullable: true);

        /// <summary>Returns the root element of the component.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the component previous values.</summary>
        public ReadOnly<IReadOnlyList<string>?> OldValue => ReadOnly<IReadOnlyList<string>?>();

        /// <summary>Returns the updated component values.</summary>
        public ReadOnly<IReadOnlyList<string>?> Value => ReadOnly<IReadOnlyList<string>?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the root element of the component.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as DdtPopupEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtPopupEventArgs")]
    public sealed class DdtPopupEventArgs : JsObject
    {
        /// <summary>Determines whether the current popup close action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the pop-up object.</summary>
        public Popup Popup => LiveObject<Popup>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.customTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.customTemplate")]
    public sealed class CustomTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DdtDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtDataBoundEventArgs")]
    public sealed class DdtDataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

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

    /// <summary>Interface for a class Fields.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "FieldsModel")]
    public sealed class FieldsModel : JsObject
    {
        /// <summary>This field specifies the child items or mapping field for the nested child items that contains an array of JSON objects.</summary>
        public Property<string> Child => Property<string>(optional: true);

        /// <summary>This field specifies the child items or mapping field for the nested child items that contains an array of JSON objects.</summary>
        public WriteOnly<FusionDropDownTreeFieldsModel<TRow>> ChildObject<TRow>() => WriteOnly<FusionDropDownTreeFieldsModel<TRow>>(name: "child", optional: true);

        /// <summary>Specifies the array of JavaScript objects or instance of Data Manager to populate the dropdown tree items.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>This fields specifies the mapping field to define the expanded state of a Dropdown tree item.</summary>
        public Property<string> Expanded => Property<string>(optional: true);

        /// <summary>This field specifies the mapping field to indicate whether the Dropdown tree item has children or not.</summary>
        public Property<string> HasChildren => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for htmlAttributes to be added to the Dropdown Tree item.</summary>
        public Property<string> HtmlAttributes => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for icon class of each Dropdown Tree item that will be added before the text.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for image URL of each Dropdown Tree item where image will be added before the text.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Specifies the parent value field mapped in the data source.</summary>
        public Property<string> ParentValue => Property<string>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query/) that will execute along with the data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
        public Property<string> Selectable => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for the selected state of the Dropdown Tree item.</summary>
        public Property<string> Selected => Property<string>(optional: true);

        /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
        public Property<string> TableName => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for text displayed as Dropdown Tree items display text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the Dropdown Tree item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Specifies the value(ID) field mapped in the data source.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DdtFilteringEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtFilteringEventArgs")]
    public sealed class DdtFilteringEventArgs : JsObject
    {
        /// <summary>Determines whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets the input event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Gets or sets the fields of Dropdown Tree.</summary>
        public FieldsModel Fields => LiveObject<FieldsModel>();

        /// <summary>To prevent the internal filtering action.</summary>
        public Property<bool> PreventDefaultAction => Property<bool>();

        /// <summary>Filter text value.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DdtFocusEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtFocusEventArgs")]
    public sealed class DdtFocusEventArgs : JsObject
    {
        /// <summary>Specifies the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies whether the element is interacted when focusing or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.footerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.footerTemplate")]
    public sealed class FooterTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.headerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.headerTemplate")]
    public sealed class HeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets code, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Code => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DdtKeyPressEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtKeyPressEventArgs")]
    public sealed class DdtKeyPressEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the actual event.</summary>
        public KeyboardEventArgs EventValue => LiveObject<KeyboardEventArgs>(name: "event");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.noRecordsTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.noRecordsTemplate")]
    public sealed class NoRecordsTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as DdtSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DdtSelectEventArgs")]
    public sealed class DdtSelectEventArgs : JsObject
    {
        /// <summary>Returns the name of action like select or unselect.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If the event is triggered by interacting the Dropdown Tree, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the currently selected Dropdown item.</summary>
        public HTMLLIElement Item => LiveObject<HTMLLIElement>();

        /// <summary>Gets itemData, which EJ2 passes here at run time (seen by the probe).</summary>
        public DdtSelectEventArgsItemData ItemData => LiveObject<DdtSelectEventArgsItemData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class TreeSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "TreeSettingsModel")]
    public sealed class TreeSettingsModel : JsObject
    {
        /// <summary>Specifies whether the child and parent tree items check states are dependent over each other when checkboxes are enabled.</summary>
        public Property<bool> AutoCheck => Property<bool>(optional: true);

        /// <summary>Determines whether the disabled children will be checked or not if their parent is checked.</summary>
        public Property<bool> CheckDisabledChildren => Property<bool>(optional: true);

        /// <summary>Specifies the action on which the parent items in the pop-up should expand or collapse.</summary>
        public Property<FusionDropDownTreeExpandOn> ExpandOn => Property<FusionDropDownTreeExpandOn>(optional: true);

        /// <summary>By default, the load on demand (Lazy load) is set to false.</summary>
        public Property<bool> LoadOnDemand => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DropDownTree.valueTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.valueTemplate")]
    public sealed class ValueTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets code, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Code => Property<string>();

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

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionDropDownTreeActionOnScrollType> ActionOnScroll => Property<FusionDropDownTreeActionOnScrollType>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Specifies the collision handler settings of the component.</summary>
        public CollisionAxis Collision => LiveObject<CollisionAxis>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public Property<string?> Content => Property<string?>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public HTMLElement ContentElement => LiveObject<HTMLElement>(name: "content", nullable: true);

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the control.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>specifies the rtl direction state of the popup element.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Gets scrollable parent elements for the given element.</summary>
        public LiveObjects<HTMLElement> GetScrollableParent(TypedSource<HTMLElement> element) => ReturnedObjects<HTMLElement>([(Arg<HTMLElement>)element]);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide() => Method();

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public AnimationModel HideAnimation => LiveObject<AnimationModel>();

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

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>specifies the popup element offset-x value, respective to the relative element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>specifies the popup element offset-y value, respective to the relative element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Specifies the popup element position, respective to the relative element.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTMLElement?> target, Arg<bool> collision) => Method([(Arg<HTMLElement?>)target, collision]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTMLElement?> target) => Method([(Arg<HTMLElement?>)target]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public Property<string> RelateTo => Property<string>();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public HTMLElement RelateToElement => LiveObject<HTMLElement>(name: "relateTo");

        /// <summary>To resolve if any collision occurs.</summary>
        public void ResolveCollision() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions, TypedSource<HTMLElement?> relativeElement) => Method([(Arg<AnimationModel?>)animationOptions, (Arg<HTMLElement?>)relativeElement]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show() => Method();

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public AnimationModel ShowAnimation => LiveObject<AnimationModel>();

        /// <summary>Specifies the relative element type of the component.</summary>
        public Property<FusionDropDownTreeTargetType> TargetType => Property<FusionDropDownTreeTargetType>();

        /// <summary>Mirrors EJ2's unwireScrollEvents.</summary>
        public void UnwireScrollEvents() => Method();

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public HTMLElement ViewPortElement => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's wireScrollEvents.</summary>
        public void WireScrollEvents() => Method();

        /// <summary>specifies the z-index value of the popup element.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public ReadOnly<HTMLElement?> ContentElementSource => ReadOnly<HTMLElement?>(name: "content");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public ReadOnly<AnimationModel> HideAnimationSource => ReadOnly<AnimationModel>(name: "hideAnimation");

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public ReadOnly<HTMLElement> RelateToElementSource => ReadOnly<HTMLElement>(name: "relateTo");

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public ReadOnly<AnimationModel> ShowAnimationSource => ReadOnly<AnimationModel>(name: "showAnimation");

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public ReadOnly<HTMLElement?> ViewPortElementSource => ReadOnly<HTMLElement?>(name: "viewPortElement");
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

    /// <summary>KeyboardEvents.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>action of the KeyboardEvent.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The KeyboardEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (that is the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The KeyboardEvent.isComposing read-only property returns a boolean value indicating if the event is fired within a composition session, i.e., after compositionstart and before compositionend.</summary>
        public ReadOnly<bool> IsComposing => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.location read-only property returns an unsigned long representing the location of the key on the keyboard or other input device.</summary>
        public ReadOnly<double> Location => ReadOnly<double>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The repeat read-only property of the KeyboardEvent interface returns a boolean value that is true if the given key is being held down such that it is automatically repeating.</summary>
        public ReadOnly<bool> Repeat => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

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

    /// <summary>The HTMLLIElement interface exposes specific properties and methods (beyond those defined by regular HTMLElement interface it also has available to it by inheritance) for manipulating list elements.</summary>
    [Mirrors("lib.dom", "HTMLLIElement")]
    public sealed class HTMLLIElement : JsObject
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

    /// <summary>What EJ2 passes or holds as DropDownTree.DdtSelectEventArgs.itemData.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownTree.DdtSelectEventArgs.itemData")]
    public sealed class DdtSelectEventArgsItemData : JsObject
    {
        /// <summary>Gets expanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Expanded => Property<bool>();

        /// <summary>Gets hasChildren, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildren => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isChecked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> IsChecked => Property<string?>();

        /// <summary>Gets parentID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> ParentID => Property<string?>();

        /// <summary>Gets selectable, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Selectable => Property<bool>();

        /// <summary>Gets selected, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Selected => Property<bool>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionDropDownTreeCollisionType> X => Property<FusionDropDownTreeCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionDropDownTreeCollisionType> Y => Property<FusionDropDownTreeCollisionType>(name: "Y", optional: true);
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionDropDownTreeEffect> Name => Property<FusionDropDownTreeEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PositionData.</summary>
    [Mirrors("@syncfusion/ej2-popups", "PositionDataModel")]
    public sealed class PositionDataModel : JsObject
    {
        /// <summary>specify the offset left value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "X", optional: true);

        /// <summary>specify the offset left value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(name: "X", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "Y", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(name: "Y", optional: true);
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

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Animation event argument for progress event handler.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationOptions")]
    public sealed class AnimationOptions : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionDropDownTreeEffect> Name => Property<FusionDropDownTreeEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionDropDownTreeDateFormatOptions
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

/// <summary>Interface for a class Fields.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-dropdowns", "FieldsModel")]
public sealed class FusionDropDownTreeFieldsModel<TRow>
{
    /// <summary>Specifies the array of JavaScript objects or instance of Data Manager to populate the dropdown tree items.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>This fields specifies the mapping field to define the expanded state of a Dropdown tree item.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Expanded { get; init; }

    /// <summary>This field specifies the mapping field to indicate whether the Dropdown tree item has children or not.</summary>
    [JsonPropertyName("hasChildren")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HasChildren { get; init; }

    /// <summary>Specifies the mapping field for htmlAttributes to be added to the Dropdown Tree item.</summary>
    [JsonPropertyName("htmlAttributes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HtmlAttributes { get; init; }

    /// <summary>Specifies the mapping field for icon class of each Dropdown Tree item that will be added before the text.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the mapping field for image URL of each Dropdown Tree item where image will be added before the text.</summary>
    [JsonPropertyName("imageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }

    /// <summary>Specifies the parent value field mapped in the data source.</summary>
    [JsonPropertyName("parentValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentValue { get; init; }

    /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
    [JsonPropertyName("selectable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selectable { get; init; }

    /// <summary>Specifies the mapping field for the selected state of the Dropdown Tree item.</summary>
    [JsonPropertyName("selected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selected { get; init; }

    /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
    [JsonPropertyName("tableName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TableName { get; init; }

    /// <summary>Specifies the mapping field for text displayed as Dropdown Tree items display text.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the Dropdown Tree item.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }

    /// <summary>Specifies the value(ID) field mapped in the data source.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionDropDownTreeNumberFormatOptions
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeActionOnScrollType>))]
public enum FusionDropDownTreeActionOnScrollType
{
    /// <summary>EJ2's hide.</summary>
    [JsonStringEnumMemberName("hide")]
    Hide,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's reposition.</summary>
    [JsonStringEnumMemberName("reposition")]
    Reposition,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeCollisionType>))]
public enum FusionDropDownTreeCollisionType
{
    /// <summary>EJ2's fit.</summary>
    [JsonStringEnumMemberName("fit")]
    Fit,

    /// <summary>EJ2's flip.</summary>
    [JsonStringEnumMemberName("flip")]
    Flip,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeEffect>))]
public enum FusionDropDownTreeEffect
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeExpandOn>))]
public enum FusionDropDownTreeExpandOn
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's DblClick.</summary>
    [JsonStringEnumMemberName("DblClick")]
    DblClick,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeFloatLabelType>))]
public enum FusionDropDownTreeFloatLabelType
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Never.</summary>
    [JsonStringEnumMemberName("Never")]
    Never,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeMode>))]
public enum FusionDropDownTreeMode
{
    /// <summary>EJ2's Box.</summary>
    [JsonStringEnumMemberName("Box")]
    Box,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Delimiter.</summary>
    [JsonStringEnumMemberName("Delimiter")]
    Delimiter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeSortOrder>))]
public enum FusionDropDownTreeSortOrder
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeTargetType>))]
public enum FusionDropDownTreeTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDropDownTreeTreeFilterType>))]
public enum FusionDropDownTreeTreeFilterType
{
    /// <summary>EJ2's Contains.</summary>
    [JsonStringEnumMemberName("Contains")]
    Contains,

    /// <summary>EJ2's EndsWith.</summary>
    [JsonStringEnumMemberName("EndsWith")]
    EndsWith,

    /// <summary>EJ2's StartsWith.</summary>
    [JsonStringEnumMemberName("StartsWith")]
    StartsWith,
}
