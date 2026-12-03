using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A list box: EJ2's ListBox, a list whose items a person selects.
/// </summary>
[Mirrors("@syncfusion/ej2-dropdowns", "ListBox")]
public sealed class FusionListBox<TValue> : FusionComponent
{
    /// <summary>Triggers before fetching data from the remote server.</summary>
    public Event<FusionListBox.ActionBeginEventArgs> ActionBegin => Event<FusionListBox.ActionBeginEventArgs>();

    /// <summary>Triggers after data is fetched successfully from the remote server.</summary>
    public Event<FusionListBox.ActionCompleteEventArgs> ActionComplete => Event<FusionListBox.ActionCompleteEventArgs>();

    /// <summary>Accepts the template and assigns it to the popup list content of the component when the data fetch request from the remote server fails.</summary>
    public WriteOnly<string> ActionFailureTemplate => WriteOnly<string>();

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<bool>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<bool> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<double> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<double>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<string> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<string>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem<TRow>(Arg<TRow> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<bool>> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<bool> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<double> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<double>> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<string> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem<TRow>(Arg<TRow> items) => Method([items]);

    /// <summary>Adds a new item to the popup list.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> items) => Method([items]);

    /// <summary>Adds a new item to the list.</summary>
    public void AddItems(TypedSource<FusionListBox.Obj> items, Arg<int> itemIndex) => Method([(Arg<FusionListBox.Obj>)items, itemIndex]);

    /// <summary>Adds a new item to the list.</summary>
    public void AddItems(TypedSource<FusionListBox.Obj> items) => Method([(Arg<FusionListBox.Obj>)items]);

    /// <summary>If 'allowDragAndDrop' is set to true, then you can perform drag and drop of the list item.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>To enable the filtering option in this component.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>Triggers before dropping the list item on another list item.</summary>
    public Event<FusionListBox.DropEventArgs> BeforeDrop => Event<FusionListBox.DropEventArgs>();

    /// <summary>Triggers while rendering each list item.</summary>
    public Event<FusionListBox.BeforeItemRenderEventArgs> BeforeItemRender => Event<FusionListBox.BeforeItemRenderEventArgs>();

    /// <summary>Triggers while select / unselect the list item.</summary>
    public Event<ListBoxChangeEventArgs> Change => Event<ListBoxChangeEventArgs>();

    /// <summary>Sets the CSS classes to root element of this component, which helps to customize the complete styles.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers when data source is populated in the list.</summary>
    public Event<FusionListBox.DataBoundEventArgs> DataBound => Event<FusionListBox.DataBoundEventArgs>();

    /// <summary>Accepts the list items either through local or remote service and binds it to the component.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<FusionListBox.DestroyedEventArgs> Destroyed => Event<FusionListBox.DestroyedEventArgs>();

    /// <summary>Triggers while dragging the list item.</summary>
    public Event<FusionListBox.DragEventArgs> Drag => Event<FusionListBox.DragEventArgs>();

    /// <summary>Triggers after dragging the list item.</summary>
    public Event<FusionListBox.DragEventArgs> DragStart => Event<FusionListBox.DragEventArgs>();

    /// <summary>Triggers before dropping the list item on another list item.</summary>
    public Event<FusionListBox.DragEventArgs> Drop => Event<FusionListBox.DragEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionListBox.HTEle Element => LiveObject<FusionListBox.HTEle>();

    /// <summary>This method is used to enable or disable the items in the ListBox based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isValue) => Method([items, enable, isValue]);

    /// <summary>This method is used to enable or disable the items in the ListBox based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

    /// <summary>This method is used to enable or disable the items in the ListBox based on the items and enable argument.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies a value that indicates whether the component is enabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>The fields property maps the columns of the data table and binds the data to the component.</summary>
    public FusionListBox.FieldSettingsModel Fields => LiveObject<FusionListBox.FieldSettingsModel>();

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource, TypedSource<FusionListBox.QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query, fields]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource, TypedSource<FusionListBox.QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query, fields]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource, TypedSource<FusionListBox.QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query, fields]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<FusionListBox.QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query, fields]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource, TypedSource<FusionListBox.QueryObject?> query) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource, TypedSource<FusionListBox.QueryObject?> query) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource, TypedSource<FusionListBox.QueryObject?> query) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<FusionListBox.QueryObject?> query) => Method([dataSource, (Arg<FusionListBox.QueryObject?>)query]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<bool>> dataSource) => Method([dataSource]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<double>> dataSource) => Method([dataSource]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter(Arg<IReadOnlyList<string>> dataSource) => Method([dataSource]);

    /// <summary>To filter the data from given data source by using query.</summary>
    public void Filter<TRow>(Arg<IReadOnlyList<TRow>> dataSource) => Method([dataSource]);

    /// <summary>Accepts the value to be displayed as a watermark text on the filter bar.</summary>
    public Property<string?> FilterBarPlaceholder => Property<string?>();

    /// <summary>Determines on which filter type, the component needs to be considered on search action.</summary>
    public Property<FusionListBoxFilterType> FilterType => Property<FusionListBoxFilterType>();

    /// <summary>Triggers on typing a character in the component.</summary>
    public Event<FusionListBox.FilteringEventArgs> Filtering => Event<FusionListBox.FilteringEventArgs>();

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<bool> value) => Method<TRow?>([value]);

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<double> value) => Method<TRow?>([value]);

    /// <summary>Gets the data Object that matches the given value.</summary>
    public MethodResult<TRow?> GetDataByValue<TRow>(Arg<string> value) => Method<TRow?>([value]);

    /// <summary>Gets the array of data Object that matches the given array of values.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDataByValues<TRow>(Arg<IReadOnlyList<bool>> value) => Method<IReadOnlyList<TRow>>([value]);

    /// <summary>Gets the array of data Object that matches the given array of values.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDataByValues<TRow>(Arg<IReadOnlyList<double>> value) => Method<IReadOnlyList<TRow>>([value]);

    /// <summary>Gets the array of data Object that matches the given array of values.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDataByValues<TRow>(Arg<IReadOnlyList<string>> value) => Method<IReadOnlyList<TRow>>([value]);

    /// <summary>Gets the updated dataSource in ListBox.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDataList<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Gets all the list items bound on this component.</summary>
    public LiveObjects<FusionListBox.ElementObject> GetItems() => ReturnedObjects<FusionListBox.ElementObject>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionListBox.HTEle GetRootElement() => ReturnedObject<FusionListBox.HTEle>();

    /// <summary>Returns the sorted Data in ListBox.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetSortedList<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Accepts the template design and assigns it to the group headers present in the popup list.</summary>
    public WriteOnly<string> GroupTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to the group headers present in the popup list.</summary>
    public Callback<FusionListBox.GroupTemplateArgs, string> GroupTemplateCallback => Callback<FusionListBox.GroupTemplateArgs, string>(name: "groupTemplate");

    /// <summary>Sets the height of the ListBox component.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Sets the height of the ListBox component.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Mirrors EJ2's hideSpinner.</summary>
    public void HideSpinner() => Method();

    /// <summary>ignoreAccent set to true, then ignores the diacritic characters or accents when filtering.</summary>
    public Property<bool> IgnoreAccent => Property<bool>();

    /// <summary>When set to ‘false’, consider the case-sensitive on performing the search to find suggestions.</summary>
    public Property<bool> IgnoreCase => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
    public Callback<FusionListBox.ItemTemplateArgs, string> ItemTemplateCallback => Callback<FusionListBox.ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets limitation to the value selection.</summary>
    public Property<double> MaximumSelectionLength => Property<double>();

    /// <summary>Moves all the values from one ListBox to the scoped ListBox.</summary>
    public void MoveAllTo(Arg<string> targetId, Arg<int> index) => Method([targetId, index]);

    /// <summary>Moves all the values from one ListBox to the scoped ListBox.</summary>
    public void MoveAllTo(Arg<string> targetId) => Method([targetId]);

    /// <summary>Moves all the values from one ListBox to the scoped ListBox.</summary>
    public void MoveAllTo() => Method();

    /// <summary>Moves the given value(s) / selected value(s) in bottom of the list.</summary>
    public void MoveBottom(Arg<IReadOnlyList<bool>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in bottom of the list.</summary>
    public void MoveBottom(Arg<IReadOnlyList<double>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in bottom of the list.</summary>
    public void MoveBottom(Arg<IReadOnlyList<string>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in bottom of the list.</summary>
    public void MoveBottom() => Method();

    /// <summary>Moves the given value(s) / selected value(s) downwards.</summary>
    public void MoveDown(Arg<IReadOnlyList<bool>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) downwards.</summary>
    public void MoveDown(Arg<IReadOnlyList<double>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) downwards.</summary>
    public void MoveDown(Arg<IReadOnlyList<string>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) downwards.</summary>
    public void MoveDown() => Method();

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<bool>> value, Arg<int> index, Arg<string> targetId) => Method([value, index, targetId]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<double>> value, Arg<int> index, Arg<string> targetId) => Method([value, index, targetId]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<string>> value, Arg<int> index, Arg<string> targetId) => Method([value, index, targetId]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<bool>> value, Arg<int> index) => Method([value, index]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<double>> value, Arg<int> index) => Method([value, index]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<string>> value, Arg<int> index) => Method([value, index]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<bool>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<double>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo(Arg<IReadOnlyList<string>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) to the given / default scoped ListBox.</summary>
    public void MoveTo() => Method();

    /// <summary>Moves the given value(s) / selected value(s) in Top of the list.</summary>
    public void MoveTop(Arg<IReadOnlyList<bool>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in Top of the list.</summary>
    public void MoveTop(Arg<IReadOnlyList<double>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in Top of the list.</summary>
    public void MoveTop(Arg<IReadOnlyList<string>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) in Top of the list.</summary>
    public void MoveTop() => Method();

    /// <summary>Moves the given value(s) / selected value(s) upwards.</summary>
    public void MoveUp(Arg<IReadOnlyList<bool>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) upwards.</summary>
    public void MoveUp(Arg<IReadOnlyList<double>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) upwards.</summary>
    public void MoveUp(Arg<IReadOnlyList<string>> value) => Method([value]);

    /// <summary>Moves the given value(s) / selected value(s) upwards.</summary>
    public void MoveUp() => Method();

    /// <summary>Accepts the template design and assigns it to popup list of component when no data is available on the component.</summary>
    public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>();

    /// <summary>Accepts the template design and assigns it to popup list of component when no data is available on the component.</summary>
    public Callback<FusionListBox.NoRecordsTemplateArgs, string> NoRecordsTemplateCallback => Callback<FusionListBox.NoRecordsTemplateArgs, string>(name: "noRecordsTemplate");

    /// <summary>Accepts the external Query which will execute along with the data processing.</summary>
    public FusionListBox.QueryObject Query => LiveObject<FusionListBox.QueryObject>(nullable: true);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<bool>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem<TRow>(Arg<IReadOnlyList<TRow>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<bool> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<double> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<double>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<string> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<string>> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem<TRow>(Arg<TRow> items, Arg<int> itemIndex) => Method([items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<bool>> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem<TRow>(Arg<IReadOnlyList<TRow>> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<bool> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<double> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<double>> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<string> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem<TRow>(Arg<TRow> items) => Method([items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItem() => Method();

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItems(TypedSource<FusionListBox.Obj?> items, Arg<int> itemIndex) => Method([(Arg<FusionListBox.Obj?>)items, itemIndex]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItems(TypedSource<FusionListBox.Obj?> items) => Method([(Arg<FusionListBox.Obj?>)items]);

    /// <summary>Removes a item from the list.</summary>
    public void RemoveItems() => Method();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<FusionListBox.ModuleDeclaration> RequiredModules() => ReturnedObjects<FusionListBox.ModuleDeclaration>();

    /// <summary>Defines the scope value to group sets of draggable and droppable ListBox.</summary>
    public Property<string> Scope => Property<string>();

    /// <summary>Triggers when an item in the popup is selected by the user either with mouse/tap or with keyboard navigation.</summary>
    public Event<FusionListBox.SelectEventArgs> Select => Event<FusionListBox.SelectEventArgs>();

    /// <summary>Based on the state parameter, entire list item will be selected/deselected.</summary>
    public void SelectAll(Arg<bool> state) => Method([state]);

    /// <summary>Based on the state parameter, entire list item will be selected/deselected.</summary>
    public void SelectAll() => Method();

    /// <summary>Based on the state parameter, specified list item will be selected/deselected.</summary>
    public void SelectItems(Arg<IReadOnlyList<string>> items, Arg<bool> state, Arg<bool> isValue) => Method([items, state, isValue]);

    /// <summary>Based on the state parameter, specified list item will be selected/deselected.</summary>
    public void SelectItems(Arg<IReadOnlyList<string>> items, Arg<bool> state) => Method([items, state]);

    /// <summary>Based on the state parameter, specified list item will be selected/deselected.</summary>
    public void SelectItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Specifies the selection mode and its type.</summary>
    public FusionListBox.SelectionSettingsModel SelectionSettings => LiveObject<FusionListBox.SelectionSettingsModel>();

    /// <summary>Mirrors EJ2's showSpinner.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Specifies the sortOrder to sort the data source.</summary>
    public Property<FusionListBoxSortOrder?> SortOrder => Property<FusionListBoxSortOrder?>();

    /// <summary>Specifies the toolbar items and its position.</summary>
    public FusionListBox.ToolbarSettingsModel ToolbarSettings => LiveObject<FusionListBox.ToolbarSettingsModel>();

    /// <summary>specifies the z-index value of the component popup element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Accepts the external Query which will execute along with the data processing.</summary>
    public ReadOnly<FusionListBox.QueryObject?> QuerySource => ReadOnly<FusionListBox.QueryObject?>(name: "query");

    /// <summary>Interface for change event args.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBoxChangeEventArgs")]
    public sealed class ListBoxChangeEventArgs : JsObject
    {
        /// <summary>Returns the selected list elements.</summary>
        public LiveObjects<FusionListBox.ElementObject> Elements => LiveObjects<FusionListBox.ElementObject>();

        /// <summary>Specifies the event.</summary>
        public FusionListBox.EventObject EventValue => LiveObject<FusionListBox.EventObject>(name: "event");

        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> Value => Property<TValue>();
    }
}

/// <summary>
/// The EJ2 objects <see cref="FusionListBox{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionListBox
{

    /// <summary>What EJ2 passes or holds as ListBox.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsQuery Query => LiveObject<ActionBeginEventArgsQuery>(nullable: true);
    }

    /// <summary>What EJ2 passes or holds as ListBox.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Result<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>What EJ2 passes or holds as obj.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "obj")]
    public sealed class Obj : JsObject
    {
    }

    /// <summary>Interface for Drop event args.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropEventArgs")]
    public sealed class DropEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current index of the selected list item.</summary>
        public Property<int> CurrentIndex => Property<int>();

        /// <summary>Returns the selected list element to be dropped.</summary>
        public ElementObject DroppedElement => LiveObject<ElementObject>();

        /// <summary>Returns the dragged list element.</summary>
        public ElementObject Helper => LiveObject<ElementObject>();

        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Returns the previous index of the selected list item.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Returns the target list element where the selected list element to be dropped.</summary>
        public ElementObject Target => LiveObject<ElementObject>();

        /// <summary>Gets handled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Handled => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for before item render event.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "BeforeItemRenderEventArgs")]
    public sealed class BeforeItemRenderEventArgs : JsObject
    {
        /// <summary>Returns the list element before rendering.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the list item before rendering.</summary>
        public Property<TRow> Item<TRow>() => Property<TRow>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ListBox.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ListBox.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for drag and drop event.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DragEventArgs")]
    public sealed class DragEventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current index of the selected list item.</summary>
        public Property<int> CurrentIndex => Property<int>(optional: true);

        /// <summary>Returns the previous and current list items of the destination list box.</summary>
        public SourceDestinationModel Destination => LiveObject<SourceDestinationModel>(optional: true);

        /// <summary>Returns true if the list element is dragged from ListBox.</summary>
        public Property<bool> DragSelected => Property<bool>(optional: true);

        /// <summary>Returns the selected list element.</summary>
        public LiveObjects<ElementObject> Elements => LiveObjects<ElementObject>();

        /// <summary>Specifies the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Returns the previous index of the selected list item.</summary>
        public Property<int> PreviousIndex => Property<int>(optional: true);

        /// <summary>Returns the previous and current list items of the source list box.</summary>
        public SourceDestinationModel Source => LiveObject<SourceDestinationModel>(optional: true);

        /// <summary>Returns the target list element where the selected list element to be dropped.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as HTEle.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HTEle")]
    public sealed class HTEle : JsObject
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
        public void UpdateData(Arg<IReadOnlyList<bool>> dataSource, TypedSource<QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<double>> dataSource, TypedSource<QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData(Arg<IReadOnlyList<string>> dataSource, TypedSource<QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void UpdateData<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<QueryObject?> query, Arg<FusionListBoxFieldSettingsModel> fields) => Method([dataSource, (Arg<QueryObject?>)query, fields]);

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

    /// <summary>What EJ2 passes or holds as ListBox.groupTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.groupTemplate")]
    public sealed class GroupTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets table, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Table => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ListBox.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as ListBox.noRecordsTemplate.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.noRecordsTemplate")]
    public sealed class NoRecordsTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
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
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Set the position of the checkbox.</summary>
        public Property<FusionListBoxCheckBoxPosition> CheckboxPosition => Property<FusionListBoxCheckBoxPosition>(optional: true);

        /// <summary>Specifies the selection modes.</summary>
        public Property<FusionListBoxSelectionMode> Mode => Property<FusionListBoxSelectionMode>(optional: true);

        /// <summary>If 'showCheckbox' is set to true, then 'checkbox' will be visualized in the list item.</summary>
        public Property<bool> ShowCheckbox => Property<bool>(optional: true);

        /// <summary>Allows you to either show or hide the selectAll option on the component.</summary>
        public Property<bool> ShowSelectAll => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies the list of tools for dual ListBox.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Positions the toolbar before/after the ListBox.</summary>
        public Property<FusionListBoxCheckBoxPosition> Position => Property<FusionListBoxCheckBoxPosition>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ListBox.actionBegin.query.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "ListBox.actionBegin.query")]
    public sealed class ActionBeginEventArgsQuery : JsObject
    {
        /// <summary>Gets fKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FKey => Property<string>();

        /// <summary>Gets isChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChild => Property<bool>();

        /// <summary>Gets key, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Key => Property<string>();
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

    /// <summary>Interface for drag and drop event args.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "SourceDestinationModel")]
    public sealed class SourceDestinationModel : JsObject
    {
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
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionListBoxDateFormatOptions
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
public sealed class FusionListBoxFieldSettingsModel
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
public sealed class FusionListBoxNumberFormatOptions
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionListBoxCheckBoxPosition>))]
public enum FusionListBoxCheckBoxPosition
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListBoxFilterType>))]
public enum FusionListBoxFilterType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionListBoxSelectionMode>))]
public enum FusionListBoxSelectionMode
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListBoxSortOrder>))]
public enum FusionListBoxSortOrder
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
