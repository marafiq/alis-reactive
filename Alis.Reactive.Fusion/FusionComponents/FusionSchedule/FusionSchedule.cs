using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A schedule: EJ2's Schedule, a calendar of events in day, week, month and other views.
/// </summary>
[Mirrors("@syncfusion/ej2-schedule", "Schedule")]
public sealed class FusionSchedule : FusionComponent
{
    /// <summary>Triggers on beginning of every scheduler action.</summary>
    public Event<ActionEventArgs> ActionBegin => Event<ActionEventArgs>();

    /// <summary>Triggers on successful completion of the scheduler actions.</summary>
    public Event<ActionEventArgs> ActionComplete => Event<ActionEventArgs>();

    /// <summary>Triggers when a scheduler action gets failed or interrupted and an error information will be returned.</summary>
    public Event<ActionEventArgs> ActionFailure => Event<ActionEventArgs>();

    /// <summary>Mirrors EJ2's activeCellsData.</summary>
    public CellClickEventArgs ActiveCellsData => LiveObject<CellClickEventArgs>();

    /// <summary>Mirrors EJ2's activeEventData.</summary>
    public EventClickArgs ActiveEventData => LiveObject<EventClickArgs>();

    /// <summary>Mirrors EJ2's activeEventTemplates.</summary>
    public Property<IReadOnlyList<string>> ActiveEventTemplates => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's activeView.</summary>
    public IRenderer ActiveView => LiveObject<IRenderer>();

    /// <summary>Mirrors EJ2's activeViewOptions.</summary>
    public ViewsData ActiveViewOptions => LiveObject<ViewsData>();

    /// <summary>Mirrors EJ2's adaptiveGroupIndex.</summary>
    public Property<int> AdaptiveGroupIndex => Property<int>();

    /// <summary>Adds the newly created event into the Schedule dataSource.</summary>
    public void AddEvent<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Adds the newly created event into the Schedule dataSource.</summary>
    public void AddEvent<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>Sets the number of days to be displayed by default in Agenda View and in case of virtual scrolling, the number of days will be fetched on each scroll-end based on this count.</summary>
    public Property<int> AgendaDaysCount => Property<int>();

    /// <summary>Mirrors EJ2's agendaModule.</summary>
    public Agenda AgendaModule => LiveObject<Agenda>();

    /// <summary>Enables clipboard functionality for appointments, allowing them to be copied using keyboard shortcuts and pasted onto the Scheduler.</summary>
    public Property<bool> AllowClipboard => Property<bool>();

    /// <summary>When set to true, allows the appointments to move over the time slots.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>This property helps user to add/edit the event in inline.</summary>
    public Property<bool> AllowInline => Property<bool>();

    /// <summary>When set to true, allows the keyboard interaction to take place on Schedule.</summary>
    public Property<bool> AllowKeyboardInteraction => Property<bool>();

    /// <summary>This property helps user to allow/prevent the selection of multiple cells.</summary>
    public Property<bool> AllowMultiCellSelection => Property<bool>();

    /// <summary>This property helps to drag the multiple selected events.</summary>
    public Property<bool> AllowMultiDrag => Property<bool>();

    /// <summary>This property helps user to allow/prevent the selection of multiple days(rows).</summary>
    public Property<bool> AllowMultiRowSelection => Property<bool>();

    /// <summary>Specifies whether overlapping appointments are allowed within the same time slot in the Scheduler.</summary>
    public Property<bool> AllowOverlap => Property<bool>();

    /// <summary>When set to true, allows the resizing of appointments.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>Defines whether to enable date navigations via swipe in touch devices or not.</summary>
    public Property<bool> AllowSwiping => Property<bool>();

    /// <summary>Triggers once when pasting an event on the scheduler.</summary>
    public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

    /// <summary>Triggers when the print event is called.</summary>
    public Event<BeforePrintEventArgs> BeforePrint => Event<BeforePrintEventArgs>();

    /// <summary>It allows the Scheduler to display in other calendar modes.</summary>
    public Property<FusionScheduleCalendarType> CalendarMode => Property<FusionScheduleCalendarType>();

    /// <summary>Mirrors EJ2's calendarUtil.</summary>
    public CalendarUtilObject CalendarUtil => LiveObject<CalendarUtilObject>();

    /// <summary>Triggers when the scheduler cells are single clicked or on single tap on the same cells in mobile devices.</summary>
    public Event<CellClickEventArgs> CellClick => Event<CellClickEventArgs>();

    /// <summary>Triggers when the scheduler cells are double clicked.</summary>
    public Event<CellClickEventArgs> CellDoubleClick => Event<CellClickEventArgs>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
    public WriteOnly<string> CellHeaderTemplate => WriteOnly<string>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
    public Callback<CellHeaderTemplateArgs, string> CellHeaderTemplateCallback => Callback<CellHeaderTemplateArgs, string>(name: "cellHeaderTemplate");

    /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
    public WriteOnly<string> CellTemplate => WriteOnly<string>();

    /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
    public Callback<CellTemplateArgs, string> CellTemplateCallback => Callback<CellTemplateArgs, string>(name: "cellTemplate");

    /// <summary>Current View could be change based on the provided parameters.</summary>
    public void ChangeCurrentView(Arg<FusionScheduleView> viewName, Arg<int> viewIndex) => Method([viewName, viewIndex]);

    /// <summary>Current View could be change based on the provided parameters.</summary>
    public void ChangeCurrentView(Arg<FusionScheduleView> viewName) => Method([viewName]);

    /// <summary>To manually close the event editor window.</summary>
    public void CloseEditor() => Method();

    /// <summary>To manually close the overlap validation Alert.</summary>
    public void CloseOverlapAlert() => Method();

    /// <summary>To manually close the quick info popup.</summary>
    public void CloseQuickInfoPopup() => Method();

    /// <summary>Closes the tooltip.</summary>
    public void CloseTooltip() => Method();

    /// <summary>This method allows to collapse the resource that available on the scheduler.</summary>
    public void CollapseResource(Arg<double> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>This method allows to collapse the resource that available on the scheduler.</summary>
    public void CollapseResource(Arg<string> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Mirrors EJ2's crudModule.</summary>
    public Crud CrudModule => LiveObject<Crud>();

    /// <summary>It is used to customize the Schedule which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Schedule element.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>Mirrors EJ2's currentAction.</summary>
    public Property<FusionScheduleCurrentAction> CurrentAction => Property<FusionScheduleCurrentAction>();

    /// <summary>Mirrors EJ2's currentTimezoneDate.</summary>
    public Property<DateTime> CurrentTimezoneDate => Property<DateTime>();

    /// <summary>To set the active view on scheduler, the currentView property can be used and it usually accepts either of the following available view options.</summary>
    public Property<FusionScheduleView> CurrentView => Property<FusionScheduleView>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers before the data binds to the scheduler.</summary>
    public Event<ReturnType> DataBinding => Event<ReturnType>();

    /// <summary>Triggers once the event data is bound to the scheduler.</summary>
    public Event<ReturnType> DataBound => Event<ReturnType>();

    /// <summary>Mirrors EJ2's dataModule.</summary>
    public Data DataModule => LiveObject<Data>();

    /// <summary>By default, Schedule follows the date-format as per the default culture assigned to it.</summary>
    public Property<string?> DateFormat => Property<string?>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
    public WriteOnly<string> DateHeaderTemplate => WriteOnly<string>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
    public Callback<DateHeaderTemplateArgs, string> DateHeaderTemplateCallback => Callback<DateHeaderTemplateArgs, string>(name: "dateHeaderTemplate");

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
    public WriteOnly<string> DateRangeTemplate => WriteOnly<string>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
    public Callback<DateRangeTemplateArgs, string> DateRangeTemplateCallback => Callback<DateRangeTemplateArgs, string>(name: "dateRangeTemplate");

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the day header cells.</summary>
    public WriteOnly<string> DayHeaderTemplate => WriteOnly<string>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the day header cells.</summary>
    public Callback<DayHeaderTemplateArgs, string> DayHeaderTemplateCallback => Callback<DayHeaderTemplateArgs, string>(name: "dayHeaderTemplate");

    /// <summary>Mirrors EJ2's dayModule.</summary>
    public Day DayModule => LiveObject<Day>();

    /// <summary>Deletes the events based on the provided ID or event collection in the argument list.</summary>
    public void DeleteEvent(Arg<double> id, Arg<FusionScheduleCurrentAction> currentAction) => Method([id, currentAction]);

    /// <summary>Deletes the events based on the provided ID or event collection in the argument list.</summary>
    public void DeleteEvent(Arg<string> id, Arg<FusionScheduleCurrentAction> currentAction) => Method([id, currentAction]);

    /// <summary>Deletes the events based on the provided ID or event collection in the argument list.</summary>
    public void DeleteEvent(Arg<double> id) => Method([id]);

    /// <summary>Deletes the events based on the provided ID or event collection in the argument list.</summary>
    public void DeleteEvent(Arg<string> id) => Method([id]);

    /// <summary>Destroys the Schedule component.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the scheduler component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Triggers when an appointment is being in a dragged state.</summary>
    public Event<DragEventArgs> Drag => Event<DragEventArgs>();

    /// <summary>Mirrors EJ2's dragAndDropModule.</summary>
    public DragAndDrop DragAndDropModule => LiveObject<DragAndDrop>();

    /// <summary>Triggers when an appointment is started to drag.</summary>
    public Event<DragEventArgs> DragStart => Event<DragEventArgs>();

    /// <summary>Triggers when the dragging of appointment is stopped.</summary>
    public Event<DragEventArgs> DragStop => Event<DragEventArgs>();

    /// <summary>The template option to render the customized footer of the editor window.</summary>
    public WriteOnly<string> EditorFooterTemplate => WriteOnly<string>();

    /// <summary>The template option to render the customized footer of the editor window.</summary>
    public Callback<EditorFooterTemplateArgs, string> EditorFooterTemplateCallback => Callback<EditorFooterTemplateArgs, string>(name: "editorFooterTemplate");

    /// <summary>The template option to render the customized header of the editor window.</summary>
    public WriteOnly<string> EditorHeaderTemplate => WriteOnly<string>();

    /// <summary>The template option to render the customized header of the editor window.</summary>
    public Callback<EditorHeaderTemplateArgs, string> EditorHeaderTemplateCallback => Callback<EditorHeaderTemplateArgs, string>(name: "editorHeaderTemplate");

    /// <summary>The template option to render the customized editor window.</summary>
    public WriteOnly<string> EditorTemplate => WriteOnly<string>();

    /// <summary>The template option to render the customized editor window.</summary>
    public Callback<EditorTemplateArgs, string> EditorTemplateCallback => Callback<EditorTemplateArgs, string>(name: "editorTemplate");

    /// <summary>Mirrors EJ2's editorTitles.</summary>
    public EventFieldsMapping EditorTitles => LiveObject<EventFieldsMapping>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>When set to true, the header view navigations are listed under the popup and if we enable resource grouping, the compact view will be enabled.</summary>
    public Property<bool> EnableAdaptiveUI => Property<bool>();

    /// <summary>When set to true, If valid, the scroll on the all day row is activated when the all day row height reaches the max height when the all day row is expanded.</summary>
    public Property<bool> EnableAllDayScroll => Property<bool>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Schedule component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>The recurrence validation will be done by default.</summary>
    public Property<bool> EnableRecurrenceValidation => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>It is used to specify the end hour, at which the Schedule ends.</summary>
    public Property<string> EndHour => Property<string>();

    /// <summary>Mirrors EJ2's eventBase.</summary>
    public EventBaseObject EventBase => LiveObject<EventBaseObject>();

    /// <summary>Triggers when the events are single clicked or on single tapping the events on the mobile devices.</summary>
    public Event<EventClickArgs> EventClick => Event<EventClickArgs>();

    /// <summary>Triggers when the events are double clicked or on double tapping the events on the desktop devices.</summary>
    public Event<EventClickArgs> EventDoubleClick => Event<EventClickArgs>();

    /// <summary>It enables the external drag and drop support for appointments on scheduler, to be able to move them out of the scheduler layout.</summary>
    public Property<string?> EventDragArea => Property<string?>();

    /// <summary>Mirrors EJ2's eventFields.</summary>
    public EventFieldsMapping EventFields => LiveObject<EventFieldsMapping>();

    /// <summary>Triggers before each of the event getting rendered on the scheduler user interface.</summary>
    public Event<EventRenderedArgs> EventRendered => Event<EventRenderedArgs>();

    /// <summary>Complete set of settings related to Schedule events to bind it to local or remote dataSource, map applicable database fields and other validation to be carried out on the available fields.</summary>
    public EventSettingsModel EventSettings => LiveObject<EventSettingsModel>(nullable: true);

    /// <summary>Mirrors EJ2's eventTooltip.</summary>
    public EventTooltipObject EventTooltip => LiveObject<EventTooltipObject>();

    /// <summary>Mirrors EJ2's eventWindow.</summary>
    public EventWindowObject EventWindow => LiveObject<EventWindowObject>();

    /// <summary>Triggers before the Excel export process begins.</summary>
    public Event<ExcelExportEventArgs> ExcelExport => Event<ExcelExportEventArgs>();

    /// <summary>Mirrors EJ2's excelExportModule.</summary>
    public ExcelExportObject ExcelExportModule => LiveObject<ExcelExportObject>();

    /// <summary>This method allows to expand the resource that available on the scheduler.</summary>
    public void ExpandResource(Arg<double> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>This method allows to expand the resource that available on the scheduler.</summary>
    public void ExpandResource(Arg<string> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Allows the Scheduler events data to be exported as an Excel file either in .xlsx or .csv file formats.</summary>
    public void ExportToExcel(Arg<FusionScheduleExportOptions> excelExportOptions) => Method([excelExportOptions]);

    /// <summary>Allows the Scheduler events data to be exported as an Excel file either in .xlsx or .csv file formats.</summary>
    public void ExportToExcel() => Method();

    /// <summary>Exports the Scheduler events to a calendar (.ics) file.</summary>
    public void ExportToICalendar(Arg<string> fileName) => Method([fileName]);

    /// <summary>Exports the Scheduler events to a calendar (.ics) file.</summary>
    public void ExportToICalendar() => Method();

    /// <summary>This option allows the user to set the first day of a week on Schedule.</summary>
    public Property<double> FirstDayOfWeek => Property<double>();

    /// <summary>This property helps render the year view customized months.</summary>
    public Property<double> FirstMonthOfYear => Property<double>();

    /// <summary>Retrieves the entire collection of block events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetBlockEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> includeOccurrences) => Method<IReadOnlyList<TRow>>([startDate, endDate, includeOccurrences]);

    /// <summary>Retrieves the entire collection of block events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetBlockEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

    /// <summary>Retrieves the entire collection of block events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetBlockEvents<TRow>(Arg<DateTime> startDate) => Method<IReadOnlyList<TRow>>([startDate]);

    /// <summary>Retrieves the entire collection of block events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetBlockEvents<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Retrieves the start and end time information of the specific cell element.</summary>
    public MethodResult<FusionScheduleCellClickEventArgs> GetCellDetails(TypedSource<ElementObject> tdCol) => Method<FusionScheduleCellClickEventArgs>([(Arg<ElementObject>)tdCol]);

    /// <summary>Retrieves the dates that lies on active view of Schedule.</summary>
    public MethodResult<IReadOnlyList<DateTime>> GetCurrentViewDates() => Method<IReadOnlyList<DateTime>>();

    /// <summary>Retrieves the events that lies on the current date range of the active view of Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetCurrentViewEvents<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Return the current view Index.</summary>
    public MethodResult<int> GetCurrentViewIndex() => Method<int>();

    /// <summary>Retrieves a formatted string representing the date range of the given date collection.</summary>
    public MethodResult<string> GetDateRangeText(Arg<IReadOnlyList<DateTime>> dates) => Method<string>([dates]);

    /// <summary>Get deleted occurrences from given recurrence series.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<double> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

    /// <summary>Get deleted occurrences from given recurrence series.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<string> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

    /// <summary>To retrieve the appointment object from element.</summary>
    public MethodResult<TRow?> GetEventDetails<TRow>(TypedSource<ElementObject> element) => Method<TRow?>([(Arg<ElementObject>)element]);

    /// <summary>Mirrors EJ2's getEventTemplateName.</summary>
    public MethodResult<string> GetEventTemplateName(Arg<int> resIndex) => Method<string>([resIndex]);

    /// <summary>Retrieves the entire collection of events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> includeOccurrences) => Method<IReadOnlyList<TRow>>([startDate, endDate, includeOccurrences]);

    /// <summary>Retrieves the entire collection of events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

    /// <summary>Retrieves the entire collection of events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetEvents<TRow>(Arg<DateTime> startDate) => Method<IReadOnlyList<TRow>>([startDate]);

    /// <summary>Retrieves the entire collection of events bound to the Schedule.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetEvents<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Select the resources to the based on id.</summary>
    public MethodResult<int> GetIndexFromResourceId(Arg<double> id, Arg<string> name) => Method<int>([id, name]);

    /// <summary>Select the resources to the based on id.</summary>
    public MethodResult<int> GetIndexFromResourceId(Arg<string> id, Arg<string> name) => Method<int>([id, name]);

    /// <summary>Select the resources to the based on id.</summary>
    public MethodResult<int> GetIndexFromResourceId(Arg<double> id) => Method<int>([id]);

    /// <summary>Select the resources to the based on id.</summary>
    public MethodResult<int> GetIndexFromResourceId(Arg<string> id) => Method<int>([id]);

    /// <summary>Retrieves the occurrences of a single recurrence event based on the provided parent ID.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<double> eventID) => Method<IReadOnlyList<TRow>>([eventID]);

    /// <summary>Retrieves the occurrences of a single recurrence event based on the provided parent ID.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<string> eventID) => Method<IReadOnlyList<TRow>>([eventID]);

    /// <summary>Retrieves all the occurrences that lies between the specific start and end time range.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByRange<TRow>(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<IReadOnlyList<TRow>>([startTime, endTime]);

    /// <summary>To get the resource collection.</summary>
    public MethodResult<IReadOnlyList<FusionScheduleResourcesModel<TRow>>> GetResourceCollections<TRow>() => Method<IReadOnlyList<FusionScheduleResourcesModel<TRow>>>();

    /// <summary>Retrieves the resource details based on the provided resource index.</summary>
    public ResourceDetails GetResourcesByIndex(Arg<int> index) => ReturnedObject<ResourceDetails>([index]);

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Retrieves the selected cell elements.</summary>
    public LiveObjects<ElementObject> GetSelectedElements() => ReturnedObjects<ElementObject>();

    /// <summary>Retrieves an array of dates based on the specified date collection direction.</summary>
    public MethodResult<IReadOnlyList<DateTime>> GetViewDates(Arg<FusionScheduleNavigationDirection> type) => Method<IReadOnlyList<DateTime>>([type]);

    /// <summary>Retrieves an array of dates based on the specified date collection direction.</summary>
    public MethodResult<IReadOnlyList<DateTime>> GetViewDates() => Method<IReadOnlyList<DateTime>>();

    /// <summary>Mirrors EJ2's globalize.</summary>
    public Internationalization Globalize => LiveObject<Internationalization>();

    /// <summary>Allows defining the group related settings of multiple resources.</summary>
    public GroupModel Group => LiveObject<GroupModel>();

    /// <summary>Template option to customize the header indent bar.</summary>
    public WriteOnly<string> HeaderIndentTemplate => WriteOnly<string>();

    /// <summary>Template option to customize the header indent bar.</summary>
    public Callback<HeaderIndentTemplateArgs, string> HeaderIndentTemplateCallback => Callback<HeaderIndentTemplateArgs, string>(name: "headerIndentTemplate");

    /// <summary>Mirrors EJ2's headerModule.</summary>
    public HeaderRenderer HeaderModule => LiveObject<HeaderRenderer>();

    /// <summary>Allows defining the collection of custom header rows to display the year, month, week, date and hour label as an individual row on the timeline view of the scheduler.</summary>
    public LiveObjects<HeaderRowsModel> HeaderRows => LiveObjects<HeaderRowsModel>();

    /// <summary>Sets the height of the Schedule component, accepting both string and number values.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Sets the height of the Schedule component, accepting both string and number values.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>The days which does not has even a single event to display will be hidden from the UI of Agenda View by default.</summary>
    public Property<bool> HideEmptyAgendaDays => Property<bool>();

    /// <summary>When the spinner is shown manually using showSpinner method, it can be hidden using this hideSpinner method.</summary>
    public void HideSpinner() => Method();

    /// <summary>Triggers when the scheduler elements are hovered.</summary>
    public Event<HoverEventArgs> Hover => Event<HoverEventArgs>();

    /// <summary>Mirrors EJ2's iCalendarExportModule.</summary>
    public ICalendarExport ICalendarExportModule => LiveObject<ICalendarExport>();

    /// <summary>Mirrors EJ2's iCalendarImportModule.</summary>
    public ICalendarImport ICalendarImportModule => LiveObject<ICalendarImport>();

    /// <summary>Imports the events from an .ics file downloaded from any of the calendars like Google or Outlook into the Scheduler.</summary>
    public void ImportICalendar(Arg<string> fileContent) => Method([fileContent]);

    /// <summary>Mirrors EJ2's inlineModule.</summary>
    public InlineEdit InlineModule => LiveObject<InlineEdit>();

    /// <summary>Mirrors EJ2's internalTimeFormat.</summary>
    public Property<string> InternalTimeFormat => Property<string>();

    /// <summary>Mirrors EJ2's isAdaptive.</summary>
    public Property<bool> IsAdaptive => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isPrinting.</summary>
    public Property<bool> IsPrinting => Property<bool>();

    /// <summary>To check whether the given time range slots are available for event creation or already occupied by other events.</summary>
    public MethodResult<bool> IsSlotAvailable(Arg<DateTime> startTime, Arg<DateTime> endTime, Arg<int> groupIndex) => Method<bool>([startTime, endTime, groupIndex]);

    /// <summary>To check whether the given time range slots are available for event creation or already occupied by other events.</summary>
    public MethodResult<bool> IsSlotAvailable(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<bool>([startTime, endTime]);

    /// <summary>To check whether the given time range slots are available for event creation or already occupied by other events.</summary>
    public MethodResult<bool> IsSlotAvailable(Arg<DateTime> startTime) => Method<bool>([startTime]);

    /// <summary>Mirrors EJ2's keyboardInteractionModule.</summary>
    public KeyboardInteraction KeyboardInteractionModule => LiveObject<KeyboardInteraction>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>To define the maximum date on the Schedule, maxDate property can be defined.</summary>
    public Property<DateTime> MaxDate => Property<DateTime>();

    /// <summary>To define the minimum date on the Schedule, minDate property can be defined.</summary>
    public Property<DateTime> MinDate => Property<DateTime>();

    /// <summary>Mirrors EJ2's monthAgendaModule.</summary>
    public MonthAgenda MonthAgendaModule => LiveObject<MonthAgenda>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month header cells.</summary>
    public WriteOnly<string> MonthHeaderTemplate => WriteOnly<string>();

    /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month header cells.</summary>
    public Callback<MonthHeaderTemplateArgs, string> MonthHeaderTemplateCallback => Callback<MonthHeaderTemplateArgs, string>(name: "monthHeaderTemplate");

    /// <summary>Mirrors EJ2's monthModule.</summary>
    public Month MonthModule => LiveObject<Month>();

    /// <summary>This option allows the user to set the number of months count to be displayed on the Schedule.</summary>
    public Property<int> MonthsCount => Property<int>();

    /// <summary>Triggers when the more events indicator are clicked.</summary>
    public Event<MoreEventsClickArgs> MoreEventsClick => Event<MoreEventsClickArgs>();

    /// <summary>Triggers before the date or view navigation takes place on scheduler.</summary>
    public Event<NavigatingEventArgs> Navigating => Event<NavigatingEventArgs>();

    /// <summary>To manually open the event editor on specific time or on certain events.</summary>
    public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> action, Arg<bool> isEventData, Arg<double> repeatType) => Method([data, action, isEventData, repeatType]);

    /// <summary>To manually open the event editor on specific time or on certain events.</summary>
    public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> action, Arg<bool> isEventData) => Method([data, action, isEventData]);

    /// <summary>To manually open the event editor on specific time or on certain events.</summary>
    public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> action) => Method([data, action]);

    /// <summary>To manually open the overlap validation Alert.</summary>
    public void OpenOverlapAlert(TypedSource<PopupOpenEventArgs> args) => Method([(Arg<PopupOpenEventArgs>)args]);

    /// <summary>To manually open the quick info popup based on cell or event details.</summary>
    public void OpenQuickInfoPopup<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Specifies the number of additional rows or columns to render outside the visible area during virtual scrolling.</summary>
    public Property<int> OverscanCount => Property<int>();

    /// <summary>Method to create a paste event with clipboard data.</summary>
    public void Paste(TypedSource<HTEle> targetElement) => Method([(Arg<HTEle>)targetElement]);

    /// <summary>Triggers before any of the scheduler popups close on the page.</summary>
    public Event<PopupCloseEventArgs> PopupClose => Event<PopupCloseEventArgs>();

    /// <summary>Triggers before any of the scheduler popups opens on the page.</summary>
    public Event<PopupOpenEventArgs> PopupOpen => Event<PopupOpenEventArgs>();

    /// <summary>Indicates whether the editor window and quick dialog popups are created and rendered in the DOM by default.</summary>
    public Property<bool> PrerenderDialogs => Property<bool>();

    /// <summary>Method allows to print the scheduler.</summary>
    public void Print(TypedSource<ScheduleModel?> printOptions) => Method([(Arg<ScheduleModel?>)printOptions]);

    /// <summary>Method allows to print the scheduler.</summary>
    public void Print() => Method();

    /// <summary>Mirrors EJ2's printModule.</summary>
    public PrintObject PrintModule => LiveObject<PrintObject>();

    /// <summary>This property helps to show quick popup after multiple cell selection.</summary>
    public Property<bool> QuickInfoOnSelectionEnd => Property<bool>();

    /// <summary>The template option to customize the quick window.</summary>
    public QuickInfoTemplatesModel QuickInfoTemplates => LiveObject<QuickInfoTemplatesModel>(nullable: true);

    /// <summary>Mirrors EJ2's quickPopup.</summary>
    public QuickPopups QuickPopup => LiveObject<QuickPopups>();

    /// <summary>When set to true, makes the Schedule to render in a read only mode.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the event dataSource.</summary>
    public void RefreshEvents(Arg<bool> isRemoteRefresh) => Method([isRemoteRefresh]);

    /// <summary>Refreshes the event dataSource.</summary>
    public void RefreshEvents() => Method();

    /// <summary>Refreshes the Schedule layout without re-render.</summary>
    public void RefreshLayout() => Method();

    /// <summary>Method to refresh the given Schedule templates.</summary>
    public void RefreshTemplates(Arg<string> templateName) => Method([templateName]);

    /// <summary>Method to refresh the given Schedule templates.</summary>
    public void RefreshTemplates() => Method();

    /// <summary>Removes the specified resource.</summary>
    public void RemoveResource(Arg<double> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Removes the specified resource.</summary>
    public void RemoveResource(Arg<IReadOnlyList<double>> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Removes the specified resource.</summary>
    public void RemoveResource(Arg<string> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Removes the specified resource.</summary>
    public void RemoveResource(Arg<IReadOnlyList<string>> resourceId, Arg<string> name) => Method([resourceId, name]);

    /// <summary>Triggers before each element of the schedule rendering on the page.</summary>
    public Event<RenderCellEventArgs> RenderCell => Event<RenderCellEventArgs>();

    /// <summary>Mirrors EJ2's renderModule.</summary>
    public Render RenderModule => LiveObject<Render>();

    /// <summary>Removes or resets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void ResetWorkHours(Arg<IReadOnlyList<DateTime>> dates, Arg<string> start, Arg<string> end, Arg<int> groupIndex) => Method([dates, start, end, groupIndex]);

    /// <summary>Removes or resets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void ResetWorkHours(Arg<IReadOnlyList<DateTime>> dates, Arg<string> start, Arg<string> end) => Method([dates, start, end]);

    /// <summary>Removes or resets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void ResetWorkHours(Arg<IReadOnlyList<DateTime>> dates, Arg<string> start) => Method([dates, start]);

    /// <summary>Removes or resets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void ResetWorkHours(Arg<IReadOnlyList<DateTime>> dates) => Method([dates]);

    /// <summary>Removes or resets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void ResetWorkHours() => Method();

    /// <summary>Mirrors EJ2's resizeModule.</summary>
    public Resize ResizeModule => LiveObject<Resize>();

    /// <summary>Triggers when an appointment is started to resize.</summary>
    public Event<ResizeEventArgs> ResizeStart => Event<ResizeEventArgs>();

    /// <summary>Triggers when the resizing of appointment is stopped.</summary>
    public Event<ResizeEventArgs> ResizeStop => Event<ResizeEventArgs>();

    /// <summary>Triggers when an appointment is being in a resizing action.</summary>
    public Event<ResizeEventArgs> Resizing => Event<ResizeEventArgs>();

    /// <summary>Mirrors EJ2's resourceBase.</summary>
    public ResourceBaseObject ResourceBase => LiveObject<ResourceBaseObject>();

    /// <summary>Mirrors EJ2's resourceCollection.</summary>
    public LiveObjects<ResourcesModel> ResourceCollection => LiveObjects<ResourcesModel>();

    /// <summary>Template option to customize the resource header bar.</summary>
    public WriteOnly<string> ResourceHeaderTemplate => WriteOnly<string>();

    /// <summary>Template option to customize the resource header bar.</summary>
    public Callback<ResourceHeaderTemplateArgs, string> ResourceHeaderTemplateCallback => Callback<ResourceHeaderTemplateArgs, string>(name: "resourceHeaderTemplate");

    /// <summary>Allows defining the collection of resources to be displayed on the Schedule.</summary>
    public LiveObjects<ResourcesModel> Resources => LiveObjects<ResourcesModel>();

    /// <summary>when set to true, allows the height of the work-cells to adjust automatically based on the number of appointments present in those time ranges.</summary>
    public Property<bool> RowAutoHeight => Property<bool>();

    /// <summary>Updates the changes made in the event object by passing it as an parameter into the dataSource.</summary>
    public void SaveEvent<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> currentAction) => Method([data, currentAction]);

    /// <summary>Updates the changes made in the event object by passing it as an parameter into the dataSource.</summary>
    public void SaveEvent<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<FusionScheduleCurrentAction> currentAction) => Method([data, currentAction]);

    /// <summary>Updates the changes made in the event object by passing it as an parameter into the dataSource.</summary>
    public void SaveEvent<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Updates the changes made in the event object by passing it as an parameter into the dataSource.</summary>
    public void SaveEvent<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>Mirrors EJ2's scheduleTouchModule.</summary>
    public ScheduleTouch ScheduleTouchModule => LiveObject<ScheduleTouch>();

    /// <summary>Mirrors EJ2's scrollLeft.</summary>
    public Property<double> ScrollLeft => Property<double>();

    /// <summary>Mirrors EJ2's scrollModule.</summary>
    public Scroll ScrollModule => LiveObject<Scroll>();

    /// <summary>Scrolls the Schedule content area to the specified time.</summary>
    public void ScrollTo(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate]);

    /// <summary>Scrolls the Schedule content area to the specified time.</summary>
    public void ScrollTo(Arg<string> hour) => Method([hour]);

    /// <summary>This method allows scroll to the position of the any resources that available on the scheduler.</summary>
    public void ScrollToResource(Arg<double> resourceId, Arg<string> groupName) => Method([resourceId, groupName]);

    /// <summary>This method allows scroll to the position of the any resources that available on the scheduler.</summary>
    public void ScrollToResource(Arg<string> resourceId, Arg<string> groupName) => Method([resourceId, groupName]);

    /// <summary>This method allows scroll to the position of the any resources that available on the scheduler.</summary>
    public void ScrollToResource(Arg<double> resourceId) => Method([resourceId]);

    /// <summary>This method allows scroll to the position of the any resources that available on the scheduler.</summary>
    public void ScrollToResource(Arg<string> resourceId) => Method([resourceId]);

    /// <summary>Mirrors EJ2's scrollTop.</summary>
    public Property<double> ScrollTop => Property<double>();

    /// <summary>Triggers when multiple cells or events are selected on the Scheduler.</summary>
    public Event<SelectEventArgs> Select => Event<SelectEventArgs>();

    /// <summary>Select the resource based on group index in mobile mode.</summary>
    public void SelectResourceByIndex(Arg<int> groupIndex) => Method([groupIndex]);

    /// <summary>To mark the active (current) date on the Schedule, selectedDate property can be defined.</summary>
    public Property<DateTime> SelectedDate => Property<DateTime>();

    /// <summary>Mirrors EJ2's selectedElements.</summary>
    public LiveObjects<ElementObject> SelectedElements => LiveObjects<ElementObject>();

    /// <summary>Set the recurrence editor instance from custom editor template.</summary>
    public void SetRecurrenceEditor(TypedSource<RecurrenceEditor> recurrenceEditor) => Method([(Arg<RecurrenceEditor>)recurrenceEditor]);

    /// <summary>To set the resource collection.</summary>
    public void SetResourceCollections<TRow>(Arg<IReadOnlyList<FusionScheduleResourcesModel<TRow>>> resourceCol, Arg<bool> isEventDataRefresh) => Method([resourceCol, isEventDataRefresh]);

    /// <summary>To set the resource collection.</summary>
    public void SetResourceCollections<TRow>(Arg<IReadOnlyList<FusionScheduleResourcesModel<TRow>>> resourceCol) => Method([resourceCol]);

    /// <summary>Sets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void SetWorkHours(Arg<IReadOnlyList<DateTime>> dates, Arg<string> start, Arg<string> end, Arg<int> groupIndex) => Method([dates, start, end, groupIndex]);

    /// <summary>Sets different working hours on the required working days by accepting the required start and end time as well as the date collection as its parameters.</summary>
    public void SetWorkHours(Arg<IReadOnlyList<DateTime>> dates, Arg<string> start, Arg<string> end) => Method([dates, start, end]);

    /// <summary>When set to false, hides the header bar of the Schedule from UI.</summary>
    public Property<bool> ShowHeaderBar => Property<bool>();

    /// <summary>When set to true, displays a quick popup with cell or event details on single clicking over the cells or on events.</summary>
    public Property<bool> ShowQuickInfo => Property<bool>();

    /// <summary>Allows to show the spinner on schedule at the required scenarios.</summary>
    public void ShowSpinner() => Method();

    /// <summary>When set to false, hides the current time indicator from the Schedule.</summary>
    public Property<bool> ShowTimeIndicator => Property<bool>();

    /// <summary>When set to true, displays the week number of the current view date range.</summary>
    public Property<bool> ShowWeekNumber => Property<bool>();

    /// <summary>When set to false, it hides the weekend days of a week from the Schedule.</summary>
    public Property<bool> ShowWeekend => Property<bool>();

    /// <summary>It is used to specify the starting hour, from which the Schedule starts to display.</summary>
    public Property<string> StartHour => Property<string>();

    /// <summary>By default, Schedule follows the time-format as per the default culture assigned to it.</summary>
    public Property<string?> TimeFormat => Property<string?>();

    /// <summary>Allows to set different time duration on Schedule along with the customized grid count.</summary>
    public TimeScaleModel TimeScale => LiveObject<TimeScaleModel>();

    /// <summary>Mirrors EJ2's timelineMonthModule.</summary>
    public TimelineMonth TimelineMonthModule => LiveObject<TimelineMonth>();

    /// <summary>Mirrors EJ2's timelineViewsModule.</summary>
    public TimelineViews TimelineViewsModule => LiveObject<TimelineViews>();

    /// <summary>Mirrors EJ2's timelineYearModule.</summary>
    public TimelineYear TimelineYearModule => LiveObject<TimelineYear>();

    /// <summary>Schedule will be assigned with specific timezone, so as to display the events in it accordingly.</summary>
    public Property<string?> Timezone => Property<string?>();

    /// <summary>Allows to define the collection of timezone items in the Schedule.</summary>
    public LiveObjects<TimezoneFields> TimezoneDataSource => LiveObjects<TimezoneFields>();

    /// <summary>To render the custom toolbar items, the toolbarItems property can be used.</summary>
    public LiveObjects<ToolbarItemModel> ToolbarItems => LiveObjects<ToolbarItemModel>();

    /// <summary>Triggers before the tooltip is rendered.</summary>
    public Event<TooltipOpenEventArgs> TooltipOpen => Event<TooltipOpenEventArgs>();

    /// <summary>Mirrors EJ2's tzModule.</summary>
    public TimezoneObject TzModule => LiveObject<TimezoneObject>();

    /// <summary>Mirrors EJ2's uiStateValues.</summary>
    public UIStateArgs UiStateValues => LiveObject<UIStateArgs>();

    /// <summary>Mirrors EJ2's viewCollections.</summary>
    public LiveObjects<ViewsData> ViewCollections => LiveObjects<ViewsData>();

    /// <summary>Mirrors EJ2's viewIndex.</summary>
    public Property<int> ViewIndex => Property<int>();

    /// <summary>This property holds the views collection and its configurations.</summary>
    public Property<IReadOnlyList<FusionScheduleView>> Views => Property<IReadOnlyList<FusionScheduleView>>();

    /// <summary>This property holds the views collection and its configurations.</summary>
    public LiveObjects<ViewsModel> ViewsObjects => LiveObjects<ViewsModel>(name: "views");

    /// <summary>Mirrors EJ2's virtualScrollModule.</summary>
    public VirtualScroll VirtualScrollModule => LiveObject<VirtualScroll>();

    /// <summary>Triggers when the scroll action is started.</summary>
    public Event<ScrollEventArgs> VirtualScrollStart => Event<ScrollEventArgs>();

    /// <summary>Triggers when the scroll action is stopped.</summary>
    public Event<ScrollEventArgs> VirtualScrollStop => Event<ScrollEventArgs>();

    /// <summary>Mirrors EJ2's weekModule.</summary>
    public Week WeekModule => LiveObject<Week>();

    /// <summary>It allows the Scheduler to display week numbers based on following available week options.</summary>
    public Property<FusionScheduleWeekRule> WeekRule => Property<FusionScheduleWeekRule>();

    /// <summary>Sets the width of the Schedule component, accepting both string and number values.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Sets the width of the Schedule component, accepting both string and number values.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's workCellAction.</summary>
    public WorkCellInteraction WorkCellAction => LiveObject<WorkCellInteraction>();

    /// <summary>It is used to set the working days on Schedule.</summary>
    public Property<IReadOnlyList<double>> WorkDays => Property<IReadOnlyList<double>>();

    /// <summary>The working hours should be highlighted on Schedule with different color shade and an additional option must be provided to highlight it or not.</summary>
    public WorkHoursModel WorkHours => LiveObject<WorkHoursModel>();

    /// <summary>Mirrors EJ2's workWeekModule.</summary>
    public WorkWeek WorkWeekModule => LiveObject<WorkWeek>();

    /// <summary>Mirrors EJ2's yearModule.</summary>
    public Year YearModule => LiveObject<Year>();

    /// <summary>Mirrors EJ2's activeEventData.</summary>
    public ReadOnly<EventClickArgs> ActiveEventDataSource => ReadOnly<EventClickArgs>(name: "activeEventData");

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

    /// <summary>An interface that holds options to control the actions of scheduler such as editing, navigation, and more.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ActionEventArgs")]
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>Gets addedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> AddedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the cancel option for the action taking place.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets changedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ChangedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Returns the appropriate data based on the action.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Returns the appropriate data based on the action.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the clicked resource row index.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Returns the toolbar items present in the Schedule header bar.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the request type of the current action.</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>An interface that holds options to control the cell click action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "CellClickEventArgs")]
    public sealed class CellClickEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public LiveObjects<HTEle> ElementElements => LiveObjects<HTEle>(name: "element", optional: true);

        /// <summary>Returns the end time of the cell.</summary>
        public Property<DateTime> EndTime => Property<DateTime>();

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the group index of the cell.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Returns true or false, based on whether the clicked cell is all-day or not.</summary>
        public Property<bool> IsAllDay => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the start time of the cell.</summary>
        public Property<DateTime> StartTime => Property<DateTime>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>An interface that holds options to control the event click action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventClickArgs")]
    public sealed class EventClickArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the date of the event.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public LiveObjects<HTEle> ElementElements => LiveObjects<HTEle>(name: "element");

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> EventValue<TRow>() => Property<TRow>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent OriginalEvent => LiveObject<MouseEvent>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<MouseEvent> OriginalEventSource => ReadOnly<MouseEvent>(name: "originalEvent");
    }

    /// <summary>What EJ2 passes or holds as IRenderer.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "IRenderer")]
    public sealed class IRenderer : JsObject
    {
        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> date) => Method<DateTime>([date], optional: true);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> selectedDate) => Method<IReadOnlyList<DateTime>>([workDays, selectedDate]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method(optional: true);

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate], optional: true);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate() => Method(optional: true);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate], optional: true);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour) => Method([hour], optional: true);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as ViewsData.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ViewsData")]
    public sealed class ViewsData : JsObject
    {
        /// <summary>Specifies whether overlapping appointments are allowed within the same time slot in the Scheduler.</summary>
        public Property<bool> AllowOverlap => Property<bool>(optional: true);

        /// <summary>It is used to allow or disallow the virtual scrolling functionality.</summary>
        public Property<bool> AllowVirtualScrolling => Property<bool>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public WriteOnly<string> CellHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public Callback<CellHeaderTemplateArgs, string> CellHeaderTemplateCallback => Callback<CellHeaderTemplateArgs, string>(name: "cellHeaderTemplate", optional: true);

        /// <summary>Mirrors EJ2's cellHeaderTemplateName.</summary>
        public Property<string> CellHeaderTemplateName => Property<string>(optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public WriteOnly<string> CellTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public Callback<CellTemplateArgs, string> CellTemplateCallback => Callback<CellTemplateArgs, string>(name: "cellTemplate", optional: true);

        /// <summary>Mirrors EJ2's cellTemplateName.</summary>
        public Property<string> CellTemplateName => Property<string>(optional: true);

        /// <summary>By default, Schedule follows the date-format as per the default culture assigned to it.</summary>
        public Property<string?> DateFormat => Property<string?>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public WriteOnly<string> DateHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public Callback<DateHeaderTemplateArgs, string> DateHeaderTemplateCallback => Callback<DateHeaderTemplateArgs, string>(name: "dateHeaderTemplate", optional: true);

        /// <summary>Mirrors EJ2's dateHeaderTemplateName.</summary>
        public Property<string> DateHeaderTemplateName => Property<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public WriteOnly<string> DateRangeTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public Callback<DateRangeTemplateArgs, string> DateRangeTemplateCallback => Callback<DateRangeTemplateArgs, string>(name: "dateRangeTemplate", optional: true);

        /// <summary>Mirrors EJ2's dateRangeTemplateName.</summary>
        public Property<string> DateRangeTemplateName => Property<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public WriteOnly<string> DayHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public Callback<DayHeaderTemplateArgs, string> DayHeaderTemplateCallback => Callback<DayHeaderTemplateArgs, string>(name: "dayHeaderTemplate", optional: true);

        /// <summary>Mirrors EJ2's dayHeaderTemplateName.</summary>
        public Property<string> DayHeaderTemplateName => Property<string>(optional: true);

        /// <summary>Specifies the starting week date at an initial rendering of month view.</summary>
        public Property<DateTime?> DisplayDate => Property<DateTime?>(optional: true);

        /// <summary>When the same view is customized with different intervals, this property allows the user to set different display name for those views.</summary>
        public Property<string?> DisplayName => Property<string?>(optional: true);

        /// <summary>Enables the lazy loading of events for scrolling actions only when the resources grouping property is enabled.</summary>
        public Property<bool> EnableLazyLoading => Property<bool>(optional: true);

        /// <summary>It is used to specify the end hour, at which the Schedule ends.</summary>
        public Property<string> EndHour => Property<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the event background.</summary>
        public WriteOnly<string> EventTemplate => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's eventTemplateName.</summary>
        public Property<string> EventTemplateName => Property<string>(optional: true);

        /// <summary>This option allows the user to set the first day of a week on Schedule.</summary>
        public Property<double> FirstDayOfWeek => Property<double>(optional: true);

        /// <summary>This property helps render the year view customized months.</summary>
        public Property<double> FirstMonthOfYear => Property<double>(optional: true);

        /// <summary>Allows to set different resource grouping options on all available schedule view modes.</summary>
        public GroupModel Group => LiveObject<GroupModel>(optional: true);

        /// <summary>The template option which is used to render the customized header indent cell on the schedule.</summary>
        public WriteOnly<string> HeaderIndentTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized header indent cell on the schedule.</summary>
        public Callback<HeaderIndentTemplateArgs, string> HeaderIndentTemplateCallback => Callback<HeaderIndentTemplateArgs, string>(name: "headerIndentTemplate", optional: true);

        /// <summary>Mirrors EJ2's headerIndentTemplateName.</summary>
        public Property<string> HeaderIndentTemplateName => Property<string>(optional: true);

        /// <summary>Allows defining the collection of custom header rows to display the year, month, week, date and hour label as an individual row on the timeline view of the scheduler.</summary>
        public LiveObjects<HeaderRowsModel> HeaderRows => LiveObjects<HeaderRowsModel>(optional: true);

        /// <summary>It accepts the number value denoting to include the number of days, weeks, workweeks or months on the defined view type.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>To denote whether the view name given on the option is active or not.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Specifies the maximum number of events to be displayed in a single row.</summary>
        public Property<double?> MaxEventsPerRow => Property<double?>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public WriteOnly<string> MonthHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public Callback<MonthHeaderTemplateArgs, string> MonthHeaderTemplateCallback => Callback<MonthHeaderTemplateArgs, string>(name: "monthHeaderTemplate", optional: true);

        /// <summary>Mirrors EJ2's monthHeaderTemplateName.</summary>
        public Property<string> MonthHeaderTemplateName => Property<string>(optional: true);

        /// <summary>This option allows the user to set the number of months count to be displayed on the Schedule.</summary>
        public Property<int> MonthsCount => Property<int>(optional: true);

        /// <summary>This property customizes the number of weeks that are shown in month view.</summary>
        public Property<double> NumberOfWeeks => Property<double>(optional: true);

        /// <summary>It accepts the schedule view name, based on which we can define with its related properties in a single object.</summary>
        public Property<FusionScheduleView?> Option => Property<FusionScheduleView?>(optional: true);

        /// <summary>It is used to specify the year view rendering orientation on the schedule.</summary>
        public Property<FusionScheduleOrientation> Orientation => Property<FusionScheduleOrientation>(optional: true);

        /// <summary>Specifies the number of additional rows or columns to render outside the visible area during virtual scrolling.</summary>
        public Property<int> OverscanCount => Property<int>(optional: true);

        /// <summary>When set to true, displays a quick popup with cell or event details on single clicking over the cells or on events.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>The template option which is used to render the customized header cells on the schedule.</summary>
        public WriteOnly<string> ResourceHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized header cells on the schedule.</summary>
        public Callback<ResourceHeaderTemplateArgs, string> ResourceHeaderTemplateCallback => Callback<ResourceHeaderTemplateArgs, string>(name: "resourceHeaderTemplate", optional: true);

        /// <summary>Mirrors EJ2's resourceHeaderTemplateName.</summary>
        public Property<string> ResourceHeaderTemplateName => Property<string>(optional: true);

        /// <summary>When set to true, displays the week number of the current view date range.</summary>
        public Property<bool> ShowWeekNumber => Property<bool>(optional: true);

        /// <summary>When set to false, it hides the weekend days of a week from the Schedule.</summary>
        public Property<bool> ShowWeekend => Property<bool>(optional: true);

        /// <summary>It is used to specify the starting hour, from which the Schedule starts to display.</summary>
        public Property<string> StartHour => Property<string>(optional: true);

        /// <summary>By default, Schedule follows the time-format as per the default culture assigned to it.</summary>
        public Property<string?> TimeFormat => Property<string?>(optional: true);

        /// <summary>Allows to set different timescale configuration on each applicable view modes such as day, week and work week.</summary>
        public TimeScaleModel TimeScale => LiveObject<TimeScaleModel>(optional: true);

        /// <summary>It is used to set the working days on schedule.</summary>
        public Property<IReadOnlyList<double>> WorkDays => Property<IReadOnlyList<double>>(optional: true);
    }

    /// <summary>agenda view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Agenda")]
    public sealed class Agenda : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's calculateResourceTableElement.</summary>
        public void CalculateResourceTableElement(TypedSource<ElementObject> tBody, Arg<double> noOfDays, Arg<DateTime> agendaDate, Arg<DateTime> agendaEnd) => Method([(Arg<ElementObject>)tBody, noOfDays, agendaDate, agendaEnd]);

        /// <summary>Mirrors EJ2's calculateResourceTableElement.</summary>
        public void CalculateResourceTableElement(TypedSource<ElementObject> tBody, Arg<double> noOfDays, Arg<DateTime> agendaDate) => Method([(Arg<ElementObject>)tBody, noOfDays, agendaDate]);

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createDateHeaderElement.</summary>
        public ElementObject CreateDateHeaderElement(Arg<DateTime> date, Arg<int> groupIndex) => ReturnedObject<ElementObject>([date, groupIndex]);

        /// <summary>Mirrors EJ2's createDateHeaderElement.</summary>
        public ElementObject CreateDateHeaderElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTableRowElement.</summary>
        public ElementObject CreateTableRowElement(Arg<DateTime> date, Arg<string> type) => ReturnedObject<ElementObject>([date, type]);

        /// <summary>Mirrors EJ2's dataSource.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's dayNavigationClick.</summary>
        public void DayNavigationClick(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> startDate) => Method<DateTime>([startDate]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartDateFromEndDate.</summary>
        public MethodResult<DateTime> GetStartDateFromEndDate(Arg<DateTime> endDate) => Method<DateTime>([endDate]);

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent(TypedSource<ElementObject> tBody, Arg<DateTime> agendaDate, Arg<DateTime> lastDate) => Method([(Arg<ElementObject>)tBody, agendaDate, lastDate]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderEmptyContent.</summary>
        public void RenderEmptyContent(TypedSource<ElementObject> tBody, Arg<DateTime> agendaDate, Arg<bool> hasNoEvents) => Method([(Arg<ElementObject>)tBody, agendaDate, hasNoEvents]);

        /// <summary>Mirrors EJ2's renderEmptyContent.</summary>
        public void RenderEmptyContent(TypedSource<ElementObject> tBody, Arg<DateTime> agendaDate) => Method([(Arg<ElementObject>)tBody, agendaDate]);

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout() => Method();

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's virtualScrollTop.</summary>
        public Property<double> VirtualScrollTop => Property<double>();

        /// <summary>Mirrors EJ2's wireEventActions.</summary>
        public void WireEventActions() => Method();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>An interface that holds the options of pasted events data.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "BeforePasteEventArgs")]
    public sealed class BeforePasteEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Returns the target element on which the cell is getting pasted.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> Element => LiveObjects<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the target element on which the cell is getting pasted.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>An interface that holds options for the before print event.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "BeforePrintEventArgs")]
    public sealed class BeforePrintEventArgs : JsObject
    {
        /// <summary>Indicates whether to cancel the print operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>The HTML element that will be printed.</summary>
        public HTEle PrintElement => LiveObject<HTEle>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The HTML element that will be printed.</summary>
        public ReadOnly<HTEle?> PrintElementSource => ReadOnly<HTEle?>(name: "printElement", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CalendarUtil.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "CalendarUtil")]
    public sealed class CalendarUtilObject : JsObject
    {
        /// <summary>Mirrors EJ2's addYears.</summary>
        public void AddYears(Arg<DateTime> date, Arg<double> interval, Arg<int> month) => Method([date, interval, month]);

        /// <summary>Mirrors EJ2's checkMonth.</summary>
        public MethodResult<bool> CheckMonth(Arg<DateTime> date, Arg<IReadOnlyList<double>> months) => Method<bool>([date, months]);

        /// <summary>Mirrors EJ2's compareMonth.</summary>
        public MethodResult<bool> CompareMonth(Arg<DateTime> date1, Arg<DateTime> date2) => Method<bool>([date1, date2]);

        /// <summary>Mirrors EJ2's firstDateOfMonth.</summary>
        public MethodResult<DateTime> FirstDateOfMonth(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<double> GetDate(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getExpectedDays.</summary>
        public MethodResult<IReadOnlyList<double>> GetExpectedDays(Arg<DateTime> date, Arg<IReadOnlyList<double>> days) => Method<IReadOnlyList<double>>([date, days]);

        /// <summary>Mirrors EJ2's getFullYear.</summary>
        public MethodResult<double> GetFullYear(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getLeapYearDaysCount.</summary>
        public MethodResult<int> GetLeapYearDaysCount() => Method<int>();

        /// <summary>Mirrors EJ2's getMonth.</summary>
        public MethodResult<double> GetMonth(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getMonthDaysCount.</summary>
        public MethodResult<int> GetMonthDaysCount(Arg<DateTime> date) => Method<int>([date]);

        /// <summary>Mirrors EJ2's getMonthEndDate.</summary>
        public MethodResult<DateTime> GetMonthEndDate(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's getMonthStartDate.</summary>
        public MethodResult<DateTime> GetMonthStartDate(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's getYearDaysCount.</summary>
        public MethodResult<int> GetYearDaysCount(Arg<DateTime> date, Arg<double> interval) => Method<int>([date, interval]);

        /// <summary>Mirrors EJ2's getYearLastDate.</summary>
        public MethodResult<DateTime> GetYearLastDate(Arg<DateTime> date, Arg<double> interval) => Method<DateTime>([date, interval]);

        /// <summary>Mirrors EJ2's isLastMonth.</summary>
        public MethodResult<bool> IsLastMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isLeapYear.</summary>
        public MethodResult<bool> IsLeapYear(Arg<int> year, Arg<double> interval) => Method<bool>([year, interval]);

        /// <summary>Mirrors EJ2's isMonthStart.</summary>
        public MethodResult<bool> IsMonthStart(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isSameMonth.</summary>
        public MethodResult<bool> IsSameMonth(Arg<DateTime> date1, Arg<DateTime> date2) => Method<bool>([date1, date2]);

        /// <summary>Mirrors EJ2's isSameYear.</summary>
        public MethodResult<bool> IsSameYear(Arg<DateTime> date1, Arg<DateTime> date2) => Method<bool>([date1, date2]);

        /// <summary>Mirrors EJ2's lastDateOfMonth.</summary>
        public MethodResult<DateTime> LastDateOfMonth(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's setDate.</summary>
        public void SetDate(Arg<DateTime> dateObj, Arg<double> date) => Method([dateObj, date]);

        /// <summary>Mirrors EJ2's setMonth.</summary>
        public void SetMonth(Arg<DateTime> date, Arg<double> interval, Arg<double> startDate) => Method([date, interval, startDate]);

        /// <summary>Mirrors EJ2's setValidDate.</summary>
        public void SetValidDate(Arg<DateTime> date1, Arg<double> interval, Arg<double> startDate, Arg<int> month, Arg<DateTime> date2) => Method([date1, interval, startDate, month, date2]);

        /// <summary>Mirrors EJ2's setValidDate.</summary>
        public void SetValidDate(Arg<DateTime> date1, Arg<double> interval, Arg<double> startDate, Arg<int> month) => Method([date1, interval, startDate, month]);

        /// <summary>Mirrors EJ2's setValidDate.</summary>
        public void SetValidDate(Arg<DateTime> date1, Arg<double> interval, Arg<double> startDate) => Method([date1, interval, startDate]);
    }

    /// <summary>What EJ2 passes or holds as Schedule.cellHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.cellHeaderTemplate")]
    public sealed class CellHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.cellTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.cellTemplate")]
    public sealed class CellTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Schedule CRUD operations.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Crud")]
    public sealed class Crud : JsObject
    {
        /// <summary>Mirrors EJ2's crudObj.</summary>
        public CrudAction CrudObj => LiveObject<CrudAction>();

        /// <summary>Mirrors EJ2's dataManagerFailure.</summary>
        public void DataManagerFailure<TRow>(Arg<FusionScheduleReturnType<TRow>> e) => Method([e]);

        /// <summary>Mirrors EJ2's deleteEvent.</summary>
        public void DeleteEvent(Arg<double> eventData, Arg<FusionScheduleCurrentAction> action) => Method([eventData, action]);

        /// <summary>Mirrors EJ2's deleteEvent.</summary>
        public void DeleteEvent(Arg<string> eventData, Arg<FusionScheduleCurrentAction> action) => Method([eventData, action]);

        /// <summary>Mirrors EJ2's refreshDataManager.</summary>
        public void RefreshDataManager() => Method();

        /// <summary>Mirrors EJ2's refreshProcessedData.</summary>
        public void RefreshProcessedData(Arg<bool> isVirtualScrollAction) => Method([isVirtualScrollAction]);

        /// <summary>Mirrors EJ2's refreshProcessedData.</summary>
        public void RefreshProcessedData() => Method();
    }

    /// <summary>An enum that holds the options for success result.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ReturnType")]
    public sealed class ReturnType : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's count.</summary>
        public Property<int> Count => Property<int>();

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Result<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReturnTypeQuery Query => LiveObject<ReturnTypeQuery>();
    }

    /// <summary>data module is used to generate query and data source.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Data")]
    public sealed class Data : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Schedule.dateHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.dateHeaderTemplate")]
    public sealed class DateHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.dateRangeTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.dateRangeTemplate")]
    public sealed class DateRangeTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets currentView, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CurrentView => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.dayHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.dayHeaderTemplate")]
    public sealed class DayHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>day view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Day")]
    public sealed class Day : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's baseCssClass.</summary>
        public Property<string> BaseCssClass => Property<string>();

        /// <summary>Mirrors EJ2's changeCurrentTimePosition.</summary>
        public void ChangeCurrentTimePosition() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createAllDayRow.</summary>
        public void CreateAllDayRow<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> tdData) => Method([(Arg<ElementObject>)table, tdData]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> tdData, Arg<FusionScheduleTimeSlotData<TRow>> r, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([tdData, r, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTd.</summary>
        public ElementObject CreateTd<TRow>(Arg<FusionScheduleTdData<TRow>> td) => ReturnedObject<ElementObject>([td]);

        /// <summary>Mirrors EJ2's currentTimeIndicatorTimer.</summary>
        public Property<double> CurrentTimeIndicatorTimer => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentTdClass.</summary>
        public MethodResult<IReadOnlyList<string>> GetContentTdClass<TRow>(Arg<FusionScheduleTimeSlotData<TRow>> r) => Method<IReadOnlyList<string>>([r]);

        /// <summary>Mirrors EJ2's getCurrentTimeIndicatorIndex.</summary>
        public MethodResult<IReadOnlyList<int>> GetCurrentTimeIndicatorIndex() => Method<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour, Arg<string> workEndHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour, workEndHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getScrollableElement.</summary>
        public ElementObject GetScrollableElement() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>(TypedSource<CallbackFunction?> handler) => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>([(Arg<CallbackFunction?>)handler]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>() => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>();

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTopFromDateTime.</summary>
        public MethodResult<double> GetTopFromDateTime(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeCurrentTimeIndicatorElements.</summary>
        public void RemoveCurrentTimeIndicatorElements() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderContentTable.</summary>
        public void RenderContentTable(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderEvents.</summary>
        public void RenderEvents() => Method();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour) => Method([hour]);

        /// <summary>Mirrors EJ2's scrollToWorkHour.</summary>
        public void ScrollToWorkHour() => Method();

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> element, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)element, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as Schedule.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>An interface that holds options to control drag action on appointments.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "DragEventArgs")]
    public sealed class DragEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Allows to drag the events outside the currently rendered date range.</summary>
        public Property<bool> DragWithinRange => Property<bool>(optional: true);

        /// <summary>Returns the drag element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Returns the end time of the clone element.</summary>
        public Property<DateTime> EndTime => Property<DateTime>(optional: true);

        /// <summary>Returns the mouse event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Defines the selectors to cancel the drop on selector target.</summary>
        public ReadOnly<string?> ExcludeSelectors => ReadOnly<string?>(optional: true);

        /// <summary>Returns the group index of the clone element.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Allows to define the interval in minutes for dragging the appointments.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the date range navigation action while dragging.</summary>
        public NavigateOptions Navigation => LiveObject<NavigateOptions>(optional: true);

        /// <summary>Allows to define the scroll related actions while dragging to the edges of scheduler.</summary>
        public ScrollOptions Scroll => LiveObject<ScrollOptions>(optional: true);

        /// <summary>Returns the start time of the clone element.</summary>
        public Property<DateTime> StartTime => Property<DateTime>(optional: true);

        /// <summary>Returns the target element on which the event is dropped.</summary>
        public HTEle Target => LiveObject<HTEle>(optional: true);

        /// <summary>Returns the drag element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Returns the mouse event.</summary>
        public ReadOnly<MouseEvent> EventValueSource => ReadOnly<MouseEvent>(name: "event");

        /// <summary>Returns the target element on which the event is dropped.</summary>
        public ReadOnly<HTEle?> TargetSource => ReadOnly<HTEle?>(name: "target", optional: true);
    }

    /// <summary>Schedule events drag actions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "DragAndDrop")]
    public sealed class DragAndDrop : JsObject
    {
        /// <summary>Mirrors EJ2's actionClass.</summary>
        public void ActionClass(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's actionObj.</summary>
        public ActionBaseArgs ActionObj => LiveObject<ActionBaseArgs>();

        /// <summary>Mirrors EJ2's autoScroll.</summary>
        public void AutoScroll() => Method();

        /// <summary>Mirrors EJ2's autoScrollValidation.</summary>
        public MethodResult<bool> AutoScrollValidation() => Method<bool>();

        /// <summary>Mirrors EJ2's calculateIntervalTime.</summary>
        public MethodResult<DateTime> CalculateIntervalTime(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement(Arg<int> resIndex, Arg<string> innerText) => ReturnedObject<HTEle>([resIndex, innerText]);

        /// <summary>Mirrors EJ2's createCloneElement.</summary>
        public HTEle CreateCloneElement(TypedSource<HTEle> element) => ReturnedObject<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's daysVariation.</summary>
        public Property<double> DaysVariation => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getChangedData.</summary>
        public MethodResult<TRow?> GetChangedData<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getContentAreaDimension.</summary>
        public MethodResult<TRow?> GetContentAreaDimension<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex(Arg<int> index) => Method<int>([index]);

        /// <summary>Mirrors EJ2's getOriginalElement.</summary>
        public LiveObjects<HTEle> GetOriginalElement(TypedSource<HTEle> element) => ReturnedObjects<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's getSelectedData.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetSelectedData<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's monthEvent.</summary>
        public MonthEvent MonthEvent => LiveObject<MonthEvent>();

        /// <summary>Mirrors EJ2's navigationWrapper.</summary>
        public void NavigationWrapper() => Method();

        /// <summary>Mirrors EJ2's removeCloneElement.</summary>
        public void RemoveCloneElement() => Method();

        /// <summary>Mirrors EJ2's removeCloneElementClasses.</summary>
        public void RemoveCloneElementClasses() => Method();

        /// <summary>Mirrors EJ2's removeDragResizeClones.</summary>
        public void RemoveDragResizeClones() => Method();

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's resizeEdges.</summary>
        public ResizeEdges ResizeEdges => LiveObject<ResizeEdges>();

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<DragEventArgs> eventArgs, Arg<bool> isMultiSelect) => Method([(Arg<DragEventArgs>)eventArgs, isMultiSelect]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<ResizeEventArgs> eventArgs, Arg<bool> isMultiSelect) => Method([(Arg<ResizeEventArgs>)eventArgs, isMultiSelect]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<DragEventArgs> eventArgs) => Method([(Arg<DragEventArgs>)eventArgs]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<ResizeEventArgs> eventArgs) => Method([(Arg<ResizeEventArgs>)eventArgs]);

        /// <summary>Mirrors EJ2's scrollArgs.</summary>
        public ActionBaseArgs ScrollArgs => LiveObject<ActionBaseArgs>();

        /// <summary>Mirrors EJ2's scrollEdges.</summary>
        public ResizeEdges ScrollEdges => LiveObject<ResizeEdges>();

        /// <summary>Mirrors EJ2's setDragArea.</summary>
        public void SetDragArea() => Method();

        /// <summary>Mirrors EJ2's updateOriginalElement.</summary>
        public void UpdateOriginalElement(TypedSource<HTEle> cloneElement) => Method([(Arg<HTEle>)cloneElement]);

        /// <summary>Mirrors EJ2's updateTimePosition.</summary>
        public void UpdateTimePosition(Arg<DateTime> date) => Method([date]);

        /// <summary>Mirrors EJ2's verticalEvent.</summary>
        public VerticalEvent VerticalEvent => LiveObject<VerticalEvent>();

        /// <summary>Mirrors EJ2's wireDragEvent.</summary>
        public void WireDragEvent(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's yearEvent.</summary>
        public YearEvent YearEvent => LiveObject<YearEvent>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.editorFooterTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.editorFooterTemplate")]
    public sealed class EditorFooterTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets IsAllDay, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAllDay => Property<bool>(name: "IsAllDay");
    }

    /// <summary>What EJ2 passes or holds as Schedule.editorHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.editorHeaderTemplate")]
    public sealed class EditorHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets IsAllDay, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAllDay => Property<bool>(name: "IsAllDay");
    }

    /// <summary>What EJ2 passes or holds as Schedule.editorTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.editorTemplate")]
    public sealed class EditorTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as EventFieldsMapping.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventFieldsMapping")]
    public sealed class EventFieldsMapping : JsObject
    {
        /// <summary>Mirrors EJ2's description.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's endTime.</summary>
        public Property<string> EndTime => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's endTimezone.</summary>
        public Property<string> EndTimezone => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's followingID.</summary>
        public Property<string> FollowingID => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isAllDay.</summary>
        public Property<string> IsAllDay => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isBlock.</summary>
        public Property<string> IsBlock => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isReadonly.</summary>
        public Property<string> IsReadonly => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's location.</summary>
        public Property<string> Location => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's recurrenceException.</summary>
        public Property<string> RecurrenceException => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's recurrenceID.</summary>
        public Property<string> RecurrenceID => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's recurrenceRule.</summary>
        public Property<string> RecurrenceRule => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's startTime.</summary>
        public Property<string> StartTime => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's startTimezone.</summary>
        public Property<string> StartTimezone => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's subject.</summary>
        public Property<string> Subject => Property<string>(optional: true);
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

    /// <summary>EventBase for appointment rendering.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventBase")]
    public sealed class EventBaseObject : JsObject
    {
        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight, Arg<bool> isScrollUpdate) => Method([selector, eventHeight, eventGap, headerHeight, indHeight, isScrollUpdate]);

        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight) => Method([selector, eventHeight, eventGap, headerHeight, indHeight]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's allDayExpandScroll.</summary>
        public void AllDayExpandScroll(TypedSource<HTEle> dateHeader) => Method([(Arg<HTEle>)dateHeader]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index, Arg<string> alpha) => Method([(Arg<HTEle>)element, data, type, index, alpha]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index) => Method([(Arg<HTEle>)element, data, type, index]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type) => Method([(Arg<HTEle>)element, data, type]);

        /// <summary>Mirrors EJ2's createBlockAppointmentElement.</summary>
        public HTEle CreateBlockAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isResourceEventTemplate) => ReturnedObject<HTEle>([record, resIndex, isResourceEventTemplate]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type, Arg<int> index) => ReturnedObject<HTEle>([type, index]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type) => ReturnedObject<HTEle>([type]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's filterEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

        /// <summary>Mirrors EJ2's filterEventsByResource.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEventsByResource<TRow>(Arg<FusionScheduleTdData<TRow>> resourceTdData) => Method<IReadOnlyList<TRow>>([resourceTdData]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement(Arg<bool> isFocused) => Method([isFocused]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement() => Method();

        /// <summary>Mirrors EJ2's generateGuid.</summary>
        public MethodResult<string> GenerateGuid() => Method<string>();

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<double> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<string> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getEventByGuid.</summary>
        public MethodResult<TRow?> GetEventByGuid<TRow>(Arg<string> guid) => Method<TRow?>([guid]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<double> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<string> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventIDType.</summary>
        public MethodResult<string> GetEventIDType() => Method<string>();

        /// <summary>Mirrors EJ2's getFilterEventsList.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilterEventsList<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Predicate> query) => Method<IReadOnlyList<TRow>>([dataSource, (Arg<Predicate>)query]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<double> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<string> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByRange.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByRange<TRow>(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<IReadOnlyList<TRow>>([startTime, endTime]);

        /// <summary>Mirrors EJ2's getProcessedEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetProcessedEvents<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getRenderedDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderedDates(Arg<IReadOnlyList<DateTime>> dateRender) => Method<IReadOnlyList<DateTime>>([dateRender]);

        /// <summary>Mirrors EJ2's getSelectedAppointments.</summary>
        public LiveObjects<ElementObject> GetSelectedAppointments() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getSelectedEventElements.</summary>
        public LiveObjects<ElementObject> GetSelectedEventElements(TypedSource<ElementObject> target) => ReturnedObjects<ElementObject>([(Arg<ElementObject>)target]);

        /// <summary>Mirrors EJ2's getSelectedEvents.</summary>
        public EventClickArgs GetSelectedEvents() => ReturnedObject<EventClickArgs>();

        /// <summary>Mirrors EJ2's getSmallestMissingNumber.</summary>
        public MethodResult<double> GetSmallestMissingNumber(Arg<IReadOnlyList<double>> array) => Method<double>([array]);

        /// <summary>Mirrors EJ2's groupOrder.</summary>
        public Property<IReadOnlyList<string>> GroupOrder => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's removeSelectedAppointmentClass.</summary>
        public void RemoveSelectedAppointmentClass() => Method();

        /// <summary>Mirrors EJ2's setWrapperAttributes.</summary>
        public void SetWrapperAttributes(TypedSource<HTEle> appointmentWrapper, Arg<int> resIndex) => Method([(Arg<HTEle>)appointmentWrapper, resIndex]);

        /// <summary>Mirrors EJ2's slots.</summary>
        public Property<IReadOnlyList<double>> Slots => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's timezonePropertyChange.</summary>
        public void TimezonePropertyChange(Arg<string> oldTimezone) => Method([oldTimezone]);

        /// <summary>Mirrors EJ2's wireAppointmentEvents.</summary>
        public void WireAppointmentEvents(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);
    }

    /// <summary>An interface that holds options to control the events (appointments) rendering in Scheduler.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventRenderedArgs")]
    public sealed class EventRenderedArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Returns the event element which is currently being rendered on the UI.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the type of the event element which is currently being rendered on the Scheduler.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Returns the event element which is currently being rendered on the UI.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Interface for a class EventSettings.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventSettingsModel")]
    public sealed class EventSettingsModel : JsObject
    {
        /// <summary>When set to false the add action will be restricted.</summary>
        public Property<bool> AllowAdding => Property<bool>(optional: true);

        /// <summary>When set to false the delete action will be restricted.</summary>
        public Property<bool> AllowDeleting => Property<bool>(optional: true);

        /// <summary>When set to false the edit action will be restricted.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>With this property, the event data will be bound to Schedule.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>When set to true will edit the future events only instead of editing entire series.</summary>
        public Property<bool> EditFollowingEvents => Property<bool>(optional: true);

        /// <summary>This property enables the event to occupy the full height that remaining from the header and more indicator.</summary>
        public Property<bool> EnableIndicator => Property<bool>(optional: true);

        /// <summary>It enables the event to occupy the full height in timeline views and full width in vertical views, excluding the header of the cell.</summary>
        public Property<bool> EnableMaxHeight => Property<bool>(optional: true);

        /// <summary>When set to true will display the normal tooltip over the events with its subject, location, start and end time.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>Defines the collection of default event fields to be bind to the Schedule.</summary>
        public FieldModel Fields => LiveObject<FieldModel>(optional: true, nullable: true);

        /// <summary>This property ignores or include the Events element bottom white space.</summary>
        public Property<bool> IgnoreWhitespace => Property<bool>(optional: true);

        /// <summary>Gets or sets a value that determines whether the start date and end date filter conditions should be included in the query itself when requesting data from the server, or passed as query parameters in the API call.</summary>
        public Property<bool> IncludeFiltersInQuery => Property<bool>(optional: true);

        /// <summary>Sets a minimum duration for an event where the events are rendered for this minimum duration when the duration of the event is lesser than this value.</summary>
        public Property<double> MinimumEventDuration => Property<double>(optional: true);

        /// <summary>Defines the external [query](https://ej2.syncfusion.com/documentation/api/data/query.html) that will be executed along with the data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Defines the resource name, to decides the color of which particular resource level is to be applied on appointments, when grouping is enabled on scheduler.</summary>
        public Property<string?> ResourceColorField => Property<string?>(optional: true);

        /// <summary>Defines the option to render the spanned events (more than 24 hours) in either AllDayRow or TimeSlot.</summary>
        public Property<FusionScheduleSpannedEventPlacement> SpannedEventPlacement => Property<FusionScheduleSpannedEventPlacement>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the event background.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto tooltip.</summary>
        public WriteOnly<string> TooltipTemplate => WriteOnly<string>(optional: true);
    }

    /// <summary>Tooltip for Schedule.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventTooltip")]
    public sealed class EventTooltipObject : JsObject
    {
        /// <summary>Mirrors EJ2's close.</summary>
        public void Close() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
    }

    /// <summary>Event editor window.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "EventWindow")]
    public sealed class EventWindowObject : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy(Arg<bool> isIgnore) => Method([isIgnore]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's dialogClose.</summary>
        public void DialogClose(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

        /// <summary>Mirrors EJ2's dialogClose.</summary>
        public void DialogClose() => Method();

        /// <summary>Mirrors EJ2's dialogObject.</summary>
        public Dialog DialogObject => LiveObject<Dialog>();

        /// <summary>Mirrors EJ2's eventSave.</summary>
        public void EventSave(TypedSource<EventObject> @event, Arg<string> alert) => Method([(Arg<EventObject>)@event, alert]);

        /// <summary>Mirrors EJ2's eventSave.</summary>
        public void EventSave(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's getEventDataFromEditor.</summary>
        public MethodResult<TRow?> GetEventDataFromEditor<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getObjectFromFormData.</summary>
        public MethodResult<TRow?> GetObjectFromFormData<TRow>(Arg<string> className) => Method<TRow?>([className]);

        /// <summary>Mirrors EJ2's getRecurrenceEditorInstance.</summary>
        public RecurrenceEditor GetRecurrenceEditorInstance() => ReturnedObject<RecurrenceEditor>();

        /// <summary>Mirrors EJ2's openEditor.</summary>
        public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> type, Arg<bool> isEventData, Arg<double> repeatType) => Method([data, type, isEventData, repeatType]);

        /// <summary>Mirrors EJ2's openEditor.</summary>
        public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> type, Arg<bool> isEventData) => Method([data, type, isEventData]);

        /// <summary>Mirrors EJ2's openEditor.</summary>
        public void OpenEditor<TRow>(Arg<TRow> data, Arg<FusionScheduleCurrentAction> type) => Method([data, type]);

        /// <summary>Mirrors EJ2's refresh.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's refreshDateTimePicker.</summary>
        public void RefreshDateTimePicker(Arg<double> duration) => Method([duration]);

        /// <summary>Mirrors EJ2's refreshDateTimePicker.</summary>
        public void RefreshDateTimePicker() => Method();

        /// <summary>Mirrors EJ2's refreshRecurrenceEditor.</summary>
        public void RefreshRecurrenceEditor() => Method();

        /// <summary>Mirrors EJ2's renderEventWindow.</summary>
        public void RenderEventWindow() => Method();

        /// <summary>Mirrors EJ2's setDialogContent.</summary>
        public void SetDialogContent() => Method();

        /// <summary>Mirrors EJ2's setDialogFooter.</summary>
        public void SetDialogFooter() => Method();

        /// <summary>Mirrors EJ2's setDialogHeader.</summary>
        public void SetDialogHeader() => Method();

        /// <summary>Mirrors EJ2's setRecurrenceEditor.</summary>
        public void SetRecurrenceEditor(TypedSource<RecurrenceEditor> recurrenceEditor) => Method([(Arg<RecurrenceEditor>)recurrenceEditor]);

        /// <summary>Mirrors EJ2's updateMinMaxDateToEditor.</summary>
        public void UpdateMinMaxDateToEditor() => Method();
    }

    /// <summary>An interface that holds the properties for the before Excel expoprt event.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ExcelExportEventArgs")]
    public sealed class ExcelExportEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the export operation.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the Worksheets that will be exported.</summary>
        public Worksheets Worksheets => LiveObject<Worksheets>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Excel Export Module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ExcelExport")]
    public sealed class ExcelExportObject : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's initializeExcelExport.</summary>
        public void InitializeExcelExport(Arg<FusionScheduleExportOptions> excelExportOptions) => Method([excelExportOptions]);

        /// <summary>Mirrors EJ2's initializeExcelExport.</summary>
        public void InitializeExcelExport() => Method();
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

    /// <summary>An interface that holds the details of a resource.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ResourceDetails")]
    public sealed class ResourceDetails : JsObject
    {
        /// <summary>Returns the respective resource date.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Returns the resource model data such as the field mapping options used within it.</summary>
        public ResourcesModel Resource => LiveObject<ResourcesModel>();

        /// <summary>It returns the child level resources in compact mode.</summary>
        public LiveObjects<ResourceDetails> ResourceChild => LiveObjects<ResourceDetails>(optional: true);

        /// <summary>It returns the Id of current resource in compact mode.</summary>
        public Property<string> ResourceId => Property<string>(optional: true);

        /// <summary>It returns the Name of current resource in compact mode.</summary>
        public Property<string> ResourceName => Property<string>(optional: true);
    }

    /// <summary>Internationalization class provides support to parse and format the number and date object to the desired format.</summary>
    [Mirrors("@syncfusion/ej2-base", "Internationalization")]
    public sealed class Internationalization : JsObject
    {
        /// <summary>Mirrors EJ2's culture.</summary>
        public Property<string> Culture => Property<string>();

        /// <summary>Returns the formatted date string based on format options.</summary>
        public MethodResult<string> FormatDate(Arg<DateTime> value, Arg<FusionScheduleDateFormatOptions> option) => Method<string>([value, option]);

        /// <summary>Returns the formatted date string based on format options.</summary>
        public MethodResult<string> FormatDate(Arg<DateTime> value) => Method<string>([value]);

        /// <summary>Returns the formatted string based on format options.</summary>
        public MethodResult<string> FormatNumber(Arg<double> value, Arg<FusionScheduleNumberFormatOptions> option) => Method<string>([value, option]);

        /// <summary>Returns the formatted string based on format options.</summary>
        public MethodResult<string> FormatNumber(Arg<double> value) => Method<string>([value]);

        /// <summary>Returns the format function for given options.</summary>
        public void GetDateFormat(Arg<FusionScheduleDateFormatOptions> options) => Method([options]);

        /// <summary>Returns the format function for given options.</summary>
        public void GetDateFormat() => Method();

        /// <summary>Returns the parser function for given options.</summary>
        public void GetDateParser(Arg<FusionScheduleDateFormatOptions> options) => Method([options]);

        /// <summary>Returns the parser function for given options.</summary>
        public void GetDateParser() => Method();

        /// <summary>Returns the First Day of the Week.</summary>
        public MethodResult<double> GetFirstDayOfWeek() => Method<double>();

        /// <summary>Returns the format function for given options.</summary>
        public void GetNumberFormat(Arg<FusionScheduleNumberFormatOptions> options) => Method([options]);

        /// <summary>Returns the format function for given options.</summary>
        public void GetNumberFormat() => Method();

        /// <summary>Returns the parser function for given options.</summary>
        public void GetNumberParser(Arg<FusionScheduleNumberFormatOptions> options) => Method([options]);

        /// <summary>Returns the parser function for given options.</summary>
        public void GetNumberParser() => Method();

        /// <summary>Returns the date object for given date string and options.</summary>
        public MethodResult<DateTime> ParseDate(Arg<string> value, Arg<FusionScheduleDateFormatOptions> option) => Method<DateTime>([value, option]);

        /// <summary>Returns the date object for given date string and options.</summary>
        public MethodResult<DateTime> ParseDate(Arg<string> value) => Method<DateTime>([value]);

        /// <summary>Returns the number object from the given string value and options.</summary>
        public MethodResult<double> ParseNumber(Arg<string> value, Arg<FusionScheduleNumberFormatOptions> option) => Method<double>([value, option]);

        /// <summary>Returns the number object from the given string value and options.</summary>
        public MethodResult<double> ParseNumber(Arg<string> value) => Method<double>([value]);
    }

    /// <summary>Interface for a class Group.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "GroupModel")]
    public sealed class GroupModel : JsObject
    {
        /// <summary>Allows creation and editing of linked appointments assigned to multiple resources.</summary>
        public Property<bool> AllowGroupEdit => Property<bool>(optional: true);

        /// <summary>When set to true, groups the resources by date where each day renders all the resource names under it.</summary>
        public Property<bool> ByDate => Property<bool>(optional: true);

        /// <summary>Decides whether to allow the resource hierarchy to group by ID.</summary>
        public Property<bool> ByGroupID => Property<bool>(optional: true);

        /// <summary>Decides whether to display the resource grouping layout in normal or compact mode in mobile devices.</summary>
        public Property<bool> EnableCompactView => Property<bool>(optional: true);

        /// <summary>Template option to customize the tooltip that displays over the resource header bar.</summary>
        public WriteOnly<string> HeaderTooltipTemplate => WriteOnly<string>(optional: true);

        /// <summary>Decides whether to show/hide the non-working days.</summary>
        public Property<bool> HideNonWorkingDays => Property<bool>(optional: true);

        /// <summary>Accepts the collection of resource names assigned to each resources and allows the grouping order on schedule based on it.</summary>
        public Property<IReadOnlyList<string>> Resources => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Schedule.headerIndentTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.headerIndentTemplate")]
    public sealed class HeaderIndentTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Header module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "HeaderRenderer")]
    public sealed class HeaderRenderer : JsObject
    {
        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's getCalendarView.</summary>
        public MethodResult<FusionScheduleGetCalendarView> GetCalendarView() => Method<FusionScheduleGetCalendarView>();

        /// <summary>Mirrors EJ2's getHeaderElement.</summary>
        public HTEle GetHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getPopUpRelativeElement.</summary>
        public HTEle GetPopUpRelativeElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's hideHeaderPopup.</summary>
        public void HideHeaderPopup() => Method();

        /// <summary>Mirrors EJ2's previousNextIconHandler.</summary>
        public void PreviousNextIconHandler() => Method();

        /// <summary>Mirrors EJ2's refresh.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's setCalendarDate.</summary>
        public void SetCalendarDate(Arg<DateTime> date) => Method([date]);

        /// <summary>Mirrors EJ2's setCalendarMinMaxDate.</summary>
        public void SetCalendarMinMaxDate() => Method();

        /// <summary>Mirrors EJ2's setCalendarTimezone.</summary>
        public void SetCalendarTimezone() => Method();

        /// <summary>Mirrors EJ2's setCalendarView.</summary>
        public void SetCalendarView() => Method();

        /// <summary>Mirrors EJ2's setDayOfWeek.</summary>
        public void SetDayOfWeek(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's updateActiveView.</summary>
        public void UpdateActiveView() => Method();

        /// <summary>Mirrors EJ2's updateAddIcon.</summary>
        public void UpdateAddIcon() => Method();

        /// <summary>Mirrors EJ2's updateDateRange.</summary>
        public void UpdateDateRange(Arg<DateTime> date) => Method([date]);

        /// <summary>Mirrors EJ2's updateDateRange.</summary>
        public void UpdateDateRange() => Method();

        /// <summary>Mirrors EJ2's updateHeaderItems.</summary>
        public void UpdateHeaderItems(Arg<string> classType) => Method([classType]);

        /// <summary>Mirrors EJ2's updateItems.</summary>
        public void UpdateItems() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Interface for a class HeaderRows.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "HeaderRowsModel")]
    public sealed class HeaderRowsModel : JsObject
    {
        /// <summary>It defines the header row type, which accepts either of the following values.</summary>
        public Property<FusionScheduleHeaderRowType?> Option => Property<FusionScheduleHeaderRowType?>(optional: true);

        /// <summary>Template option to customize the individual header rows.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>An interface that holds options to control the hover action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "HoverEventArgs")]
    public sealed class HoverEventArgs : JsObject
    {
        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Returns the mouse event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Returns the mouse event.</summary>
        public ReadOnly<MouseEvent> EventValueSource => ReadOnly<MouseEvent>(name: "event");
    }

    /// <summary>ICalendar Export Module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ICalendarExport")]
    public sealed class ICalendarExport : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getCalendarString.</summary>
        public MethodResult<string> GetCalendarString(Arg<string> fileName) => Method<string>([fileName]);

        /// <summary>Mirrors EJ2's getCalendarString.</summary>
        public MethodResult<string> GetCalendarString() => Method<string>();
    }

    /// <summary>ICalendar Import Module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ICalendarImport")]
    public sealed class ICalendarImport : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's initializeCalendarImport.</summary>
        public void InitializeCalendarImport(Arg<string> fileContent) => Method([fileContent]);
    }

    /// <summary>Inline Edit interactions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "InlineEdit")]
    public sealed class InlineEdit : JsObject
    {
        /// <summary>Mirrors EJ2's createInlineAppointmentElement.</summary>
        public HTEle CreateInlineAppointmentElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's documentClick.</summary>
        public void DocumentClick(TypedSource<HTMLInputElement> target) => Method([(Arg<HTMLInputElement>)target]);

        /// <summary>Mirrors EJ2's getInlineElement.</summary>
        public HTMLInputElement GetInlineElement() => ReturnedObject<HTMLInputElement>(nullable: true);

        /// <summary>Mirrors EJ2's inlineCrudActions.</summary>
        public void InlineCrudActions(TypedSource<HTMLTableCellElement> target) => Method([(Arg<HTMLTableCellElement>)target]);

        /// <summary>Mirrors EJ2's removeInlineAppointmentElement.</summary>
        public void RemoveInlineAppointmentElement() => Method();
    }

    /// <summary>Keyboard interaction.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "KeyboardInteraction")]
    public sealed class KeyboardInteraction : JsObject
    {
        /// <summary>Mirrors EJ2's onMouseSelection.</summary>
        public void OnMouseSelection(TypedSource<MouseEvent> e) => Method([(Arg<MouseEvent>)e]);

        /// <summary>Mirrors EJ2's pasteHandler.</summary>
        public void PasteHandler(TypedSource<ClipboardEvent> clipboardEvent, TypedSource<HTEle?> targetElement) => Method([(Arg<ClipboardEvent>)clipboardEvent, (Arg<HTEle?>)targetElement]);

        /// <summary>Mirrors EJ2's pasteHandler.</summary>
        public void PasteHandler(TypedSource<ClipboardEvent> clipboardEvent) => Method([(Arg<ClipboardEvent>)clipboardEvent]);

        /// <summary>Mirrors EJ2's processClipboardAction.</summary>
        public void ProcessClipboardAction(Arg<bool> isCut) => Method([isCut]);

        /// <summary>Mirrors EJ2's selectedCells.</summary>
        public LiveObjects<HTMLTableCellElement> SelectedCells => LiveObjects<HTMLTableCellElement>();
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

    /// <summary>month agenda view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "MonthAgenda")]
    public sealed class MonthAgenda : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's agendaBase.</summary>
        public AgendaBase AgendaBase => LiveObject<AgendaBase>();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> data, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([data, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's dayNameFormat.</summary>
        public Property<string> DayNameFormat => Property<string>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetContentSlots<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([startDate, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDayNameFormat.</summary>
        public MethodResult<string> GetDayNameFormat() => Method<string>();

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getMonthEnd.</summary>
        public MethodResult<DateTime> GetMonthEnd(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getMonthStart.</summary>
        public MethodResult<DateTime> GetMonthStart(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> selectedDate) => Method<IReadOnlyList<DateTime>>([workDays, selectedDate]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's monthAgendaDate.</summary>
        public Property<DateTime> MonthAgendaDate => Property<DateTime>();

        /// <summary>Mirrors EJ2's onCellClick.</summary>
        public void OnCellClick(Arg<FusionScheduleCellClickEventArgs> @event) => Method([@event]);

        /// <summary>Mirrors EJ2's onContentScroll.</summary>
        public void OnContentScroll(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's onDataReady.</summary>
        public void OnDataReady(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's onScrollUIUpdate.</summary>
        public void OnScrollUIUpdate(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderAppointmentContainer.</summary>
        public void RenderAppointmentContainer() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderLeftIndent.</summary>
        public void RenderLeftIndent(TypedSource<ElementObject> tr) => Method([(Arg<ElementObject>)tr]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> content, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)content, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's unWireEvents.</summary>
        public void UnWireEvents() => Method();

        /// <summary>Mirrors EJ2's updateClassList.</summary>
        public void UpdateClassList<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's updateSelectedCellClass.</summary>
        public void UpdateSelectedCellClass<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as Schedule.monthHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.monthHeaderTemplate")]
    public sealed class MonthHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>month view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Month")]
    public sealed class Month : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> data, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([data, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's dayNameFormat.</summary>
        public Property<string> DayNameFormat => Property<string>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetContentSlots<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([startDate, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDayNameFormat.</summary>
        public MethodResult<string> GetDayNameFormat() => Method<string>();

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getMonthEnd.</summary>
        public MethodResult<DateTime> GetMonthEnd(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getMonthStart.</summary>
        public MethodResult<DateTime> GetMonthStart(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> selectedDate) => Method<IReadOnlyList<DateTime>>([workDays, selectedDate]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's onCellClick.</summary>
        public void OnCellClick(Arg<FusionScheduleCellClickEventArgs> @event) => Method([@event]);

        /// <summary>Mirrors EJ2's onContentScroll.</summary>
        public void OnContentScroll(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's onDataReady.</summary>
        public void OnDataReady(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's onScrollUIUpdate.</summary>
        public void OnScrollUIUpdate(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderAppointmentContainer.</summary>
        public void RenderAppointmentContainer() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderLeftIndent.</summary>
        public void RenderLeftIndent(TypedSource<ElementObject> tr) => Method([(Arg<ElementObject>)tr]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> content, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)content, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's unWireEvents.</summary>
        public void UnWireEvents() => Method();

        /// <summary>Mirrors EJ2's updateClassList.</summary>
        public void UpdateClassList<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's updateSelectedCellClass.</summary>
        public void UpdateSelectedCellClass<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>An interface that holds options to control the actions on clicking the more event indicator.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "MoreEventsClickArgs")]
    public sealed class MoreEventsClickArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the end time of the cell.</summary>
        public Property<DateTime> EndTime => Property<DateTime>();

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Returns the group index of the cell.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Defines the option to show/hide the popup.</summary>
        public Property<bool> IsPopupOpen => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the start time of the cell.</summary>
        public Property<DateTime> StartTime => Property<DateTime>();

        /// <summary>Defines the option to navigate the particular view.</summary>
        public Property<FusionScheduleView> ViewName => Property<FusionScheduleView>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>An interface that holds options to control the date and view navigations.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "NavigatingEventArgs")]
    public sealed class NavigatingEventArgs : JsObject
    {
        /// <summary>Returns the action type either as date or view due to which the navigation takes place.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the current date value after navigation takes place.</summary>
        public Property<DateTime> CurrentDate => Property<DateTime>(optional: true);

        /// <summary>Returns the active view name after the view navigation takes place.</summary>
        public Property<string> CurrentView => Property<string>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the date value before date navigation takes place.</summary>
        public Property<DateTime> PreviousDate => Property<DateTime>(optional: true);

        /// <summary>Returns the view name before the view navigation takes place.</summary>
        public Property<string> PreviousView => Property<string>(optional: true);

        /// <summary>Returns the active view index after the view navigation takes place.</summary>
        public Property<int> ViewIndex => Property<int>(optional: true);
    }

    /// <summary>An interface that holds options to control the popup open action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "PopupOpenEventArgs")]
    public sealed class PopupOpenEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the cell or event data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Allows to specify the time duration to be used on editor window, based on which the start and end time fields will display the time values.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Returns the popup wrapper element.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Returns the type of the popup which is currently being opted to open.</summary>
        public Property<FusionSchedulePopupType> Type => Property<FusionSchedulePopupType>();

        /// <summary>Returns the popup wrapper element.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>An interface that holds options to control the popup close action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "PopupCloseEventArgs")]
    public sealed class PopupCloseEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the cell or event data.</summary>
        public ReadOnly<TRow?> Data<TRow>() => ReadOnly<TRow?>(optional: true);

        /// <summary>Returns the popup wrapper element.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Return the current interaction event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Returns the type of the popup which is currently being opted to open.</summary>
        public Property<FusionSchedulePopupType> Type => Property<FusionSchedulePopupType>();

        /// <summary>Returns the popup wrapper element.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Return the current interaction event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Returns the target element on which the popup is getting opened.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class Schedule.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ScheduleModel")]
    public sealed class ScheduleModel : JsObject
    {
        /// <summary>Triggers on beginning of every scheduler action.</summary>
        public Event<ActionEventArgs> ActionBegin => Event<ActionEventArgs>();

        /// <summary>Triggers on successful completion of the scheduler actions.</summary>
        public Event<ActionEventArgs> ActionComplete => Event<ActionEventArgs>();

        /// <summary>Triggers when a scheduler action gets failed or interrupted and an error information will be returned.</summary>
        public Event<ActionEventArgs> ActionFailure => Event<ActionEventArgs>();

        /// <summary>Sets the number of days to be displayed by default in Agenda View and in case of virtual scrolling, the number of days will be fetched on each scroll-end based on this count.</summary>
        public Property<int> AgendaDaysCount => Property<int>(optional: true);

        /// <summary>Enables clipboard functionality for appointments, allowing them to be copied using keyboard shortcuts and pasted onto the Scheduler.</summary>
        public Property<bool> AllowClipboard => Property<bool>(optional: true);

        /// <summary>When set to true, allows the appointments to move over the time slots.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>This property helps user to add/edit the event in inline.</summary>
        public Property<bool> AllowInline => Property<bool>(optional: true);

        /// <summary>When set to true, allows the keyboard interaction to take place on Schedule.</summary>
        public Property<bool> AllowKeyboardInteraction => Property<bool>(optional: true);

        /// <summary>This property helps user to allow/prevent the selection of multiple cells.</summary>
        public Property<bool> AllowMultiCellSelection => Property<bool>(optional: true);

        /// <summary>This property helps to drag the multiple selected events.</summary>
        public Property<bool> AllowMultiDrag => Property<bool>(optional: true);

        /// <summary>This property helps user to allow/prevent the selection of multiple days(rows).</summary>
        public Property<bool> AllowMultiRowSelection => Property<bool>(optional: true);

        /// <summary>Specifies whether overlapping appointments are allowed within the same time slot in the Scheduler.</summary>
        public Property<bool> AllowOverlap => Property<bool>(optional: true);

        /// <summary>When set to true, allows the resizing of appointments.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>Defines whether to enable date navigations via swipe in touch devices or not.</summary>
        public Property<bool> AllowSwiping => Property<bool>(optional: true);

        /// <summary>Triggers once when pasting an event on the scheduler.</summary>
        public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

        /// <summary>Triggers when the print event is called.</summary>
        public Event<BeforePrintEventArgs> BeforePrint => Event<BeforePrintEventArgs>();

        /// <summary>It allows the Scheduler to display in other calendar modes.</summary>
        public Property<FusionScheduleCalendarType> CalendarMode => Property<FusionScheduleCalendarType>(optional: true);

        /// <summary>Triggers when the scheduler cells are single clicked or on single tap on the same cells in mobile devices.</summary>
        public Event<CellClickEventArgs> CellClick => Event<CellClickEventArgs>();

        /// <summary>Triggers when the scheduler cells are double clicked.</summary>
        public Event<CellClickEventArgs> CellDoubleClick => Event<CellClickEventArgs>();

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public WriteOnly<string> CellHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public Callback<CellHeaderTemplateArgs, string> CellHeaderTemplateCallback => Callback<CellHeaderTemplateArgs, string>(name: "cellHeaderTemplate", optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public WriteOnly<string> CellTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public Callback<CellTemplateArgs, string> CellTemplateCallback => Callback<CellTemplateArgs, string>(name: "cellTemplate", optional: true);

        /// <summary>It is used to customize the Schedule which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Schedule element.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>To set the active view on scheduler, the currentView property can be used and it usually accepts either of the following available view options.</summary>
        public Property<FusionScheduleView> CurrentView => Property<FusionScheduleView>(optional: true);

        /// <summary>Triggers before the data binds to the scheduler.</summary>
        public Event<ReturnType> DataBinding => Event<ReturnType>();

        /// <summary>Triggers once the event data is bound to the scheduler.</summary>
        public Event<ReturnType> DataBound => Event<ReturnType>();

        /// <summary>By default, Schedule follows the date-format as per the default culture assigned to it.</summary>
        public Property<string?> DateFormat => Property<string?>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public WriteOnly<string> DateHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public Callback<DateHeaderTemplateArgs, string> DateHeaderTemplateCallback => Callback<DateHeaderTemplateArgs, string>(name: "dateHeaderTemplate", optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public WriteOnly<string> DateRangeTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public Callback<DateRangeTemplateArgs, string> DateRangeTemplateCallback => Callback<DateRangeTemplateArgs, string>(name: "dateRangeTemplate", optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the day header cells.</summary>
        public WriteOnly<string> DayHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the day header cells.</summary>
        public Callback<DayHeaderTemplateArgs, string> DayHeaderTemplateCallback => Callback<DayHeaderTemplateArgs, string>(name: "dayHeaderTemplate", optional: true);

        /// <summary>Triggers when the scheduler component is destroyed.</summary>
        public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

        /// <summary>Triggers when an appointment is being in a dragged state.</summary>
        public Event<DragEventArgs> Drag => Event<DragEventArgs>();

        /// <summary>Triggers when an appointment is started to drag.</summary>
        public Event<DragEventArgs> DragStart => Event<DragEventArgs>();

        /// <summary>Triggers when the dragging of appointment is stopped.</summary>
        public Event<DragEventArgs> DragStop => Event<DragEventArgs>();

        /// <summary>The template option to render the customized footer of the editor window.</summary>
        public WriteOnly<string> EditorFooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option to render the customized footer of the editor window.</summary>
        public Callback<EditorFooterTemplateArgs, string> EditorFooterTemplateCallback => Callback<EditorFooterTemplateArgs, string>(name: "editorFooterTemplate", optional: true);

        /// <summary>The template option to render the customized header of the editor window.</summary>
        public WriteOnly<string> EditorHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option to render the customized header of the editor window.</summary>
        public Callback<EditorHeaderTemplateArgs, string> EditorHeaderTemplateCallback => Callback<EditorHeaderTemplateArgs, string>(name: "editorHeaderTemplate", optional: true);

        /// <summary>The template option to render the customized editor window.</summary>
        public WriteOnly<string> EditorTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option to render the customized editor window.</summary>
        public Callback<EditorTemplateArgs, string> EditorTemplateCallback => Callback<EditorTemplateArgs, string>(name: "editorTemplate", optional: true);

        /// <summary>When set to true, the header view navigations are listed under the popup and if we enable resource grouping, the compact view will be enabled.</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>(optional: true);

        /// <summary>When set to true, If valid, the scroll on the all day row is activated when the all day row height reaches the max height when the all day row is expanded.</summary>
        public Property<bool> EnableAllDayScroll => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Schedule component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>The recurrence validation will be done by default.</summary>
        public Property<bool> EnableRecurrenceValidation => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>It is used to specify the end hour, at which the Schedule ends.</summary>
        public Property<string> EndHour => Property<string>(optional: true);

        /// <summary>Triggers when the events are single clicked or on single tapping the events on the mobile devices.</summary>
        public Event<EventClickArgs> EventClick => Event<EventClickArgs>();

        /// <summary>Triggers when the events are double clicked or on double tapping the events on the desktop devices.</summary>
        public Event<EventClickArgs> EventDoubleClick => Event<EventClickArgs>();

        /// <summary>It enables the external drag and drop support for appointments on scheduler, to be able to move them out of the scheduler layout.</summary>
        public Property<string?> EventDragArea => Property<string?>(optional: true);

        /// <summary>Triggers before each of the event getting rendered on the scheduler user interface.</summary>
        public Event<EventRenderedArgs> EventRendered => Event<EventRenderedArgs>();

        /// <summary>Complete set of settings related to Schedule events to bind it to local or remote dataSource, map applicable database fields and other validation to be carried out on the available fields.</summary>
        public EventSettingsModel EventSettings => LiveObject<EventSettingsModel>(optional: true, nullable: true);

        /// <summary>Triggers before the Excel export process begins.</summary>
        public Event<ExcelExportEventArgs> ExcelExport => Event<ExcelExportEventArgs>();

        /// <summary>This option allows the user to set the first day of a week on Schedule.</summary>
        public Property<double> FirstDayOfWeek => Property<double>(optional: true);

        /// <summary>This property helps render the year view customized months.</summary>
        public Property<double> FirstMonthOfYear => Property<double>(optional: true);

        /// <summary>Allows defining the group related settings of multiple resources.</summary>
        public GroupModel Group => LiveObject<GroupModel>(optional: true);

        /// <summary>Template option to customize the header indent bar.</summary>
        public WriteOnly<string> HeaderIndentTemplate => WriteOnly<string>(optional: true);

        /// <summary>Template option to customize the header indent bar.</summary>
        public Callback<HeaderIndentTemplateArgs, string> HeaderIndentTemplateCallback => Callback<HeaderIndentTemplateArgs, string>(name: "headerIndentTemplate", optional: true);

        /// <summary>Allows defining the collection of custom header rows to display the year, month, week, date and hour label as an individual row on the timeline view of the scheduler.</summary>
        public LiveObjects<HeaderRowsModel> HeaderRows => LiveObjects<HeaderRowsModel>(optional: true);

        /// <summary>Sets the height of the Schedule component, accepting both string and number values.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Sets the height of the Schedule component, accepting both string and number values.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>The days which does not has even a single event to display will be hidden from the UI of Agenda View by default.</summary>
        public Property<bool> HideEmptyAgendaDays => Property<bool>(optional: true);

        /// <summary>Triggers when the scheduler elements are hovered.</summary>
        public Event<HoverEventArgs> Hover => Event<HoverEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>To define the maximum date on the Schedule, maxDate property can be defined.</summary>
        public Property<DateTime> MaxDate => Property<DateTime>(optional: true);

        /// <summary>To define the minimum date on the Schedule, minDate property can be defined.</summary>
        public Property<DateTime> MinDate => Property<DateTime>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month header cells.</summary>
        public WriteOnly<string> MonthHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month header cells.</summary>
        public Callback<MonthHeaderTemplateArgs, string> MonthHeaderTemplateCallback => Callback<MonthHeaderTemplateArgs, string>(name: "monthHeaderTemplate", optional: true);

        /// <summary>This option allows the user to set the number of months count to be displayed on the Schedule.</summary>
        public Property<int> MonthsCount => Property<int>(optional: true);

        /// <summary>Triggers when the more events indicator are clicked.</summary>
        public Event<MoreEventsClickArgs> MoreEventsClick => Event<MoreEventsClickArgs>();

        /// <summary>Triggers before the date or view navigation takes place on scheduler.</summary>
        public Event<NavigatingEventArgs> Navigating => Event<NavigatingEventArgs>();

        /// <summary>Specifies the number of additional rows or columns to render outside the visible area during virtual scrolling.</summary>
        public Property<int> OverscanCount => Property<int>(optional: true);

        /// <summary>Triggers before any of the scheduler popups close on the page.</summary>
        public Event<PopupCloseEventArgs> PopupClose => Event<PopupCloseEventArgs>();

        /// <summary>Triggers before any of the scheduler popups opens on the page.</summary>
        public Event<PopupOpenEventArgs> PopupOpen => Event<PopupOpenEventArgs>();

        /// <summary>Indicates whether the editor window and quick dialog popups are created and rendered in the DOM by default.</summary>
        public Property<bool> PrerenderDialogs => Property<bool>(optional: true);

        /// <summary>This property helps to show quick popup after multiple cell selection.</summary>
        public Property<bool> QuickInfoOnSelectionEnd => Property<bool>(optional: true);

        /// <summary>The template option to customize the quick window.</summary>
        public QuickInfoTemplatesModel QuickInfoTemplates => LiveObject<QuickInfoTemplatesModel>(optional: true, nullable: true);

        /// <summary>When set to true, makes the Schedule to render in a read only mode.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Triggers before each element of the schedule rendering on the page.</summary>
        public Event<RenderCellEventArgs> RenderCell => Event<RenderCellEventArgs>();

        /// <summary>Triggers when an appointment is started to resize.</summary>
        public Event<ResizeEventArgs> ResizeStart => Event<ResizeEventArgs>();

        /// <summary>Triggers when the resizing of appointment is stopped.</summary>
        public Event<ResizeEventArgs> ResizeStop => Event<ResizeEventArgs>();

        /// <summary>Triggers when an appointment is being in a resizing action.</summary>
        public Event<ResizeEventArgs> Resizing => Event<ResizeEventArgs>();

        /// <summary>Template option to customize the resource header bar.</summary>
        public WriteOnly<string> ResourceHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Template option to customize the resource header bar.</summary>
        public Callback<ResourceHeaderTemplateArgs, string> ResourceHeaderTemplateCallback => Callback<ResourceHeaderTemplateArgs, string>(name: "resourceHeaderTemplate", optional: true);

        /// <summary>Allows defining the collection of resources to be displayed on the Schedule.</summary>
        public LiveObjects<ResourcesModel> Resources => LiveObjects<ResourcesModel>(optional: true);

        /// <summary>when set to true, allows the height of the work-cells to adjust automatically based on the number of appointments present in those time ranges.</summary>
        public Property<bool> RowAutoHeight => Property<bool>(optional: true);

        /// <summary>Triggers when multiple cells or events are selected on the Scheduler.</summary>
        public Event<SelectEventArgs> Select => Event<SelectEventArgs>();

        /// <summary>To mark the active (current) date on the Schedule, selectedDate property can be defined.</summary>
        public Property<DateTime> SelectedDate => Property<DateTime>(optional: true);

        /// <summary>When set to false, hides the header bar of the Schedule from UI.</summary>
        public Property<bool> ShowHeaderBar => Property<bool>(optional: true);

        /// <summary>When set to true, displays a quick popup with cell or event details on single clicking over the cells or on events.</summary>
        public Property<bool> ShowQuickInfo => Property<bool>(optional: true);

        /// <summary>When set to false, hides the current time indicator from the Schedule.</summary>
        public Property<bool> ShowTimeIndicator => Property<bool>(optional: true);

        /// <summary>When set to true, displays the week number of the current view date range.</summary>
        public Property<bool> ShowWeekNumber => Property<bool>(optional: true);

        /// <summary>When set to false, it hides the weekend days of a week from the Schedule.</summary>
        public Property<bool> ShowWeekend => Property<bool>(optional: true);

        /// <summary>It is used to specify the starting hour, from which the Schedule starts to display.</summary>
        public Property<string> StartHour => Property<string>(optional: true);

        /// <summary>By default, Schedule follows the time-format as per the default culture assigned to it.</summary>
        public Property<string?> TimeFormat => Property<string?>(optional: true);

        /// <summary>Allows to set different time duration on Schedule along with the customized grid count.</summary>
        public TimeScaleModel TimeScale => LiveObject<TimeScaleModel>(optional: true);

        /// <summary>Schedule will be assigned with specific timezone, so as to display the events in it accordingly.</summary>
        public Property<string?> Timezone => Property<string?>(optional: true);

        /// <summary>Allows to define the collection of timezone items in the Schedule.</summary>
        public LiveObjects<TimezoneFields> TimezoneDataSource => LiveObjects<TimezoneFields>(optional: true);

        /// <summary>To render the custom toolbar items, the toolbarItems property can be used.</summary>
        public LiveObjects<ToolbarItemModel> ToolbarItems => LiveObjects<ToolbarItemModel>(optional: true);

        /// <summary>Triggers before the tooltip is rendered.</summary>
        public Event<TooltipOpenEventArgs> TooltipOpen => Event<TooltipOpenEventArgs>();

        /// <summary>This property holds the views collection and its configurations.</summary>
        public Property<IReadOnlyList<FusionScheduleView>> Views => Property<IReadOnlyList<FusionScheduleView>>(optional: true);

        /// <summary>This property holds the views collection and its configurations.</summary>
        public LiveObjects<ViewsModel> ViewsObjects => LiveObjects<ViewsModel>(name: "views", optional: true);

        /// <summary>Triggers when the scroll action is started.</summary>
        public Event<ScrollEventArgs> VirtualScrollStart => Event<ScrollEventArgs>();

        /// <summary>Triggers when the scroll action is stopped.</summary>
        public Event<ScrollEventArgs> VirtualScrollStop => Event<ScrollEventArgs>();

        /// <summary>It allows the Scheduler to display week numbers based on following available week options.</summary>
        public Property<FusionScheduleWeekRule> WeekRule => Property<FusionScheduleWeekRule>(optional: true);

        /// <summary>Sets the width of the Schedule component, accepting both string and number values.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Sets the width of the Schedule component, accepting both string and number values.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>It is used to set the working days on Schedule.</summary>
        public Property<IReadOnlyList<double>> WorkDays => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>The working hours should be highlighted on Schedule with different color shade and an additional option must be provided to highlight it or not.</summary>
        public WorkHoursModel WorkHours => LiveObject<WorkHoursModel>(optional: true);
    }

    /// <summary>Print Module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Print")]
    public sealed class PrintObject : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's print.</summary>
        public void Print(TypedSource<ScheduleModel?> printOptions) => Method([(Arg<ScheduleModel?>)printOptions]);

        /// <summary>Mirrors EJ2's print.</summary>
        public void Print() => Method();
    }

    /// <summary>Interface for a class QuickInfoTemplates.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "QuickInfoTemplatesModel")]
    public sealed class QuickInfoTemplatesModel : JsObject
    {
        /// <summary>Template option to customize the content area of the quick popup.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Template option to customize the footer section of quick popup.</summary>
        public WriteOnly<string> Footer => WriteOnly<string>(optional: true);

        /// <summary>Template option to customize the header section of quick popup.</summary>
        public WriteOnly<string> Header => WriteOnly<string>(optional: true);

        /// <summary>Template option to customize the header section of quick popup.</summary>
        public Property<FusionScheduleTemplateType> TemplateType => Property<FusionScheduleTemplateType>(optional: true);
    }

    /// <summary>Quick Popups interactions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "QuickPopups")]
    public sealed class QuickPopups : JsObject
    {
        /// <summary>Mirrors EJ2's deleteClick.</summary>
        public void DeleteClick(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyQuickDialog.</summary>
        public void DestroyQuickDialog() => Method();

        /// <summary>Mirrors EJ2's getResourceText.</summary>
        public MethodResult<string> GetResourceText(Arg<FusionScheduleCellClickEventArgs> args, Arg<string> type) => Method<string>([args, type]);

        /// <summary>Mirrors EJ2's getResourceText.</summary>
        public MethodResult<string> GetResourceText(TypedSource<EventClickArgs> args, Arg<string> type) => Method<string>([(Arg<EventClickArgs>)args, type]);

        /// <summary>Mirrors EJ2's moreEventClick.</summary>
        public void MoreEventClick(TypedSource<EventClickArgs> data, Arg<DateTime> endDate, Arg<string> groupIndex) => Method([(Arg<EventClickArgs>)data, endDate, groupIndex]);

        /// <summary>Mirrors EJ2's moreEventClick.</summary>
        public void MoreEventClick(TypedSource<EventClickArgs> data, Arg<DateTime> endDate) => Method([(Arg<EventClickArgs>)data, endDate]);

        /// <summary>Mirrors EJ2's morePopup.</summary>
        public Popup MorePopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's onClosePopup.</summary>
        public void OnClosePopup(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

        /// <summary>Mirrors EJ2's onClosePopup.</summary>
        public void OnClosePopup() => Method();

        /// <summary>Mirrors EJ2's openDeleteAlert.</summary>
        public void OpenDeleteAlert() => Method();

        /// <summary>Mirrors EJ2's openRecurrenceAlert.</summary>
        public void OpenRecurrenceAlert() => Method();

        /// <summary>Mirrors EJ2's openRecurrenceValidationAlert.</summary>
        public void OpenRecurrenceValidationAlert(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's openValidationError.</summary>
        public void OpenValidationError(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's quickDialog.</summary>
        public Dialog QuickDialog => LiveObject<Dialog>();

        /// <summary>Mirrors EJ2's quickPopup.</summary>
        public Popup QuickPopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's quickPopupHide.</summary>
        public void QuickPopupHide(Arg<bool> hideAnimation) => Method([hideAnimation]);

        /// <summary>Mirrors EJ2's quickPopupHide.</summary>
        public void QuickPopupHide() => Method();

        /// <summary>Mirrors EJ2's refreshMorePopup.</summary>
        public void RefreshMorePopup() => Method();

        /// <summary>Mirrors EJ2's refreshQuickDialog.</summary>
        public void RefreshQuickDialog() => Method();

        /// <summary>Mirrors EJ2's refreshQuickPopup.</summary>
        public void RefreshQuickPopup() => Method();

        /// <summary>Mirrors EJ2's renderQuickDialog.</summary>
        public void RenderQuickDialog() => Method();

        /// <summary>Mirrors EJ2's tapHoldEventPopup.</summary>
        public void TapHoldEventPopup(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);
    }

    /// <summary>An interface that holds options to control the rendering of all cells (work, time, resource, header, and more).</summary>
    [Mirrors("@syncfusion/ej2-schedule", "RenderCellEventArgs")]
    public sealed class RenderCellEventArgs : JsObject
    {
        /// <summary>Returns the date value of the cell that is currently rendering on UI.</summary>
        public ReadOnly<DateTime?> Date => ReadOnly<DateTime?>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the type of the elements which is currently being rendered on the UI.</summary>
        public Property<string> ElementType => Property<string>();

        /// <summary>Returns the group index of the cell.</summary>
        public ReadOnly<int?> GroupIndex => ReadOnly<int?>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the actual HTML element on which the required custom styling can be applied.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>Schedule DOM rendering.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Render")]
    public sealed class Render : JsObject
    {
        /// <summary>Mirrors EJ2's render.</summary>
        public void RenderValue(Arg<FusionScheduleView> viewName, Arg<bool> isDataRefresh) => Method([viewName, isDataRefresh], name: "render");

        /// <summary>Mirrors EJ2's render.</summary>
        public void RenderValue(Arg<FusionScheduleView> viewName) => Method([viewName], name: "render");

        /// <summary>Mirrors EJ2's updateHeader.</summary>
        public void UpdateHeader() => Method();

        /// <summary>Mirrors EJ2's updateLabelText.</summary>
        public void UpdateLabelText(Arg<string> view) => Method([view]);
    }

    /// <summary>Schedule events resize actions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Resize")]
    public sealed class Resize : JsObject
    {
        /// <summary>Mirrors EJ2's actionClass.</summary>
        public void ActionClass(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's actionObj.</summary>
        public ActionBaseArgs ActionObj => LiveObject<ActionBaseArgs>();

        /// <summary>Mirrors EJ2's autoScroll.</summary>
        public void AutoScroll() => Method();

        /// <summary>Mirrors EJ2's autoScrollValidation.</summary>
        public MethodResult<bool> AutoScrollValidation() => Method<bool>();

        /// <summary>Mirrors EJ2's calculateIntervalTime.</summary>
        public MethodResult<DateTime> CalculateIntervalTime(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement(Arg<int> resIndex, Arg<string> innerText) => ReturnedObject<HTEle>([resIndex, innerText]);

        /// <summary>Mirrors EJ2's createCloneElement.</summary>
        public HTEle CreateCloneElement(TypedSource<HTEle> element) => ReturnedObject<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's daysVariation.</summary>
        public Property<double> DaysVariation => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getChangedData.</summary>
        public MethodResult<TRow?> GetChangedData<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getContentAreaDimension.</summary>
        public MethodResult<TRow?> GetContentAreaDimension<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex(Arg<int> index) => Method<int>([index]);

        /// <summary>Mirrors EJ2's getOriginalElement.</summary>
        public LiveObjects<HTEle> GetOriginalElement(TypedSource<HTEle> element) => ReturnedObjects<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's monthEvent.</summary>
        public MonthEvent MonthEvent => LiveObject<MonthEvent>();

        /// <summary>Mirrors EJ2's removeCloneElement.</summary>
        public void RemoveCloneElement() => Method();

        /// <summary>Mirrors EJ2's removeCloneElementClasses.</summary>
        public void RemoveCloneElementClasses() => Method();

        /// <summary>Mirrors EJ2's removeDragResizeClones.</summary>
        public void RemoveDragResizeClones() => Method();

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderDynamicElement.</summary>
        public void RenderDynamicElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's resizeEdges.</summary>
        public ResizeEdges ResizeEdges => LiveObject<ResizeEdges>();

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<DragEventArgs> eventArgs, Arg<bool> isMultiSelect) => Method([(Arg<DragEventArgs>)eventArgs, isMultiSelect]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<ResizeEventArgs> eventArgs, Arg<bool> isMultiSelect) => Method([(Arg<ResizeEventArgs>)eventArgs, isMultiSelect]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<DragEventArgs> eventArgs) => Method([(Arg<DragEventArgs>)eventArgs]);

        /// <summary>Mirrors EJ2's saveChangedData.</summary>
        public void SaveChangedData(TypedSource<ResizeEventArgs> eventArgs) => Method([(Arg<ResizeEventArgs>)eventArgs]);

        /// <summary>Mirrors EJ2's scrollArgs.</summary>
        public ActionBaseArgs ScrollArgs => LiveObject<ActionBaseArgs>();

        /// <summary>Mirrors EJ2's scrollEdges.</summary>
        public ResizeEdges ScrollEdges => LiveObject<ResizeEdges>();

        /// <summary>Mirrors EJ2's updateOriginalElement.</summary>
        public void UpdateOriginalElement(TypedSource<HTEle> cloneElement) => Method([(Arg<HTEle>)cloneElement]);

        /// <summary>Mirrors EJ2's updateTimePosition.</summary>
        public void UpdateTimePosition(Arg<DateTime> date) => Method([date]);

        /// <summary>Mirrors EJ2's verticalEvent.</summary>
        public VerticalEvent VerticalEvent => LiveObject<VerticalEvent>();

        /// <summary>Mirrors EJ2's wireResizeEvent.</summary>
        public void WireResizeEvent(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's yearEvent.</summary>
        public YearEvent YearEvent => LiveObject<YearEvent>();
    }

    /// <summary>An interface that holds options to control resize action on appointments.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ResizeEventArgs")]
    public sealed class ResizeEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Returns the resize element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Returns the end time of the clone element.</summary>
        public Property<DateTime> EndTime => Property<DateTime>(optional: true);

        /// <summary>Returns the mouse event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Returns the group index of the clone element.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Allows to define the interval in minutes for resizing the appointments.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to define the scroll related actions while resizing to the edges of scheduler.</summary>
        public ScrollOptions Scroll => LiveObject<ScrollOptions>(optional: true);

        /// <summary>Returns the start time of the clone element.</summary>
        public Property<DateTime> StartTime => Property<DateTime>(optional: true);

        /// <summary>Returns the resize element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Returns the mouse event.</summary>
        public ReadOnly<MouseEvent> EventValueSource => ReadOnly<MouseEvent>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as ResourceBase.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ResourceBase")]
    public sealed class ResourceBaseObject : JsObject
    {
        /// <summary>Mirrors EJ2's bindResourcesData.</summary>
        public void BindResourcesData(Arg<bool> isSetModel) => Method([isSetModel]);

        /// <summary>Mirrors EJ2's createResourceColumn.</summary>
        public ElementObject CreateResourceColumn() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's expandedResources.</summary>
        public LiveObjects<TdData> ExpandedResources => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's generateCustomHours.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateCustomHours<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> renderDates, Arg<string> startHour, Arg<string> endHour, Arg<IReadOnlyList<string>> groupOrder) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, startHour, endHour, groupOrder]);

        /// <summary>Mirrors EJ2's generateCustomHours.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateCustomHours<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> renderDates, Arg<string> startHour, Arg<string> endHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, startHour, endHour]);

        /// <summary>Mirrors EJ2's generateResourceLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateResourceLevels<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> innerDates, Arg<bool> isTimeLine) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([innerDates, isTimeLine]);

        /// <summary>Mirrors EJ2's generateResourceLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateResourceLevels<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> innerDates) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([innerDates]);

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> resData, Arg<bool> isVirtualScroll) => ReturnedObjects<ElementObject>([resData, isVirtualScroll]);

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> resData) => ReturnedObjects<ElementObject>([resData]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId<TRow>(Arg<double> id, Arg<string> name, Arg<FusionScheduleResourcesModel<TRow>> resourceData) => Method<int>([id, name, resourceData]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId<TRow>(Arg<string> id, Arg<string> name, Arg<FusionScheduleResourcesModel<TRow>> resourceData) => Method<int>([id, name, resourceData]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId(Arg<double> id, Arg<string> name) => Method<int>([id, name]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId(Arg<string> id, Arg<string> name) => Method<int>([id, name]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId(Arg<double> id) => Method<int>([id]);

        /// <summary>Mirrors EJ2's getIndexFromResourceId.</summary>
        public MethodResult<int> GetIndexFromResourceId(Arg<string> id) => Method<int>([id]);

        /// <summary>Mirrors EJ2's getResourceRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetResourceRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's hideResourceRows.</summary>
        public void HideResourceRows(TypedSource<ElementObject> tBody) => Method([(Arg<ElementObject>)tBody]);

        /// <summary>Mirrors EJ2's lastResourceLevel.</summary>
        public LiveObjects<TdData> LastResourceLevel => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's onTreeIconClick.</summary>
        public void OnTreeIconClick(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's refreshLayout.</summary>
        public void RefreshLayout(Arg<bool> isSetModel) => Method([isSetModel]);

        /// <summary>Mirrors EJ2's removeResource.</summary>
        public void RemoveResource(Arg<double> resourceId, Arg<string> name) => Method([resourceId, name]);

        /// <summary>Mirrors EJ2's removeResource.</summary>
        public void RemoveResource(Arg<IReadOnlyList<double>> resourceId, Arg<string> name) => Method([resourceId, name]);

        /// <summary>Mirrors EJ2's removeResource.</summary>
        public void RemoveResource(Arg<string> resourceId, Arg<string> name) => Method([resourceId, name]);

        /// <summary>Mirrors EJ2's removeResource.</summary>
        public void RemoveResource(Arg<IReadOnlyList<string>> resourceId, Arg<string> name) => Method([resourceId, name]);

        /// <summary>Mirrors EJ2's renderResourceHeader.</summary>
        public void RenderResourceHeader() => Method();

        /// <summary>Mirrors EJ2's renderResourceHeaderIndent.</summary>
        public void RenderResourceHeaderIndent(TypedSource<ElementObject> tr) => Method([(Arg<ElementObject>)tr]);

        /// <summary>Mirrors EJ2's renderResourceTree.</summary>
        public void RenderResourceTree() => Method();

        /// <summary>Mirrors EJ2's renderedResources.</summary>
        public LiveObjects<TdData> RenderedResources => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's resourceCollection.</summary>
        public LiveObjects<ResourcesModel> ResourceCollection => LiveObjects<ResourcesModel>();

        /// <summary>Mirrors EJ2's resourceDateTree.</summary>
        public LiveObjects<TdData> ResourceDateTree => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's resourceExpand.</summary>
        public void ResourceExpand(Arg<double> id, Arg<string> name, Arg<bool> hide) => Method([id, name, hide]);

        /// <summary>Mirrors EJ2's resourceExpand.</summary>
        public void ResourceExpand(Arg<string> id, Arg<string> name, Arg<bool> hide) => Method([id, name, hide]);

        /// <summary>Mirrors EJ2's resourceScroll.</summary>
        public void ResourceScroll(Arg<double> id, Arg<string> name) => Method([id, name]);

        /// <summary>Mirrors EJ2's resourceScroll.</summary>
        public void ResourceScroll(Arg<string> id, Arg<string> name) => Method([id, name]);

        /// <summary>Mirrors EJ2's selectResourceByIndex.</summary>
        public void SelectResourceByIndex(Arg<int> groupIndex) => Method([groupIndex]);

        /// <summary>Mirrors EJ2's setExpandedResources.</summary>
        public void SetExpandedResources() => Method();

        /// <summary>Mirrors EJ2's setRenderedResources.</summary>
        public void SetRenderedResources() => Method();

        /// <summary>Mirrors EJ2's setResourceCollection.</summary>
        public void SetResourceCollection() => Method();

        /// <summary>Mirrors EJ2's updateContent.</summary>
        public void UpdateContent(Arg<int> index, Arg<bool> hide) => Method([index, hide]);

        /// <summary>Mirrors EJ2's updateVirtualContent.</summary>
        public void UpdateVirtualContent(Arg<int> index, Arg<bool> expand, TypedSource<EventObject> e, TypedSource<ElementObject> target) => Method([index, expand, (Arg<EventObject>)e, (Arg<ElementObject>)target]);
    }

    /// <summary>Interface for a class Resources.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ResourcesModel")]
    public sealed class ResourcesModel : JsObject
    {
        /// <summary>When set to true, allows multiple selection of resource names, thus creating multiple instances of same appointment for the selected resources.</summary>
        public Property<bool> AllowMultiple => Property<bool>(optional: true);

        /// <summary>It maps the color field from the dataSource, which is used to specify colors for the resources.</summary>
        public Property<string> ColorField => Property<string>(optional: true);

        /// <summary>It maps the cssClass field from the dataSource, which is used to specify different styles to each resource appointments.</summary>
        public Property<string> CssClassField => Property<string>(optional: true);

        /// <summary>Assigns the resource dataSource The data can be passed either as an array of JavaScript objects, or else can create an instance of [DataManager](https://ej2.syncfusion.com/documentation/api/data/datamanager.html) in case of processing remote data and can be assigned to the dataSource property.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>It maps the endHour field from the dataSource, which is used to specify different work end hour for each resources.</summary>
        public Property<string> EndHourField => Property<string>(optional: true);

        /// <summary>It maps the expanded field from the dataSource, which is used to specify whether each resource levels in timeline view needs to be maintained in an expanded or collapsed state by default.</summary>
        public Property<string> ExpandedField => Property<string>(optional: true);

        /// <summary>A value that binds to the resource field of event object.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>It maps the groupID field from the dataSource, which is used to specify under which parent resource, the child should be grouped.</summary>
        public Property<string> GroupIDField => Property<string>(optional: true);

        /// <summary>It maps the id field from the dataSource and is used to uniquely identify the resources.</summary>
        public Property<string> IdField => Property<string>(optional: true);

        /// <summary>It represents a unique resource name for differentiating various resource objects while grouping.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Defines the external [query](https://ej2.syncfusion.com/documentation/api/data/query.html) that will be executed along with the data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>It maps the startHour field from the dataSource, which is used to specify different work start hour for each resources.</summary>
        public Property<string> StartHourField => Property<string>(optional: true);

        /// <summary>It maps the text field from the dataSource, which is used to specify the resource names.</summary>
        public Property<string> TextField => Property<string>(optional: true);

        /// <summary>It holds the title of the resource field to be displayed on the schedule event editor window.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>It maps the working days field from the dataSource, which is used to specify different working days for each resources.</summary>
        public Property<string> WorkDaysField => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Schedule.resourceHeaderTemplate.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.resourceHeaderTemplate")]
    public sealed class ResourceHeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets resource, which EJ2 passes here at run time (seen by the probe).</summary>
        public ResourceHeaderTemplateArgsResource Resource => LiveObject<ResourceHeaderTemplateArgsResource>();

        /// <summary>Gets resourceData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ResourceHeaderTemplateArgsResourceData ResourceData => LiveObject<ResourceHeaderTemplateArgsResourceData>();
    }

    /// <summary>touch module is used to handle touch interactions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ScheduleTouch")]
    public sealed class ScheduleTouch : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's resetValues.</summary>
        public void ResetValues() => Method();
    }

    /// <summary>Scroll module.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Scroll")]
    public sealed class Scroll : JsObject
    {
    }

    /// <summary>An interface that holds options to control the select action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "SelectEventArgs")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Determines whether to select multiple row.</summary>
        public Property<bool> AllowMultipleRow => Property<bool>(optional: true);

        /// <summary>Return the appropriate cell or event data based on the action.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Return the appropriate cell or event data based on the action.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public LiveObjects<HTEle> ElementElements => LiveObjects<HTEle>(name: "element");

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the clicked resource row index.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the request type of the current action.</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Determines whether to open the quick popup on multiple cell selection.</summary>
        public Property<bool> ShowQuickPopup => Property<bool>(optional: true);

        /// <summary>Returns the single or collection of HTML element(s).</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Represents the RecurrenceEditor component.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "RecurrenceEditor")]
    public sealed class RecurrenceEditor : JsObject
    {
        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Sets the specific calendar type to be applied on recurrence editor.</summary>
        public Property<FusionScheduleCalendarType> CalendarMode => Property<FusionScheduleCalendarType>();

        /// <summary>Triggers for value changes on every sub-controls rendered within the recurrence editor.</summary>
        public Event<RecurrenceEditorChangeEventArgs> Change => Event<RecurrenceEditorChangeEventArgs>();

        /// <summary>Allows styling with custom class names.</summary>
        public Property<string?> CssClass => Property<string?>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Sets the user specific date format on recurrence editor.</summary>
        public Property<string?> DateFormat => Property<string?>();

        /// <summary>Destroys the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Triggers when the component is destroyed.</summary>
        public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Sets the type of recurrence end for the recurrence pattern on the editor.</summary>
        public Property<IReadOnlyList<FusionScheduleEndTypes>> EndTypes => Property<IReadOnlyList<FusionScheduleEndTypes>>();

        /// <summary>Sets the first day of the week.</summary>
        public Property<double> FirstDayOfWeek => Property<double>();

        /// <summary>Sets the recurrence pattern on the editor.</summary>
        public Property<IReadOnlyList<FusionScheduleFrequencies>> Frequencies => Property<IReadOnlyList<FusionScheduleFrequencies>>();

        /// <summary>Get the properties to be maintained in the persisted state.</summary>
        public MethodResult<string> GetPersistData() => Method<string>();

        /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
        public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate, Arg<int> maximumCount, Arg<DateTime> viewDate) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate, maximumCount, viewDate]);

        /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
        public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate, Arg<int> maximumCount) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate, maximumCount]);

        /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
        public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate]);

        /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
        public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule) => Method<IReadOnlyList<double>>([startDate, rule]);

        /// <summary>Mirrors EJ2's getRecurrenceRule.</summary>
        public MethodResult<string> GetRecurrenceRule() => Method<string>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRuleSummary.</summary>
        public MethodResult<string> GetRuleSummary(Arg<string> rule) => Method<string>([rule]);

        /// <summary>Mirrors EJ2's getRuleSummary.</summary>
        public MethodResult<string> GetRuleSummary() => Method<string>();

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

        /// <summary>Mirrors EJ2's localeObj.</summary>
        public L10n LocaleObj => LiveObject<L10n>();

        /// <summary>Sets the maximum date on recurrence editor.</summary>
        public Property<DateTime> MaxDate => Property<DateTime>();

        /// <summary>Sets the minimum date on recurrence editor.</summary>
        public Property<DateTime> MinDate => Property<DateTime>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's resetFields.</summary>
        public void ResetFields() => Method();

        /// <summary>Sets the current repeat type to be set on the recurrence editor.</summary>
        public Property<double> SelectedType => Property<double>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Mirrors EJ2's setRecurrenceRule.</summary>
        public void SetRecurrenceRule(Arg<string> rule, Arg<DateTime> startDate) => Method([rule, startDate]);

        /// <summary>Mirrors EJ2's setRecurrenceRule.</summary>
        public void SetRecurrenceRule(Arg<string> rule) => Method([rule]);

        /// <summary>Sets the start date on recurrence editor.</summary>
        public Property<DateTime> StartDate => Property<DateTime>();

        /// <summary>Mirrors EJ2's updateRuleUntilDate.</summary>
        public void UpdateRuleUntilDate(Arg<DateTime> startDate) => Method([startDate]);

        /// <summary>Sets the recurrence rule as its output values.</summary>
        public Property<string?> Value => Property<string?>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Interface for a class TimeScale.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TimeScaleModel")]
    public sealed class TimeScaleModel : JsObject
    {
        /// <summary>When set to true, allows the schedule to display the appointments accurately against the exact time duration.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Defines the time duration on which the time axis to be displayed either in 1 hour or 30 minutes interval and so on.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>The template option to be applied for major time slot.</summary>
        public WriteOnly<string> MajorSlotTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option to be applied for minor time slot.</summary>
        public WriteOnly<string> MinorSlotTemplate => WriteOnly<string>(optional: true);

        /// <summary>Decides the number of slot count to be split for the specified time interval duration.</summary>
        public Property<int> SlotCount => Property<int>(optional: true);
    }

    /// <summary>timeline month view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TimelineMonth")]
    public sealed class TimelineMonth : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> data, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([data, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's dayNameFormat.</summary>
        public Property<string> DayNameFormat => Property<string>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetContentSlots<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([startDate, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDayNameFormat.</summary>
        public MethodResult<string> GetDayNameFormat() => Method<string>();

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getMonthEnd.</summary>
        public MethodResult<DateTime> GetMonthEnd(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getMonthStart.</summary>
        public MethodResult<DateTime> GetMonthStart(Arg<DateTime> currentDate) => Method<DateTime>([currentDate]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> selectedDate) => Method<IReadOnlyList<DateTime>>([workDays, selectedDate]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's onCellClick.</summary>
        public void OnCellClick(Arg<FusionScheduleCellClickEventArgs> @event) => Method([@event]);

        /// <summary>Mirrors EJ2's onContentScroll.</summary>
        public void OnContentScroll(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's onDataReady.</summary>
        public void OnDataReady() => Method();

        /// <summary>Mirrors EJ2's onScrollUIUpdate.</summary>
        public void OnScrollUIUpdate(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderAppointmentContainer.</summary>
        public void RenderAppointmentContainer() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderLeftIndent.</summary>
        public void RenderLeftIndent(TypedSource<ElementObject> tr) => Method([(Arg<ElementObject>)tr]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> content, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)content, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's unWireEvents.</summary>
        public void UnWireEvents() => Method();

        /// <summary>Mirrors EJ2's updateClassList.</summary>
        public void UpdateClassList<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's updateSelectedCellClass.</summary>
        public void UpdateSelectedCellClass<TRow>(Arg<FusionScheduleTdData<TRow>> data) => Method([data]);

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>timeline views.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TimelineViews")]
    public sealed class TimelineViews : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's baseCssClass.</summary>
        public Property<string> BaseCssClass => Property<string>();

        /// <summary>Mirrors EJ2's changeCurrentTimePosition.</summary>
        public void ChangeCurrentTimePosition() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createAllDayRow.</summary>
        public void CreateAllDayRow<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> tdData) => Method([(Arg<ElementObject>)table, tdData]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> tdData, Arg<FusionScheduleTimeSlotData<TRow>> r, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([tdData, r, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTd.</summary>
        public ElementObject CreateTd<TRow>(Arg<FusionScheduleTdData<TRow>> td) => ReturnedObject<ElementObject>([td]);

        /// <summary>Mirrors EJ2's currentTimeIndicatorTimer.</summary>
        public Property<double> CurrentTimeIndicatorTimer => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentTdClass.</summary>
        public MethodResult<IReadOnlyList<string>> GetContentTdClass<TRow>(Arg<FusionScheduleTimeSlotData<TRow>> r) => Method<IReadOnlyList<string>>([r]);

        /// <summary>Mirrors EJ2's getCurrentTimeIndicatorIndex.</summary>
        public MethodResult<IReadOnlyList<int>> GetCurrentTimeIndicatorIndex() => Method<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour, Arg<string> workEndHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour, workEndHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getScrollableElement.</summary>
        public ElementObject GetScrollableElement() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>(TypedSource<CallbackFunction?> handler) => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>([(Arg<CallbackFunction?>)handler]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>() => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>();

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTopFromDateTime.</summary>
        public MethodResult<double> GetTopFromDateTime(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeCurrentTimeIndicatorElements.</summary>
        public void RemoveCurrentTimeIndicatorElements() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderContentTable.</summary>
        public void RenderContentTable(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderEvents.</summary>
        public void RenderEvents() => Method();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate]);

        /// <summary>Mirrors EJ2's scrollToWorkHour.</summary>
        public void ScrollToWorkHour() => Method();

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> element, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)element, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>timeline year view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TimelineYear")]
    public sealed class TimelineYear : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's columnCount.</summary>
        public Property<int> ColumnCount => Property<int>();

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableColGroup.</summary>
        public HTEle CreateTableColGroup(Arg<int> count) => ReturnedObject<HTEle>([count]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> startHour, Arg<string> endHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, startHour, endHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> startHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, startHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getMonthDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetMonthDates(Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([date]);

        /// <summary>Mirrors EJ2's getMonthName.</summary>
        public MethodResult<string> GetMonthName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getMonths.</summary>
        public MethodResult<IReadOnlyList<double>> GetMonths() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getRowColumnCount.</summary>
        public MethodResult<int> GetRowColumnCount(Arg<string> type) => Method<int>([type]);

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getScrollableElement.</summary>
        public ElementObject GetScrollableElement() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's onContentScroll.</summary>
        public void OnContentScroll(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's onDataReady.</summary>
        public void OnDataReady(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's onScrollUiUpdate.</summary>
        public void OnScrollUiUpdate(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderCalendarContent.</summary>
        public HTEle RenderCalendarContent(Arg<DateTime> currentDate) => ReturnedObject<HTEle>([currentDate]);

        /// <summary>Mirrors EJ2's renderCalendarHeader.</summary>
        public HTEle RenderCalendarHeader(Arg<DateTime> currentDate) => ReturnedObject<HTEle>([currentDate]);

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent(TypedSource<HTEle> contentWrapper) => Method([(Arg<HTEle>)contentWrapper]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader(TypedSource<HTEle> headerWrapper) => Method([(Arg<HTEle>)headerWrapper]);

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> className) => Method([className]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceContent.</summary>
        public void RenderResourceContent(TypedSource<HTEle> wrapper, TypedSource<HTMLTableSectionElement> monthBody, TypedSource<HTMLTableSectionElement> contentBody) => Method([(Arg<HTEle>)wrapper, (Arg<HTMLTableSectionElement>)monthBody, (Arg<HTMLTableSectionElement>)contentBody]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's rowCount.</summary>
        public Property<int> RowCount => Property<int>();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>An interface that represents time zone and display text for scheduler.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TimezoneFields")]
    public sealed class TimezoneFields : JsObject
    {
        /// <summary>Assigns the timezone display text.</summary>
        public Property<string> Text => Property<string>(name: "Text");

        /// <summary>Assigns the [IANA](https://docs.actian.com/ingres/11.0/index.html#page/Ing_Install/IANA_World_Regions_and_Time_Zone_Names.htm) timezone value.</summary>
        public Property<string> Value => Property<string>(name: "Value");
    }

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionScheduleItemAlign> Align => Property<FusionScheduleItemAlign>(optional: true);

        /// <summary>Event triggers when click the toolbar item.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the unique name for each toolbar item rendered in Schedule.</summary>
        public Property<FusionScheduleToolbarName> Name => Property<FusionScheduleToolbarName>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionScheduleOverflowOption> Overflow => Property<FusionScheduleOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionScheduleDisplayMode> ShowTextOn => Property<FusionScheduleDisplayMode>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> SuffixIcon => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the Toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on hovering the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specifies the types of command to be rendered in the Toolbar.</summary>
        public Property<FusionScheduleItemType> Type => Property<FusionScheduleItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>An interface that holds the options for the tooltip event in the Schedule component.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TooltipOpenEventArgs")]
    public sealed class TooltipOpenEventArgs : JsObject
    {
        /// <summary>Determines whether the tooltip should be canceled or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>The content to be displayed in the tooltip.</summary>
        public HTEle Content => LiveObject<HTEle>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>The target element that triggered the tooltip.</summary>
        public HTEle Target => LiveObject<HTEle>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The content to be displayed in the tooltip.</summary>
        public ReadOnly<HTEle?> ContentSource => ReadOnly<HTEle?>(name: "content", optional: true);

        /// <summary>The target element that triggered the tooltip.</summary>
        public ReadOnly<HTEle?> TargetSource => ReadOnly<HTEle?>(name: "target", optional: true);
    }

    /// <summary>Time zone.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Timezone")]
    public sealed class TimezoneObject : JsObject
    {
        /// <summary>Mirrors EJ2's add.</summary>
        public MethodResult<DateTime> Add(Arg<DateTime> date, Arg<string> timezone) => Method<DateTime>([date, timezone]);

        /// <summary>Mirrors EJ2's convert.</summary>
        public MethodResult<DateTime> Convert(Arg<DateTime> date, Arg<double> fromOffset, Arg<double> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's convert.</summary>
        public MethodResult<DateTime> Convert(Arg<DateTime> date, Arg<double> fromOffset, Arg<string> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's convert.</summary>
        public MethodResult<DateTime> Convert(Arg<DateTime> date, Arg<string> fromOffset, Arg<double> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's convert.</summary>
        public MethodResult<DateTime> Convert(Arg<DateTime> date, Arg<string> fromOffset, Arg<string> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's getLocalTimezoneName.</summary>
        public MethodResult<string> GetLocalTimezoneName() => Method<string>();

        /// <summary>Mirrors EJ2's offset.</summary>
        public MethodResult<double> Offset(Arg<DateTime> date, Arg<string> timezone) => Method<double>([date, timezone]);

        /// <summary>Mirrors EJ2's remove.</summary>
        public MethodResult<DateTime> Remove(Arg<DateTime> date, Arg<string> timezone) => Method<DateTime>([date, timezone]);

        /// <summary>Mirrors EJ2's removeLocalOffset.</summary>
        public MethodResult<DateTime> RemoveLocalOffset(Arg<DateTime> date) => Method<DateTime>([date]);

        /// <summary>Mirrors EJ2's timezoneData.</summary>
        public LiveObjects<TimezoneFields> TimezoneData => LiveObjects<TimezoneFields>();
    }

    /// <summary>What EJ2 passes or holds as UIStateArgs.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "UIStateArgs")]
    public sealed class UIStateArgs : JsObject
    {
        /// <summary>Mirrors EJ2's action.</summary>
        public Property<bool> Action => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's expand.</summary>
        public Property<bool> Expand => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's groupIndex.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's isBlock.</summary>
        public Property<bool> IsBlock => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isCustomMonth.</summary>
        public Property<bool> IsCustomMonth => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isGroupAdaptive.</summary>
        public Property<bool> IsGroupAdaptive => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isIgnoreOccurrence.</summary>
        public Property<bool> IsIgnoreOccurrence => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isInitial.</summary>
        public Property<bool> IsInitial => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPreventEventRefresh.</summary>
        public Property<bool> IsPreventEventRefresh => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPreventTimezone.</summary>
        public Property<bool> IsPreventTimezone => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isSwipeScroll.</summary>
        public Property<bool> IsSwipeScroll => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isTapHold.</summary>
        public Property<bool> IsTapHold => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isTouchScroll.</summary>
        public Property<bool> IsTouchScroll => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isTransformed.</summary>
        public Property<bool> IsTransformed => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's scheduleHeight.</summary>
        public Property<double> ScheduleHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Views.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ViewsModel")]
    public sealed class ViewsModel : JsObject
    {
        /// <summary>Specifies whether overlapping appointments are allowed within the same time slot in the Scheduler.</summary>
        public Property<bool> AllowOverlap => Property<bool>(optional: true);

        /// <summary>It is used to allow or disallow the virtual scrolling functionality.</summary>
        public Property<bool> AllowVirtualScrolling => Property<bool>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public WriteOnly<string> CellHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the month date cells.</summary>
        public Callback<CellHeaderTemplateArgs, string> CellHeaderTemplateCallback => Callback<CellHeaderTemplateArgs, string>(name: "cellHeaderTemplate", optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public WriteOnly<string> CellTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized work cells on the Schedule.</summary>
        public Callback<CellTemplateArgs, string> CellTemplateCallback => Callback<CellTemplateArgs, string>(name: "cellTemplate", optional: true);

        /// <summary>By default, Schedule follows the date-format as per the default culture assigned to it.</summary>
        public Property<string?> DateFormat => Property<string?>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public WriteOnly<string> DateHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the date header cells.</summary>
        public Callback<DateHeaderTemplateArgs, string> DateHeaderTemplateCallback => Callback<DateHeaderTemplateArgs, string>(name: "dateHeaderTemplate", optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public WriteOnly<string> DateRangeTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the header date range.</summary>
        public Callback<DateRangeTemplateArgs, string> DateRangeTemplateCallback => Callback<DateRangeTemplateArgs, string>(name: "dateRangeTemplate", optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public WriteOnly<string> DayHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public Callback<DayHeaderTemplateArgs, string> DayHeaderTemplateCallback => Callback<DayHeaderTemplateArgs, string>(name: "dayHeaderTemplate", optional: true);

        /// <summary>Specifies the starting week date at an initial rendering of month view.</summary>
        public Property<DateTime?> DisplayDate => Property<DateTime?>(optional: true);

        /// <summary>When the same view is customized with different intervals, this property allows the user to set different display name for those views.</summary>
        public Property<string?> DisplayName => Property<string?>(optional: true);

        /// <summary>Enables the lazy loading of events for scrolling actions only when the resources grouping property is enabled.</summary>
        public Property<bool> EnableLazyLoading => Property<bool>(optional: true);

        /// <summary>It is used to specify the end hour, at which the Schedule ends.</summary>
        public Property<string> EndHour => Property<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the event background.</summary>
        public WriteOnly<string> EventTemplate => WriteOnly<string>(optional: true);

        /// <summary>This option allows the user to set the first day of a week on Schedule.</summary>
        public Property<double> FirstDayOfWeek => Property<double>(optional: true);

        /// <summary>This property helps render the year view customized months.</summary>
        public Property<double> FirstMonthOfYear => Property<double>(optional: true);

        /// <summary>Allows to set different resource grouping options on all available schedule view modes.</summary>
        public GroupModel Group => LiveObject<GroupModel>(optional: true);

        /// <summary>The template option which is used to render the customized header indent cell on the schedule.</summary>
        public WriteOnly<string> HeaderIndentTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized header indent cell on the schedule.</summary>
        public Callback<HeaderIndentTemplateArgs, string> HeaderIndentTemplateCallback => Callback<HeaderIndentTemplateArgs, string>(name: "headerIndentTemplate", optional: true);

        /// <summary>Allows defining the collection of custom header rows to display the year, month, week, date and hour label as an individual row on the timeline view of the scheduler.</summary>
        public LiveObjects<HeaderRowsModel> HeaderRows => LiveObjects<HeaderRowsModel>(optional: true);

        /// <summary>It accepts the number value denoting to include the number of days, weeks, workweeks or months on the defined view type.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>To denote whether the view name given on the option is active or not.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Specifies the maximum number of events to be displayed in a single row.</summary>
        public Property<double?> MaxEventsPerRow => Property<double?>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public WriteOnly<string> MonthHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>It accepts either the string or HTMLElement as template design content and parse it appropriately before displaying it onto the Year view day cell header.</summary>
        public Callback<MonthHeaderTemplateArgs, string> MonthHeaderTemplateCallback => Callback<MonthHeaderTemplateArgs, string>(name: "monthHeaderTemplate", optional: true);

        /// <summary>This option allows the user to set the number of months count to be displayed on the Schedule.</summary>
        public Property<int> MonthsCount => Property<int>(optional: true);

        /// <summary>This property customizes the number of weeks that are shown in month view.</summary>
        public Property<double> NumberOfWeeks => Property<double>(optional: true);

        /// <summary>It accepts the schedule view name, based on which we can define with its related properties in a single object.</summary>
        public Property<FusionScheduleView?> Option => Property<FusionScheduleView?>(optional: true);

        /// <summary>It is used to specify the year view rendering orientation on the schedule.</summary>
        public Property<FusionScheduleOrientation> Orientation => Property<FusionScheduleOrientation>(optional: true);

        /// <summary>Specifies the number of additional rows or columns to render outside the visible area during virtual scrolling.</summary>
        public Property<int> OverscanCount => Property<int>(optional: true);

        /// <summary>When set to true, displays a quick popup with cell or event details on single clicking over the cells or on events.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>The template option which is used to render the customized header cells on the schedule.</summary>
        public WriteOnly<string> ResourceHeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>The template option which is used to render the customized header cells on the schedule.</summary>
        public Callback<ResourceHeaderTemplateArgs, string> ResourceHeaderTemplateCallback => Callback<ResourceHeaderTemplateArgs, string>(name: "resourceHeaderTemplate", optional: true);

        /// <summary>When set to true, displays the week number of the current view date range.</summary>
        public Property<bool> ShowWeekNumber => Property<bool>(optional: true);

        /// <summary>When set to false, it hides the weekend days of a week from the Schedule.</summary>
        public Property<bool> ShowWeekend => Property<bool>(optional: true);

        /// <summary>It is used to specify the starting hour, from which the Schedule starts to display.</summary>
        public Property<string> StartHour => Property<string>(optional: true);

        /// <summary>By default, Schedule follows the time-format as per the default culture assigned to it.</summary>
        public Property<string?> TimeFormat => Property<string?>(optional: true);

        /// <summary>Allows to set different timescale configuration on each applicable view modes such as day, week and work week.</summary>
        public TimeScaleModel TimeScale => LiveObject<TimeScaleModel>(optional: true);

        /// <summary>It is used to set the working days on schedule.</summary>
        public Property<IReadOnlyList<double>> WorkDays => Property<IReadOnlyList<double>>(optional: true);
    }

    /// <summary>Virtual Scroll.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "VirtualScroll")]
    public sealed class VirtualScroll : JsObject
    {
        /// <summary>Mirrors EJ2's bufferCount.</summary>
        public Property<int> BufferCount => Property<int>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's enableTransition.</summary>
        public Property<bool> EnableTransition => Property<bool>();

        /// <summary>Mirrors EJ2's existingDataCollection.</summary>
        public LiveObjects<TdData> ExistingDataCollection => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's getRenderedCount.</summary>
        public MethodResult<int> GetRenderedCount() => Method<int>();

        /// <summary>Mirrors EJ2's isHorizontalScroll.</summary>
        public Property<bool> IsHorizontalScroll => Property<bool>();

        /// <summary>Mirrors EJ2's isRemoteRefresh.</summary>
        public Property<bool> IsRemoteRefresh => Property<bool>();

        /// <summary>Mirrors EJ2's refreshLayout.</summary>
        public void RefreshLayout() => Method();

        /// <summary>Mirrors EJ2's renderVirtualTrack.</summary>
        public void RenderVirtualTrack(TypedSource<ElementObject> contentWrap) => Method([(Arg<ElementObject>)contentWrap]);

        /// <summary>Mirrors EJ2's setItemSize.</summary>
        public void SetItemSize() => Method();

        /// <summary>Mirrors EJ2's setRenderedDates.</summary>
        public void SetRenderedDates<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> resCollection) => Method([resCollection]);

        /// <summary>Mirrors EJ2's updateContent.</summary>
        public void UpdateContent<TRow>(TypedSource<HTEle> resWrap, TypedSource<HTEle> conWrap, TypedSource<HTEle> eventWrap, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> resCollection) => Method([(Arg<HTEle>)resWrap, (Arg<HTEle>)conWrap, (Arg<HTEle>)eventWrap, resCollection]);

        /// <summary>Mirrors EJ2's updateFocusedWorkCell.</summary>
        public void UpdateFocusedWorkCell() => Method();

        /// <summary>Mirrors EJ2's updateVirtualScrollHeight.</summary>
        public void UpdateVirtualScrollHeight() => Method();

        /// <summary>Mirrors EJ2's updateVirtualTrackHeight.</summary>
        public void UpdateVirtualTrackHeight(TypedSource<HTEle> wrap) => Method([(Arg<HTEle>)wrap]);

        /// <summary>Mirrors EJ2's virtualScrolling.</summary>
        public void VirtualScrolling() => Method();
    }

    /// <summary>An interface that holds options of virtual scroll action.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ScrollEventArgs")]
    public sealed class ScrollEventArgs : JsObject
    {
        /// <summary>Returns the end date from the active view of scheduler.</summary>
        public Property<DateTime> EndDate => Property<DateTime>();

        /// <summary>Returns the group index of last resource which is currently being rendered.</summary>
        public Property<int> EndIndex => Property<int>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the start date from the active view of scheduler.</summary>
        public Property<DateTime> StartDate => Property<DateTime>();

        /// <summary>Returns the group index of first resource which is currently being rendered.</summary>
        public Property<int> StartIndex => Property<int>();
    }

    /// <summary>week view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Week")]
    public sealed class Week : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's baseCssClass.</summary>
        public Property<string> BaseCssClass => Property<string>();

        /// <summary>Mirrors EJ2's changeCurrentTimePosition.</summary>
        public void ChangeCurrentTimePosition() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createAllDayRow.</summary>
        public void CreateAllDayRow<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> tdData) => Method([(Arg<ElementObject>)table, tdData]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> tdData, Arg<FusionScheduleTimeSlotData<TRow>> r, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([tdData, r, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTd.</summary>
        public ElementObject CreateTd<TRow>(Arg<FusionScheduleTdData<TRow>> td) => ReturnedObject<ElementObject>([td]);

        /// <summary>Mirrors EJ2's currentTimeIndicatorTimer.</summary>
        public Property<double> CurrentTimeIndicatorTimer => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentTdClass.</summary>
        public MethodResult<IReadOnlyList<string>> GetContentTdClass<TRow>(Arg<FusionScheduleTimeSlotData<TRow>> r) => Method<IReadOnlyList<string>>([r]);

        /// <summary>Mirrors EJ2's getCurrentTimeIndicatorIndex.</summary>
        public MethodResult<IReadOnlyList<int>> GetCurrentTimeIndicatorIndex() => Method<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour, Arg<string> workEndHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour, workEndHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getScrollableElement.</summary>
        public ElementObject GetScrollableElement() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>(TypedSource<CallbackFunction?> handler) => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>([(Arg<CallbackFunction?>)handler]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>() => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>();

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTopFromDateTime.</summary>
        public MethodResult<double> GetTopFromDateTime(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeCurrentTimeIndicatorElements.</summary>
        public void RemoveCurrentTimeIndicatorElements() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderContentTable.</summary>
        public void RenderContentTable(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderEvents.</summary>
        public void RenderEvents() => Method();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour) => Method([hour]);

        /// <summary>Mirrors EJ2's scrollToWorkHour.</summary>
        public void ScrollToWorkHour() => Method();

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> element, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)element, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Work cell interactions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "WorkCellInteraction")]
    public sealed class WorkCellInteraction : JsObject
    {
        /// <summary>Mirrors EJ2's cellDblClick.</summary>
        public void CellDblClick(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's cellMouseDown.</summary>
        public void CellMouseDown(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
    }

    /// <summary>Interface for a class WorkHours.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "WorkHoursModel")]
    public sealed class WorkHoursModel : JsObject
    {
        /// <summary>It accepts the time string in short skeleton format Hm and usually denotes the end of the working hour range.</summary>
        public Property<string> End => Property<string>(optional: true);

        /// <summary>When set to true, highlights the cells of working hour range with an active color.</summary>
        public Property<bool> Highlight => Property<bool>(optional: true);

        /// <summary>It accepts the time string in short skeleton format Hm and usually denotes the start of the working hour range.</summary>
        public Property<string> Start => Property<string>(optional: true);
    }

    /// <summary>work week view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "WorkWeek")]
    public sealed class WorkWeek : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's baseCssClass.</summary>
        public Property<string> BaseCssClass => Property<string>();

        /// <summary>Mirrors EJ2's changeCurrentTimePosition.</summary>
        public void ChangeCurrentTimePosition() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createAllDayRow.</summary>
        public void CreateAllDayRow<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> tdData) => Method([(Arg<ElementObject>)table, tdData]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createContentTd.</summary>
        public ElementObject CreateContentTd<TRow>(Arg<FusionScheduleTdData<TRow>> tdData, Arg<FusionScheduleTimeSlotData<TRow>> r, TypedSource<ElementObject> td) => ReturnedObject<ElementObject>([tdData, r, (Arg<ElementObject>)td]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTd.</summary>
        public ElementObject CreateTd<TRow>(Arg<FusionScheduleTdData<TRow>> td) => ReturnedObject<ElementObject>([td]);

        /// <summary>Mirrors EJ2's currentTimeIndicatorTimer.</summary>
        public Property<double> CurrentTimeIndicatorTimer => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getContentTdClass.</summary>
        public MethodResult<IReadOnlyList<string>> GetContentTdClass<TRow>(Arg<FusionScheduleTimeSlotData<TRow>> r) => Method<IReadOnlyList<string>>([r]);

        /// <summary>Mirrors EJ2's getCurrentTimeIndicatorIndex.</summary>
        public MethodResult<IReadOnlyList<int>> GetCurrentTimeIndicatorIndex() => Method<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour, Arg<string> workEndHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour, workEndHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> workStartHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, workStartHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getLeftPanelElement.</summary>
        public HTEle GetLeftPanelElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getScrollableElement.</summary>
        public ElementObject GetScrollableElement() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>(TypedSource<CallbackFunction?> handler) => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>([(Arg<CallbackFunction?>)handler]);

        /// <summary>Mirrors EJ2's getTimeSlotRows.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>> GetTimeSlotRows<TRow>() => Method<IReadOnlyList<FusionScheduleTimeSlotData<TRow>>>();

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTopFromDateTime.</summary>
        public MethodResult<double> GetTopFromDateTime(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeCurrentTimeIndicatorElements.</summary>
        public void RemoveCurrentTimeIndicatorElements() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent() => Method();

        /// <summary>Mirrors EJ2's renderContentArea.</summary>
        public ElementObject RenderContentArea() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderContentTable.</summary>
        public void RenderContentTable(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderDatesHeader.</summary>
        public ElementObject RenderDatesHeader() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's renderEvents.</summary>
        public void RenderEvents() => Method();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader() => Method();

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollLeftPanel.</summary>
        public void ScrollLeftPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour, Arg<DateTime> scrollDate) => Method([hour, scrollDate]);

        /// <summary>Mirrors EJ2's scrollToHour.</summary>
        public void ScrollToHour(Arg<string> hour) => Method([hour]);

        /// <summary>Mirrors EJ2's scrollToWorkHour.</summary>
        public void ScrollToWorkHour() => Method();

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setContentHeight.</summary>
        public void SetContentHeight(TypedSource<HTEle> element, TypedSource<HTEle> leftPanelElement, Arg<double> height) => Method([(Arg<HTEle>)element, (Arg<HTEle>)leftPanelElement, height]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>year view.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Year")]
    public sealed class Year : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's columnCount.</summary>
        public Property<int> ColumnCount => Property<int>();

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableColGroup.</summary>
        public HTEle CreateTableColGroup(Arg<int> count) => ReturnedObject<HTEle>([count]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> startHour, Arg<string> endHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, startHour, endHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays, Arg<string> startHour) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays, startHour]);

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndDateFromStartDate.</summary>
        public MethodResult<DateTime> GetEndDateFromStartDate(Arg<DateTime> start) => Method<DateTime>([start]);

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getMonthDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetMonthDates(Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([date]);

        /// <summary>Mirrors EJ2's getMonthName.</summary>
        public MethodResult<string> GetMonthName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getMonths.</summary>
        public MethodResult<IReadOnlyList<double>> GetMonths() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getRowColumnCount.</summary>
        public MethodResult<int> GetRowColumnCount(Arg<string> type) => Method<int>([type]);

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isInverseTableSelect.</summary>
        public Property<bool> IsInverseTableSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's onContentScroll.</summary>
        public void OnContentScroll(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's onDataReady.</summary>
        public void OnDataReady(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's onScrollUiUpdate.</summary>
        public void OnScrollUiUpdate(Arg<FusionScheduleNotifyEventArgs> args) => Method([args]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's renderCalendarContent.</summary>
        public HTEle RenderCalendarContent(Arg<DateTime> currentDate) => ReturnedObject<HTEle>([currentDate]);

        /// <summary>Mirrors EJ2's renderCalendarHeader.</summary>
        public HTEle RenderCalendarHeader(Arg<DateTime> currentDate) => ReturnedObject<HTEle>([currentDate]);

        /// <summary>Mirrors EJ2's renderContent.</summary>
        public void RenderContent(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderHeader.</summary>
        public void RenderHeader(TypedSource<HTEle> headerWrapper) => Method([(Arg<HTEle>)headerWrapper]);

        /// <summary>Mirrors EJ2's renderLayout.</summary>
        public void RenderLayout(Arg<string> className) => Method([className]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's rowCount.</summary>
        public Property<int> RowCount => Property<int>();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewClass.</summary>
        public Property<string> ViewClass => Property<string>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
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

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionScheduleItemAlign> Align => Property<FusionScheduleItemAlign>(optional: true);

        /// <summary>Event triggers when click the toolbar item.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionScheduleOverflowOption> Overflow => Property<FusionScheduleOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionScheduleDisplayMode> ShowTextOn => Property<FusionScheduleDisplayMode>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> SuffixIcon => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the Toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on hovering the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specifies the types of command to be rendered in the Toolbar.</summary>
        public Property<FusionScheduleItemType> Type => Property<FusionScheduleItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as TdData.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "TdData")]
    public sealed class TdData : JsObject
    {
        /// <summary>Mirrors EJ2's className.</summary>
        public Property<IReadOnlyList<string>> ClassName => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's colSpan.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's date.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's endHour.</summary>
        public Property<DateTime> EndHour => Property<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's groupIndex.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's groupOrder.</summary>
        public Property<IReadOnlyList<string>> GroupOrder => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>(optional: true);

        /// <summary>Mirrors EJ2's resource.</summary>
        public ResourcesModel Resource => LiveObject<ResourcesModel>(optional: true);

        /// <summary>Mirrors EJ2's resourceLevelIndex.</summary>
        public Property<int> ResourceLevelIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's rowSpan.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's startHour.</summary>
        public Property<DateTime> StartHour => Property<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Mirrors EJ2's workDays.</summary>
        public Property<IReadOnlyList<double>> WorkDays => Property<IReadOnlyList<double>>(optional: true);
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

    /// <summary>What EJ2 passes or holds as CrudAction.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "CrudAction")]
    public sealed class CrudAction : JsObject
    {
        /// <summary>Mirrors EJ2's isCrudAction.</summary>
        public Property<bool> IsCrudAction => Property<bool>();

        /// <summary>Mirrors EJ2's sourceEvent.</summary>
        public LiveObjects<TdData> SourceEvent => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's targetEvent.</summary>
        public LiveObjects<TdData> TargetEvent => LiveObjects<TdData>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.ReturnType.query.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.ReturnType.query")]
    public sealed class ReturnTypeQuery : JsObject
    {
        /// <summary>Gets fKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FKey => Property<string>();

        /// <summary>Gets isChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChild => Property<bool>();

        /// <summary>Gets key, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Key => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as CallbackFunction.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "CallbackFunction")]
    public sealed class CallbackFunction : JsObject
    {
        /// <summary>Mirrors EJ2's length.</summary>
        public ReadOnly<int> Length => ReadOnly<int>();

        /// <summary>Returns the name of the function.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Returns a string representation of a function.</summary>
        public MethodResult<string> ToStringValue() => Method<string>(name: "toString");
    }

    /// <summary>An interface that holds options to control the navigation, while performing drag action on appointments.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "NavigateOptions")]
    public sealed class NavigateOptions : JsObject
    {
        /// <summary>Allows to enable or disable the auto navigation while performing drag action on appointments.</summary>
        public Property<bool> Enable => Property<bool>();

        /// <summary>Allows to define the time delay value while navigating.</summary>
        public Property<double> TimeDelay => Property<double>();
    }

    /// <summary>An interface that holds options to control the scrolling action while performing drag and resizing action on appointments.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ScrollOptions")]
    public sealed class ScrollOptions : JsObject
    {
        /// <summary>Allows to enable or disable the auto scrolling while performing drag and resizing action on appointments.</summary>
        public Property<bool> Enable => Property<bool>();

        /// <summary>Allows to define the scroll step value.</summary>
        public Property<double> ScrollBy => Property<double>();

        /// <summary>Allows to define the time delay value while scrolling.</summary>
        public Property<double> TimeDelay => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ActionBaseArgs.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ActionBaseArgs")]
    public sealed class ActionBaseArgs : JsObject
    {
        /// <summary>Mirrors EJ2's X.</summary>
        public Property<double> X => Property<double>(name: "X", optional: true);

        /// <summary>Mirrors EJ2's Y.</summary>
        public Property<double> Y => Property<double>(name: "Y", optional: true);

        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's actionIndex.</summary>
        public Property<int> ActionIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's cellHeight.</summary>
        public Property<double> CellHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's cellWidth.</summary>
        public Property<double> CellWidth => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's clone.</summary>
        public HTEle Clone => LiveObject<HTEle>(optional: true);

        /// <summary>Mirrors EJ2's cloneElement.</summary>
        public LiveObjects<HTEle> CloneElement => LiveObjects<HTEle>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Mirrors EJ2's end.</summary>
        public Property<DateTime> End => Property<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's excludeSelectors.</summary>
        public Property<string> ExcludeSelectors => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's groupIndex.</summary>
        public Property<int> GroupIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's interval.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's isAllDay.</summary>
        public Property<bool> IsAllDay => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's navigation.</summary>
        public NavigateOptions Navigation => LiveObject<NavigateOptions>(optional: true);

        /// <summary>Mirrors EJ2's navigationInterval.</summary>
        public Property<double> NavigationInterval => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's originalElement.</summary>
        public LiveObjects<HTEle> OriginalElement => LiveObjects<HTEle>(optional: true);

        /// <summary>Mirrors EJ2's pageX.</summary>
        public Property<double> PageX => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's pageY.</summary>
        public Property<double> PageY => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's scroll.</summary>
        public ScrollOptions Scroll => LiveObject<ScrollOptions>(optional: true);

        /// <summary>Mirrors EJ2's scrollInterval.</summary>
        public Property<double> ScrollInterval => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's slotInterval.</summary>
        public Property<double> SlotInterval => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's start.</summary>
        public Property<DateTime> Start => Property<DateTime>(optional: true);

        /// <summary>Mirrors EJ2's target.</summary>
        public EventTarget Target => LiveObject<EventTarget>(optional: true);

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's clone.</summary>
        public ReadOnly<HTEle?> CloneSource => ReadOnly<HTEle?>(name: "clone", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
    }

    /// <summary>Month view events render.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "MonthEvent")]
    public sealed class MonthEvent : JsObject
    {
        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight, Arg<bool> isScrollUpdate) => Method([selector, eventHeight, eventGap, headerHeight, indHeight, isScrollUpdate]);

        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight) => Method([selector, eventHeight, eventGap, headerHeight, indHeight]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's adjustAppointments.</summary>
        public void AdjustAppointments(Arg<double> conWidth) => Method([conWidth]);

        /// <summary>Mirrors EJ2's allDayExpandScroll.</summary>
        public void AllDayExpandScroll(TypedSource<HTEle> dateHeader) => Method([(Arg<HTEle>)dateHeader]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index, Arg<string> alpha) => Method([(Arg<HTEle>)element, data, type, index, alpha]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index) => Method([(Arg<HTEle>)element, data, type, index]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type) => Method([(Arg<HTEle>)element, data, type]);

        /// <summary>Mirrors EJ2's cellHeight.</summary>
        public Property<double> CellHeight => Property<double>();

        /// <summary>Mirrors EJ2's cellWidth.</summary>
        public Property<double> CellWidth => Property<double>();

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isCloneElement) => ReturnedObject<HTEle>([record, resIndex, isCloneElement]);

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex) => ReturnedObject<HTEle>([record, resIndex]);

        /// <summary>Mirrors EJ2's createBlockAppointmentElement.</summary>
        public HTEle CreateBlockAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isResourceEventTemplate) => ReturnedObject<HTEle>([record, resIndex, isResourceEventTemplate]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type, Arg<int> index) => ReturnedObject<HTEle>([type, index]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type) => ReturnedObject<HTEle>([type]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Mirrors EJ2's dateRender.</summary>
        public Property<IReadOnlyList<DateTime>> DateRender => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's eventHeight.</summary>
        public Property<double> EventHeight => Property<double>();

        /// <summary>Mirrors EJ2's fields.</summary>
        public EventFieldsMapping Fields => LiveObject<EventFieldsMapping>();

        /// <summary>Mirrors EJ2's filterEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

        /// <summary>Mirrors EJ2's filterEventsByResource.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEventsByResource<TRow>(Arg<FusionScheduleTdData<TRow>> resourceTdData) => Method<IReadOnlyList<TRow>>([resourceTdData]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement(Arg<bool> isFocused) => Method([isFocused]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement() => Method();

        /// <summary>Mirrors EJ2's generateGuid.</summary>
        public MethodResult<string> GenerateGuid() => Method<string>();

        /// <summary>Mirrors EJ2's getCellTd.</summary>
        public HTEle GetCellTd(Arg<int> day) => ReturnedObject<HTEle>([day]);

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<double> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<string> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getEventByGuid.</summary>
        public MethodResult<TRow?> GetEventByGuid<TRow>(Arg<string> guid) => Method<TRow?>([guid]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<double> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<string> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventIDType.</summary>
        public MethodResult<string> GetEventIDType() => Method<string>();

        /// <summary>Mirrors EJ2's getEventWidth.</summary>
        public MethodResult<double> GetEventWidth(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> isAllDay, Arg<int> count) => Method<double>([startDate, endDate, isAllDay, count]);

        /// <summary>Mirrors EJ2's getFilterEventsList.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilterEventsList<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Predicate> query) => Method<IReadOnlyList<TRow>>([dataSource, (Arg<Predicate>)query]);

        /// <summary>Mirrors EJ2's getFilteredEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilteredEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<string> groupIndex) => Method<IReadOnlyList<TRow>>([startDate, endDate, groupIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex(Arg<DateTime> date) => Method<int>([date]);

        /// <summary>Mirrors EJ2's getMoreIndicatorElement.</summary>
        public HTEle GetMoreIndicatorElement(Arg<int> count, Arg<DateTime> startDate, Arg<DateTime> endDate) => ReturnedObject<HTEle>([count, startDate, endDate]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<double> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<string> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByRange.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByRange<TRow>(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<IReadOnlyList<TRow>>([startTime, endTime]);

        /// <summary>Mirrors EJ2's getPosition.</summary>
        public MethodResult<double> GetPosition(Arg<DateTime> startTime, Arg<DateTime> endTime, Arg<bool> isAllDay, Arg<int> day) => Method<double>([startTime, endTime, isAllDay, day]);

        /// <summary>Mirrors EJ2's getProcessedEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetProcessedEvents<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getRenderedDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderedDates(Arg<IReadOnlyList<DateTime>> dateRender) => Method<IReadOnlyList<DateTime>>([dateRender]);

        /// <summary>Mirrors EJ2's getRowTop.</summary>
        public MethodResult<double> GetRowTop(Arg<int> resIndex) => Method<double>([resIndex]);

        /// <summary>Mirrors EJ2's getSelectedAppointments.</summary>
        public LiveObjects<ElementObject> GetSelectedAppointments() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getSelectedEventElements.</summary>
        public LiveObjects<ElementObject> GetSelectedEventElements(TypedSource<ElementObject> target) => ReturnedObjects<ElementObject>([(Arg<ElementObject>)target]);

        /// <summary>Mirrors EJ2's getSelectedEvents.</summary>
        public EventClickArgs GetSelectedEvents() => ReturnedObject<EventClickArgs>();

        /// <summary>Mirrors EJ2's getSlotDates.</summary>
        public void GetSlotDates(Arg<IReadOnlyList<double>> workDays) => Method([workDays]);

        /// <summary>Mirrors EJ2's getSlotDates.</summary>
        public void GetSlotDates() => Method();

        /// <summary>Mirrors EJ2's getSmallestMissingNumber.</summary>
        public MethodResult<double> GetSmallestMissingNumber(Arg<IReadOnlyList<double>> array) => Method<double>([array]);

        /// <summary>Mirrors EJ2's groupOrder.</summary>
        public Property<IReadOnlyList<string>> GroupOrder => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's inlineValue.</summary>
        public Property<bool> InlineValue => Property<bool>();

        /// <summary>Mirrors EJ2's maxHeight.</summary>
        public Property<bool> MaxHeight => Property<bool>();

        /// <summary>Mirrors EJ2's maxOrIndicator.</summary>
        public Property<bool> MaxOrIndicator => Property<bool>();

        /// <summary>Mirrors EJ2's moreIndicatorClick.</summary>
        public void MoreIndicatorClick(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's moreIndicatorHeight.</summary>
        public Property<double> MoreIndicatorHeight => Property<double>();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's removeHeightProperty.</summary>
        public void RemoveHeightProperty(Arg<string> selector) => Method([selector]);

        /// <summary>Mirrors EJ2's removeSelectedAppointmentClass.</summary>
        public void RemoveSelectedAppointmentClass() => Method();

        /// <summary>Mirrors EJ2's renderAppointments.</summary>
        public void RenderAppointments() => Method();

        /// <summary>Mirrors EJ2's renderBlockIndicator.</summary>
        public void RenderBlockIndicator(TypedSource<HTEle> cellTd, Arg<double> position, Arg<int> resIndex) => Method([(Arg<HTEle>)cellTd, position, resIndex]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderEventsHandler.</summary>
        public void RenderEventsHandler<TRow>(Arg<IReadOnlyList<DateTime>> dateRender, Arg<IReadOnlyList<double>> workDays, Arg<FusionScheduleTdData<TRow>> resData) => Method([dateRender, workDays, resData]);

        /// <summary>Mirrors EJ2's renderEventsHandler.</summary>
        public void RenderEventsHandler(Arg<IReadOnlyList<DateTime>> dateRender, Arg<IReadOnlyList<double>> workDays) => Method([dateRender, workDays]);

        /// <summary>Mirrors EJ2's renderResourceEvents.</summary>
        public void RenderResourceEvents() => Method();

        /// <summary>Mirrors EJ2's renderType.</summary>
        public Property<string> RenderType => Property<string>();

        /// <summary>Mirrors EJ2's setMaxEventHeight.</summary>
        public void SetMaxEventHeight(TypedSource<HTEle> @event, TypedSource<HTEle> cell) => Method([(Arg<HTEle>)@event, (Arg<HTEle>)cell]);

        /// <summary>Mirrors EJ2's setWrapperAttributes.</summary>
        public void SetWrapperAttributes(TypedSource<HTEle> appointmentWrapper, Arg<int> resIndex) => Method([(Arg<HTEle>)appointmentWrapper, resIndex]);

        /// <summary>Mirrors EJ2's slots.</summary>
        public Property<IReadOnlyList<double>> Slots => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's timezonePropertyChange.</summary>
        public void TimezonePropertyChange(Arg<string> oldTimezone) => Method([oldTimezone]);

        /// <summary>Mirrors EJ2's updateBlockElements.</summary>
        public void UpdateBlockElements() => Method();

        /// <summary>Mirrors EJ2's updateCellHeight.</summary>
        public void UpdateCellHeight(TypedSource<HTEle> cell, Arg<double> height) => Method([(Arg<HTEle>)cell, height]);

        /// <summary>Mirrors EJ2's wireAppointmentEvents.</summary>
        public void WireAppointmentEvents(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's withIndicator.</summary>
        public Property<bool> WithIndicator => Property<bool>();

        /// <summary>Mirrors EJ2's workCells.</summary>
        public LiveObjects<HTEle> WorkCells => LiveObjects<HTEle>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as ResizeEdges.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "ResizeEdges")]
    public sealed class ResizeEdges : JsObject
    {
        /// <summary>Mirrors EJ2's bottom.</summary>
        public Property<bool> Bottom => Property<bool>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<bool> Left => Property<bool>();

        /// <summary>Mirrors EJ2's right.</summary>
        public Property<bool> Right => Property<bool>();

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<bool> Top => Property<bool>();
    }

    /// <summary>Vertical view appointment rendering.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "VerticalEvent")]
    public sealed class VerticalEvent : JsObject
    {
        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight, Arg<bool> isScrollUpdate) => Method([selector, eventHeight, eventGap, headerHeight, indHeight, isScrollUpdate]);

        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight) => Method([selector, eventHeight, eventGap, headerHeight, indHeight]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's allDayElement.</summary>
        public LiveObjects<HTEle> AllDayElement => LiveObjects<HTEle>();

        /// <summary>Mirrors EJ2's allDayExpandScroll.</summary>
        public void AllDayExpandScroll(TypedSource<HTEle> dateHeader) => Method([(Arg<HTEle>)dateHeader]);

        /// <summary>Mirrors EJ2's allDayLevel.</summary>
        public Property<double> AllDayLevel => Property<double>();

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index, Arg<string> alpha) => Method([(Arg<HTEle>)element, data, type, index, alpha]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index) => Method([(Arg<HTEle>)element, data, type, index]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type) => Method([(Arg<HTEle>)element, data, type]);

        /// <summary>Mirrors EJ2's cellHeight.</summary>
        public Property<double> CellHeight => Property<double>();

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement<TRow>(Arg<TRow> record, Arg<bool> isAllDay, Arg<TRow> data, Arg<double> resource) => ReturnedObject<HTEle>([record, isAllDay, data, resource]);

        /// <summary>Mirrors EJ2's createBlockAppointmentElement.</summary>
        public HTEle CreateBlockAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isResourceEventTemplate) => ReturnedObject<HTEle>([record, resIndex, isResourceEventTemplate]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type, Arg<int> index) => ReturnedObject<HTEle>([type, index]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type) => ReturnedObject<HTEle>([type]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Mirrors EJ2's dateRender.</summary>
        public Property<IReadOnlyList<DateTime>> DateRender => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's fields.</summary>
        public EventFieldsMapping Fields => LiveObject<EventFieldsMapping>();

        /// <summary>Mirrors EJ2's filterEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

        /// <summary>Mirrors EJ2's filterEventsByResource.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEventsByResource<TRow>(Arg<FusionScheduleTdData<TRow>> resourceTdData) => Method<IReadOnlyList<TRow>>([resourceTdData]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement(Arg<bool> isFocused) => Method([isFocused]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement() => Method();

        /// <summary>Mirrors EJ2's generateGuid.</summary>
        public MethodResult<string> GenerateGuid() => Method<string>();

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<double> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<string> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getEventByGuid.</summary>
        public MethodResult<TRow?> GetEventByGuid<TRow>(Arg<string> guid) => Method<TRow?>([guid]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<double> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<string> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventIDType.</summary>
        public MethodResult<string> GetEventIDType() => Method<string>();

        /// <summary>Mirrors EJ2's getFilterEventsList.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilterEventsList<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Predicate> query) => Method<IReadOnlyList<TRow>>([dataSource, (Arg<Predicate>)query]);

        /// <summary>Mirrors EJ2's getHeight.</summary>
        public MethodResult<double> GetHeight(Arg<DateTime> start, Arg<DateTime> end) => Method<double>([start, end]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<double> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<string> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByRange.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByRange<TRow>(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<IReadOnlyList<TRow>>([startTime, endTime]);

        /// <summary>Mirrors EJ2's getProcessedEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetProcessedEvents<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getRenderedDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderedDates(Arg<IReadOnlyList<DateTime>> dateRender) => Method<IReadOnlyList<DateTime>>([dateRender]);

        /// <summary>Mirrors EJ2's getSelectedAppointments.</summary>
        public LiveObjects<ElementObject> GetSelectedAppointments() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getSelectedEventElements.</summary>
        public LiveObjects<ElementObject> GetSelectedEventElements(TypedSource<ElementObject> target) => ReturnedObjects<ElementObject>([(Arg<ElementObject>)target]);

        /// <summary>Mirrors EJ2's getSelectedEvents.</summary>
        public EventClickArgs GetSelectedEvents() => ReturnedObject<EventClickArgs>();

        /// <summary>Mirrors EJ2's getSmallestMissingNumber.</summary>
        public MethodResult<double> GetSmallestMissingNumber(Arg<IReadOnlyList<double>> array) => Method<double>([array]);

        /// <summary>Mirrors EJ2's getStartCount.</summary>
        public MethodResult<int> GetStartCount() => Method<int>();

        /// <summary>Mirrors EJ2's getTopValue.</summary>
        public MethodResult<double> GetTopValue(Arg<DateTime> date) => Method<double>([date]);

        /// <summary>Mirrors EJ2's groupOrder.</summary>
        public Property<IReadOnlyList<string>> GroupOrder => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's initializeValues.</summary>
        public void InitializeValues() => Method();

        /// <summary>Mirrors EJ2's isSpannedEvent.</summary>
        public MethodResult<TRow?> IsSpannedEvent<TRow>(Arg<TRow> record, Arg<int> day, Arg<double> resource) => Method<TRow?>([record, day, resource]);

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's removeSelectedAppointmentClass.</summary>
        public void RemoveSelectedAppointmentClass() => Method();

        /// <summary>Mirrors EJ2's renderAppointments.</summary>
        public void RenderAppointments() => Method();

        /// <summary>Mirrors EJ2's resources.</summary>
        public LiveObjects<TdData> Resources => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's setWrapperAttributes.</summary>
        public void SetWrapperAttributes(TypedSource<HTEle> appointmentWrapper, Arg<int> resIndex) => Method([(Arg<HTEle>)appointmentWrapper, resIndex]);

        /// <summary>Mirrors EJ2's slots.</summary>
        public Property<IReadOnlyList<double>> Slots => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's timezonePropertyChange.</summary>
        public void TimezonePropertyChange(Arg<string> oldTimezone) => Method([oldTimezone]);

        /// <summary>Mirrors EJ2's wireAppointmentEvents.</summary>
        public void WireAppointmentEvents(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);
    }

    /// <summary>Year view events render.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "YearEvent")]
    public sealed class YearEvent : JsObject
    {
        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight, Arg<bool> isScrollUpdate) => Method([selector, eventHeight, eventGap, headerHeight, indHeight, isScrollUpdate]);

        /// <summary>Mirrors EJ2's addCellHeight.</summary>
        public void AddCellHeight(Arg<string> selector, Arg<double> eventHeight, Arg<double> eventGap, Arg<double> headerHeight, Arg<double> indHeight) => Method([selector, eventHeight, eventGap, headerHeight, indHeight]);

        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Mirrors EJ2's adjustAppointments.</summary>
        public void AdjustAppointments(Arg<double> conWidth) => Method([conWidth]);

        /// <summary>Mirrors EJ2's allDayExpandScroll.</summary>
        public void AllDayExpandScroll(TypedSource<HTEle> dateHeader) => Method([(Arg<HTEle>)dateHeader]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index, Arg<string> alpha) => Method([(Arg<HTEle>)element, data, type, index, alpha]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type, Arg<IReadOnlyList<string>> index) => Method([(Arg<HTEle>)element, data, type, index]);

        /// <summary>Mirrors EJ2's applyResourceColor.</summary>
        public void ApplyResourceColor<TRow>(TypedSource<HTEle> element, Arg<TRow> data, Arg<string> type) => Method([(Arg<HTEle>)element, data, type]);

        /// <summary>Mirrors EJ2's cellHeader.</summary>
        public Property<double> CellHeader => Property<double>();

        /// <summary>Mirrors EJ2's cellHeight.</summary>
        public Property<double> CellHeight => Property<double>();

        /// <summary>Mirrors EJ2's cellWidth.</summary>
        public Property<double> CellWidth => Property<double>();

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isCloneElement) => ReturnedObject<HTEle>([record, resIndex, isCloneElement]);

        /// <summary>Mirrors EJ2's createAppointmentElement.</summary>
        public HTEle CreateAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex) => ReturnedObject<HTEle>([record, resIndex]);

        /// <summary>Mirrors EJ2's createBlockAppointmentElement.</summary>
        public HTEle CreateBlockAppointmentElement<TRow>(Arg<TRow> record, Arg<int> resIndex, Arg<bool> isResourceEventTemplate) => ReturnedObject<HTEle>([record, resIndex, isResourceEventTemplate]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type, Arg<int> index) => ReturnedObject<HTEle>([type, index]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper(Arg<string> type) => ReturnedObject<HTEle>([type]);

        /// <summary>Mirrors EJ2's createEventWrapper.</summary>
        public HTEle CreateEventWrapper() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Mirrors EJ2's dateRender.</summary>
        public Property<IReadOnlyList<DateTime>> DateRender => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's eventContainers.</summary>
        public LiveObjects<HTEle> EventContainers => LiveObjects<HTEle>();

        /// <summary>Mirrors EJ2's eventHeight.</summary>
        public Property<double> EventHeight => Property<double>();

        /// <summary>Mirrors EJ2's fields.</summary>
        public EventFieldsMapping Fields => LiveObject<EventFieldsMapping>();

        /// <summary>Mirrors EJ2's filterEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<IReadOnlyList<TRow>>([startDate, endDate]);

        /// <summary>Mirrors EJ2's filterEventsByResource.</summary>
        public MethodResult<IReadOnlyList<TRow>> FilterEventsByResource<TRow>(Arg<FusionScheduleTdData<TRow>> resourceTdData) => Method<IReadOnlyList<TRow>>([resourceTdData]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement(Arg<bool> isFocused) => Method([isFocused]);

        /// <summary>Mirrors EJ2's focusElement.</summary>
        public void FocusElement() => Method();

        /// <summary>Mirrors EJ2's generateGuid.</summary>
        public MethodResult<string> GenerateGuid() => Method<string>();

        /// <summary>Mirrors EJ2's getCellTd.</summary>
        public HTEle GetCellTd() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<double> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getDeletedOccurrences.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetDeletedOccurrences<TRow>(Arg<string> recurrenceData) => Method<IReadOnlyList<TRow>>([recurrenceData]);

        /// <summary>Mirrors EJ2's getEventByGuid.</summary>
        public MethodResult<TRow?> GetEventByGuid<TRow>(Arg<string> guid) => Method<TRow?>([guid]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<double> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventById.</summary>
        public MethodResult<TRow?> GetEventById<TRow>(Arg<string> id) => Method<TRow?>([id]);

        /// <summary>Mirrors EJ2's getEventIDType.</summary>
        public MethodResult<string> GetEventIDType() => Method<string>();

        /// <summary>Mirrors EJ2's getEventWidth.</summary>
        public MethodResult<double> GetEventWidth(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> isAllDay, Arg<int> count) => Method<double>([startDate, endDate, isAllDay, count]);

        /// <summary>Mirrors EJ2's getFilterEventsList.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilterEventsList<TRow>(Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Predicate> query) => Method<IReadOnlyList<TRow>>([dataSource, (Arg<Predicate>)query]);

        /// <summary>Mirrors EJ2's getFilteredEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilteredEvents<TRow>(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<string> groupIndex) => Method<IReadOnlyList<TRow>>([startDate, endDate, groupIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex(Arg<DateTime> date) => Method<int>([date]);

        /// <summary>Mirrors EJ2's getMoreIndicatorElement.</summary>
        public HTEle GetMoreIndicatorElement(Arg<int> count, Arg<DateTime> startDate, Arg<DateTime> endDate) => ReturnedObject<HTEle>([count, startDate, endDate]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<double> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByID.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByID<TRow>(Arg<string> id) => Method<IReadOnlyList<TRow>>([id]);

        /// <summary>Mirrors EJ2's getOccurrencesByRange.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetOccurrencesByRange<TRow>(Arg<DateTime> startTime, Arg<DateTime> endTime) => Method<IReadOnlyList<TRow>>([startTime, endTime]);

        /// <summary>Mirrors EJ2's getPosition.</summary>
        public MethodResult<double> GetPosition(Arg<DateTime> startTime, Arg<DateTime> endTime, Arg<bool> isAllDay, Arg<int> day) => Method<double>([startTime, endTime, isAllDay, day]);

        /// <summary>Mirrors EJ2's getProcessedEvents.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetProcessedEvents<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getRenderedDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderedDates(Arg<IReadOnlyList<DateTime>> dateRender) => Method<IReadOnlyList<DateTime>>([dateRender]);

        /// <summary>Mirrors EJ2's getRowTop.</summary>
        public MethodResult<double> GetRowTop(Arg<int> resIndex) => Method<double>([resIndex]);

        /// <summary>Mirrors EJ2's getSelectedAppointments.</summary>
        public LiveObjects<ElementObject> GetSelectedAppointments() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getSelectedEventElements.</summary>
        public LiveObjects<ElementObject> GetSelectedEventElements(TypedSource<ElementObject> target) => ReturnedObjects<ElementObject>([(Arg<ElementObject>)target]);

        /// <summary>Mirrors EJ2's getSelectedEvents.</summary>
        public EventClickArgs GetSelectedEvents() => ReturnedObject<EventClickArgs>();

        /// <summary>Mirrors EJ2's getSlotDates.</summary>
        public void GetSlotDates() => Method();

        /// <summary>Mirrors EJ2's getSmallestMissingNumber.</summary>
        public MethodResult<double> GetSmallestMissingNumber(Arg<IReadOnlyList<double>> array) => Method<double>([array]);

        /// <summary>Mirrors EJ2's getSortComparerIndex.</summary>
        public MethodResult<int> GetSortComparerIndex(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<int>([startDate, endDate]);

        /// <summary>Mirrors EJ2's groupOrder.</summary>
        public Property<IReadOnlyList<string>> GroupOrder => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's inlineValue.</summary>
        public Property<bool> InlineValue => Property<bool>();

        /// <summary>Mirrors EJ2's maxHeight.</summary>
        public Property<bool> MaxHeight => Property<bool>();

        /// <summary>Mirrors EJ2's maxOrIndicator.</summary>
        public Property<bool> MaxOrIndicator => Property<bool>();

        /// <summary>Mirrors EJ2's moreIndicatorClick.</summary>
        public void MoreIndicatorClick(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's moreIndicatorHeight.</summary>
        public Property<double> MoreIndicatorHeight => Property<double>();

        /// <summary>Mirrors EJ2's removeEventListener.</summary>
        public void RemoveEventListener() => Method();

        /// <summary>Mirrors EJ2's removeHeightProperty.</summary>
        public void RemoveHeightProperty(Arg<string> selector) => Method([selector]);

        /// <summary>Mirrors EJ2's removeSelectedAppointmentClass.</summary>
        public void RemoveSelectedAppointmentClass() => Method();

        /// <summary>Mirrors EJ2's renderAppointments.</summary>
        public void RenderAppointments() => Method();

        /// <summary>Mirrors EJ2's renderBlockIndicator.</summary>
        public void RenderBlockIndicator(TypedSource<HTEle> cellTd, Arg<double> position, Arg<int> resIndex) => Method([(Arg<HTEle>)cellTd, position, resIndex]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element, Arg<bool> isAppointment) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element, isAppointment]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<ElementObject> cellTd, TypedSource<HTEle> element) => Method([(Arg<ElementObject>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderElement.</summary>
        public void RenderElement(TypedSource<HTEle> cellTd, TypedSource<HTEle> element) => Method([(Arg<HTEle>)cellTd, (Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's renderEventsHandler.</summary>
        public void RenderEventsHandler<TRow>(Arg<IReadOnlyList<DateTime>> dateRender, Arg<IReadOnlyList<double>> workDays, Arg<FusionScheduleTdData<TRow>> resData) => Method([dateRender, workDays, resData]);

        /// <summary>Mirrors EJ2's renderEventsHandler.</summary>
        public void RenderEventsHandler(Arg<IReadOnlyList<DateTime>> dateRender, Arg<IReadOnlyList<double>> workDays) => Method([dateRender, workDays]);

        /// <summary>Mirrors EJ2's renderResourceEvents.</summary>
        public void RenderResourceEvents() => Method();

        /// <summary>Mirrors EJ2's renderType.</summary>
        public Property<string> RenderType => Property<string>();

        /// <summary>Mirrors EJ2's setMaxEventHeight.</summary>
        public void SetMaxEventHeight(TypedSource<HTEle> @event, TypedSource<HTEle> cell) => Method([(Arg<HTEle>)@event, (Arg<HTEle>)cell]);

        /// <summary>Mirrors EJ2's setWrapperAttributes.</summary>
        public void SetWrapperAttributes(TypedSource<HTEle> appointmentWrapper, Arg<int> resIndex) => Method([(Arg<HTEle>)appointmentWrapper, resIndex]);

        /// <summary>Mirrors EJ2's slotCount.</summary>
        public Property<int> SlotCount => Property<int>();

        /// <summary>Mirrors EJ2's slots.</summary>
        public Property<IReadOnlyList<double>> Slots => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's slotsPerDay.</summary>
        public Property<double> SlotsPerDay => Property<double>();

        /// <summary>Mirrors EJ2's timezonePropertyChange.</summary>
        public void TimezonePropertyChange(Arg<string> oldTimezone) => Method([oldTimezone]);

        /// <summary>Mirrors EJ2's updateBlockElements.</summary>
        public void UpdateBlockElements() => Method();

        /// <summary>Mirrors EJ2's updateCellHeight.</summary>
        public void UpdateCellHeight(TypedSource<HTEle> cell, Arg<double> height) => Method([(Arg<HTEle>)cell, height]);

        /// <summary>Mirrors EJ2's wireAppointmentEvents.</summary>
        public void WireAppointmentEvents(TypedSource<HTEle> element) => Method([(Arg<HTEle>)element]);

        /// <summary>Mirrors EJ2's withIndicator.</summary>
        public Property<bool> WithIndicator => Property<bool>();

        /// <summary>Mirrors EJ2's workCells.</summary>
        public LiveObjects<HTEle> WorkCells => LiveObjects<HTEle>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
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

    /// <summary>Interface for a class Field.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "FieldModel")]
    public sealed class FieldModel : JsObject
    {
        /// <summary>It maps the description field from the dataSource and denotes the event description which is optional.</summary>
        public FieldOptionsModel Description => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>The endTime field defines the end time of an event and it is mandatory to provide the end time for any of the valid event objects.</summary>
        public FieldOptionsModel EndTime => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>It maps the endTimezone field from the dataSource and usually accepts the valid [IANA timezone names](https://docs.actian.com/ingres/11.0/index.html#page/Ing_Install/IANA_World_Regions_and_Time_Zone_Names.htm).</summary>
        public FieldOptionsModel EndTimezone => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>The followingID field is mapped from dataSource and usually holds the ID value of the main parent event.</summary>
        public Property<string?> FollowingID => Property<string?>(optional: true);

        /// <summary>The id field needs to be defined as mandatory, when the Schedule is bound to remote data and it is optional, if the same is bound with JSON data.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>The isAllDay field is mapped from the dataSource and is used to denote whether an event is created for an entire day or for specific time alone.</summary>
        public FieldOptionsModel IsAllDay => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>The isBlock field allows you to block certain time interval on the Scheduler.</summary>
        public Property<string?> IsBlock => Property<string?>(optional: true);

        /// <summary>The isReadonly field is mapped from the dataSource and is used to prevent the CRUD actions on specific events.</summary>
        public Property<string?> IsReadonly => Property<string?>(optional: true);

        /// <summary>It maps the location field from the dataSource and the location field value will be displayed over events, while given it for an event object.</summary>
        public FieldOptionsModel Location => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>It maps the recurrenceException field from dataSource and is used to hold the exception dates which needs to be excluded from recurring type.</summary>
        public FieldOptionsModel RecurrenceException => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>It maps the recurrenceID field from dataSource and usually holds the ID value of the parent recurrence event.</summary>
        public FieldOptionsModel RecurrenceID => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>It maps the recurrenceRule field from dataSource and is used to uniquely identify whether the event belongs to a recurring event type or normal ones.</summary>
        public FieldOptionsModel RecurrenceRule => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>The startTime field defines the start time of an event and it is mandatory to provide it for any of the valid event objects.</summary>
        public FieldOptionsModel StartTime => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>It maps the startTimezone field from the dataSource and usually accepts the valid [IANA timezone names](https://docs.actian.com/ingres/11.0/index.html#page/Ing_Install/IANA_World_Regions_and_Time_Zone_Names.htm).</summary>
        public FieldOptionsModel StartTimezone => LiveObject<FieldOptionsModel>(optional: true);

        /// <summary>The subject field is optional, and usually assigns the subject text to each of the events.</summary>
        public FieldOptionsModel Subject => LiveObject<FieldOptionsModel>(optional: true);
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
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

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
        public HTEle Element => LiveObject<HTEle>();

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
        public MethodResult<FusionScheduleDialogDimension> GetDimension() => Method<FusionScheduleDialogDimension>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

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
        public Property<IReadOnlyList<FusionScheduleResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionScheduleResizeHandles>>();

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
        public HTEle TargetElement => LiveObject<HTEle>(name: "target", nullable: true);

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public ReadOnly<HTEle?> TargetElementSource => ReadOnly<HTEle?>(name: "target");
    }

    /// <summary>Worksheets class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Worksheets")]
    public sealed class Worksheets : JsObject
    {
        /// <summary>Returns the item located at the specified index.</summary>
        public Worksheet At(Arg<int> index) => ReturnedObject<Worksheet>([index], nullable: true);

        /// <summary>Returns the this object after copying a section of the array identified by start and end to the same array starting at position target.</summary>
        public LiveObjects<Worksheet> CopyWithin(Arg<double> target, Arg<double> start, Arg<double> end) => ReturnedObjects<Worksheet>([target, start, end]);

        /// <summary>Returns the this object after copying a section of the array identified by start and end to the same array starting at position target.</summary>
        public LiveObjects<Worksheet> CopyWithin(Arg<double> target, Arg<double> start) => ReturnedObjects<Worksheet>([target, start]);

        /// <summary>Returns an iterable of key, value pairs for every entry in the array.</summary>
        public void Entries() => Method();

        /// <summary>Changes all array elements from start to end index to a static value and returns the modified array.</summary>
        public LiveObjects<Worksheet> Fill(TypedSource<Worksheet> value, Arg<double> start, Arg<double> end) => ReturnedObjects<Worksheet>([(Arg<Worksheet>)value, start, end]);

        /// <summary>Changes all array elements from start to end index to a static value and returns the modified array.</summary>
        public LiveObjects<Worksheet> Fill(TypedSource<Worksheet> value, Arg<double> start) => ReturnedObjects<Worksheet>([(Arg<Worksheet>)value, start]);

        /// <summary>Changes all array elements from start to end index to a static value and returns the modified array.</summary>
        public LiveObjects<Worksheet> Fill(TypedSource<Worksheet> value) => ReturnedObjects<Worksheet>([(Arg<Worksheet>)value]);

        /// <summary>Returns a new array with all sub-array elements concatenated into it recursively up to the specified depth.</summary>
        public void Flat() => Method();

        /// <summary>Determines whether an array includes a certain element, returning true or false as appropriate.</summary>
        public MethodResult<bool> Includes(TypedSource<Worksheet> searchElement, Arg<int> fromIndex) => Method<bool>([(Arg<Worksheet>)searchElement, fromIndex]);

        /// <summary>Determines whether an array includes a certain element, returning true or false as appropriate.</summary>
        public MethodResult<bool> Includes(TypedSource<Worksheet> searchElement) => Method<bool>([(Arg<Worksheet>)searchElement]);

        /// <summary>Returns the index of the first occurrence of a value in an array, or -1 if it is not present.</summary>
        public MethodResult<double> IndexOf(TypedSource<Worksheet> searchElement, Arg<int> fromIndex) => Method<double>([(Arg<Worksheet>)searchElement, fromIndex]);

        /// <summary>Returns the index of the first occurrence of a value in an array, or -1 if it is not present.</summary>
        public MethodResult<double> IndexOf(TypedSource<Worksheet> searchElement) => Method<double>([(Arg<Worksheet>)searchElement]);

        /// <summary>Adds all the elements of an array into a string, separated by the specified separator string.</summary>
        public MethodResult<string> Join(Arg<string> separator) => Method<string>([separator]);

        /// <summary>Adds all the elements of an array into a string, separated by the specified separator string.</summary>
        public MethodResult<string> Join() => Method<string>();

        /// <summary>Returns an iterable of keys in the array.</summary>
        public void Keys() => Method();

        /// <summary>Returns the index of the last occurrence of a specified value in an array, or -1 if it is not present.</summary>
        public MethodResult<int> LastIndexOf(TypedSource<Worksheet> searchElement, Arg<int> fromIndex) => Method<int>([(Arg<Worksheet>)searchElement, fromIndex]);

        /// <summary>Returns the index of the last occurrence of a specified value in an array, or -1 if it is not present.</summary>
        public MethodResult<int> LastIndexOf(TypedSource<Worksheet> searchElement) => Method<int>([(Arg<Worksheet>)searchElement]);

        /// <summary>Gets or sets the length of the array.</summary>
        public Property<int> Length => Property<int>();

        /// <summary>Removes the last element from an array and returns it.</summary>
        public Worksheet Pop() => ReturnedObject<Worksheet>(nullable: true);

        /// <summary>Reverses the elements in an array in place.</summary>
        public LiveObjects<Worksheet> Reverse() => ReturnedObjects<Worksheet>();

        /// <summary>Removes the first element from an array and returns it.</summary>
        public Worksheet Shift() => ReturnedObject<Worksheet>(nullable: true);

        /// <summary>Returns a copy of a section of an array.</summary>
        public LiveObjects<Worksheet> Slice(Arg<double> start, Arg<double> end) => ReturnedObjects<Worksheet>([start, end]);

        /// <summary>Returns a copy of a section of an array.</summary>
        public LiveObjects<Worksheet> Slice(Arg<double> start) => ReturnedObjects<Worksheet>([start]);

        /// <summary>Returns a copy of a section of an array.</summary>
        public LiveObjects<Worksheet> Slice() => ReturnedObjects<Worksheet>();

        /// <summary>Sorts an array in place.</summary>
        public LiveObjects<Worksheet> Sort() => ReturnedObjects<Worksheet>();

        /// <summary>Removes elements from an array and, if necessary, inserts new elements in their place, returning the deleted elements.</summary>
        public LiveObjects<Worksheet> Splice(Arg<double> start, Arg<int> deleteCount) => ReturnedObjects<Worksheet>([start, deleteCount]);

        /// <summary>Removes elements from an array and, if necessary, inserts new elements in their place, returning the deleted elements.</summary>
        public LiveObjects<Worksheet> Splice(Arg<double> start) => ReturnedObjects<Worksheet>([start]);

        /// <summary>Returns a string representation of an array.</summary>
        public MethodResult<string> ToLocaleString() => Method<string>();

        /// <summary>Returns a string representation of an array.</summary>
        public MethodResult<string> ToLocaleString(Arg<string> locales) => Method<string>([locales]);

        /// <summary>Returns a string representation of an array.</summary>
        public MethodResult<string> ToLocaleString(Arg<IReadOnlyList<string>> locales) => Method<string>([locales]);

        /// <summary>Returns a string representation of an array.</summary>
        public MethodResult<string> ToStringValue() => Method<string>(name: "toString");

        /// <summary>Returns an iterable of values in the array.</summary>
        public void Values() => Method();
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

    /// <summary>The HTMLTableCellElement interface provides special properties and methods (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating the layout and presentation of table cells, either header cells ( ) or data cells ( ), in an HTML document.</summary>
    [Mirrors("lib.dom", "HTMLTableCellElement")]
    public sealed class HTMLTableCellElement : JsObject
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

    /// <summary>The ClipboardEvent interface of the Clipboard API represents events providing information related to modification of the clipboard, that is cut, copy, and paste events.</summary>
    [Mirrors("lib.dom", "ClipboardEvent")]
    public sealed class ClipboardEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as AgendaBase.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "AgendaBase")]
    public sealed class AgendaBase : JsObject
    {
        /// <summary>Mirrors EJ2's addAttributes.</summary>
        public void AddAttributes<TRow>(Arg<FusionScheduleTdData<TRow>> td, TypedSource<ElementObject> element) => Method([td, (Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's addAutoHeightClass.</summary>
        public void AddAutoHeightClass(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's calculateResourceTableElement.</summary>
        public void CalculateResourceTableElement(TypedSource<ElementObject> tBody, Arg<double> noOfDays, Arg<DateTime> agendaDate, Arg<DateTime> agendaEnd) => Method([(Arg<ElementObject>)tBody, noOfDays, agendaDate, agendaEnd]);

        /// <summary>Mirrors EJ2's calculateResourceTableElement.</summary>
        public void CalculateResourceTableElement(TypedSource<ElementObject> tBody, Arg<double> noOfDays, Arg<DateTime> agendaDate) => Method([(Arg<ElementObject>)tBody, noOfDays, agendaDate]);

        /// <summary>Mirrors EJ2's colLevels.</summary>
        public LiveObjects<TdData> ColLevels => LiveObjects<TdData>();

        /// <summary>Mirrors EJ2's collapseRows.</summary>
        public void CollapseRows(TypedSource<ElementObject> wrap) => Method([(Arg<ElementObject>)wrap]);

        /// <summary>Mirrors EJ2's createColGroup.</summary>
        public void CreateColGroup<TRow>(TypedSource<ElementObject> table, Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> lastRow) => Method([(Arg<ElementObject>)table, lastRow]);

        /// <summary>Mirrors EJ2's createDateHeaderElement.</summary>
        public ElementObject CreateDateHeaderElement(Arg<DateTime> date, Arg<int> groupIndex) => ReturnedObject<ElementObject>([date, groupIndex]);

        /// <summary>Mirrors EJ2's createDateHeaderElement.</summary>
        public ElementObject CreateDateHeaderElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's createEventTable.</summary>
        public ElementObject CreateEventTable(Arg<int> trCount) => ReturnedObject<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout(Arg<string> className) => ReturnedObject<ElementObject>([className]);

        /// <summary>Mirrors EJ2's createTableLayout.</summary>
        public ElementObject CreateTableLayout() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's createTableRowElement.</summary>
        public ElementObject CreateTableRowElement(Arg<DateTime> date, Arg<string> type) => ReturnedObject<ElementObject>([date, type]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's endDate.</summary>
        public MethodResult<DateTime> EndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([startDate, endDate]);

        /// <summary>Mirrors EJ2's formatDateRange.</summary>
        public MethodResult<string> FormatDateRange(Arg<DateTime> startDate) => Method<string>([startDate]);

        /// <summary>Mirrors EJ2's formatViewLabel.</summary>
        public MethodResult<string> FormatViewLabel(Arg<string> view, Arg<DateTime> startDate, Arg<DateTime> endDate) => Method<string>([view, startDate, endDate]);

        /// <summary>Mirrors EJ2's generateColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GenerateColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getAdjustedDate.</summary>
        public MethodResult<DateTime> GetAdjustedDate(Arg<DateTime> startTime) => Method<DateTime>([startTime]);

        /// <summary>Mirrors EJ2's getColumnLevels.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetColumnLevels<TRow>() => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>();

        /// <summary>Mirrors EJ2's getContentAreaElement.</summary>
        public HTEle GetContentAreaElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getContentRows.</summary>
        public LiveObjects<ElementObject> GetContentRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's getDate.</summary>
        public MethodResult<string> GetDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date, Arg<IReadOnlyList<DateTime>> dateCollection) => Method<string>([date, dateCollection]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getDateRangeText.</summary>
        public MethodResult<string> GetDateRangeText() => Method<string>();

        /// <summary>Mirrors EJ2's getDateSlots.</summary>
        public MethodResult<IReadOnlyList<FusionScheduleTdData<TRow>>> GetDateSlots<TRow>(Arg<IReadOnlyList<DateTime>> renderDates, Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<FusionScheduleTdData<TRow>>>([renderDates, workDays]);

        /// <summary>Mirrors EJ2's getDatesHeaderElement.</summary>
        public HTEle GetDatesHeaderElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getDayName.</summary>
        public MethodResult<string> GetDayName(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getEndDate.</summary>
        public MethodResult<DateTime> GetEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEndHour.</summary>
        public MethodResult<DateTime> GetEndHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getEventRows.</summary>
        public LiveObjects<ElementObject> GetEventRows(Arg<int> trCount) => ReturnedObjects<ElementObject>([trCount]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getGroupIndices.</summary>
        public MethodResult<IReadOnlyList<double>> GetGroupIndices() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getHeaderBarHeight.</summary>
        public MethodResult<double> GetHeaderBarHeight() => Method<double>();

        /// <summary>Mirrors EJ2's getLabelText.</summary>
        public MethodResult<string> GetLabelText(Arg<string> view) => Method<string>([view]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date, Arg<string> className) => ReturnedObject<ElementObject>([date, className]);

        /// <summary>Mirrors EJ2's getMobileDateElement.</summary>
        public ElementObject GetMobileDateElement(Arg<DateTime> date) => ReturnedObject<ElementObject>([date]);

        /// <summary>Mirrors EJ2's getNextPreviousDate.</summary>
        public MethodResult<DateTime> GetNextPreviousDate(Arg<FusionScheduleNavigationDirection> type) => Method<DateTime>([type]);

        /// <summary>Mirrors EJ2's getPanel.</summary>
        public HTEle GetPanel() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays, Arg<DateTime> date) => Method<IReadOnlyList<DateTime>>([workDays, date]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates(Arg<IReadOnlyList<double>> workDays) => Method<IReadOnlyList<DateTime>>([workDays]);

        /// <summary>Mirrors EJ2's getRenderDates.</summary>
        public MethodResult<IReadOnlyList<DateTime>> GetRenderDates() => Method<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate<TRow>(Arg<IReadOnlyList<FusionScheduleTdData<TRow>>> dataCollection) => Method<IReadOnlyList<double>>([dataCollection]);

        /// <summary>Mirrors EJ2's getRenderedDate.</summary>
        public MethodResult<IReadOnlyList<double>> GetRenderedDate() => Method<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's getScrollXIndent.</summary>
        public MethodResult<double> GetScrollXIndent(TypedSource<HTEle> content) => Method<double>([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's getStartDate.</summary>
        public MethodResult<DateTime> GetStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getStartHour.</summary>
        public MethodResult<DateTime> GetStartHour() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getTime.</summary>
        public MethodResult<string> GetTime(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getTimelineDate.</summary>
        public MethodResult<string> GetTimelineDate(Arg<DateTime> date) => Method<string>([date]);

        /// <summary>Mirrors EJ2's getViewEndDate.</summary>
        public MethodResult<DateTime> GetViewEndDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's getViewStartDate.</summary>
        public MethodResult<DateTime> GetViewStartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's highlightCurrentTime.</summary>
        public void HighlightCurrentTime() => Method();

        /// <summary>Mirrors EJ2's isCurrentDate.</summary>
        public MethodResult<bool> IsCurrentDate(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isCurrentMonth.</summary>
        public MethodResult<bool> IsCurrentMonth(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isScrolledBottom.</summary>
        public Property<bool> IsScrolledBottom => Property<bool>();

        /// <summary>Mirrors EJ2's isTimelineView.</summary>
        public MethodResult<bool> IsTimelineView() => Method<bool>();

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, workDays]);

        /// <summary>Mirrors EJ2's isWorkDay.</summary>
        public MethodResult<bool> IsWorkDay(Arg<DateTime> date) => Method<bool>([date]);

        /// <summary>Mirrors EJ2's isWorkHour.</summary>
        public MethodResult<bool> IsWorkHour(Arg<DateTime> date, Arg<DateTime> startHour, Arg<DateTime> endHour, Arg<IReadOnlyList<double>> workDays) => Method<bool>([date, startHour, endHour, workDays]);

        /// <summary>Mirrors EJ2's previousNextAction.</summary>
        public Property<FusionScheduleNavigationDirection> PreviousNextAction => Property<FusionScheduleNavigationDirection>();

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method();

        /// <summary>Mirrors EJ2's refreshResourceHeader.</summary>
        public void RefreshResourceHeader() => Method();

        /// <summary>Mirrors EJ2's renderDates.</summary>
        public Property<IReadOnlyList<DateTime>> RenderDates => Property<IReadOnlyList<DateTime>>();

        /// <summary>Mirrors EJ2's renderEmptyContent.</summary>
        public void RenderEmptyContent(TypedSource<ElementObject> tBody, Arg<DateTime> agendaDate, Arg<bool> hasNoEvents) => Method([(Arg<ElementObject>)tBody, agendaDate, hasNoEvents]);

        /// <summary>Mirrors EJ2's renderEmptyContent.</summary>
        public void RenderEmptyContent(TypedSource<ElementObject> tBody, Arg<DateTime> agendaDate) => Method([(Arg<ElementObject>)tBody, agendaDate]);

        /// <summary>Mirrors EJ2's renderPanel.</summary>
        public void RenderPanel(Arg<string> type) => Method([type]);

        /// <summary>Mirrors EJ2's renderResourceMobileLayout.</summary>
        public void RenderResourceMobileLayout() => Method();

        /// <summary>Mirrors EJ2's resetColLevels.</summary>
        public void ResetColLevels() => Method();

        /// <summary>Mirrors EJ2's resetColWidth.</summary>
        public void ResetColWidth() => Method();

        /// <summary>Mirrors EJ2's retainScrollPosition.</summary>
        public void RetainScrollPosition() => Method();

        /// <summary>Mirrors EJ2's scrollHeaderLabels.</summary>
        public void ScrollHeaderLabels(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's scrollToDate.</summary>
        public void ScrollToDate(Arg<DateTime> scrollDate) => Method([scrollDate]);

        /// <summary>Mirrors EJ2's scrollTopPanel.</summary>
        public void ScrollTopPanel(TypedSource<HTEle> target) => Method([(Arg<HTEle>)target]);

        /// <summary>Mirrors EJ2's setAriaAttributes.</summary>
        public void SetAriaAttributes(TypedSource<ElementObject> table) => Method([(Arg<ElementObject>)table]);

        /// <summary>Mirrors EJ2's setColWidth.</summary>
        public void SetColWidth(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's setPanel.</summary>
        public void SetPanel(TypedSource<HTEle> panel) => Method([(Arg<HTEle>)panel]);

        /// <summary>Mirrors EJ2's setPersistence.</summary>
        public void SetPersistence() => Method();

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData, Arg<string> className) => Method([(Arg<ElementObject>)tdElement, tdData, className]);

        /// <summary>Mirrors EJ2's setResourceHeaderContent.</summary>
        public void SetResourceHeaderContent<TRow>(TypedSource<ElementObject> tdElement, Arg<FusionScheduleTdData<TRow>> tdData) => Method([(Arg<ElementObject>)tdElement, tdData]);

        /// <summary>Mirrors EJ2's skipPersistenceSave.</summary>
        public Property<bool> SkipPersistenceSave => Property<bool>();

        /// <summary>Mirrors EJ2's startDate.</summary>
        public MethodResult<DateTime> StartDate() => Method<DateTime>();

        /// <summary>Mirrors EJ2's viewIndex.</summary>
        public Property<int> ViewIndex => Property<int>();

        /// <summary>Mirrors EJ2's wireEventActions.</summary>
        public void WireEventActions() => Method();

        /// <summary>Mirrors EJ2's wireExpandCollapseIconEvents.</summary>
        public void WireExpandCollapseIconEvents() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionScheduleActionOnScrollType> ActionOnScroll => Property<FusionScheduleActionOnScrollType>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Specifies the collision handler settings of the component.</summary>
        public CollisionAxis Collision => LiveObject<CollisionAxis>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public Property<string?> Content => Property<string?>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public HTEle ContentElement => LiveObject<HTEle>(name: "content", nullable: true);

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the control.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>specifies the rtl direction state of the popup element.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Gets scrollable parent elements for the given element.</summary>
        public LiveObjects<HTEle> GetScrollableParent(TypedSource<HTEle> element) => ReturnedObjects<HTEle>([(Arg<HTEle>)element]);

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
        public void RefreshPosition(TypedSource<HTEle?> target, Arg<bool> collision) => Method([(Arg<HTEle?>)target, collision]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTEle?> target) => Method([(Arg<HTEle?>)target]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public Property<string> RelateTo => Property<string>();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public HTEle RelateToElement => LiveObject<HTEle>(name: "relateTo");

        /// <summary>To resolve if any collision occurs.</summary>
        public void ResolveCollision() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions, TypedSource<HTEle?> relativeElement) => Method([(Arg<AnimationModel?>)animationOptions, (Arg<HTEle?>)relativeElement]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show() => Method();

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public AnimationModel ShowAnimation => LiveObject<AnimationModel>();

        /// <summary>Specifies the relative element type of the component.</summary>
        public Property<FusionScheduleTargetType> TargetType => Property<FusionScheduleTargetType>();

        /// <summary>Mirrors EJ2's unwireScrollEvents.</summary>
        public void UnwireScrollEvents() => Method();

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public HTEle ViewPortElement => LiveObject<HTEle>(nullable: true);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's wireScrollEvents.</summary>
        public void WireScrollEvents() => Method();

        /// <summary>specifies the z-index value of the popup element.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public ReadOnly<HTEle?> ContentElementSource => ReadOnly<HTEle?>(name: "content");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public ReadOnly<AnimationModel> HideAnimationSource => ReadOnly<AnimationModel>(name: "hideAnimation");

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public ReadOnly<HTEle> RelateToElementSource => ReadOnly<HTEle>(name: "relateTo");

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public ReadOnly<AnimationModel> ShowAnimationSource => ReadOnly<AnimationModel>(name: "showAnimation");

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public ReadOnly<HTEle?> ViewPortElementSource => ReadOnly<HTEle?>(name: "viewPortElement");
    }

    /// <summary>What EJ2 passes or holds as Schedule.resourceHeaderTemplate.resource.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.resourceHeaderTemplate.resource")]
    public sealed class ResourceHeaderTemplateArgsResource : JsObject
    {
        /// <summary>Gets allowMultiple, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowMultiple => Property<bool>();

        /// <summary>Gets colorField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColorField => Property<string>();

        /// <summary>Gets cssClassField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClassField => Property<string>();

        /// <summary>Gets endHourField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> EndHourField => Property<string>();

        /// <summary>Gets expandedField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ExpandedField => Property<string>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets groupIDField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupIDField => Property<string>();

        /// <summary>Gets idField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IdField => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets startHourField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StartHourField => Property<string>();

        /// <summary>Gets textField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TextField => Property<string>();

        /// <summary>Gets title, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Gets workDaysField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> WorkDaysField => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Schedule.resourceHeaderTemplate.resourceData.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "Schedule.resourceHeaderTemplate.resourceData")]
    public sealed class ResourceHeaderTemplateArgsResourceData : JsObject
    {
        /// <summary>Gets Id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>(name: "Id");

        /// <summary>Gets Text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>(name: "Text");
    }

    /// <summary>Interface that holds the option on changing the rule in the recurrence editor.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "RecurrenceEditorChangeEventArgs")]
    public sealed class RecurrenceEditorChangeEventArgs : JsObject
    {
        /// <summary>Returns the current recurrence rule.</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>The HTMLTableSectionElement interface provides special properties and methods (beyond the HTMLElement interface it also has available to it by inheritance) for manipulating the layout and presentation of sections, that is headers, footers and bodies ( , , and , respectively) in an HTML table.</summary>
    [Mirrors("lib.dom", "HTMLTableSectionElement")]
    public sealed class HTMLTableSectionElement : JsObject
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

    /// <summary>An interface that holds options to control the toolbar clicked action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar Item Object.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Defines the current Event arguments.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Interface for a class FieldOptions.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "FieldOptionsModel")]
    public sealed class FieldOptionsModel : JsObject
    {
        /// <summary>Assigns the specific default value to the fields, when no values are provided to those fields from dataSource.</summary>
        public Property<string?> Default => Property<string?>(optional: true);

        /// <summary>Denotes the field name to be mapped from the dataSource for every event fields.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Assigns the label values to be displayed for the event editor fields.</summary>
        public Property<string?> Title => Property<string?>(optional: true);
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
        public Property<FusionScheduleDialogEffect> Effect => Property<FusionScheduleDialogEffect>(optional: true);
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
        public HTEle Container => LiveObject<HTEle>();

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
        public HTEle TargetElement => LiveObject<HTEle>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTEle> ContainerSource => ReadOnly<HTEle>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTEle?> TargetElementSource => ReadOnly<HTEle?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTEle Container => LiveObject<HTEle>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the value to override max-height value of dialog.</summary>
        public Property<string> MaxHeight => Property<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTEle TargetElement => LiveObject<HTEle>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTEle> ContainerSource => ReadOnly<HTEle>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTEle?> TargetElementSource => ReadOnly<HTEle?>(name: "target", optional: true);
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

    /// <summary>Worksheet class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Worksheet")]
    public sealed class Worksheet : JsObject
    {
        /// <summary>Mirrors EJ2's autoFilters.</summary>
        public AutoFilters AutoFilters => LiveObject<AutoFilters>();

        /// <summary>Mirrors EJ2's columns.</summary>
        public LiveObjects<Column> Columns => LiveObjects<Column>();

        /// <summary>Mirrors EJ2's enableRtl.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Mirrors EJ2's freezePanes.</summary>
        public FreezePane FreezePanes => LiveObject<FreezePane>();

        /// <summary>Mirrors EJ2's hyperLinks.</summary>
        public LiveObjects<HyperLink> HyperLinks => LiveObjects<HyperLink>();

        /// <summary>Mirrors EJ2's images.</summary>
        public LiveObjects<Image> Images => LiveObjects<Image>();

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's isSummaryRowBelow.</summary>
        public Property<bool> IsSummaryRowBelow => Property<bool>();

        /// <summary>Mirrors EJ2's mergeCells.</summary>
        public MergeCells MergeCells => LiveObject<MergeCells>();

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Mirrors EJ2's rows.</summary>
        public Rows Rows => LiveObject<Rows>();

        /// <summary>Mirrors EJ2's showGridLines.</summary>
        public Property<bool> ShowGridLines => Property<bool>();
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionScheduleCollisionType> X => Property<FusionScheduleCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionScheduleCollisionType> Y => Property<FusionScheduleCollisionType>(name: "Y", optional: true);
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
        public Property<FusionScheduleEffect> Name => Property<FusionScheduleEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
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
        public Property<FusionScheduleIconPosition> IconPosition => Property<FusionScheduleIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);
    }

    /// <summary>AutoFilters class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "AutoFilters")]
    public sealed class AutoFilters : JsObject
    {
        /// <summary>Mirrors EJ2's column.</summary>
        public Property<double> Column => Property<double>();

        /// <summary>Mirrors EJ2's lastColumn.</summary>
        public Property<double> LastColumn => Property<double>();

        /// <summary>Mirrors EJ2's lastRow.</summary>
        public Property<double> LastRow => Property<double>();

        /// <summary>Mirrors EJ2's row.</summary>
        public Property<double> Row => Property<double>();
    }

    /// <summary>Column class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Column")]
    public sealed class Column : JsObject
    {
        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>FreezePane class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "FreezePane")]
    public sealed class FreezePane : JsObject
    {
        /// <summary>Mirrors EJ2's column.</summary>
        public Property<double> Column => Property<double>();

        /// <summary>Mirrors EJ2's leftCell.</summary>
        public Property<string> LeftCell => Property<string>();

        /// <summary>Mirrors EJ2's row.</summary>
        public Property<double> Row => Property<double>();
    }

    /// <summary>Hyperlink class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "HyperLink")]
    public sealed class HyperLink : JsObject
    {
        /// <summary>Mirrors EJ2's display.</summary>
        public Property<string> Display => Property<string>();

        /// <summary>Mirrors EJ2's location.</summary>
        public Property<string> Location => Property<string>();

        /// <summary>Mirrors EJ2's rId.</summary>
        public Property<double> RId => Property<double>();

        /// <summary>Mirrors EJ2's ref.</summary>
        public Property<string> Ref => Property<string>();

        /// <summary>Mirrors EJ2's target.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Mirrors EJ2's toolTip.</summary>
        public Property<string> ToolTip => Property<string>();

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<FusionScheduleHyperLinkType> Type => Property<FusionScheduleHyperLinkType>();
    }

    /// <summary>Image class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Image")]
    public sealed class Image : JsObject
    {
        /// <summary>Mirrors EJ2's column.</summary>
        public Property<double> Column => Property<double>();

        /// <summary>Mirrors EJ2's firstColumnOffset.</summary>
        public Property<double> FirstColumnOffset => Property<double>();

        /// <summary>Mirrors EJ2's firstRowOffset.</summary>
        public Property<double> FirstRowOffset => Property<double>();

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's horizontalFlip.</summary>
        public Property<bool> HorizontalFlip => Property<bool>();

        /// <summary>Mirrors EJ2's image.</summary>
        public Property<string> ImageValue => Property<string>(name: "image");

        /// <summary>Mirrors EJ2's lastColOffset.</summary>
        public Property<double> LastColOffset => Property<double>();

        /// <summary>Mirrors EJ2's lastColumn.</summary>
        public Property<double> LastColumn => Property<double>();

        /// <summary>Mirrors EJ2's lastRow.</summary>
        public Property<double> LastRow => Property<double>();

        /// <summary>Mirrors EJ2's lastRowOffset.</summary>
        public Property<double> LastRowOffset => Property<double>();

        /// <summary>Mirrors EJ2's rotation.</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Mirrors EJ2's row.</summary>
        public Property<double> Row => Property<double>();

        /// <summary>Mirrors EJ2's verticalFlip.</summary>
        public Property<bool> VerticalFlip => Property<bool>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>MergeCells class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "MergeCells")]
    public sealed class MergeCells : JsObject
    {
    }

    /// <summary>Rows class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Rows")]
    public sealed class Rows : JsObject
    {
        /// <summary>Mirrors EJ2's add.</summary>
        public Event<Row> Add => Event<Row>();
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
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionScheduleEffect> Name => Property<FusionScheduleEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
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

    /// <summary>MergeCell.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "MergeCell")]
    public sealed class MergeCell : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's ref.</summary>
        public Property<string> Ref => Property<string>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Row class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Row")]
    public sealed class Row : JsObject
    {
        /// <summary>Mirrors EJ2's cells.</summary>
        public Cells Cells => LiveObject<Cells>();

        /// <summary>Mirrors EJ2's grouping.</summary>
        public Grouping Grouping => LiveObject<Grouping>();

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's spans.</summary>
        public Property<string> Spans => Property<string>();
    }

    /// <summary>Cells class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Cells")]
    public sealed class Cells : JsObject
    {
        /// <summary>Mirrors EJ2's add.</summary>
        public Event<Cell> Add => Event<Cell>();
    }

    /// <summary>Grouping class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Grouping")]
    public sealed class Grouping : JsObject
    {
        /// <summary>Mirrors EJ2's isCollapsed.</summary>
        public Property<bool> IsCollapsed => Property<bool>();

        /// <summary>Mirrors EJ2's isHidden.</summary>
        public Property<bool> IsHidden => Property<bool>();

        /// <summary>Mirrors EJ2's outlineLevel.</summary>
        public Property<double> OutlineLevel => Property<double>();
    }

    /// <summary>Worksheet class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Cell")]
    public sealed class Cell : JsObject
    {
        /// <summary>Mirrors EJ2's cellStyle.</summary>
        public CellStyle CellStyle => LiveObject<CellStyle>();

        /// <summary>Mirrors EJ2's colSpan.</summary>
        public Property<double> ColSpan => Property<double>();

        /// <summary>Mirrors EJ2's formula.</summary>
        public Property<string> Formula => Property<string>();

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's refName.</summary>
        public Property<string> RefName => Property<string>();

        /// <summary>Mirrors EJ2's rowSpan.</summary>
        public Property<double> RowSpan => Property<double>();

        /// <summary>Mirrors EJ2's saveType.</summary>
        public Property<string> SaveType => Property<string>();

        /// <summary>Mirrors EJ2's sharedStringIndex.</summary>
        public Property<int> SharedStringIndex => Property<int>();

        /// <summary>Mirrors EJ2's styleIndex.</summary>
        public Property<int> StyleIndex => Property<int>();

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Mirrors EJ2's value.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value");

        /// <summary>Mirrors EJ2's value.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value");

        /// <summary>Mirrors EJ2's value.</summary>
        public WriteOnly<string> Value => WriteOnly<string>();
    }

    /// <summary>CellStyle class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "CellStyle")]
    public sealed class CellStyle : JsObject
    {
        /// <summary>Mirrors EJ2's backColor.</summary>
        public Property<string> BackColor => Property<string>();

        /// <summary>Mirrors EJ2's bold.</summary>
        public Property<bool> Bold => Property<bool>();

        /// <summary>Mirrors EJ2's borders.</summary>
        public Borders Borders => LiveObject<Borders>();

        /// <summary>Mirrors EJ2's fontColor.</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>Mirrors EJ2's fontName.</summary>
        public Property<string> FontName => Property<string>();

        /// <summary>Mirrors EJ2's fontSize.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Mirrors EJ2's hAlign.</summary>
        public Property<FusionScheduleHAlignType> HAlign => Property<FusionScheduleHAlignType>();

        /// <summary>Mirrors EJ2's indent.</summary>
        public Property<double> Indent => Property<double>();

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's isGlobalStyle.</summary>
        public Property<bool> IsGlobalStyle => Property<bool>();

        /// <summary>Mirrors EJ2's italic.</summary>
        public Property<bool> Italic => Property<bool>();

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Mirrors EJ2's numFmtId.</summary>
        public Property<double> NumFmtId => Property<double>();

        /// <summary>Mirrors EJ2's numberFormat.</summary>
        public Property<string> NumberFormat => Property<string>();

        /// <summary>Mirrors EJ2's rotation.</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Mirrors EJ2's strikeThrough.</summary>
        public Property<bool> StrikeThrough => Property<bool>();

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Mirrors EJ2's underline.</summary>
        public Property<bool> Underline => Property<bool>();

        /// <summary>Mirrors EJ2's vAlign.</summary>
        public Property<FusionScheduleVAlignType> VAlign => Property<FusionScheduleVAlignType>();

        /// <summary>Mirrors EJ2's wrapText.</summary>
        public Property<bool> WrapText => Property<bool>();
    }

    /// <summary>Borders class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Borders")]
    public sealed class Borders : JsObject
    {
        /// <summary>Mirrors EJ2's all.</summary>
        public Border All => LiveObject<Border>();

        /// <summary>Mirrors EJ2's bottom.</summary>
        public Border Bottom => LiveObject<Border>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Border Left => LiveObject<Border>();

        /// <summary>Mirrors EJ2's right.</summary>
        public Border Right => LiveObject<Border>();

        /// <summary>Mirrors EJ2's top.</summary>
        public Border Top => LiveObject<Border>();
    }

    /// <summary>Border class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Border")]
    public sealed class Border : JsObject
    {
        /// <summary>Mirrors EJ2's color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Mirrors EJ2's lineStyle.</summary>
        public Property<FusionScheduleLineStyle> LineStyle => Property<FusionScheduleLineStyle>();
    }
}

/// <summary>An interface that holds options to control the cell click action.</summary>
[Mirrors("@syncfusion/ej2-schedule", "CellClickEventArgs")]
public sealed class FusionScheduleCellClickEventArgs
{
    /// <summary>Defines the cancel option.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>Returns the end time of the cell.</summary>
    [JsonPropertyName("endTime")]
    public required DateTime EndTime { get; init; }

    /// <summary>Returns the group index of the cell.</summary>
    [JsonPropertyName("groupIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GroupIndex { get; init; }

    /// <summary>Returns true or false, based on whether the clicked cell is all-day or not.</summary>
    [JsonPropertyName("isAllDay")]
    public required bool IsAllDay { get; init; }

    /// <summary>Specifies name of the event.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Returns the start time of the cell.</summary>
    [JsonPropertyName("startTime")]
    public required DateTime StartTime { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionScheduleDateFormatOptions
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
public sealed class FusionScheduleDialogDimension
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>An interface that holds the field name and its header text to export to excel.</summary>
[Mirrors("@syncfusion/ej2-schedule", "ExportFieldInfo")]
public sealed class FusionScheduleExportFieldInfo
{
    /// <summary>Defines the field name to export.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Defines the header display text.</summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

/// <summary>An interface that holds export options.</summary>
[Mirrors("@syncfusion/ej2-schedule", "ExportOptions")]
public sealed class FusionScheduleExportOptions
{
    /// <summary>The exportType allows you to set the format of an Excel file to be exported either as .xlsx or .csv.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionScheduleExcelFormat? ExportType { get; init; }

    /// <summary>The custom or specific field collection of event dataSource to be exported can be provided through fields option.</summary>
    [JsonPropertyName("fields")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Fields { get; init; }

    /// <summary>Specifies the collection of field name and its header text to export to excel.</summary>
    [JsonPropertyName("fieldsInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionScheduleExportFieldInfo>? FieldsInfo { get; init; }

    /// <summary>The fileName denotes the name to be given for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>There also exists option to export each individual instances of the recurring events to an Excel file, by setting true or false to the includeOccurrences option, denoting either to include or exclude the occurrences as separate instances on an exported Excel file.</summary>
    [JsonPropertyName("includeOccurrences")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeOccurrences { get; init; }

    /// <summary>Defines the delimiter for csv file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }
}

/// <summary>A value EJ2 takes or answers as NotifyEventArgs, built in C#.</summary>
[Mirrors("@syncfusion/ej2-schedule", "NotifyEventArgs")]
public sealed class FusionScheduleNotifyEventArgs
{
    /// <summary>EJ2's cssProperties.</summary>
    [JsonPropertyName("cssProperties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionScheduleScrollCss? CssProperties { get; init; }

    /// <summary>EJ2's isPreventScrollUpdate.</summary>
    [JsonPropertyName("isPreventScrollUpdate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPreventScrollUpdate { get; init; }

    /// <summary>EJ2's module.</summary>
    [JsonPropertyName("module")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Module { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionScheduleNumberFormatOptions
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

/// <summary>Interface for a class Resources.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-schedule", "ResourcesModel")]
public sealed class FusionScheduleResourcesModel<TRow>
{
    /// <summary>When set to true, allows multiple selection of resource names, thus creating multiple instances of same appointment for the selected resources.</summary>
    [JsonPropertyName("allowMultiple")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowMultiple { get; init; }

    /// <summary>It maps the color field from the dataSource, which is used to specify colors for the resources.</summary>
    [JsonPropertyName("colorField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ColorField { get; init; }

    /// <summary>It maps the cssClass field from the dataSource, which is used to specify different styles to each resource appointments.</summary>
    [JsonPropertyName("cssClassField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClassField { get; init; }

    /// <summary>Assigns the resource dataSource The data can be passed either as an array of JavaScript objects, or else can create an instance of [DataManager](https://ej2.syncfusion.com/documentation/api/data/datamanager.html) in case of processing remote data and can be assigned to the dataSource property.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>It maps the endHour field from the dataSource, which is used to specify different work end hour for each resources.</summary>
    [JsonPropertyName("endHourField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EndHourField { get; init; }

    /// <summary>It maps the expanded field from the dataSource, which is used to specify whether each resource levels in timeline view needs to be maintained in an expanded or collapsed state by default.</summary>
    [JsonPropertyName("expandedField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExpandedField { get; init; }

    /// <summary>A value that binds to the resource field of event object.</summary>
    [JsonPropertyName("field")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>It maps the groupID field from the dataSource, which is used to specify under which parent resource, the child should be grouped.</summary>
    [JsonPropertyName("groupIDField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupIDField { get; init; }

    /// <summary>It maps the id field from the dataSource and is used to uniquely identify the resources.</summary>
    [JsonPropertyName("idField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IdField { get; init; }

    /// <summary>It represents a unique resource name for differentiating various resource objects while grouping.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>It maps the startHour field from the dataSource, which is used to specify different work start hour for each resources.</summary>
    [JsonPropertyName("startHourField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StartHourField { get; init; }

    /// <summary>It maps the text field from the dataSource, which is used to specify the resource names.</summary>
    [JsonPropertyName("textField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextField { get; init; }

    /// <summary>It holds the title of the resource field to be displayed on the schedule event editor window.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>It maps the working days field from the dataSource, which is used to specify different working days for each resources.</summary>
    [JsonPropertyName("workDaysField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WorkDaysField { get; init; }
}

/// <summary>An enum that holds the options for success result.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-schedule", "ReturnType")]
public sealed class FusionScheduleReturnType<TRow>
{
    /// <summary>EJ2's cancel.</summary>
    [JsonPropertyName("cancel")]
    public required bool Cancel { get; init; }

    /// <summary>EJ2's count.</summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>EJ2's result.</summary>
    [JsonPropertyName("result")]
    public required IReadOnlyList<TRow> Result { get; init; }
}

/// <summary>A value EJ2 takes or answers as ScrollCss, built in C#.</summary>
[Mirrors("@syncfusion/ej2-schedule", "ScrollCss")]
public sealed class FusionScheduleScrollCss
{
    /// <summary>EJ2's border.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Border { get; init; }

    /// <summary>EJ2's padding.</summary>
    [JsonPropertyName("padding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Padding { get; init; }

    /// <summary>EJ2's rtlBorder.</summary>
    [JsonPropertyName("rtlBorder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RtlBorder { get; init; }

    /// <summary>EJ2's rtlPadding.</summary>
    [JsonPropertyName("rtlPadding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RtlPadding { get; init; }
}

/// <summary>A value EJ2 takes or answers as TdData, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-schedule", "TdData")]
public sealed class FusionScheduleTdData<TRow>
{
    /// <summary>EJ2's className.</summary>
    [JsonPropertyName("className")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? ClassName { get; init; }

    /// <summary>EJ2's colSpan.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>EJ2's cssClass.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>EJ2's date.</summary>
    [JsonPropertyName("date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? Date { get; init; }

    /// <summary>EJ2's endHour.</summary>
    [JsonPropertyName("endHour")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? EndHour { get; init; }

    /// <summary>EJ2's groupIndex.</summary>
    [JsonPropertyName("groupIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GroupIndex { get; init; }

    /// <summary>EJ2's groupOrder.</summary>
    [JsonPropertyName("groupOrder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? GroupOrder { get; init; }

    /// <summary>EJ2's renderDates.</summary>
    [JsonPropertyName("renderDates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DateTime>? RenderDates { get; init; }

    /// <summary>EJ2's resource.</summary>
    [JsonPropertyName("resource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionScheduleResourcesModel<TRow>? Resource { get; init; }

    /// <summary>EJ2's resourceLevelIndex.</summary>
    [JsonPropertyName("resourceLevelIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ResourceLevelIndex { get; init; }

    /// <summary>EJ2's rowSpan.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>EJ2's startHour.</summary>
    [JsonPropertyName("startHour")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? StartHour { get; init; }

    /// <summary>EJ2's type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>EJ2's workDays.</summary>
    [JsonPropertyName("workDays")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? WorkDays { get; init; }
}

/// <summary>A value EJ2 takes or answers as TimeSlotData, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-schedule", "TimeSlotData")]
public sealed class FusionScheduleTimeSlotData<TRow>
{
    /// <summary>EJ2's className.</summary>
    [JsonPropertyName("className")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? ClassName { get; init; }

    /// <summary>EJ2's colSpan.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>EJ2's cssClass.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>EJ2's date.</summary>
    [JsonPropertyName("date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? Date { get; init; }

    /// <summary>EJ2's endHour.</summary>
    [JsonPropertyName("endHour")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? EndHour { get; init; }

    /// <summary>EJ2's first.</summary>
    [JsonPropertyName("first")]
    public required bool First { get; init; }

    /// <summary>EJ2's groupIndex.</summary>
    [JsonPropertyName("groupIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GroupIndex { get; init; }

    /// <summary>EJ2's groupOrder.</summary>
    [JsonPropertyName("groupOrder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? GroupOrder { get; init; }

    /// <summary>EJ2's last.</summary>
    [JsonPropertyName("last")]
    public required bool Last { get; init; }

    /// <summary>EJ2's middle.</summary>
    [JsonPropertyName("middle")]
    public required bool Middle { get; init; }

    /// <summary>EJ2's renderDates.</summary>
    [JsonPropertyName("renderDates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DateTime>? RenderDates { get; init; }

    /// <summary>EJ2's resource.</summary>
    [JsonPropertyName("resource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionScheduleResourcesModel<TRow>? Resource { get; init; }

    /// <summary>EJ2's resourceLevelIndex.</summary>
    [JsonPropertyName("resourceLevelIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ResourceLevelIndex { get; init; }

    /// <summary>EJ2's rowSpan.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>EJ2's startHour.</summary>
    [JsonPropertyName("startHour")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? StartHour { get; init; }

    /// <summary>EJ2's type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>EJ2's workDays.</summary>
    [JsonPropertyName("workDays")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? WorkDays { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleActionOnScrollType>))]
public enum FusionScheduleActionOnScrollType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleCalendarType>))]
public enum FusionScheduleCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleCollisionType>))]
public enum FusionScheduleCollisionType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleCurrentAction>))]
public enum FusionScheduleCurrentAction
{
    /// <summary>EJ2's Add.</summary>
    [JsonStringEnumMemberName("Add")]
    Add,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's DeleteFollowingEvents.</summary>
    [JsonStringEnumMemberName("DeleteFollowingEvents")]
    DeleteFollowingEvents,

    /// <summary>EJ2's DeleteOccurrence.</summary>
    [JsonStringEnumMemberName("DeleteOccurrence")]
    DeleteOccurrence,

    /// <summary>EJ2's DeleteSeries.</summary>
    [JsonStringEnumMemberName("DeleteSeries")]
    DeleteSeries,

    /// <summary>EJ2's EditFollowingEvents.</summary>
    [JsonStringEnumMemberName("EditFollowingEvents")]
    EditFollowingEvents,

    /// <summary>EJ2's EditOccurrence.</summary>
    [JsonStringEnumMemberName("EditOccurrence")]
    EditOccurrence,

    /// <summary>EJ2's EditSeries.</summary>
    [JsonStringEnumMemberName("EditSeries")]
    EditSeries,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleDialogEffect>))]
public enum FusionScheduleDialogEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleDisplayMode>))]
public enum FusionScheduleDisplayMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Overflow.</summary>
    [JsonStringEnumMemberName("Overflow")]
    Overflow,

    /// <summary>EJ2's Toolbar.</summary>
    [JsonStringEnumMemberName("Toolbar")]
    Toolbar,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleEffect>))]
public enum FusionScheduleEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleEndTypes>))]
public enum FusionScheduleEndTypes
{
    /// <summary>EJ2's count.</summary>
    [JsonStringEnumMemberName("count")]
    Count,

    /// <summary>EJ2's never.</summary>
    [JsonStringEnumMemberName("never")]
    Never,

    /// <summary>EJ2's until.</summary>
    [JsonStringEnumMemberName("until")]
    Until,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleExcelFormat>))]
public enum FusionScheduleExcelFormat
{
    /// <summary>EJ2's csv.</summary>
    [JsonStringEnumMemberName("csv")]
    Csv,

    /// <summary>EJ2's xlsx.</summary>
    [JsonStringEnumMemberName("xlsx")]
    Xlsx,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleFrequencies>))]
public enum FusionScheduleFrequencies
{
    /// <summary>EJ2's daily.</summary>
    [JsonStringEnumMemberName("daily")]
    Daily,

    /// <summary>EJ2's monthly.</summary>
    [JsonStringEnumMemberName("monthly")]
    Monthly,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's weekly.</summary>
    [JsonStringEnumMemberName("weekly")]
    Weekly,

    /// <summary>EJ2's yearly.</summary>
    [JsonStringEnumMemberName("yearly")]
    Yearly,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleGetCalendarView>))]
public enum FusionScheduleGetCalendarView
{
    /// <summary>EJ2's Decade.</summary>
    [JsonStringEnumMemberName("Decade")]
    Decade,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleHAlignType>))]
public enum FusionScheduleHAlignType
{
    /// <summary>EJ2's center .</summary>
    [JsonStringEnumMemberName("center ")]
    Center,

    /// <summary>EJ2's general.</summary>
    [JsonStringEnumMemberName("general")]
    General,

    /// <summary>EJ2's justify.</summary>
    [JsonStringEnumMemberName("justify")]
    Justify,

    /// <summary>EJ2's left.</summary>
    [JsonStringEnumMemberName("left")]
    Left,

    /// <summary>EJ2's right.</summary>
    [JsonStringEnumMemberName("right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleHeaderRowType>))]
public enum FusionScheduleHeaderRowType
{
    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Hour.</summary>
    [JsonStringEnumMemberName("Hour")]
    Hour,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's Week.</summary>
    [JsonStringEnumMemberName("Week")]
    Week,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleHyperLinkType>))]
public enum FusionScheduleHyperLinkType
{
    /// <summary>EJ2's file.</summary>
    [JsonStringEnumMemberName("file")]
    File,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's unc.</summary>
    [JsonStringEnumMemberName("unc")]
    Unc,

    /// <summary>EJ2's url.</summary>
    [JsonStringEnumMemberName("url")]
    Url,

    /// <summary>EJ2's workbook.</summary>
    [JsonStringEnumMemberName("workbook")]
    Workbook,
}

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleIconPosition>))]
public enum FusionScheduleIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleItemAlign>))]
public enum FusionScheduleItemAlign
{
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleItemType>))]
public enum FusionScheduleItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's Input.</summary>
    [JsonStringEnumMemberName("Input")]
    Input,

    /// <summary>EJ2's Separator.</summary>
    [JsonStringEnumMemberName("Separator")]
    Separator,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleLineStyle>))]
public enum FusionScheduleLineStyle
{
    /// <summary>EJ2's medium.</summary>
    [JsonStringEnumMemberName("medium")]
    Medium,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's thick.</summary>
    [JsonStringEnumMemberName("thick")]
    Thick,

    /// <summary>EJ2's thin.</summary>
    [JsonStringEnumMemberName("thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleNavigationDirection>))]
public enum FusionScheduleNavigationDirection
{
    /// <summary>EJ2's Current.</summary>
    [JsonStringEnumMemberName("Current")]
    Current,

    /// <summary>EJ2's Next.</summary>
    [JsonStringEnumMemberName("Next")]
    Next,

    /// <summary>EJ2's Previous.</summary>
    [JsonStringEnumMemberName("Previous")]
    Previous,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleOrientation>))]
public enum FusionScheduleOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleOverflowOption>))]
public enum FusionScheduleOverflowOption
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Show.</summary>
    [JsonStringEnumMemberName("Show")]
    Show,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSchedulePopupType>))]
public enum FusionSchedulePopupType
{
    /// <summary>EJ2's DeleteAlert.</summary>
    [JsonStringEnumMemberName("DeleteAlert")]
    DeleteAlert,

    /// <summary>EJ2's EditEventInfo.</summary>
    [JsonStringEnumMemberName("EditEventInfo")]
    EditEventInfo,

    /// <summary>EJ2's Editor.</summary>
    [JsonStringEnumMemberName("Editor")]
    Editor,

    /// <summary>EJ2's EventContainer.</summary>
    [JsonStringEnumMemberName("EventContainer")]
    EventContainer,

    /// <summary>EJ2's OverlapAlert.</summary>
    [JsonStringEnumMemberName("OverlapAlert")]
    OverlapAlert,

    /// <summary>EJ2's QuickInfo.</summary>
    [JsonStringEnumMemberName("QuickInfo")]
    QuickInfo,

    /// <summary>EJ2's RecurrenceAlert.</summary>
    [JsonStringEnumMemberName("RecurrenceAlert")]
    RecurrenceAlert,

    /// <summary>EJ2's RecurrenceValidationAlert.</summary>
    [JsonStringEnumMemberName("RecurrenceValidationAlert")]
    RecurrenceValidationAlert,

    /// <summary>EJ2's ValidationAlert.</summary>
    [JsonStringEnumMemberName("ValidationAlert")]
    ValidationAlert,

    /// <summary>EJ2's ViewEventInfo.</summary>
    [JsonStringEnumMemberName("ViewEventInfo")]
    ViewEventInfo,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleResizeHandles>))]
public enum FusionScheduleResizeHandles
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleSpannedEventPlacement>))]
public enum FusionScheduleSpannedEventPlacement
{
    /// <summary>EJ2's AllDayRow.</summary>
    [JsonStringEnumMemberName("AllDayRow")]
    AllDayRow,

    /// <summary>EJ2's TimeSlot.</summary>
    [JsonStringEnumMemberName("TimeSlot")]
    TimeSlot,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleTargetType>))]
public enum FusionScheduleTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleTemplateType>))]
public enum FusionScheduleTemplateType
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Cell.</summary>
    [JsonStringEnumMemberName("Cell")]
    Cell,

    /// <summary>EJ2's Event.</summary>
    [JsonStringEnumMemberName("Event")]
    Event,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleToolbarName>))]
public enum FusionScheduleToolbarName
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's DateRangeText.</summary>
    [JsonStringEnumMemberName("DateRangeText")]
    DateRangeText,

    /// <summary>EJ2's NewEvent.</summary>
    [JsonStringEnumMemberName("NewEvent")]
    NewEvent,

    /// <summary>EJ2's Next.</summary>
    [JsonStringEnumMemberName("Next")]
    Next,

    /// <summary>EJ2's Previous.</summary>
    [JsonStringEnumMemberName("Previous")]
    Previous,

    /// <summary>EJ2's Today.</summary>
    [JsonStringEnumMemberName("Today")]
    Today,

    /// <summary>EJ2's Views.</summary>
    [JsonStringEnumMemberName("Views")]
    Views,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleVAlignType>))]
public enum FusionScheduleVAlignType
{
    /// <summary>EJ2's bottom.</summary>
    [JsonStringEnumMemberName("bottom")]
    Bottom,

    /// <summary>EJ2's center.</summary>
    [JsonStringEnumMemberName("center")]
    Center,

    /// <summary>EJ2's top.</summary>
    [JsonStringEnumMemberName("top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleView>))]
public enum FusionScheduleView
{
    /// <summary>EJ2's Agenda.</summary>
    [JsonStringEnumMemberName("Agenda")]
    Agenda,

    /// <summary>EJ2's Day.</summary>
    [JsonStringEnumMemberName("Day")]
    Day,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's MonthAgenda.</summary>
    [JsonStringEnumMemberName("MonthAgenda")]
    MonthAgenda,

    /// <summary>EJ2's TimelineDay.</summary>
    [JsonStringEnumMemberName("TimelineDay")]
    TimelineDay,

    /// <summary>EJ2's TimelineMonth.</summary>
    [JsonStringEnumMemberName("TimelineMonth")]
    TimelineMonth,

    /// <summary>EJ2's TimelineWeek.</summary>
    [JsonStringEnumMemberName("TimelineWeek")]
    TimelineWeek,

    /// <summary>EJ2's TimelineWorkWeek.</summary>
    [JsonStringEnumMemberName("TimelineWorkWeek")]
    TimelineWorkWeek,

    /// <summary>EJ2's TimelineYear.</summary>
    [JsonStringEnumMemberName("TimelineYear")]
    TimelineYear,

    /// <summary>EJ2's Week.</summary>
    [JsonStringEnumMemberName("Week")]
    Week,

    /// <summary>EJ2's WorkWeek.</summary>
    [JsonStringEnumMemberName("WorkWeek")]
    WorkWeek,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionScheduleWeekRule>))]
public enum FusionScheduleWeekRule
{
    /// <summary>EJ2's FirstDay.</summary>
    [JsonStringEnumMemberName("FirstDay")]
    FirstDay,

    /// <summary>EJ2's FirstFourDayWeek.</summary>
    [JsonStringEnumMemberName("FirstFourDayWeek")]
    FirstFourDayWeek,

    /// <summary>EJ2's FirstFullWeek.</summary>
    [JsonStringEnumMemberName("FirstFullWeek")]
    FirstFullWeek,
}
