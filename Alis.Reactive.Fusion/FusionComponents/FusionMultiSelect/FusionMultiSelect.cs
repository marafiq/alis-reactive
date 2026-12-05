using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A multi-select box: EJ2's MultiSelect, which holds the list of values a person chose from its items.
/// </summary>
[Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect")]
public sealed class FusionMultiSelect<TValue> : FusionComponent, IInputComponent
{
    /// <summary>Triggers before fetching data from the remote server.</summary>
    public Event<FusionMultiSelect.ActionBeginEventArgs> ActionBegin => Event<FusionMultiSelect.ActionBeginEventArgs>();

    /// <summary>Triggers after data is fetched successfully from the remote server.</summary>
    public Event<FusionMultiSelect.ActionCompleteEventArgs> ActionComplete => Event<FusionMultiSelect.ActionCompleteEventArgs>();

    /// <summary>Accepts the template and assigns it to the popup list content of the MultiSelect component when the data fetch request from the remote server fails.</summary>
    public WriteOnly<string> ActionFailureTemplate => WriteOnly<string>();

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<bool>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<bool> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<double> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<double>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<string> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<string>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem<TRow>(Arg<TRow> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<bool>> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<bool> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<double> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<double>> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<string> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem<TRow>(Arg<TRow> items) => Method([items]);

    /// <summary>Adds a new item to the multiselect popup list.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> items) => Method([items]);

    /// <summary>By default, the typed value is converting into chip or update as value of the component when you press the enter key or select from the popup.</summary>
    public Property<bool> AddTagOnBlur => Property<bool>();

    /// <summary>Allows user to add a [custom value](../../multi-select/custom-value), the value which is not present in the suggestion list.</summary>
    public Property<bool> AllowCustomValue => Property<bool>();

    /// <summary>To enable the filtering option in this component.</summary>
    public Property<bool?> AllowFiltering => Property<bool?>();

    /// <summary>Defines whether the object binding is allowed or not in the component.</summary>
    public Property<bool> AllowObjectBinding => Property<bool>();

    /// <summary>Gets or sets a value that indicates whether the Multiselect popup can be resized.</summary>
    public Property<bool> AllowResize => Property<bool>();

    /// <summary>Fires when popup opens before animation.</summary>
    public Event<FusionMultiSelect.BeforeOpenEventArgs> BeforeOpen => Event<FusionMultiSelect.BeforeOpenEventArgs>();

    /// <summary>Fires before select all process.</summary>
    public Event<FusionMultiSelect.ISelectAllEventArgs> BeforeSelectAll => Event<FusionMultiSelect.ISelectAllEventArgs>();

    /// <summary>Event triggers when the input get focus-out.</summary>
    public Event<FusionMultiSelect.BlurEventArgs> Blur => Event<FusionMultiSelect.BlurEventArgs>();

    /// <summary>Fires each time when selection changes happened in list items after model and input value get affected.</summary>
    public Event<MultiSelectChangeEventArgs> Change => Event<MultiSelectChangeEventArgs>();

    /// <summary>By default, the multiselect component fires the change event while focus out the component.</summary>
    public Property<bool> ChangeOnBlur => Property<bool>();

    /// <summary>Event triggers when the chip selection.</summary>
    public Event<FusionMultiSelect.MouseEvent> ChipSelection => Event<FusionMultiSelect.MouseEvent>();

    /// <summary>Allows you to clear the selected values from the Multiselect component.</summary>
    public void Clear() => Method();

    /// <summary>Fires when popup close after animation completion.</summary>
    public Event<FusionMultiSelect.PopupEventArgs> Close => Event<FusionMultiSelect.PopupEventArgs>();

    /// <summary>Based on the property, when item get select popup visibility state will changed.</summary>
    public Property<bool> ClosePopupOnSelect => Property<bool>();

    /// <summary>Sets the CSS classes to root element of this component which helps to customize the complete styles.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>Triggers when the [customValue](../../multi-select/custom-value) is selected.</summary>
    public Event<FusionMultiSelect.CustomValueEventArgs> CustomValueSelection => Event<FusionMultiSelect.CustomValueEventArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers when data source is populated in the popup list..</summary>
    public Event<FusionMultiSelect.DataBoundEventArgs> DataBound => Event<FusionMultiSelect.DataBoundEventArgs>();

    /// <summary>Accepts the list items either through local or remote service and binds it to the MultiSelect component.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Specifies the delay time in milliseconds for filtering operations.</summary>
    public Property<double> DebounceDelay => Property<double>();

    /// <summary>Sets the delimiter character for 'default' and 'delimiter' visibility modes.</summary>
    public Property<string> DelimiterChar => Property<string>();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<FusionMultiSelect.DestroyedEventArgs> Destroyed => Event<FusionMultiSelect.DestroyedEventArgs>();

    /// <summary>Method to disable specific item in the popup.</summary>
    public void DisableItem(TypedSource<FusionMultiSelect.HTMLLIElement> item) => Method([(Arg<FusionMultiSelect.HTMLLIElement>)item]);

    /// <summary>Method to disable specific item in the popup.</summary>
    public void DisableItem(Arg<double> item) => Method([item]);

    /// <summary>Method to disable specific item in the popup.</summary>
    public void DisableItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Method to disable specific item in the popup.</summary>
    public void DisableItem(Arg<string> item) => Method([item]);

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionMultiSelect.HTMLElement Element => LiveObject<FusionMultiSelect.HTMLElement>();

    /// <summary>Specifies a Boolean value that indicates the whether the grouped list items are allowed to check by checking the group header in checkbox mode.</summary>
    public Property<bool> EnableGroupCheckBox => Property<bool>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting MultiSelect component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Reorder the selected items in popup visibility state.</summary>
    public Property<bool> EnableSelectionOrder => Property<bool>();

    /// <summary>Defines whether to enable virtual scrolling in the component.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Specifies a value that indicates whether the MultiSelect component is enabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>The fields property maps the columns of the data table and binds the data to the component.</summary>
    public FusionMultiSelect.FieldSettingsModel Fields => LiveObject<FusionMultiSelect.FieldSettingsModel>();

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query, fields]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query, fields]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query, fields]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query, fields]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<FusionMultiSelect.QueryObject?> query) => Method([dataSource, (Arg<FusionMultiSelect.QueryObject?>)query]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource) => Method([dataSource]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource) => Method([dataSource]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource) => Method([dataSource]);

    /// <summary>To filter the multiselect data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource) => Method([dataSource]);

    /// <summary>Accepts the value to be displayed as a watermark text on the filter bar.</summary>
    public Property<string?> FilterBarPlaceholder => Property<string?>();

    /// <summary>Determines on which filter type, the MultiSelect component needs to be considered on search action.</summary>
    public Property<FusionMultiSelectFilterType> FilterType => Property<FusionMultiSelectFilterType>();

    /// <summary>Triggers event,when user types a text in search box.</summary>
    public Event<FusionMultiSelect.FilteringEventArgs> Filtering => Event<FusionMultiSelect.FilteringEventArgs>();

    /// <summary>Specifies whether to display the floating label above the input element.</summary>
    public Property<FusionMultiSelectFloatLabelType> FloatLabelType => Property<FusionMultiSelectFloatLabelType>();

    /// <summary>Event triggers when the input get focused.</summary>
    public Event<FusionMultiSelect.FocusEventArgs> Focus => Event<FusionMultiSelect.FocusEventArgs>();

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from widget, if the widget is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Accepts the template design and assigns it to the footer container of the popup list.</summary>
    public WriteOnly<string> FooterTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to the footer container of the popup list.</summary>
    public Callback<FusionMultiSelect.FooterTemplateArgs, string> FooterTemplateCallback => Callback<FusionMultiSelect.FooterTemplateArgs, string>(name: "footerTemplate");

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<bool> value) => Method<TRow?>([value]);

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<double> value) => Method<TRow?>([value]);

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<string> value) => Method<TRow?>([value]);

    /// <summary>Gets all the list items bound on this component.</summary>
    public LiveObjects<FusionMultiSelect.ElementObject> GetItems() => ReturnedObjects<FusionMultiSelect.ElementObject>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionMultiSelect.HTMLElement GetRootElement() => ReturnedObject<FusionMultiSelect.HTMLElement>();

    /// <summary>Accepts the template design and assigns it to the group headers present in the MultiSelect popup list.</summary>
    public WriteOnly<string> GroupTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to the group headers present in the MultiSelect popup list.</summary>
    public Callback<FusionMultiSelect.GroupTemplateArgs, string> GroupTemplateCallback => Callback<FusionMultiSelect.GroupTemplateArgs, string>(name: "groupTemplate");

    /// <summary>Accepts the template design and assigns it to the header container of the popup list.</summary>
    public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to the header container of the popup list.</summary>
    public Callback<FusionMultiSelect.HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<FusionMultiSelect.HeaderTemplateArgs, string>(name: "headerTemplate");

    /// <summary>Hides the popup, if the popup in a open state.</summary>
    public void HidePopup(TypedSource<FusionMultiSelect.KeyboardEventArgs?> e) => Method([(Arg<FusionMultiSelect.KeyboardEventArgs?>)e]);

    /// <summary>Hides the popup, if the popup in a open state.</summary>
    public void HidePopup(TypedSource<FusionMultiSelect.MouseEvent?> e) => Method([(Arg<FusionMultiSelect.MouseEvent?>)e]);

    /// <summary>Hides the popup, if the popup in a open state.</summary>
    public void HidePopup() => Method();

    /// <summary>Hides the selected item from the list item.</summary>
    public Property<bool> HideSelectedItem => Property<bool>();

    /// <summary>Hides the spinner loader.</summary>
    public void HideSpinner() => Method();

    /// <summary>Gets or sets the additional attribute to HtmlAttributes property in MultiSelect, which helps to add attribute like title, name etc, input should be key value pair.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>ignoreAccent set to true, then ignores the diacritic characters or accents when filtering.</summary>
    public Property<bool> IgnoreAccent => Property<bool>();

    /// <summary>Sets [case sensitive](../../multi-select/filtering/#case-sensitive-filtering) option for filter operation.</summary>
    public Property<bool> IgnoreCase => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Defines whether the popup opens in fullscreen mode on mobile devices when filtering is enabled.</summary>
    public Property<bool> IsDeviceFullScreen => Property<bool>();

    /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
    public Callback<FusionMultiSelect.ItemTemplateArgs, string> ItemTemplateCallback => Callback<FusionMultiSelect.ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets limitation to the value selection.</summary>
    public Property<double> MaximumSelectionLength => Property<double>();

    /// <summary>configures visibility mode for component interaction.</summary>
    public Property<FusionMultiSelectMode> Mode => Property<FusionMultiSelectMode>();

    /// <summary>Accepts the template design and assigns it to popup list of MultiSelect component when no data is available on the component.</summary>
    public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to popup list of MultiSelect component when no data is available on the component.</summary>
    public Callback<FusionMultiSelect.NoRecordsTemplateArgs, string> NoRecordsTemplateCallback => Callback<FusionMultiSelect.NoRecordsTemplateArgs, string>(name: "noRecordsTemplate");

    /// <summary>Fires when popup opens after animation completion.</summary>
    public Event<FusionMultiSelect.PopupEventArgs> Open => Event<FusionMultiSelect.PopupEventArgs>();

    /// <summary>Whether to automatically open the popup when the control is clicked.</summary>
    public Property<bool> OpenOnClick => Property<bool>();

    /// <summary>Gets or sets the placeholder in the component to display the given information in input when no item selected.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Gets or sets the height of the popup list.</summary>
    public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight");

    /// <summary>Gets or sets the height of the popup list.</summary>
    public WriteOnly<string> PopupHeight => WriteOnly<string>();

    /// <summary>Gets or sets the width of the popup list and percentage values has calculated based on input width.</summary>
    public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth");

    /// <summary>Gets or sets the width of the popup list and percentage values has calculated based on input width.</summary>
    public WriteOnly<string> PopupWidth => WriteOnly<string>();

    /// <summary>Accepts the external Query which will execute along with the data processing in MultiSelect.</summary>
    public FusionMultiSelect.QueryObject Query => LiveObject<FusionMultiSelect.QueryObject>(nullable: true);

    /// <summary>Gets or sets the readonly to input or not.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Fires after the selected item removed from the widget.</summary>
    public Event<FusionMultiSelect.RemoveEventArgs> Removed => Event<FusionMultiSelect.RemoveEventArgs>();

    /// <summary>Fires before the selected item removed from the widget.</summary>
    public Event<FusionMultiSelect.RemoveEventArgs> Removing => Event<FusionMultiSelect.RemoveEventArgs>();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<FusionMultiSelect.ModuleDeclaration> RequiredModules() => ReturnedObjects<FusionMultiSelect.ModuleDeclaration>();

    /// <summary>Triggers when the user starts resizing the Multiselect popup.</summary>
    public Event<FusionMultiSelect.MouseEvent> ResizeStart => Event<FusionMultiSelect.MouseEvent>();

    /// <summary>Triggers when the user finishes resizing the Multiselect popup.</summary>
    public Event<FusionMultiSelect.MouseEvent> ResizeStop => Event<FusionMultiSelect.MouseEvent>();

    /// <summary>Triggers continuously while the Multiselect popup is being resized by the user.</summary>
    public Event<FusionMultiSelect.MouseEvent> Resizing => Event<FusionMultiSelect.MouseEvent>();

    /// <summary>Triggers when an item in the popup is selected by the user either with mouse/tap or with keyboard navigation.</summary>
    public Event<FusionMultiSelect.SelectEventArgs> Select => Event<FusionMultiSelect.SelectEventArgs>();

    /// <summary>Based on the state parameter, entire list item will be selected/deselected.</summary>
    public void SelectAll(Arg<bool> state) => Method([state]);

    /// <summary>Specifies the selectAllText to be displayed on the component.</summary>
    public Property<string> SelectAllText => Property<string>();

    /// <summary>Fires after select all process completion.</summary>
    public Event<FusionMultiSelect.ISelectAllEventArgs> SelectedAll => Event<FusionMultiSelect.ISelectAllEventArgs>();

    /// <summary>Enables close icon with the each selected item.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Allows you to either show or hide the DropDown button on the component.</summary>
    public Property<bool> ShowDropDownIcon => Property<bool>();

    /// <summary>Shows the popup, if the popup in a closed state.</summary>
    public void ShowPopup(TypedSource<FusionMultiSelect.KeyboardEventArgs?> e) => Method([(Arg<FusionMultiSelect.KeyboardEventArgs?>)e]);

    /// <summary>Shows the popup, if the popup in a closed state.</summary>
    public void ShowPopup(TypedSource<FusionMultiSelect.EventObject?> e) => Method([(Arg<FusionMultiSelect.EventObject?>)e]);

    /// <summary>Shows the popup, if the popup in a closed state.</summary>
    public void ShowPopup() => Method();

    /// <summary>Allows you to either show or hide the selectAll option on the component.</summary>
    public Property<bool> ShowSelectAll => Property<bool>();

    /// <summary>Shows the spinner loader.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Specifies the sortOrder to sort the data source.</summary>
    public Property<FusionMultiSelectSortOrder?> SortOrder => Property<FusionMultiSelectSortOrder?>();

    /// <summary>Fires before set the selected item as chip in the component.</summary>
    public Event<FusionMultiSelect.TaggingEventArgs> Tagging => Event<FusionMultiSelect.TaggingEventArgs>();

    /// <summary>Selects the list item which maps the data text field in the component.</summary>
    public Property<string?> Text => Property<string?>();

    /// <summary>Mirrors EJ2's ulElement.</summary>
    public FusionMultiSelect.HTMLElement UlElement => LiveObject<FusionMultiSelect.HTMLElement>();

    /// <summary>Specifies the UnSelectAllText to be displayed on the component.</summary>
    public Property<string> UnSelectAllText => Property<string>();

    /// <summary>Selects the list item which maps the data value field in the component.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    /// <summary>Accepts the template design and assigns it to the selected list item in the input element of the component.</summary>
    public WriteOnly<string> ValueTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to the selected list item in the input element of the component.</summary>
    public Callback<FusionMultiSelect.ValueTemplateArgs, string> ValueTemplateCallback => Callback<FusionMultiSelect.ValueTemplateArgs, string>(name: "valueTemplate");

    /// <summary>Gets or sets the width of the component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Gets or sets the width of the component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>specifies the z-index value of the component popup element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<FusionMultiSelect.HTMLElement> ElementSource => ReadOnly<FusionMultiSelect.HTMLElement>(name: "element");

    /// <summary>Accepts the external Query which will execute along with the data processing in MultiSelect.</summary>
    public ReadOnly<FusionMultiSelect.QueryObject?> QuerySource => ReadOnly<FusionMultiSelect.QueryObject?>(name: "query");

    /// <summary>Mirrors EJ2's ulElement.</summary>
    public ReadOnly<FusionMultiSelect.HTMLElement> UlElementSource => ReadOnly<FusionMultiSelect.HTMLElement>(name: "ulElement");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>What EJ2 passes or holds as MultiSelectChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelectChangeEventArgs")]
    public sealed class MultiSelectChangeEventArgs : JsObject
    {
        /// <summary>Specifies the original event arguments.</summary>
        public FusionMultiSelect.EventObject E => LiveObject<FusionMultiSelect.EventObject>();

        /// <summary>Returns the root element of the component.</summary>
        public FusionMultiSelect.HTMLElement Element => LiveObject<FusionMultiSelect.HTMLElement>();

        /// <summary>Specifies the original event arguments.</summary>
        public FusionMultiSelect.EventObject EventValue => LiveObject<FusionMultiSelect.EventObject>(name: "event");

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> OldValue => Property<TValue>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> Value => Property<TValue>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<FusionMultiSelect.EventObject> ESource => ReadOnly<FusionMultiSelect.EventObject>(name: "e");

        /// <summary>Returns the root element of the component.</summary>
        public ReadOnly<FusionMultiSelect.HTMLElement> ElementSource => ReadOnly<FusionMultiSelect.HTMLElement>(name: "element");

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<FusionMultiSelect.EventObject> EventValueSource => ReadOnly<FusionMultiSelect.EventObject>(name: "event");
    }
}

/// <summary>
/// The EJ2 objects <see cref="FusionMultiSelect{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionMultiSelect
{

    /// <summary>What EJ2 passes or holds as MultiSelect.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Result<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.beforeOpen.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.beforeOpen")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ISelectAllEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ISelectAllEventArgs")]
    public sealed class ISelectAllEventArgs : JsObject
    {
        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies whether it is selectAll or deSelectAll.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the selected items as JSON Object from the data source.</summary>
        public Property<IReadOnlyList<TRow>> ItemData<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Returns the selected list items.</summary>
        public LiveObjects<HTMLLIElement> Items => LiveObjects<HTMLLIElement>();

        /// <summary>Specifies whether the select event is fired.</summary>
        public Property<bool> PreventSelectEvent => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.blur.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.blur")]
    public sealed class BlurEventArgs : JsObject
    {
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as PopupEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "PopupEventArgs")]
    public sealed class PopupEventArgs : JsObject
    {
        /// <summary>Specifies the animation Object.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies the popup Object.</summary>
        public Popup Popup => LiveObject<Popup>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the animation Object.</summary>
        public ReadOnly<AnimationModel?> AnimationSource => ReadOnly<AnimationModel?>(name: "animation", optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CustomValueEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "CustomValueEventArgs")]
    public sealed class CustomValueEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets newData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CustomValueEventArgsNewData NewData => LiveObject<CustomValueEventArgsNewData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Interface for a class FieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "FieldSettingsModel")]
    public sealed class FieldSettingsModel : JsObject
    {
        /// <summary>Defines whether the particular field value is disabled or not.</summary>
        public Property<string?> Disabled => Property<string?>(optional: true);

        /// <summary>Group the list items with it's related items by mapping groupBy field.</summary>
        public Property<string?> GroupBy => Property<string?>(optional: true);

        /// <summary>Allows additional attributes such as title, disabled, etc., to configure the elements in various ways to meet the criteria.</summary>
        public Property<string?> HtmlAttributes => Property<string?>(optional: true);

        /// <summary>Maps the icon class column from data table for each list item.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Maps the text column from data table for each list item.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Maps the value column from data table for each list item.</summary>
        public Property<string?> Value => Property<string?>(optional: true);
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

    /// <summary>What EJ2 passes or holds as FilteringEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "FilteringEventArgs")]
    public sealed class FilteringEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>To prevent the internal filtering action.</summary>
        public Property<bool> PreventDefaultAction => Property<bool>();

        /// <summary>Search text value.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<bool>> dataSource, TypedSource<QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<double>> dataSource, TypedSource<QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<string>> dataSource, TypedSource<QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<QueryObject?> query, Arg<FusionMultiSelectFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<bool>> dataSource, TypedSource<QueryObject?> query) => Method([dataSource, (Arg<QueryObject?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<double>> dataSource, TypedSource<QueryObject?> query) => Method([dataSource, (Arg<QueryObject?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<string>> dataSource, TypedSource<QueryObject?> query) => Method([dataSource, (Arg<QueryObject?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<QueryObject?> query) => Method([dataSource, (Arg<QueryObject?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<bool>> dataSource) => Method([dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<double>> dataSource) => Method([dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<string>> dataSource) => Method([dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData<TRow>(Arg<IReadOnlyList<TRow>> dataSource) => Method([dataSource]);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public KeyboardEvent EventValue => LiveObject<KeyboardEvent>(name: "event");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.focus.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.focus")]
    public sealed class FocusEventArgs : JsObject
    {
        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public FocusEvent EventValue => LiveObject<FocusEvent>(name: "event");

        /// <summary>Gets isInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.footerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.footerTemplate")]
    public sealed class FooterTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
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

    /// <summary>What EJ2 passes or holds as MultiSelect.groupTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.groupTemplate")]
    public sealed class GroupTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets kind, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Kind => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.headerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.headerTemplate")]
    public sealed class HeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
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

    /// <summary>What EJ2 passes or holds as MultiSelect.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.noRecordsTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.noRecordsTemplate")]
    public sealed class NoRecordsTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as RemoveEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "RemoveEventArgs")]
    public sealed class RemoveEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject E => LiveObject<EventObject>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the selected list item.</summary>
        public HTMLLIElement Item => LiveObject<HTMLLIElement>();

        /// <summary>Returns the selected item as JSON Object from the data source.</summary>
        public Property<TRow> ItemData<TRow>() => Property<TRow>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject> ESource => ReadOnly<EventObject>(name: "e");

        /// <summary>Returns the selected list item.</summary>
        public ReadOnly<HTMLLIElement> ItemSource => ReadOnly<HTMLLIElement>(name: "item");
    }

    /// <summary>Interface for module declaration.</summary>
    [Mirrors("@syncfusion/ej2-base", "ModuleDeclaration")]
    public sealed class ModuleDeclaration : JsObject
    {
        /// <summary>Specifies whether it is a property or not.</summary>
        public Property<bool> IsProperty => Property<bool>(optional: true);

        /// <summary>Specifies the member for module declaration.</summary>
        public Property<string> Member => Property<string>();

        /// <summary>Specifies the name for module declaration.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "SelectEventArgs")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject E => LiveObject<EventObject>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the selected list item.</summary>
        public HTMLLIElement Item => LiveObject<HTMLLIElement>();

        /// <summary>Returns the selected item as JSON Object from the data source.</summary>
        public Property<TRow> ItemData<TRow>() => Property<TRow>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject> ESource => ReadOnly<EventObject>(name: "e");

        /// <summary>Returns the selected list item.</summary>
        public ReadOnly<HTMLLIElement> ItemSource => ReadOnly<HTMLLIElement>(name: "item");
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

    /// <summary>What EJ2 passes or holds as TaggingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "TaggingEventArgs")]
    public sealed class TaggingEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject E => LiveObject<EventObject>(nullable: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the selected item as JSON Object from the data source.</summary>
        public Property<TRow> ItemData<TRow>() => Property<TRow>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> ESource => ReadOnly<EventObject?>(name: "e");
    }

    /// <summary>What EJ2 passes or holds as MultiSelect.valueTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.valueTemplate")]
    public sealed class ValueTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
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
        public Property<FusionMultiSelectEffect> Name => Property<FusionMultiSelectEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
    }

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionMultiSelectActionOnScrollType> ActionOnScroll => Property<FusionMultiSelectActionOnScrollType>();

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
        public Property<FusionMultiSelectTargetType> TargetType => Property<FusionMultiSelectTargetType>();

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

    /// <summary>What EJ2 passes or holds as MultiSelect.CustomValueEventArgs.newData.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelect.CustomValueEventArgs.newData")]
    public sealed class CustomValueEventArgsNewData : JsObject
    {
        /// <summary>Gets code, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Code => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>KeyboardEvent objects describe a user interaction with the keyboard; each event describes a single interaction between the user and a key (or combination of a key with modifier keys) on the keyboard.</summary>
    [Mirrors("lib.dom", "KeyboardEvent")]
    public sealed class KeyboardEvent : JsObject
    {
        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>The FocusEvent interface represents focus-related events, including focus, blur, focusin, and focusout.</summary>
    [Mirrors("lib.dom", "FocusEvent")]
    public sealed class FocusEvent : JsObject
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
        public Property<FusionMultiSelectEffect> Name => Property<FusionMultiSelectEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionMultiSelectCollisionType> X => Property<FusionMultiSelectCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionMultiSelectCollisionType> Y => Property<FusionMultiSelectCollisionType>(name: "Y", optional: true);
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
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionMultiSelectDateFormatOptions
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

/// <summary>Interface for a class FieldSettings.</summary>
[Mirrors("@syncfusion/ej2-dropdowns", "FieldSettingsModel")]
public sealed class FusionMultiSelectFieldSettingsModel
{
    /// <summary>Defines whether the particular field value is disabled or not.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Disabled { get; init; }

    /// <summary>Group the list items with it's related items by mapping groupBy field.</summary>
    [JsonPropertyName("groupBy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupBy { get; init; }

    /// <summary>Allows additional attributes such as title, disabled, etc., to configure the elements in various ways to meet the criteria.</summary>
    [JsonPropertyName("htmlAttributes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HtmlAttributes { get; init; }

    /// <summary>Maps the icon class column from data table for each list item.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Maps the text column from data table for each list item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Maps the value column from data table for each list item.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionMultiSelectNumberFormatOptions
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectActionOnScrollType>))]
public enum FusionMultiSelectActionOnScrollType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectCollisionType>))]
public enum FusionMultiSelectCollisionType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectEffect>))]
public enum FusionMultiSelectEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectFilterType>))]
public enum FusionMultiSelectFilterType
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectFloatLabelType>))]
public enum FusionMultiSelectFloatLabelType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectMode>))]
public enum FusionMultiSelectMode
{
    /// <summary>EJ2's Box.</summary>
    [JsonStringEnumMemberName("Box")]
    Box,

    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Delimiter.</summary>
    [JsonStringEnumMemberName("Delimiter")]
    Delimiter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectSortOrder>))]
public enum FusionMultiSelectSortOrder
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMultiSelectTargetType>))]
public enum FusionMultiSelectTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}
