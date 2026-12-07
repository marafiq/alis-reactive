using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A Kanban board: EJ2's Kanban, cards in columns by the value of their key member.
/// </summary>
[Mirrors("@syncfusion/ej2-kanban", "Kanban")]
public sealed class FusionKanban : FusionComponent
{
    /// <summary>Triggers on beginning of every Kanban action.</summary>
    public Event<ActionEventArgs> ActionBegin => Event<ActionEventArgs>();

    /// <summary>Triggers on successful completion of the Kanban actions.</summary>
    public Event<ActionEventArgs> ActionComplete => Event<ActionEventArgs>();

    /// <summary>Triggers when a Kanban action gets failed or interrupted and an error information will be returned.</summary>
    public Event<ActionEventArgs> ActionFailure => Event<ActionEventArgs>();

    /// <summary>Mirrors EJ2's actionModule.</summary>
    public Action ActionModule => LiveObject<Action>();

    /// <summary>Mirrors EJ2's activeCardData.</summary>
    public CardClickEventArgs ActiveCardData => LiveObject<CardClickEventArgs>();

    /// <summary>Add the column to Kanban board dynamically based on the provided column options and index in the argument list.</summary>
    public void AddColumn(TypedSource<ColumnsModel> columnOptions, Arg<int> index) => Method([(Arg<ColumnsModel>)columnOptions, index]);

    /// <summary>Enables or disables the column drag and drop actions in Kanban.</summary>
    public Property<bool> AllowColumnDragAndDrop => Property<bool>();

    /// <summary>Enables or disables the drag and drop actions in Kanban.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>When this property is set to true, it allows the keyboard interaction in Kanban.</summary>
    public Property<bool> AllowKeyboard => Property<bool>();

    /// <summary>Triggers on single-clicking the Kanban cards.</summary>
    public Event<CardClickEventArgs> CardClick => Event<CardClickEventArgs>();

    /// <summary>Triggers on double-clicking the Kanban cards.</summary>
    public Event<CardClickEventArgs> CardDoubleClick => Event<CardClickEventArgs>();

    /// <summary>Sets the height of the each card in the kanban.</summary>
    public Property<string> CardHeight => Property<string>();

    /// <summary>Triggers before each card of the Kanban rendering on the page.</summary>
    public Event<CardRenderedEventArgs> CardRendered => Event<CardRenderedEventArgs>();

    /// <summary>Defines the Kanban board related settings such as header field, content field, template, show or hide header, and single or multiple selection.</summary>
    public CardSettingsModel CardSettings => LiveObject<CardSettingsModel>();

    /// <summary>To manually close the dialog.</summary>
    public void CloseDialog() => Method();

    /// <summary>Mirrors EJ2's columnDataCount.</summary>
    public Property<IReadOnlyDictionary<string, double>> ColumnDataCount => Property<IReadOnlyDictionary<string, double>>();

    /// <summary>Triggers during the column drag operation.</summary>
    public Event<ColumnDragEventArgs> ColumnDrag => Event<ColumnDragEventArgs>();

    /// <summary>Mirrors EJ2's columnDragAndDropModule.</summary>
    public ColumnDragAndDrop ColumnDragAndDropModule => LiveObject<ColumnDragAndDrop>();

    /// <summary>Triggers when a column drag operation starts.</summary>
    public Event<ColumnDragEventArgs> ColumnDragStart => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when a column is dropped.</summary>
    public Event<ColumnDragEventArgs> ColumnDrop => Event<ColumnDragEventArgs>();

    /// <summary>Defines the Kanban board columns and their properties such as header text, key field, template, allow toggle, expand or collapse state, min or max count, and show or hide item count.</summary>
    public LiveObjects<ColumnsModel> Columns => LiveObjects<ColumnsModel>();

    /// <summary>Defines the constraint type used to apply validation based on column or swimlane.</summary>
    public Property<FusionKanbanConstraintType> ConstraintType => Property<FusionKanbanConstraintType>();

    /// <summary>Mirrors EJ2's crudModule.</summary>
    public Crud CrudModule => LiveObject<Crud>();

    /// <summary>It is used to customize the Kanban, which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Kanban element.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers before the data binds to the Kanban.</summary>
    public Event<ReturnType> DataBinding => Event<ReturnType>();

    /// <summary>Triggers once the event data is bound to the Kanban.</summary>
    public Event<ReturnType> DataBound => Event<ReturnType>();

    /// <summary>Mirrors EJ2's dataModule.</summary>
    public Data DataModule => LiveObject<Data>();

    /// <summary>With this property, the card data will be bound to Kanban.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Triggers when the grid data is added, deleted and updated.</summary>
    public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

    /// <summary>Triggers when the grid actions such as Sorting, Paging, Grouping etc., are done.</summary>
    public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

    /// <summary>Deletes the card based on the provided ID or card collection in the argument list.</summary>
    public void DeleteCard(Arg<double> cardData) => Method([cardData]);

    /// <summary>Deletes the card based on the provided ID or card collection in the argument list.</summary>
    public void DeleteCard(Arg<string> cardData) => Method([cardData]);

    /// <summary>Deletes the column based on the provided index value.</summary>
    public void DeleteColumn(Arg<int> index) => Method([index]);

    /// <summary>Removes the control from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers before the dialog closes.</summary>
    public Event<DialogEventArgs> DialogClose => Event<DialogEventArgs>();

    /// <summary>Mirrors EJ2's dialogModule.</summary>
    public KanbanDialog DialogModule => LiveObject<KanbanDialog>();

    /// <summary>Triggers before the dialog opens.</summary>
    public Event<DialogEventArgs> DialogOpen => Event<DialogEventArgs>();

    /// <summary>Defines the dialog settings such as template and fields.</summary>
    public DialogSettingsModel DialogSettings => LiveObject<DialogSettingsModel>();

    /// <summary>Triggers when the card is dragging to other stage or other swimlane.</summary>
    public Event<DragEventArgs> Drag => Event<DragEventArgs>();

    /// <summary>Mirrors EJ2's dragAndDropModule.</summary>
    public DragAndDrop DragAndDropModule => LiveObject<DragAndDrop>();

    /// <summary>Triggers when the card drag actions starts.</summary>
    public Event<DragEventArgs> DragStart => Event<DragEventArgs>();

    /// <summary>Triggers when the card drag actions stops.</summary>
    public Event<DragEventArgs> DragStop => Event<DragEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Determine whether to prevent cross-site scripting code in Kanban data entry fields.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables or disables the persisting Kanban board's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables or disables the tooltip in Kanban board.</summary>
    public Property<bool> EnableTooltip => Property<bool>();

    /// <summary>When the enableVirtualization property is set to true in a Kanban, it will only render the cards that are currently visible within the viewport, and will load additional cards as the user scrolls vertically through the Kanban.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Defines the ID of drop Kanban on which drop should occur.</summary>
    public Property<IReadOnlyList<string>> ExternalDropId => Property<IReadOnlyList<string>>();

    /// <summary>Returns the card details based on card ID from the board.</summary>
    public MethodResult<TRow?> GetCardDetails<TRow>(TypedSource<ElementObject> target) => Method<TRow?>([(Arg<ElementObject>)target]);

    /// <summary>Returns the column data based on column key input.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnKey, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnKey, dataSource]);

    /// <summary>Returns the column data based on column key input.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnKey, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnKey, dataSource]);

    /// <summary>Returns the column data based on column key input.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnKey) => Method<IReadOnlyList<TRow>>([columnKey]);

    /// <summary>Returns the column data based on column key input.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnKey) => Method<IReadOnlyList<TRow>>([columnKey]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Gets the list of selected cards from the board.</summary>
    public LiveObjects<HTMLElement> GetSelectedCards() => ReturnedObjects<HTMLElement>();

    /// <summary>Returns the swimlane column data based on swimlane keyField input.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetSwimlaneData<TRow>(Arg<string> keyField) => Method<IReadOnlyList<TRow>>([keyField]);

    /// <summary>Sets the height of the Kanban board, accepting both string and number values.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Sets the height of the Kanban board, accepting both string and number values.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides the column from Kanban board based on the provided key in the columns.</summary>
    public void HideColumn(Arg<double> key) => Method([key]);

    /// <summary>Hides the column from Kanban board based on the provided key in the columns.</summary>
    public void HideColumn(Arg<string> key) => Method([key]);

    /// <summary>When the spinner is shown manually using the showSpinner method, it can be hidden using this hideSpinner method.</summary>
    public void HideSpinner() => Method();

    /// <summary>Mirrors EJ2's isAdaptive.</summary>
    public Property<bool> IsAdaptive => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isExternalKanbanDrop.</summary>
    public Property<bool> IsExternalKanbanDrop => Property<bool>();

    /// <summary>Mirrors EJ2's isInitialRender.</summary>
    public Property<bool> IsInitialRender => Property<bool>();

    /// <summary>Defines the key field of Kanban board.</summary>
    public Property<string?> KeyField => Property<string?>();

    /// <summary>Mirrors EJ2's keyboardModule.</summary>
    public Keyboard KeyboardModule => LiveObject<Keyboard>();

    /// <summary>Mirrors EJ2's layoutModule.</summary>
    public LayoutRender LayoutModule => LiveObject<LayoutRender>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>To manually open the dialog.</summary>
    public void OpenDialog<TRow>(Arg<FusionKanbanCurrentAction> action, Arg<TRow> data) => Method([action, data]);

    /// <summary>To manually open the dialog.</summary>
    public void OpenDialog(Arg<FusionKanbanCurrentAction> action) => Method([action]);

    /// <summary>Defines the external [query](http://ej2.syncfusion.com/documentation/data/api-query.html) that will be executed along with the data processing.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Triggers before each column of the Kanban rendering on the page.</summary>
    public Event<QueryCellInfoEventArgs> QueryCellInfo => Event<QueryCellInfoEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Method to refresh the column header.</summary>
    public void RefreshHeader() => Method();

    /// <summary>Method to refresh the Kanban UI based on modified records.</summary>
    public void RefreshUI<TRow>(Arg<FusionKanbanActionEventArgs<TRow>> args, Arg<int> index) => Method([args, index]);

    /// <summary>Method to refresh the Kanban UI based on modified records.</summary>
    public void RefreshUI<TRow>(Arg<FusionKanbanActionEventArgs<TRow>> args) => Method([args]);

    /// <summary>Mirrors EJ2's renderTemplates.</summary>
    public void RenderTemplates() => Method();

    /// <summary>Mirrors EJ2's resetTemplates.</summary>
    public void ResetTemplates(Arg<IReadOnlyList<string>> templates) => Method([templates]);

    /// <summary>Mirrors EJ2's resetTemplates.</summary>
    public void ResetTemplates() => Method();

    /// <summary>Mirrors EJ2's scrollPosition.</summary>
    public ScrollPositionObject ScrollPosition => LiveObject<ScrollPositionObject>();

    /// <summary>Shows the column from hidden based on the provided key in the columns.</summary>
    public void ShowColumn(Arg<double> key) => Method([key]);

    /// <summary>Shows the column from hidden based on the provided key in the columns.</summary>
    public void ShowColumn(Arg<string> key) => Method([key]);

    /// <summary>Enable or disable the columns when empty dataSource.</summary>
    public Property<bool> ShowEmptyColumn => Property<bool>();

    /// <summary>Allows you to show the spinner on Kanban at the required scenarios.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Defines the sort settings such as field and direction.</summary>
    public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>();

    /// <summary>Defines the stacked header for Kanban columns with text and key fields.</summary>
    public LiveObjects<StackedHeadersModel> StackedHeaders => LiveObjects<StackedHeadersModel>();

    /// <summary>Defines the swimlane settings to Kanban board such as key field, text field, template, allow drag-and-drop, show or hide empty row, show or hide items count, and more.</summary>
    public SwimlaneSettingsModel SwimlaneSettings => LiveObject<SwimlaneSettingsModel>();

    /// <summary>Mirrors EJ2's swimlaneToggleArray.</summary>
    public Property<IReadOnlyList<string>> SwimlaneToggleArray => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's templateParser.</summary>
    public MethodResult<TRow?> TemplateParser<TRow>(Arg<string> template) => Method<TRow?>([template]);

    /// <summary>Mirrors EJ2's tooltipModule.</summary>
    public KanbanTooltip TooltipModule => LiveObject<KanbanTooltip>();

    /// <summary>Defines the template content to card’s tooltip.</summary>
    public WriteOnly<string> TooltipTemplate => WriteOnly<string>();

    /// <summary>Defines the template content to card’s tooltip.</summary>
    public Callback<TooltipTemplateArgs, string> TooltipTemplateCallback => Callback<TooltipTemplateArgs, string>(name: "tooltipTemplate");

    /// <summary>Mirrors EJ2's touchModule.</summary>
    public KanbanTouch TouchModule => LiveObject<KanbanTouch>();

    /// <summary>Mirrors EJ2's unwireColumnDragEvent.</summary>
    public void UnwireColumnDragEvent() => Method();

    /// <summary>Mirrors EJ2's virtualLayoutModule.</summary>
    public VirtualLayoutRender VirtualLayoutModule => LiveObject<VirtualLayoutRender>();

    /// <summary>Sets the width of the Kanban board, accepting both string and number values.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Sets the width of the Kanban board, accepting both string and number values.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's wireColumnDragEvent.</summary>
    public void WireColumnDragEvent() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Provides information about a ActionBegin, ActionComplete, ActionFailure event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ActionEventArgs")]
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>Defines the cancel option for the action taking place.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets changedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ChangedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the request type of the current action.</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Returns the target HTML element.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets cancelEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public void CancelEdit() => Method(optional: true);

        /// <summary>Gets endEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public void EndEdit() => Method(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets state, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionEventArgsState State => LiveObject<ActionEventArgsState>(optional: true);

        /// <summary>Returns the target HTML element.</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Action module is used to perform card actions.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Action")]
    public sealed class Action : JsObject
    {
        /// <summary>Mirrors EJ2's addButtonClick.</summary>
        public void AddButtonClick(TypedSource<ElementObject> target) => Method([(Arg<ElementObject>)target]);

        /// <summary>Mirrors EJ2's addColumn.</summary>
        public void AddColumn(TypedSource<ColumnsModel> columnOptions, Arg<int> index) => Method([(Arg<ColumnsModel>)columnOptions, index]);

        /// <summary>Mirrors EJ2's cardClick.</summary>
        public void CardClick(TypedSource<KeyboardEvent> e, TypedSource<HTMLElement?> selectedCard) => Method([(Arg<KeyboardEvent>)e, (Arg<HTMLElement?>)selectedCard]);

        /// <summary>Mirrors EJ2's cardClick.</summary>
        public void CardClick(TypedSource<KeyboardEvent> e) => Method([(Arg<KeyboardEvent>)e]);

        /// <summary>Mirrors EJ2's cardSelection.</summary>
        public void CardSelection(TypedSource<ElementObject> target, Arg<bool> isCtrl, Arg<bool> isShift) => Method([(Arg<ElementObject>)target, isCtrl, isShift]);

        /// <summary>Mirrors EJ2's clickHandler.</summary>
        public void ClickHandler(TypedSource<KeyboardEvent> e) => Method([(Arg<KeyboardEvent>)e]);

        /// <summary>Mirrors EJ2's columnExpandCollapse.</summary>
        public void ColumnExpandCollapse(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's columnExpandCollapse.</summary>
        public void ColumnExpandCollapse(TypedSource<HTMLElement> e) => Method([(Arg<HTMLElement>)e]);

        /// <summary>Mirrors EJ2's columnToggle.</summary>
        public void ColumnToggle(TypedSource<HTMLTableHeaderCellElement> target) => Method([(Arg<HTMLTableHeaderCellElement>)target]);

        /// <summary>Mirrors EJ2's columnToggleArray.</summary>
        public Property<IReadOnlyList<string>> ColumnToggleArray => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's deleteColumn.</summary>
        public void DeleteColumn(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's doubleClickHandler.</summary>
        public void DoubleClickHandler(TypedSource<MouseEvent> e) => Method([(Arg<MouseEvent>)e]);

        /// <summary>Mirrors EJ2's hideColumn.</summary>
        public void HideColumn(Arg<double> key) => Method([key]);

        /// <summary>Mirrors EJ2's hideColumn.</summary>
        public void HideColumn(Arg<string> key) => Method([key]);

        /// <summary>Mirrors EJ2's hideColumnKeys.</summary>
        public Property<IReadOnlyList<string>> HideColumnKeys => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's lastCardSelection.</summary>
        public ElementObject LastCardSelection => LiveObject<ElementObject>();

        /// <summary>Mirrors EJ2's rowExpandCollapse.</summary>
        public void RowExpandCollapse(TypedSource<EventObject> e, TypedSource<HTMLElement?> isFrozenElem) => Method([(Arg<EventObject>)e, (Arg<HTMLElement?>)isFrozenElem]);

        /// <summary>Mirrors EJ2's rowExpandCollapse.</summary>
        public void RowExpandCollapse(TypedSource<HTMLElement> e, TypedSource<HTMLElement?> isFrozenElem) => Method([(Arg<HTMLElement>)e, (Arg<HTMLElement?>)isFrozenElem]);

        /// <summary>Mirrors EJ2's rowExpandCollapse.</summary>
        public void RowExpandCollapse(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's rowExpandCollapse.</summary>
        public void RowExpandCollapse(TypedSource<HTMLElement> e) => Method([(Arg<HTMLElement>)e]);

        /// <summary>Mirrors EJ2's selectionArray.</summary>
        public Property<IReadOnlyList<string>> SelectionArray => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's showColumn.</summary>
        public void ShowColumn(Arg<double> key) => Method([key]);

        /// <summary>Mirrors EJ2's showColumn.</summary>
        public void ShowColumn(Arg<string> key) => Method([key]);

        /// <summary>Mirrors EJ2's lastCardSelection.</summary>
        public ReadOnly<ElementObject> LastCardSelectionSource => ReadOnly<ElementObject>(name: "lastCardSelection");
    }

    /// <summary>Provides information about a Card Click/Double Click event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "CardClickEventArgs")]
    public sealed class CardClickEventArgs : JsObject
    {
        /// <summary>Defines the cancel option for the action taking place.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Interface for a class Columns.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ColumnsModel")]
    public sealed class ColumnsModel : JsObject
    {
        /// <summary>Enable or disable column drag.</summary>
        public Property<bool> AllowDrag => Property<bool>(optional: true);

        /// <summary>Enable or disable column drop.</summary>
        public Property<bool> AllowDrop => Property<bool>(optional: true);

        /// <summary>Enable or disable toggle column.</summary>
        public Property<bool> AllowToggle => Property<bool>(optional: true);

        /// <summary>Defines the column header title.</summary>
        public Property<string?> HeaderText => Property<string?>(optional: true);

        /// <summary>Defines the collapsed or expandable state.</summary>
        public Property<bool> IsExpanded => Property<bool>(optional: true);

        /// <summary>Defines the column keyField.</summary>
        public WriteOnly<double> KeyFieldNumber => WriteOnly<double>(name: "keyField", optional: true);

        /// <summary>Defines the column keyField.</summary>
        public WriteOnly<string> KeyField => WriteOnly<string>(optional: true);

        /// <summary>Defines the maximum card count in column.</summary>
        public Property<int?> MaxCount => Property<int?>(optional: true);

        /// <summary>Defines the minimum card count in column.</summary>
        public Property<int?> MinCount => Property<int?>(optional: true);

        /// <summary>Enable or disable cell add button.</summary>
        public Property<bool> ShowAddButton => Property<bool>(optional: true);

        /// <summary>Enable or disable card count in column.</summary>
        public Property<bool> ShowItemCount => Property<bool>(optional: true);

        /// <summary>Defines the column template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the column transition.</summary>
        public Property<IReadOnlyList<string>> TransitionColumns => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Provides information about a CardRendered event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "CardRenderedEventArgs")]
    public sealed class CardRenderedEventArgs : JsObject
    {
        /// <summary>Defines the cancel option for the action taking place.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>Interface for a class CardSettings.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "CardSettingsModel")]
    public sealed class CardSettingsModel : JsObject
    {
        /// <summary>Defines the card content text.</summary>
        public Property<string?> ContentField => Property<string?>(optional: true);

        /// <summary>Defines the card icons.</summary>
        public Property<string?> FooterCssField => Property<string?>(optional: true);

        /// <summary>Defines the card color.</summary>
        public Property<string?> GrabberField => Property<string?>(optional: true);

        /// <summary>Defines the card header text.</summary>
        public Property<string?> HeaderField => Property<string?>(optional: true);

        /// <summary>It defines the card selection type, which accepts either of the following values.</summary>
        public Property<FusionKanbanSelectionType> SelectionType => Property<FusionKanbanSelectionType>(optional: true);

        /// <summary>Show or hide the card header.</summary>
        public Property<bool> ShowHeader => Property<bool>(optional: true);

        /// <summary>Defines the card content labels.</summary>
        public Property<string?> TagsField => Property<string?>(optional: true);

        /// <summary>Defines the card template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>Provides information about a column drag and drop operations.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ColumnDragEventArgs")]
    public sealed class ColumnDragEventArgs : JsObject
    {
        /// <summary>If set to true, the drag operation will be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public ColumnDragEventArgsColumn Column => LiveObject<ColumnDragEventArgsColumn>(optional: true);

        /// <summary>The final index position where the column is dropped.</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>The HTML element representing the column being dragged.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>The original mouse or touch event that triggered the drag operation.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>The index of the column before the drag operation began.</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>The index where the column is currently being dragged to.</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The HTML element representing the column being dragged.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>The original mouse or touch event that triggered the drag operation.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>ColumnDragAndDrop module is used to perform column reordering actions.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ColumnDragAndDrop")]
    public sealed class ColumnDragAndDrop : JsObject
    {
        /// <summary>Mirrors EJ2's unwireColumnDragEvents.</summary>
        public void UnwireColumnDragEvents(TypedSource<HTMLElement> headerCell) => Method([(Arg<HTMLElement>)headerCell]);

        /// <summary>Mirrors EJ2's wireColumnDragEvents.</summary>
        public void WireColumnDragEvents(TypedSource<HTMLElement> headerCell) => Method([(Arg<HTMLElement>)headerCell]);
    }

    /// <summary>Kanban CRUD module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Crud")]
    public sealed class Crud : JsObject
    {
        /// <summary>Mirrors EJ2's deleteCard.</summary>
        public void DeleteCard(Arg<double> cardData) => Method([cardData]);

        /// <summary>Mirrors EJ2's deleteCard.</summary>
        public void DeleteCard(Arg<string> cardData) => Method([cardData]);
    }

    /// <summary>Defines types to be used as ReturnType.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ReturnType")]
    public sealed class ReturnType : JsObject
    {
        /// <summary>Mirrors EJ2's count.</summary>
        public Property<int> Count => Property<int>();

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Result<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets cancelEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public void CancelEdit() => Method(optional: true);

        /// <summary>Gets changedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ChangedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Gets endEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public void EndEdit() => Method(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReturnTypeQuery Query => LiveObject<ReturnTypeQuery>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets state, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReturnTypeState State => LiveObject<ReturnTypeState>(optional: true);
    }

    /// <summary>Kanban data module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Data")]
    public sealed class Data : JsObject
    {
        /// <summary>The function is used to refresh the UI once the data manager action is completed.</summary>
        public void RefreshUI<TRow>(Arg<FusionKanbanActionEventArgs<TRow>> args, Arg<double> position, Arg<bool> isDropped) => Method([args, position, isDropped]);

        /// <summary>The function is used to refresh the UI once the data manager action is completed.</summary>
        public void RefreshUI<TRow>(Arg<FusionKanbanActionEventArgs<TRow>> args, Arg<double> position) => Method([args, position]);

        /// <summary>Mirrors EJ2's setState.</summary>
        public MethodResult<TRow?> SetState<TRow>(TypedSource<PendingState> state) => Method<TRow?>([(Arg<PendingState>)state]);
    }

    /// <summary>Provides information about changed the data event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgs : JsObject
    {
        /// <summary>Gets changedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ChangedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the index value.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the query.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true);

        /// <summary>Defines the current action type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the state of the performed action.</summary>
        public DataStateChangeEventArgs State => LiveObject<DataStateChangeEventArgs>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Custom data service event types.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
    {
        /// <summary>Defines the Kanban action details.</summary>
        public ActionEventArgs Action => LiveObject<ActionEventArgs>(optional: true);

        /// <summary>Defines the selected field names.</summary>
        public Property<IReadOnlyList<string>> Select => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the remote table name.</summary>
        public Property<string> Table => Property<string>(optional: true);

        /// <summary>Defines the filter criteria.</summary>
        public LiveObjects<Predicate> Where => LiveObjects<Predicate>(optional: true);
    }

    /// <summary>Provides information about a DialogOpen event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DialogEventArgs")]
    public sealed class DialogEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Returns the popup wrapper element.</summary>
        public ElementObject Element => LiveObject<ElementObject>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the dialog actions.</summary>
        public Property<FusionKanbanCurrentAction> RequestType => Property<FusionKanbanCurrentAction>(optional: true);

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Returns the popup wrapper element.</summary>
        public ReadOnly<ElementObject?> ElementSource => ReadOnly<ElementObject?>(name: "element", optional: true);

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Dialog module is used to perform card actions.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "KanbanDialog")]
    public sealed class KanbanDialog : JsObject
    {
        /// <summary>Mirrors EJ2's closeDialog.</summary>
        public void CloseDialog() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's dialogObj.</summary>
        public Dialog DialogObj => LiveObject<Dialog>();

        /// <summary>Mirrors EJ2's formObj.</summary>
        public FormValidator FormObj => LiveObject<FormValidator>();

        /// <summary>Mirrors EJ2's openDialog.</summary>
        public void OpenDialog<TRow>(Arg<FusionKanbanCurrentAction> action, Arg<TRow> data) => Method([action, data]);

        /// <summary>Mirrors EJ2's openDialog.</summary>
        public void OpenDialog(Arg<FusionKanbanCurrentAction> action) => Method([action]);
    }

    /// <summary>Interface for a class DialogSettings.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DialogSettingsModel")]
    public sealed class DialogSettingsModel : JsObject
    {
        /// <summary>Defines the dialog fields.</summary>
        public LiveObjects<DialogFieldsModel> Fields => LiveObjects<DialogFieldsModel>(optional: true);

        /// <summary>Customize the model object configuration for the edit or add Dialog of Kanban.</summary>
        public KanbanDialogModel Model => LiveObject<KanbanDialogModel>(optional: true, nullable: true);

        /// <summary>Defines the dialog template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>Provides information about a Drag, Drag Start/End event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DragEventArgs")]
    public sealed class DragEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Defines the dropped card position.</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Returns the drag element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Returns the drag element.</summary>
        public LiveObjects<HTMLElement> ElementElements => LiveObjects<HTMLElement>(name: "element");

        /// <summary>Returns the mouse event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the drag element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Returns the mouse event.</summary>
        public ReadOnly<MouseEvent> EventValueSource => ReadOnly<MouseEvent>(name: "event");
    }

    /// <summary>Drag and Drop module is used to perform card actions.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DragAndDrop")]
    public sealed class DragAndDrop : JsObject
    {
        /// <summary>Mirrors EJ2's dragObj.</summary>
        public DragArgs DragObj => LiveObject<DragArgs>();

        /// <summary>Mirrors EJ2's isDragging.</summary>
        public Property<bool> IsDragging => Property<bool>();

        /// <summary>Mirrors EJ2's removeEmptyTrElement.</summary>
        public void RemoveEmptyTrElement() => Method();

        /// <summary>Mirrors EJ2's unWireDragEvents.</summary>
        public void UnWireDragEvents(TypedSource<HTMLElement> element) => Method([(Arg<HTMLElement>)element]);

        /// <summary>Mirrors EJ2's wireDragEvents.</summary>
        public void WireDragEvents(TypedSource<HTMLElement> element) => Method([(Arg<HTMLElement>)element]);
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

    /// <summary>Kanban keyboard module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Keyboard")]
    public sealed class Keyboard : JsObject
    {
        /// <summary>Mirrors EJ2's addRemoveTabIndex.</summary>
        public void AddRemoveTabIndex(Arg<string> action) => Method([action]);

        /// <summary>Mirrors EJ2's cardTabIndexRemove.</summary>
        public void CardTabIndexRemove() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
    }

    /// <summary>Kanban layout rendering module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "LayoutRender")]
    public sealed class LayoutRender : JsObject
    {
        /// <summary>Mirrors EJ2's columnKeys.</summary>
        public Property<IReadOnlyList<string>> ColumnKeys => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's disableAttributeSelection.</summary>
        public void DisableAttributeSelection(TypedSource<ElementObject> cards) => Method([(Arg<ElementObject>)cards]);

        /// <summary>Mirrors EJ2's frozenOrder.</summary>
        public Property<double> FrozenOrder => Property<double>();

        /// <summary>Mirrors EJ2's frozenRows.</summary>
        public void FrozenRows(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's frozenRows.</summary>
        public void FrozenRows() => Method();

        /// <summary>Mirrors EJ2's frozenSwimlaneRow.</summary>
        public HTMLElement FrozenSwimlaneRow => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's getColumnCards.</summary>
        public MethodResult<TRow?> GetColumnCards<TRow>(Arg<IReadOnlyList<TRow>> data) => Method<TRow?>([data]);

        /// <summary>Mirrors EJ2's getColumnCards.</summary>
        public MethodResult<TRow?> GetColumnCards<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnValue, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnValue, dataSource]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnValue, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnValue, dataSource]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnValue) => Method<IReadOnlyList<TRow>>([columnValue]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnValue) => Method<IReadOnlyList<TRow>>([columnValue]);

        /// <summary>Mirrors EJ2's getRows.</summary>
        public LiveObjects<HeaderArgs> GetRows() => ReturnedObjects<HeaderArgs>();

        /// <summary>Mirrors EJ2's getSwimlaneCards.</summary>
        public MethodResult<TRow?> GetSwimlaneCards<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getWidth.</summary>
        public MethodResult<double> GetWidth() => Method<double>();

        /// <summary>Mirrors EJ2's hidePopup.</summary>
        public void HidePopup() => Method();

        /// <summary>Mirrors EJ2's isSelectedCard.</summary>
        public Property<bool> IsSelectedCard => Property<bool>();

        /// <summary>Mirrors EJ2's kanbanRows.</summary>
        public LiveObjects<HeaderArgs> KanbanRows => LiveObjects<HeaderArgs>();

        /// <summary>Mirrors EJ2's popupOverlay.</summary>
        public HTMLElement PopupOverlay => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's refresh.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's refreshCards.</summary>
        public void RefreshCards() => Method();

        /// <summary>Mirrors EJ2's refreshHeaders.</summary>
        public void RefreshHeaders() => Method();

        /// <summary>Mirrors EJ2's removeCard.</summary>
        public void RemoveCard<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>Mirrors EJ2's removeFrozenRows.</summary>
        public void RemoveFrozenRows() => Method();

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>Mirrors EJ2's renderSwimlaneHeader.</summary>
        public void RenderSwimlaneHeader() => Method();

        /// <summary>Mirrors EJ2's renderSwimlaneTree.</summary>
        public void RenderSwimlaneTree() => Method();

        /// <summary>Mirrors EJ2's scrollLeft.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>Mirrors EJ2's swimlaneIndex.</summary>
        public Property<int> SwimlaneIndex => Property<int>();

        /// <summary>Mirrors EJ2's treePopup.</summary>
        public Popup TreePopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's treeViewObj.</summary>
        public TreeView TreeViewObj => LiveObject<TreeView>();

        /// <summary>Mirrors EJ2's unWireDragEvent.</summary>
        public void UnWireDragEvent() => Method();

        /// <summary>Mirrors EJ2's unWireEvents.</summary>
        public void UnWireEvents() => Method();

        /// <summary>Mirrors EJ2's updateScrollPosition.</summary>
        public void UpdateScrollPosition() => Method();

        /// <summary>Mirrors EJ2's wireDragEvent.</summary>
        public void WireDragEvent() => Method();

        /// <summary>Mirrors EJ2's wireEvents.</summary>
        public void WireEvents() => Method();

        /// <summary>Mirrors EJ2's frozenSwimlaneRow.</summary>
        public ReadOnly<HTMLElement> FrozenSwimlaneRowSource => ReadOnly<HTMLElement>(name: "frozenSwimlaneRow");

        /// <summary>Mirrors EJ2's popupOverlay.</summary>
        public ReadOnly<HTMLElement> PopupOverlaySource => ReadOnly<HTMLElement>(name: "popupOverlay");
    }

    /// <summary>L10n modules provides localized text for different culture.</summary>
    [Mirrors("@syncfusion/ej2-base", "L10n")]
    public sealed class L10n : JsObject
    {
        /// <summary>Returns current locale text for the property based on the culture name and control name.</summary>
        public MethodResult<string> GetConstant(Arg<string> prop) => Method<string>([prop]);

        /// <summary>Sets the locale text.</summary>
        public void SetLocale(Arg<string> locale) => Method([locale]);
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

    /// <summary>Provides information about a QueryCellInfo event.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "QueryCellInfoEventArgs")]
    public sealed class QueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the cancel option for the action taking place.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the object of the elements which is currently being rendered on the UI.</summary>
        public LiveObjects<HeaderArgs> Data => LiveObjects<HeaderArgs>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the request type of column rendering.</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as ScrollPosition.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ScrollPosition")]
    public sealed class ScrollPositionObject : JsObject
    {
        /// <summary>Mirrors EJ2's content.</summary>
        public ScrollOffset Content => LiveObject<ScrollOffset>();
    }

    /// <summary>Interface for a class SortSettings.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "SortSettingsModel")]
    public sealed class SortSettingsModel : JsObject
    {
        /// <summary>Sort the cards.</summary>
        public Property<FusionKanbanSortDirection> Direction => Property<FusionKanbanSortDirection>(optional: true);

        /// <summary>Defines the sort field.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Sort the cards.</summary>
        public Property<FusionKanbanSortOrderBy> SortBy => Property<FusionKanbanSortOrderBy>(optional: true);
    }

    /// <summary>Interface for a class StackedHeaders.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "StackedHeadersModel")]
    public sealed class StackedHeadersModel : JsObject
    {
        /// <summary>Defines the multiple columns keyField.</summary>
        public Property<string?> KeyFields => Property<string?>(optional: true);

        /// <summary>Defines the column header text.</summary>
        public Property<string?> Text => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class SwimlaneSettings.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "SwimlaneSettingsModel")]
    public sealed class SwimlaneSettingsModel : JsObject
    {
        /// <summary>Enable or disable the card drag and drop actions.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Enables or disables the freeze the swimlane rows.</summary>
        public Property<bool> EnableFrozenRows => Property<bool>(optional: true);

        /// <summary>Defines the swimlane key field.</summary>
        public Property<string?> KeyField => Property<string?>(optional: true);

        /// <summary>Enable or disable empty swimlane.</summary>
        public Property<bool> ShowEmptyRow => Property<bool>(optional: true);

        /// <summary>Enable or disable items count.</summary>
        public Property<bool> ShowItemCount => Property<bool>(optional: true);

        /// <summary>Enable or disable unassigned swimlane group.</summary>
        public Property<bool> ShowUnassignedRow => Property<bool>(optional: true);

        /// <summary>Sort the swimlane resources.</summary>
        public Property<FusionKanbanSortDirection> SortDirection => Property<FusionKanbanSortDirection>(optional: true);

        /// <summary>Defines the swimlane row template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the swimlane header text field.</summary>
        public Property<string?> TextField => Property<string?>(optional: true);
    }

    /// <summary>Tooltip for Kanban board.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "KanbanTooltip")]
    public sealed class KanbanTooltip : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's tooltipObj.</summary>
        public Tooltip TooltipObj => LiveObject<Tooltip>();
    }

    /// <summary>What EJ2 passes or holds as Kanban.tooltipTemplate.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.tooltipTemplate")]
    public sealed class TooltipTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>Kanban touch module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "KanbanTouch")]
    public sealed class KanbanTouch : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's mobilePopup.</summary>
        public Popup MobilePopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's tabHold.</summary>
        public Property<bool> TabHold => Property<bool>();

        /// <summary>Mirrors EJ2's unWireTouchEvents.</summary>
        public void UnWireTouchEvents() => Method();

        /// <summary>Mirrors EJ2's updatePopupContent.</summary>
        public void UpdatePopupContent() => Method();

        /// <summary>Mirrors EJ2's wireTouchEvents.</summary>
        public void WireTouchEvents() => Method();
    }

    /// <summary>Kanban layout rendering module.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "VirtualLayoutRender")]
    public sealed class VirtualLayoutRender : JsObject
    {
        /// <summary>Mirrors EJ2's columnKeys.</summary>
        public Property<IReadOnlyList<string>> ColumnKeys => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's currentStatus.</summary>
        public VirtualScrollInfo CurrentStatus => LiveObject<VirtualScrollInfo>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's disableAttributeSelection.</summary>
        public void DisableAttributeSelection(TypedSource<ElementObject> cards) => Method([(Arg<ElementObject>)cards]);

        /// <summary>Mirrors EJ2's ensureColumnNotEmpty.</summary>
        public void EnsureColumnNotEmpty(Arg<string> draggedColumnKey) => Method([draggedColumnKey]);

        /// <summary>Mirrors EJ2's frozenOrder.</summary>
        public Property<double> FrozenOrder => Property<double>();

        /// <summary>Mirrors EJ2's frozenSwimlaneRow.</summary>
        public HTMLElement FrozenSwimlaneRow => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's getColumnCards.</summary>
        public MethodResult<TRow?> GetColumnCards<TRow>(Arg<IReadOnlyList<TRow>> data) => Method<TRow?>([data]);

        /// <summary>Mirrors EJ2's getColumnCards.</summary>
        public MethodResult<TRow?> GetColumnCards<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnValue, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnValue, dataSource]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnValue, Arg<IReadOnlyList<TRow>> dataSource) => Method<IReadOnlyList<TRow>>([columnValue, dataSource]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<double> columnValue) => Method<IReadOnlyList<TRow>>([columnValue]);

        /// <summary>Mirrors EJ2's getColumnData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetColumnData<TRow>(Arg<string> columnValue) => Method<IReadOnlyList<TRow>>([columnValue]);

        /// <summary>Mirrors EJ2's getWidth.</summary>
        public MethodResult<double> GetWidth() => Method<double>();

        /// <summary>Mirrors EJ2's hidePopup.</summary>
        public void HidePopup() => Method();

        /// <summary>Mirrors EJ2's isSelectedCard.</summary>
        public Property<bool> IsSelectedCard => Property<bool>();

        /// <summary>Mirrors EJ2's kanbanRows.</summary>
        public LiveObjects<HeaderArgs> KanbanRows => LiveObjects<HeaderArgs>();

        /// <summary>Mirrors EJ2's popupOverlay.</summary>
        public HTMLElement PopupOverlay => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's refresh.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's refreshCards.</summary>
        public void RefreshCards() => Method();

        /// <summary>Mirrors EJ2's refreshColumnData.</summary>
        public void RefreshColumnData(Arg<string> draggedColumnKey, Arg<string> droppedColumnKey, Arg<string> requestType, Arg<string> crudKeyField) => Method([draggedColumnKey, droppedColumnKey, requestType, crudKeyField]);

        /// <summary>Mirrors EJ2's refreshColumnData.</summary>
        public void RefreshColumnData(Arg<string> draggedColumnKey, Arg<string> droppedColumnKey, Arg<string> requestType) => Method([draggedColumnKey, droppedColumnKey, requestType]);

        /// <summary>Mirrors EJ2's refreshColumnData.</summary>
        public void RefreshColumnData(Arg<string> draggedColumnKey, Arg<string> droppedColumnKey) => Method([draggedColumnKey, droppedColumnKey]);

        /// <summary>Mirrors EJ2's refreshHeaders.</summary>
        public void RefreshHeaders() => Method();

        /// <summary>Mirrors EJ2's removeCard.</summary>
        public void RemoveCard<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data, Arg<int> index, Arg<bool> isDropped, Arg<string> requestType) => Method([data, index, isDropped, requestType]);

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data, Arg<int> index, Arg<bool> isDropped) => Method([data, index, isDropped]);

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

        /// <summary>Mirrors EJ2's renderCardBasedOnIndex.</summary>
        public void RenderCardBasedOnIndex<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>Mirrors EJ2's renderSwimlaneHeader.</summary>
        public void RenderSwimlaneHeader() => Method();

        /// <summary>Mirrors EJ2's renderSwimlaneTree.</summary>
        public void RenderSwimlaneTree() => Method();

        /// <summary>Mirrors EJ2's scrollLeft.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>Mirrors EJ2's treePopup.</summary>
        public Popup TreePopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's treeViewObj.</summary>
        public TreeView TreeViewObj => LiveObject<TreeView>();

        /// <summary>Mirrors EJ2's unWireDragEvent.</summary>
        public void UnWireDragEvent() => Method();

        /// <summary>Mirrors EJ2's unWireEvents.</summary>
        public void UnWireEvents() => Method();

        /// <summary>Mirrors EJ2's updateScrollPosition.</summary>
        public void UpdateScrollPosition() => Method();

        /// <summary>Mirrors EJ2's wireDragEvent.</summary>
        public void WireDragEvent() => Method();

        /// <summary>Mirrors EJ2's wireEvents.</summary>
        public void WireEvents() => Method();

        /// <summary>Mirrors EJ2's frozenSwimlaneRow.</summary>
        public ReadOnly<HTMLElement> FrozenSwimlaneRowSource => ReadOnly<HTMLElement>(name: "frozenSwimlaneRow");

        /// <summary>Mirrors EJ2's popupOverlay.</summary>
        public ReadOnly<HTMLElement> PopupOverlaySource => ReadOnly<HTMLElement>(name: "popupOverlay");
    }

    /// <summary>What EJ2 passes or holds as Kanban.ActionEventArgs.state.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ActionEventArgs.state")]
    public sealed class ActionEventArgsState : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionEventArgsStateAction Action => LiveObject<ActionEventArgsStateAction>();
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

    /// <summary>What EJ2 passes or holds as HTMLTableHeaderCellElement.</summary>
    [Mirrors("lib.dom", "HTMLTableHeaderCellElement")]
    public sealed class HTMLTableHeaderCellElement : JsObject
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

    /// <summary>What EJ2 passes or holds as Kanban.ColumnDragEventArgs.column.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ColumnDragEventArgs.column")]
    public sealed class ColumnDragEventArgsColumn : JsObject
    {
        /// <summary>Gets allowDrag, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDrag => Property<bool>();

        /// <summary>Gets allowDrop, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDrop => Property<bool>();

        /// <summary>Gets allowToggle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowToggle => Property<bool>();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets keyField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> KeyField => Property<string>();

        /// <summary>Gets showAddButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowAddButton => Property<bool>();

        /// <summary>Gets showItemCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowItemCount => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as Kanban.ReturnType.query.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ReturnType.query")]
    public sealed class ReturnTypeQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Kanban.ReturnType.state.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ReturnType.state")]
    public sealed class ReturnTypeState : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReturnTypeStateAction Action => LiveObject<ReturnTypeStateAction>();
    }

    /// <summary>What EJ2 passes or holds as PendingState.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "PendingState")]
    public sealed class PendingState : JsObject
    {
        /// <summary>DataSource changed through set model.</summary>
        public Property<bool> IsDataChanged => Property<bool>(optional: true);

        /// <summary>Defines the current state of the action.</summary>
        public Property<bool> IsPending => Property<bool>(optional: true);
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

    /// <summary>Represents the dialog component that displays the information and get input from the user.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Dialog")]
    public sealed class Dialog : JsObject
    {
        /// <summary>Specifies the value whether the dialog component can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the animation settings of the dialog component.</summary>
        public AnimationSettingsModel AnimationSettings => LiveObject<AnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Event triggers before the dialog is closed.</summary>
        public Event<BeforeCloseEventArgs> BeforeClose => Event<BeforeCloseEventArgs>();

        /// <summary>Event triggers when the dialog is being opened.</summary>
        public Event<BeforeOpenEventArgs> BeforeOpen => Event<BeforeOpenEventArgs>();

        /// <summary>Event triggers before sanitize the value.</summary>
        public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

        /// <summary>Configures the action buttons that contains button properties with primary attributes and click events.</summary>
        public LiveObjects<ButtonPropsModel> Buttons => LiveObjects<ButtonPropsModel>();

        /// <summary>Specifies the boolean value whether the dialog can be closed with the escape key that is used to control the dialog's closing behavior.</summary>
        public Property<bool> CloseOnEscape => Property<bool>();

        /// <summary>Specifies the value that can be displayed in dialog's content area.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Specifies the CSS class name that can be appended with root element of the dialog.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Event triggers when the dialog is destroyed.</summary>
        public Event<EventObject> Destroyed => Event<EventObject>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the persistence of the dialog's dimensions and position state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Specifies the value whether the dialog component can be resized by the end-user.</summary>
        public Property<bool> EnableResize => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies the template value that can be displayed with dialog's footer area.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>();

        /// <summary>Returns the current width and height of the Dialog.</summary>
        public MethodResult<FusionKanbanDialogDimension> GetDimension() => Method<FusionKanbanDialogDimension>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Specifies the value that can be displayed in the dialog's title area that can be configured with plain text or HTML elements.</summary>
        public WriteOnly<string> Header => WriteOnly<string>();

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide() => Method();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Specifies the Boolean value whether the dialog can be displayed as modal or non-modal.</summary>
        public Property<bool> IsModal => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight");

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>();

        /// <summary>Specifies the value where the dialog can be positioned within the document or target.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refreshes the dialog's position when the user changes its header and footer height/width dynamically.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the resize handles direction in the dialog component that can be resized by the end-user.</summary>
        public Property<IReadOnlyList<FusionKanbanResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionKanbanResizeHandles>>();

        /// <summary>Mirrors EJ2's sanitizeHelper.</summary>
        public MethodResult<string> SanitizeHelper(Arg<string> value) => Method<string>([value]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show(Arg<bool> isFullScreen) => Method([isFullScreen]);

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show() => Method();

        /// <summary>Specifies the value that represents whether the close icon is shown in the dialog component.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public Property<string?> Target => Property<string?>();

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", nullable: true);

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target");
    }

    /// <summary>FormValidator class enables you to validate the form fields based on your defined rules html let formObject = new FormValidator('#formId', { rules: { Name: { required: true }, Age: { range: [18, 30] } }; }); formObject.validate();.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FormValidator")]
    public sealed class FormValidator : JsObject
    {
        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Trigger when a select/drop-down field is changed.</summary>
        public Event<EventObject> Change => Event<EventObject>();

        /// <summary>Triggers when a check box field is clicked.</summary>
        public Event<EventObject> Click => Event<EventObject>();

        /// <summary>Bind property changes immediately to components.</summary>
        public void DataBind() => Method();

        /// <summary>Specifies the default messages for validation rules.</summary>
        public Property<IReadOnlyDictionary<string, string>> DefaultMessages => Property<IReadOnlyDictionary<string, string>>();

        /// <summary>Destroy the form validator object and error elements.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLFormElement Element => LiveObject<HTMLFormElement>();

        /// <summary>Sets the defined css class to error fields.</summary>
        public Property<string> ErrorClass => Property<string>();

        /// <summary>Specify HTML element for error container.</summary>
        public Property<string> ErrorContainer => Property<string>();

        /// <summary>Specify HTML element for error.</summary>
        public Property<string> ErrorElement => Property<string>();

        /// <summary>Option to display the error.</summary>
        public Property<FusionKanbanErrorOption> ErrorOption => Property<FusionKanbanErrorOption>();

        /// <summary>Triggers when a field's focused out.</summary>
        public Event<EventObject> Focusout => Event<EventObject>();

        /// <summary>Get input element by name.</summary>
        public HTMLInputElement GetInputElement(Arg<string> name) => ReturnedObject<HTMLInputElement>([name]);

        /// <summary>Ignores input fields based on the class name.</summary>
        public Property<string> Ignore => Property<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Trigger when keyup is triggered in any fields.</summary>
        public Event<KeyboardEvent> Keyup => Event<KeyboardEvent>();

        /// <summary>default locale variable.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Allows you to refresh the form validator base events to the elements inside the form.</summary>
        public void Refresh() => Method();

        /// <summary>Remove validation to the corresponding field based on name attribute.</summary>
        public void RemoveRules(Arg<string> name, Arg<IReadOnlyList<string>> rules) => Method([name, rules]);

        /// <summary>Remove validation to the corresponding field based on name attribute.</summary>
        public void RemoveRules(Arg<string> name) => Method([name]);

        /// <summary>Remove validation to the corresponding field based on name attribute.</summary>
        public void RemoveRules() => Method();

        /// <summary>Reset the value of all the fields in form.</summary>
        public void Reset() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Triggers before form is being submitted.</summary>
        public Event<EventObject> Submit => Event<EventObject>();

        /// <summary>Sets the defined css class to valid fields.</summary>
        public Property<string> ValidClass => Property<string>();

        /// <summary>Validate the current form values using defined rules.</summary>
        public MethodResult<bool> Validate(Arg<string> selected) => Method<bool>([selected]);

        /// <summary>Validate the current form values using defined rules.</summary>
        public MethodResult<bool> Validate() => Method<bool>();
    }

    /// <summary>Interface for a class DialogFields.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DialogFieldsModel")]
    public sealed class DialogFieldsModel : JsObject
    {
        /// <summary>Defines the field key.</summary>
        public Property<string?> Key => Property<string?>(optional: true);

        /// <summary>Defines the field text.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>It defines the field type, which accepts either of the following values.</summary>
        public Property<FusionKanbanDialogFieldType?> Type => Property<FusionKanbanDialogFieldType?>(optional: true);
    }

    /// <summary>Interface for a class KanbanDialog.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "KanbanDialogModel")]
    public sealed class KanbanDialogModel : JsObject
    {
        /// <summary>Specifies the value whether the Kanban's dialog can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>(optional: true);

        /// <summary>Specifies the animation settings of the Kanban'ss dialog.</summary>
        public AnimationSettingsModel AnimationSettings => LiveObject<AnimationSettingsModel>(optional: true);

        /// <summary>Specifies the boolean value whether the dialog can be closed with the escape key that is used to control the dialog's closing behavior.</summary>
        public Property<bool> CloseOnEscape => Property<bool>(optional: true);

        /// <summary>Specifies the CSS class name that can be appended with root element of the dialog.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the value whether the Kanban's dialog can be resized by the end-user.</summary>
        public Property<bool> EnableResize => Property<bool>(optional: true);

        /// <summary>Specifies the height of the Kanban's dialog.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the height of the Kanban's dialog.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies the Boolean value whether the dialog can be displayed as modal or non-modal.</summary>
        public Property<bool> IsModal => Property<bool>(optional: true);

        /// <summary>Specify the min-height of the Kanban's dialog.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight", optional: true);

        /// <summary>Specify the min-height of the Kanban's dialog.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the value where the dialog can be positioned within the document or target.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>(optional: true);

        /// <summary>Specifies the value that represents whether the close icon is shown in the Kanban's dialog.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>(optional: true);

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public Property<string?> Target => Property<string?>(optional: true);

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true, nullable: true);

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another Kanban's dialog.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DragArgs.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "DragArgs")]
    public sealed class DragArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cloneElement.</summary>
        public HTMLElement CloneElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's draggedClone.</summary>
        public HTMLElement DraggedClone => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's instance.</summary>
        public Draggable Instance => LiveObject<Draggable>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's navigationInterval.</summary>
        public Property<double> NavigationInterval => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's pageX.</summary>
        public Property<double> PageX => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's pageY.</summary>
        public Property<double> PageY => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's selectedCards.</summary>
        public HTMLElement SelectedCards => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's selectedCards.</summary>
        public LiveObjects<HTMLElement> SelectedCardsElements => LiveObjects<HTMLElement>(name: "selectedCards", optional: true);

        /// <summary>Mirrors EJ2's targetClone.</summary>
        public HTMLElement TargetClone => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's targetCloneMulti.</summary>
        public HTMLElement TargetCloneMulti => LiveObject<HTMLElement>(optional: true);

        /// <summary>Mirrors EJ2's cloneElement.</summary>
        public ReadOnly<HTMLElement?> CloneElementSource => ReadOnly<HTMLElement?>(name: "cloneElement", optional: true);

        /// <summary>Mirrors EJ2's draggedClone.</summary>
        public ReadOnly<HTMLElement?> DraggedCloneSource => ReadOnly<HTMLElement?>(name: "draggedClone", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Mirrors EJ2's selectedCards.</summary>
        public ReadOnly<HTMLElement?> SelectedCardsSource => ReadOnly<HTMLElement?>(name: "selectedCards", optional: true);

        /// <summary>Mirrors EJ2's targetClone.</summary>
        public ReadOnly<HTMLElement?> TargetCloneSource => ReadOnly<HTMLElement?>(name: "targetClone", optional: true);

        /// <summary>Mirrors EJ2's targetCloneMulti.</summary>
        public ReadOnly<HTMLElement?> TargetCloneMultiSource => ReadOnly<HTMLElement?>(name: "targetCloneMulti", optional: true);
    }

    /// <summary>Provide information about Swimlane HeaderArgs.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "HeaderArgs")]
    public sealed class HeaderArgs : JsObject
    {
        /// <summary>Defines the number of Cards.</summary>
        public Property<int> Count => Property<int>(optional: true);

        /// <summary>Defines the Swimlane key field.</summary>
        public WriteOnly<double> KeyFieldNumber => WriteOnly<double>(name: "keyField");

        /// <summary>Defines the Swimlane key field.</summary>
        public WriteOnly<string> KeyField => WriteOnly<string>();

        /// <summary>Defines the Swimlane header text field.</summary>
        public Property<string> TextField => Property<string>();
    }

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionKanbanActionOnScrollType> ActionOnScroll => Property<FusionKanbanActionOnScrollType>();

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
        public Property<FusionKanbanTargetType> TargetType => Property<FusionKanbanTargetType>();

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

    /// <summary>The TreeView component is used to represent hierarchical data in a tree like structure with advanced functions to perform edit, drag and drop, selection with check-box, and more.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeView")]
    public sealed class TreeView : JsObject
    {
        /// <summary>Event callback that is raised while any TreeView action failed to fetch the desired results.</summary>
        public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

        /// <summary>Indicates whether the TreeView allows drag and drop of nodes.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>();

        /// <summary>Enables or disables editing of the text in the TreeView node.</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Enables or disables multi-selection of nodes.</summary>
        public Property<bool> AllowMultiSelection => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Enables or disables text wrapping when text exceeds the bounds in the TreeView node.</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Specifies the type of animation applied on expanding and collapsing the nodes along with duration.</summary>
        public NodeAnimationSettingsModel Animation => LiveObject<NodeAnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Allow us to specify the parent and child nodes to get auto check while we check or uncheck a node.</summary>
        public Property<bool> AutoCheck => Property<bool>();

        /// <summary>Editing can also be enabled by using the beginEdit property, instead of clicking on the TreeView node.</summary>
        public void BeginEdit(TypedSource<ElementObject> node) => Method([(Arg<ElementObject>)node]);

        /// <summary>Editing can also be enabled by using the beginEdit property, instead of clicking on the TreeView node.</summary>
        public void BeginEdit(Arg<string> node) => Method([node]);

        /// <summary>Checks all the unchecked nodes.</summary>
        public void CheckAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Checks all the unchecked nodes.</summary>
        public void CheckAll() => Method();

        /// <summary>Determines whether the disabled children will be checked or not if their parent is checked.</summary>
        public Property<bool> CheckDisabledChildren => Property<bool>();

        /// <summary>Specifies whether the item should be checked or unchecked when the node is clicked.</summary>
        public Property<bool> CheckOnClick => Property<bool>();

        /// <summary>The checkedNodes property is used to set the nodes that need to be checked.</summary>
        public Property<IReadOnlyList<string>> CheckedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes) => Method([nodes, level, excludeHiddenNodes]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level) => Method([nodes, level]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll() => Method();

        /// <summary>Specifies one or more than one CSS classes to be added with root element of the TreeView to help customize the appearance of the component.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Event callback that is raised when data source is populated in the TreeView.</summary>
        public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

        /// <summary>Event callback that is raised when data source is changed in the TreeView.</summary>
        public Event<DataSourceChangedEventArgsObject> DataSourceChanged => Event<DataSourceChangedEventArgsObject>();

        /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
        public void Destroy() => Method();

        /// <summary>Enables rendering of raw text content in the Treeview component without HTML encoding.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Disables the collection of nodes by passing the ID of nodes or node elements in the array.</summary>
        public void DisableNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Specifies a value that indicates whether the TreeView component is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public Property<string?> DragArea => Property<string?>();

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public HTMLElement DragAreaElement => LiveObject<HTMLElement>(name: "dragArea", nullable: true);

        /// <summary>Event callback that is raised before the TreeView node is appended to the TreeView element.</summary>
        public Event<DrawNodeEventArgs> DrawNode => Event<DrawNodeEventArgs>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the TreeView component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables the collection of disabled nodes by passing the ID of nodes or node elements in the array.</summary>
        public void EnableNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Enables or disables persisting TreeView state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Ensures visibility of the TreeView node by using node ID or node element.</summary>
        public void EnsureVisible(TypedSource<ElementObject> node) => Method([(Arg<ElementObject>)node]);

        /// <summary>Ensures visibility of the TreeView node by using node ID or node element.</summary>
        public void EnsureVisible(Arg<string> node) => Method([node]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes, Arg<bool> preventAnimation) => Method([nodes, level, excludeHiddenNodes, preventAnimation]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes) => Method([nodes, level, excludeHiddenNodes]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level) => Method([nodes, level]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll() => Method();

        /// <summary>Specifies the action on which the node expands or collapses.</summary>
        public Property<FusionKanbanExpandOnSettings> ExpandOn => Property<FusionKanbanExpandOnSettings>();

        /// <summary>Represents the expanded nodes in the TreeView component.</summary>
        public Property<IReadOnlyList<string>> ExpandedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Specifies the data source and mapping fields to render TreeView nodes.</summary>
        public FieldsSettingsModel Fields => LiveObject<FieldsSettingsModel>();

        /// <summary>If this property is set to true, then the entire TreeView node will be navigate-able instead of text element.</summary>
        public Property<bool> FullRowNavigable => Property<bool>();

        /// <summary>On enabling this property, the entire row of the TreeView node gets selected by clicking a node.</summary>
        public Property<bool> FullRowSelect => Property<bool>();

        /// <summary>Gets all the checked nodes including child, whether it is loaded or not.</summary>
        public MethodResult<IReadOnlyList<string>> GetAllCheckedNodes() => Method<IReadOnlyList<string>>();

        /// <summary>Gets all the disabled nodes including child, whether it is loaded or not.</summary>
        public MethodResult<IReadOnlyList<string>> GetDisabledNodes() => Method<IReadOnlyList<string>>();

        /// <summary>Gets the node's data such as id, text, parentID, selected, isChecked, and expanded by passing the node element or it's ID.</summary>
        public MethodResult<TRow?> GetNode<TRow>(TypedSource<ElementObject> node) => Method<TRow?>([(Arg<ElementObject>)node]);

        /// <summary>Gets the node's data such as id, text, parentID, selected, isChecked, and expanded by passing the node element or it's ID.</summary>
        public MethodResult<TRow?> GetNode<TRow>(Arg<string> node) => Method<TRow?>([node]);

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>(TypedSource<ElementObject?> node) => Method<IReadOnlyList<TRow>>([(Arg<ElementObject?>)node]);

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>(Arg<string> node) => Method<IReadOnlyList<TRow>>([node]);

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isFilter.</summary>
        public Property<bool> IsFilter => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Event callback that is raised when key press is successful.</summary>
        public Event<NodeKeyPressEventArgs> KeyPress => Event<NodeKeyPressEventArgs>();

        /// <summary>By default, the load on demand (Lazy load) is set to true.</summary>
        public Property<bool> LoadOnDemand => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, TypedSource<ElementObject> target, Arg<int> index, Arg<bool> preventTargetExpand) => Method([sourceNodes, (Arg<ElementObject>)target, index, preventTargetExpand]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, Arg<string> target, Arg<int> index, Arg<bool> preventTargetExpand) => Method([sourceNodes, target, index, preventTargetExpand]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, TypedSource<ElementObject> target, Arg<int> index) => Method([sourceNodes, (Arg<ElementObject>)target, index]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, Arg<string> target, Arg<int> index) => Method([sourceNodes, target, index]);

        /// <summary>Event callback that is raised when the TreeView node is checked/unchecked successfully.</summary>
        public Event<NodeCheckEventArgs> NodeChecked => Event<NodeCheckEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is to be checked/unchecked.</summary>
        public Event<NodeCheckEventArgs> NodeChecking => Event<NodeCheckEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is clicked successfully.</summary>
        public Event<NodeClickEventArgs> NodeClicked => Event<NodeClickEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node collapses successfully.</summary>
        public Event<NodeExpandEventArgs> NodeCollapsed => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node collapses.</summary>
        public Event<NodeExpandEventArgs> NodeCollapsing => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node drag (move) starts.</summary>
        public Event<DragAndDropEventArgs> NodeDragStart => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node drag (move) is stopped.</summary>
        public Event<DragAndDropEventArgs> NodeDragStop => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is dragged (moved) continuously.</summary>
        public Event<DragAndDropEventArgs> NodeDragging => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is dropped on target element successfully.</summary>
        public Event<DragAndDropEventArgs> NodeDropped => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is renamed successfully.</summary>
        public Event<NodeEditEventArgs> NodeEdited => Event<NodeEditEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is renamed.</summary>
        public Event<NodeEditEventArgs> NodeEditing => Event<NodeEditEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node expands successfully.</summary>
        public Event<NodeExpandEventArgs> NodeExpanded => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is to be expanded.</summary>
        public Event<NodeExpandEventArgs> NodeExpanding => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is selected/unselected successfully.</summary>
        public Event<NodeSelectEventArgs> NodeSelected => Event<NodeSelectEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is selected/unselected.</summary>
        public Event<NodeSelectEventArgs> NodeSelecting => Event<NodeSelectEventArgs>();

        /// <summary>Specifies a template to render customized content for all the nodes.</summary>
        public WriteOnly<string> NodeTemplate => WriteOnly<string>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Removes the collection of TreeView nodes by passing the array of node details as argument to this method.</summary>
        public void RemoveNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Represents the selected nodes in the TreeView component.</summary>
        public Property<IReadOnlyList<string>> SelectedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Indicates that the nodes will display CheckBoxes in the TreeView.</summary>
        public Property<bool> ShowCheckBox => Property<bool>();

        /// <summary>Specifies a value that indicates whether the nodes are sorted in the ascending or descending order, or are not sorted at all.</summary>
        public Property<FusionKanbanSortOrder> SortOrder => Property<FusionKanbanSortOrder>();

        /// <summary>Unchecks all the checked nodes.</summary>
        public void UncheckAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Unchecks all the checked nodes.</summary>
        public void UncheckAll() => Method();

        /// <summary>Replaces the text of the TreeView node with the given text only when the allowEditing property is enabled.</summary>
        public void UpdateNode(TypedSource<ElementObject> target, Arg<string> newText) => Method([(Arg<ElementObject>)target, newText]);

        /// <summary>Replaces the text of the TreeView node with the given text only when the allowEditing property is enabled.</summary>
        public void UpdateNode(Arg<string> target, Arg<string> newText) => Method([target, newText]);

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public ReadOnly<HTMLElement?> DragAreaElementSource => ReadOnly<HTMLElement?>(name: "dragArea");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as ScrollOffset.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "ScrollOffset")]
    public sealed class ScrollOffset : JsObject
    {
        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Represents the Tooltip component that displays a piece of information about the target element on mouse hover.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Tooltip")]
    public sealed class Tooltip : JsObject
    {
        /// <summary>We can trigger afterClose event when the Tooltip Component gets closed.</summary>
        public Event<TooltipEventArgs> AfterClose => Event<TooltipEventArgs>();

        /// <summary>We can trigger afterOpen event after the Tooltip Component gets opened.</summary>
        public Event<TooltipEventArgs> AfterOpen => Event<TooltipEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>We can set the same or different animation option to Tooltip while it is in open or close state.</summary>
        public AnimationModelObject Animation => LiveObject<AnimationModelObject>();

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
        public void Close(Arg<FusionKanbanTooltipAnimationSettings> animation) => Method([animation]);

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
        public void Open(TypedSource<HTMLElement?> element, Arg<FusionKanbanTooltipAnimationSettings> animation) => Method([(Arg<HTMLElement?>)element, animation]);

        /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
        public void Open(TypedSource<HTMLElement?> element) => Method([(Arg<HTMLElement?>)element]);

        /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
        public void Open() => Method();

        /// <summary>It is used to open the Tooltip after the specified delay in milliseconds.</summary>
        public Property<double> OpenDelay => Property<double>();

        /// <summary>It is used to determine the device mode to display the Tooltip content.</summary>
        public Property<string> OpensOn => Property<string>();

        /// <summary>It is used to set the position of Tooltip element, with respect to Target element.</summary>
        public Property<FusionKanbanPosition> Position => Property<FusionKanbanPosition>();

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
        public Property<FusionKanbanTipPointerPosition> TipPointerPosition => Property<FusionKanbanTipPointerPosition>();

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

    /// <summary>Provides information about virtual scroll information.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "VirtualScrollInfo")]
    public sealed class VirtualScrollInfo : JsObject
    {
        /// <summary>Mirrors EJ2's block.</summary>
        public Property<double> Block => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public WriteOnly<double> ColumnNumber => WriteOnly<double>(name: "column", optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public WriteOnly<string> Column => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's columnHeight.</summary>
        public Property<double> ColumnHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's columnOverAllHeight.</summary>
        public Property<double> ColumnOverAllHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentBlockIndex.</summary>
        public Property<IReadOnlyList<int>> CurrentBlockIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's currentScrollTop.</summary>
        public Property<double> CurrentScrollTop => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's maxBlock.</summary>
        public Property<double> MaxBlock => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's newBlockIndex.</summary>
        public Property<IReadOnlyList<int>> NewBlockIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's oldBlockIndex.</summary>
        public Property<IReadOnlyList<int>> OldBlockIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's page.</summary>
        public Property<int> Page => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's previousScrollTop.</summary>
        public Property<double> PreviousScrollTop => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's previousTimeStamps.</summary>
        public Property<double> PreviousTimeStamps => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's scrollDirection.</summary>
        public Property<string> ScrollDirection => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's singleIndexCardCount.</summary>
        public Property<int> SingleIndexCardCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's totalColumnData.</summary>
        public Property<double> TotalColumnData => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Kanban.ActionEventArgs.state.action.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ActionEventArgs.state.action")]
    public sealed class ActionEventArgsStateAction : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Kanban.ReturnType.state.action.</summary>
    [Mirrors("@syncfusion/ej2-kanban", "Kanban.ReturnType.state.action")]
    public sealed class ReturnTypeStateAction : JsObject
    {
    }

    /// <summary>Interface for a class AnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationSettingsModel")]
    public sealed class AnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the delay in milliseconds to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specifies the duration in milliseconds that the animation takes to open or close the dialog.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation name that should be applied on open and close the dialog.</summary>
        public Property<FusionKanbanDialogEffect> Effect => Property<FusionKanbanDialogEffect>(optional: true);
    }

    /// <summary>Provides information about a BeforeClose event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeCloseEventArgs")]
    public sealed class BeforeCloseEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns whether the dialog, is closed by "close icon", "overlayClick", "escape" and "user action".</summary>
        public Property<string> ClosedBy => Property<string>(optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Determines whether the event is triggered by interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets or sets a value indicating Whether to prevent focus from returning to the previously active element after dialog closure.</summary>
        public Property<bool> PreventFocus => Property<bool>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the value to override max-height value of dialog.</summary>
        public Property<string> MaxHeight => Property<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);
    }

    /// <summary>Interface for a class ButtonProps.</summary>
    [Mirrors("@syncfusion/ej2-popups", "ButtonPropsModel")]
    public sealed class ButtonPropsModel : JsObject
    {
        /// <summary>Specifies the button component properties to render the dialog buttons.</summary>
        public ButtonModel ButtonModel => LiveObject<ButtonModel>(optional: true);

        /// <summary>Specifies the flat appearance of the dialog buttons.</summary>
        public Property<bool> IsFlat => Property<bool>(optional: true);

        /// <summary>Specify the type of the button.</summary>
        public Property<string> Type => Property<string>(optional: true);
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

    /// <summary>The HTMLFormElement interface represents a element in the DOM.</summary>
    [Mirrors("lib.dom", "HTMLFormElement")]
    public sealed class HTMLFormElement : JsObject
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

    /// <summary>The HTMLInputElement interface provides special properties and methods for manipulating the options, layout, and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLInputElement")]
    public sealed class HTMLInputElement : JsObject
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

    /// <summary>Draggable Module provides support to enable draggable functionality in Dom Elements.</summary>
    [Mirrors("@syncfusion/ej2-base", "Draggable")]
    public sealed class Draggable : JsObject
    {
        /// <summary>Defines the child element selector which will prevent dragging of element.</summary>
        public Property<string> Abort => Property<string>();

        /// <summary>Defines the child element selector which will prevent dragging of element.</summary>
        public Property<IReadOnlyList<string>> AbortList => Property<IReadOnlyList<string>>(name: "abort");

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Defines the axis to limit the draggable element drag path.The possible axis path values are x - Allows drag movement in horizontal direction only.</summary>
        public Property<FusionKanbanDragDirection> Axis => Property<FusionKanbanDragDirection>();

        /// <summary>If clone set to true, drag operations are performed in duplicate element of the draggable element.</summary>
        public Property<bool> Clone => Property<bool>();

        /// <summary>Defines the distance between the cursor and the draggable element.</summary>
        public PositionModel CursorAt => LiveObject<PositionModel>();

        /// <summary>Bind property changes immediately to components.</summary>
        public void DataBind() => Method();

        /// <summary>To remove the instance from the element.</summary>
        public void Destroy() => Method();

        /// <summary>Defines the minimum distance draggable element to be moved to trigger the drag operation.</summary>
        public Property<double> Distance => Property<double>();

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public Property<string> DragArea => Property<string>();

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public HTMLElement DragAreaElement => LiveObject<HTMLElement>(name: "dragArea");

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Defines the child element selector which will act as drag handle.</summary>
        public Property<string> Handle => Property<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Defines the dragArea is scrollable or not.</summary>
        public Property<bool> IsDragScroll => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
        public void OnPropertyChanged(TypedSource<DraggableModel> newProp, TypedSource<DraggableModel> oldProp) => Method([(Arg<DraggableModel>)newProp, (Arg<DraggableModel>)oldProp]);

        /// <summary>Defines the scope value to group sets of draggable and droppable items.</summary>
        public Property<string> Scope => Property<string>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public ReadOnly<HTMLElement> DragAreaElementSource => ReadOnly<HTMLElement>(name: "dragArea");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionKanbanCollisionType> X => Property<FusionKanbanCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionKanbanCollisionType> Y => Property<FusionKanbanCollisionType>(name: "Y", optional: true);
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
        public Property<FusionKanbanActionSettingsEffect> Name => Property<FusionKanbanActionSettingsEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
    }

    /// <summary>Interface for Failure event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class NodeAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeAnimationSettingsModel")]
    public sealed class NodeAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation that applies on collapsing the nodes.</summary>
        public ActionSettingsModel Collapse => LiveObject<ActionSettingsModel>(optional: true);

        /// <summary>Specifies the animation that applies on expanding the nodes.</summary>
        public ActionSettingsModel Expand => LiveObject<ActionSettingsModel>(optional: true);
    }

    /// <summary>Interface for DataBound event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DataBoundEventArgs")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Return the TreeView data.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>Interface for DataSourceChanged event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgsObject : JsObject
    {
        /// <summary>Return the action which triggers the event.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Return the updated TreeView data.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>Interface for DrawNode event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DrawNodeEventArgs")]
    public sealed class DrawNodeEventArgs : JsObject
    {
        /// <summary>Return the current rendering node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the current rendering node text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class FieldsSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "FieldsSettingsModel")]
    public sealed class FieldsSettingsModel : JsObject
    {
        /// <summary>Binds the field settings for child nodes or mapping field for nested nodes objects that contain array of JSON objects.</summary>
        public Property<string> Child => Property<string>(optional: true);

        /// <summary>Binds the field settings for child nodes or mapping field for nested nodes objects that contain array of JSON objects.</summary>
        public WriteOnly<FusionKanbanFieldsSettingsModel<TRow>> ChildObject<TRow>() => WriteOnly<FusionKanbanFieldsSettingsModel<TRow>>(name: "child", optional: true);

        /// <summary>Specifies the array of JavaScript objects or instance of DataManager to populate the nodes.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the mapping field for expand state of the TreeView node.</summary>
        public Property<string> Expanded => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for hasChildren to check whether a node has child nodes or not.</summary>
        public Property<string> HasChildren => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for htmlAttributes to be added to the TreeView node.</summary>
        public Property<string> HtmlAttributes => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for icon class of each TreeView node that will be added before the text.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the ID field mapped in dataSource.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for image URL of each TreeView node where image will be added before the text.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Specifies the field for checked state of the TreeView node.</summary>
        public Property<string> IsChecked => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for navigateUrl to be added as hyper-link of the TreeView node.</summary>
        public Property<string> NavigateUrl => Property<string>(optional: true);

        /// <summary>Specifies the parent ID field mapped in dataSource.</summary>
        public Property<string> ParentID => Property<string>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query/) that will execute along with data processing.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true, nullable: true);

        /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
        public Property<string> Selectable => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for selected state of the TreeView node.</summary>
        public Property<string> Selected => Property<string>(optional: true);

        /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
        public Property<string> TableName => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for text displayed as TreeView node's display text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the TreeView node.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>Interface for NodeKeyPress event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeKeyPressEventArgs")]
    public sealed class NodeKeyPressEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the actual event.</summary>
        public KeyboardEventArgs EventValue => LiveObject<KeyboardEventArgs>(name: "event");

        /// <summary>Return the current active TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for NodeCheck event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeCheckEventArgs")]
    public sealed class NodeCheckEventArgs : JsObject
    {
        /// <summary>Return the name of action like check or un-check.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the currently checked node as JSON object from data source.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the currently checked TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for NodeClick event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeClickEventArgs")]
    public sealed class NodeClickEventArgs : JsObject
    {
        /// <summary>Return the actual event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Return the current clicked TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the actual event.</summary>
        public ReadOnly<MouseEvent> EventValueSource => ReadOnly<MouseEvent>(name: "event");
    }

    /// <summary>Interface for NodeExpand event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeExpandEventArgs")]
    public sealed class NodeExpandEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the expanded/collapsed TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for DragAndDrop event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DragAndDropEventArgs")]
    public sealed class DragAndDropEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the cloned element.</summary>
        public HTMLElement ClonedNode => LiveObject<HTMLElement>();

        /// <summary>Return the currently dragged TreeView node.</summary>
        public HTMLLIElement DraggedNode => LiveObject<HTMLLIElement>();

        /// <summary>Return the dragged element's source parent.</summary>
        public ElementObject DraggedParentNode => LiveObject<ElementObject>();

        /// <summary>Returns the dragged/dropped element's target index position.</summary>
        public Property<int> DropIndex => Property<int>();

        /// <summary>Return the cloned element's drop status icon while dragging.</summary>
        public Property<string> DropIndicator => Property<string>();

        /// <summary>Returns the dragged/dropped element's target level.</summary>
        public Property<double> DropLevel => Property<double>();

        /// <summary>Return the dragged element's destination parent.</summary>
        public ElementObject DropTarget => LiveObject<ElementObject>();

        /// <summary>Return the dropped TreeView node.</summary>
        public HTMLLIElement DroppedNode => LiveObject<HTMLLIElement>();

        /// <summary>Denotes the cloned element's drop position relative to the dropped node while dragging.</summary>
        public Property<string> Position => Property<string>();

        /// <summary>Return boolean value for preventing auto-expanding of parent node.</summary>
        public Property<bool> PreventTargetExpand => Property<bool>(optional: true);

        /// <summary>Return the target element from which drag starts/end.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Return the cloned element.</summary>
        public ReadOnly<HTMLElement> ClonedNodeSource => ReadOnly<HTMLElement>(name: "clonedNode");

        /// <summary>Return the dragged element's source parent.</summary>
        public ReadOnly<ElementObject> DraggedParentNodeSource => ReadOnly<ElementObject>(name: "draggedParentNode");

        /// <summary>Return the dragged element's destination parent.</summary>
        public ReadOnly<ElementObject> DropTargetSource => ReadOnly<ElementObject>(name: "dropTarget");

        /// <summary>Return the target element from which drag starts/end.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for NodeEdit event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeEditEventArgs")]
    public sealed class NodeEditEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets or sets the inner HTML of TreeView node while editing.</summary>
        public Property<string> InnerHtml => Property<string>();

        /// <summary>Return the current TreeView node new text.</summary>
        public Property<string> NewText => Property<string>();

        /// <summary>Return the current TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the current TreeView node old text.</summary>
        public Property<string> OldText => Property<string>();
    }

    /// <summary>Interface for NodeSelect event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeSelectEventArgs")]
    public sealed class NodeSelectEventArgs : JsObject
    {
        /// <summary>Return the name of action like select or un-select.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the currently selected TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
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

        /// <summary>It is used to specify the current event object.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationModel")]
    public sealed class AnimationModelObject : JsObject
    {
        /// <summary>Animation settings to be applied on the Tooltip, when it is closed.</summary>
        public TooltipAnimationSettings Close => LiveObject<TooltipAnimationSettings>(optional: true);

        /// <summary>Animation settings to be applied on the Tooltip, while it is being shown over the target.</summary>
        public TooltipAnimationSettings Open => LiveObject<TooltipAnimationSettings>(optional: true);
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Interface for a class Button.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ButtonModel")]
    public sealed class ButtonModel : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Triggers once the component rendering is completed.</summary>
        public Event<EventObject> Created => Event<EventObject>();

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionKanbanIconPosition> IconPosition => Property<FusionKanbanIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Position.</summary>
    [Mirrors("@syncfusion/ej2-base", "PositionModel")]
    public sealed class PositionModel : JsObject
    {
        /// <summary>Specifies the left position of cursor in draggable.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the left position of cursor in draggable.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Draggable.</summary>
    [Mirrors("@syncfusion/ej2-base", "DraggableModel")]
    public sealed class DraggableModel : JsObject
    {
        /// <summary>Defines the child element selector which will prevent dragging of element.</summary>
        public Property<string> Abort => Property<string>(optional: true);

        /// <summary>Defines the child element selector which will prevent dragging of element.</summary>
        public Property<IReadOnlyList<string>> AbortList => Property<IReadOnlyList<string>>(name: "abort", optional: true);

        /// <summary>Defines the axis to limit the draggable element drag path.The possible axis path values are x - Allows drag movement in horizontal direction only.</summary>
        public Property<FusionKanbanDragDirection> Axis => Property<FusionKanbanDragDirection>(optional: true);

        /// <summary>If clone set to true, drag operations are performed in duplicate element of the draggable element.</summary>
        public Property<bool> Clone => Property<bool>(optional: true);

        /// <summary>Defines the distance between the cursor and the draggable element.</summary>
        public PositionModel CursorAt => LiveObject<PositionModel>(optional: true);

        /// <summary>Defines the minimum distance draggable element to be moved to trigger the drag operation.</summary>
        public Property<double> Distance => Property<double>(optional: true);

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public Property<string> DragArea => Property<string>(optional: true);

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public HTMLElement DragAreaElement => LiveObject<HTMLElement>(name: "dragArea", optional: true);

        /// <summary>Defines the child element selector which will act as drag handle.</summary>
        public Property<string> Handle => Property<string>(optional: true);

        /// <summary>Defines the dragArea is scrollable or not.</summary>
        public Property<bool> IsDragScroll => Property<bool>(optional: true);

        /// <summary>Defines the scope value to group sets of draggable and droppable items.</summary>
        public Property<string> Scope => Property<string>(optional: true);

        /// <summary>Defines the parent element in which draggable element movement will be restricted.</summary>
        public ReadOnly<HTMLElement?> DragAreaElementSource => ReadOnly<HTMLElement?>(name: "dragArea", optional: true);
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
        public Property<FusionKanbanActionSettingsEffect> Name => Property<FusionKanbanActionSettingsEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }

    /// <summary>Interface for a class ActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ActionSettingsModel")]
    public sealed class ActionSettingsModel : JsObject
    {
        /// <summary>Specifies the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation timing function.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the type of animation.</summary>
        public Property<FusionKanbanActionSettingsEffect> Effect => Property<FusionKanbanActionSettingsEffect>(optional: true);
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

    /// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
    public sealed class TooltipAnimationSettings : JsObject
    {
        /// <summary>It is used to denote the delay value in milliseconds and indicating the waiting time before animation begins.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>It is used to denote the duration of the animation that is completed per animation cycle.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>It is used to apply the Animation effect on the Tooltip, during open and close actions.</summary>
        public Property<FusionKanbanTooltipAnimationSettingsEffect> Effect => Property<FusionKanbanTooltipAnimationSettingsEffect>(optional: true);
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }
}

/// <summary>Provides information about a ActionBegin, ActionComplete, ActionFailure event.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-kanban", "ActionEventArgs")]
public sealed class FusionKanbanActionEventArgs<TRow>
{
    /// <summary>Returns the appropriate added data based on the action.</summary>
    [JsonPropertyName("addedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? AddedRecords { get; init; }

    /// <summary>Defines the cancel option for the action taking place.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>Returns the appropriate changed data based on the action.</summary>
    [JsonPropertyName("changedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? ChangedRecords { get; init; }

    /// <summary>Returns the appropriate deleted data based on the action.</summary>
    [JsonPropertyName("deletedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DeletedRecords { get; init; }

    /// <summary>Specifies name of the event.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Returns the request type of the current action.</summary>
    [JsonPropertyName("requestType")]
    public required string RequestType { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionKanbanDateFormatOptions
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

/// <summary>A value EJ2 takes or answers as DialogDimension, built in C#.</summary>
[Mirrors("@syncfusion/ej2-popups", "DialogDimension")]
public sealed class FusionKanbanDialogDimension
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>Interface for a class FieldsSettings.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-navigations", "FieldsSettingsModel")]
public sealed class FusionKanbanFieldsSettingsModel<TRow>
{
    /// <summary>Specifies the array of JavaScript objects or instance of DataManager to populate the nodes.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Specifies the mapping field for expand state of the TreeView node.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Expanded { get; init; }

    /// <summary>Specifies the mapping field for hasChildren to check whether a node has child nodes or not.</summary>
    [JsonPropertyName("hasChildren")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HasChildren { get; init; }

    /// <summary>Specifies the mapping field for htmlAttributes to be added to the TreeView node.</summary>
    [JsonPropertyName("htmlAttributes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HtmlAttributes { get; init; }

    /// <summary>Specifies the mapping field for icon class of each TreeView node that will be added before the text.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the ID field mapped in dataSource.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the mapping field for image URL of each TreeView node where image will be added before the text.</summary>
    [JsonPropertyName("imageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }

    /// <summary>Specifies the field for checked state of the TreeView node.</summary>
    [JsonPropertyName("isChecked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IsChecked { get; init; }

    /// <summary>Specifies the mapping field for navigateUrl to be added as hyper-link of the TreeView node.</summary>
    [JsonPropertyName("navigateUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NavigateUrl { get; init; }

    /// <summary>Specifies the parent ID field mapped in dataSource.</summary>
    [JsonPropertyName("parentID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentID { get; init; }

    /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
    [JsonPropertyName("selectable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selectable { get; init; }

    /// <summary>Specifies the mapping field for selected state of the TreeView node.</summary>
    [JsonPropertyName("selected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selected { get; init; }

    /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
    [JsonPropertyName("tableName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TableName { get; init; }

    /// <summary>Specifies the mapping field for text displayed as TreeView node's display text.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the TreeView node.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionKanbanNumberFormatOptions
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

/// <summary>Interface for a class Position.</summary>
[Mirrors("@syncfusion/ej2-base", "PositionModel")]
public sealed class FusionKanbanPositionModel
{
    /// <summary>Specifies the left position of cursor in draggable.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Specifies the left position of cursor in draggable.</summary>
    [JsonPropertyName("top")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Top { get; init; }
}

/// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
[Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
public sealed class FusionKanbanTooltipAnimationSettings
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
    public FusionKanbanTooltipAnimationSettingsEffect? Effect { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanActionOnScrollType>))]
public enum FusionKanbanActionOnScrollType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanActionSettingsEffect>))]
public enum FusionKanbanActionSettingsEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanCollisionType>))]
public enum FusionKanbanCollisionType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanConstraintType>))]
public enum FusionKanbanConstraintType
{
    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Swimlane.</summary>
    [JsonStringEnumMemberName("Swimlane")]
    Swimlane,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanCurrentAction>))]
public enum FusionKanbanCurrentAction
{
    /// <summary>EJ2's Add.</summary>
    [JsonStringEnumMemberName("Add")]
    Add,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanDialogEffect>))]
public enum FusionKanbanDialogEffect
{
    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's FadeZoom.</summary>
    [JsonStringEnumMemberName("FadeZoom")]
    FadeZoom,

    /// <summary>EJ2's FlipLeftDown.</summary>
    [JsonStringEnumMemberName("FlipLeftDown")]
    FlipLeftDown,

    /// <summary>EJ2's FlipLeftUp.</summary>
    [JsonStringEnumMemberName("FlipLeftUp")]
    FlipLeftUp,

    /// <summary>EJ2's FlipRightDown.</summary>
    [JsonStringEnumMemberName("FlipRightDown")]
    FlipRightDown,

    /// <summary>EJ2's FlipRightUp.</summary>
    [JsonStringEnumMemberName("FlipRightUp")]
    FlipRightUp,

    /// <summary>EJ2's FlipXDown.</summary>
    [JsonStringEnumMemberName("FlipXDown")]
    FlipXDown,

    /// <summary>EJ2's FlipXUp.</summary>
    [JsonStringEnumMemberName("FlipXUp")]
    FlipXUp,

    /// <summary>EJ2's FlipYLeft.</summary>
    [JsonStringEnumMemberName("FlipYLeft")]
    FlipYLeft,

    /// <summary>EJ2's FlipYRight.</summary>
    [JsonStringEnumMemberName("FlipYRight")]
    FlipYRight,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottom.</summary>
    [JsonStringEnumMemberName("SlideBottom")]
    SlideBottom,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideTop.</summary>
    [JsonStringEnumMemberName("SlideTop")]
    SlideTop,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanDialogFieldType>))]
public enum FusionKanbanDialogFieldType
{
    /// <summary>EJ2's DropDown.</summary>
    [JsonStringEnumMemberName("DropDown")]
    DropDown,

    /// <summary>EJ2's Numeric.</summary>
    [JsonStringEnumMemberName("Numeric")]
    Numeric,

    /// <summary>EJ2's TextArea.</summary>
    [JsonStringEnumMemberName("TextArea")]
    TextArea,

    /// <summary>EJ2's TextBox.</summary>
    [JsonStringEnumMemberName("TextBox")]
    TextBox,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanDragDirection>))]
public enum FusionKanbanDragDirection
{
    /// <summary>EJ2's x.</summary>
    [JsonStringEnumMemberName("x")]
    X,

    /// <summary>EJ2's y.</summary>
    [JsonStringEnumMemberName("y")]
    Y,
}

/// <summary>ErrorOption values.</summary>
public enum FusionKanbanErrorOption
{
    /// <summary>EJ2's 1.</summary>
    Label = 1,

    /// <summary>EJ2's 0.</summary>
    Message = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanExpandOnSettings>))]
public enum FusionKanbanExpandOnSettings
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

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanIconPosition>))]
public enum FusionKanbanIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanPosition>))]
public enum FusionKanbanPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanResizeHandles>))]
public enum FusionKanbanResizeHandles
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's East.</summary>
    [JsonStringEnumMemberName("East")]
    East,

    /// <summary>EJ2's North.</summary>
    [JsonStringEnumMemberName("North")]
    North,

    /// <summary>EJ2's NorthEast.</summary>
    [JsonStringEnumMemberName("NorthEast")]
    NorthEast,

    /// <summary>EJ2's NorthWest.</summary>
    [JsonStringEnumMemberName("NorthWest")]
    NorthWest,

    /// <summary>EJ2's South.</summary>
    [JsonStringEnumMemberName("South")]
    South,

    /// <summary>EJ2's SouthEast.</summary>
    [JsonStringEnumMemberName("SouthEast")]
    SouthEast,

    /// <summary>EJ2's SouthWest.</summary>
    [JsonStringEnumMemberName("SouthWest")]
    SouthWest,

    /// <summary>EJ2's West.</summary>
    [JsonStringEnumMemberName("West")]
    West,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanSelectionType>))]
public enum FusionKanbanSelectionType
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanSortDirection>))]
public enum FusionKanbanSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanSortOrder>))]
public enum FusionKanbanSortOrder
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanSortOrderBy>))]
public enum FusionKanbanSortOrderBy
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's DataSourceOrder.</summary>
    [JsonStringEnumMemberName("DataSourceOrder")]
    DataSourceOrder,

    /// <summary>EJ2's Index.</summary>
    [JsonStringEnumMemberName("Index")]
    Index,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanTargetType>))]
public enum FusionKanbanTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanTipPointerPosition>))]
public enum FusionKanbanTipPointerPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionKanbanTooltipAnimationSettingsEffect>))]
public enum FusionKanbanTooltipAnimationSettingsEffect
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
