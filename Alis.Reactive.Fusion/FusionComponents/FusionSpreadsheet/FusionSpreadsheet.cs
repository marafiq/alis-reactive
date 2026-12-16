using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A spreadsheet: EJ2's Spreadsheet, sheets of cells a person edits, sorts, formats and links.
/// </summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet")]
public sealed class FusionSpreadsheet : FusionComponent
{
    /// <summary>This method is used to unfreeze the frozen rows and columns from the active sheet.</summary>
    public void Unfreeze(Arg<double> sheet) => Method([sheet], name: "Unfreeze");

    /// <summary>This method is used to unfreeze the frozen rows and columns from the active sheet.</summary>
    public void Unfreeze(Arg<string> sheet) => Method([sheet], name: "Unfreeze");

    /// <summary>This method is used to unfreeze the frozen rows and columns from the active sheet.</summary>
    public void Unfreeze() => Method(name: "Unfreeze");

    /// <summary>Triggers when the Spreadsheet actions (such as editing, formatting, sorting etc..) are starts.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>Triggers when the spreadsheet actions (such as editing, formatting, sorting etc..) gets completed.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Specifies the active sheet index in the workbook.</summary>
    public Property<int> ActiveSheetIndex => Property<int>();

    /// <summary>To add context menu items.</summary>
    public void AddContextMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text, Arg<bool> insertAfter, Arg<bool> isUniqueId) => Method([items, text, insertAfter, isUniqueId]);

    /// <summary>To add context menu items.</summary>
    public void AddContextMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text, Arg<bool> insertAfter) => Method([items, text, insertAfter]);

    /// <summary>To add context menu items.</summary>
    public void AddContextMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text) => Method([items, text]);

    /// <summary>To add custom library function.</summary>
    public void AddCustomFunction(Arg<string> functionHandler, Arg<string> functionName, Arg<string> formulaDescription) => Method([functionHandler, functionName, formulaDescription]);

    /// <summary>To add custom library function.</summary>
    public void AddCustomFunction(Arg<string> functionHandler, Arg<string> functionName) => Method([functionHandler, functionName]);

    /// <summary>To add custom library function.</summary>
    public void AddCustomFunction(Arg<string> functionHandler) => Method([functionHandler]);

    /// <summary>This method is used to add data validation.</summary>
    public void AddDataValidation(Arg<FusionSpreadsheetValidationModel> rules, Arg<string> range) => Method([rules, range]);

    /// <summary>This method is used to add data validation.</summary>
    public void AddDataValidation(Arg<FusionSpreadsheetValidationModel> rules) => Method([rules]);

    /// <summary>Adds the defined name to the Spreadsheet.</summary>
    public MethodResult<bool> AddDefinedName(Arg<FusionSpreadsheetDefineNameModel> definedName) => Method<bool>([definedName]);

    /// <summary>To add custom file menu items.</summary>
    public void AddFileMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text, Arg<bool> insertAfter, Arg<bool> isUniqueId) => Method([items, text, insertAfter, isUniqueId]);

    /// <summary>To add custom file menu items.</summary>
    public void AddFileMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text, Arg<bool> insertAfter) => Method([items, text, insertAfter]);

    /// <summary>To add custom file menu items.</summary>
    public void AddFileMenuItems(Arg<IReadOnlyList<FusionSpreadsheetMenuItemModel>> items, Arg<string> text) => Method([items, text]);

    /// <summary>To add the hyperlink in the cell {% codeBlock src='spreadsheet/addHyperlink/index.md' %}{% endcodeBlock %}.</summary>
    public void AddHyperlink(Arg<FusionSpreadsheetHyperlinkModel> hyperlink, Arg<string> address, Arg<string> displayText) => Method([hyperlink, address, displayText]);

    /// <summary>To add the hyperlink in the cell {% codeBlock src='spreadsheet/addHyperlink/index.md' %}{% endcodeBlock %}.</summary>
    public void AddHyperlink(Arg<string> hyperlink, Arg<string> address, Arg<string> displayText) => Method([hyperlink, address, displayText]);

    /// <summary>To add the hyperlink in the cell {% codeBlock src='spreadsheet/addHyperlink/index.md' %}{% endcodeBlock %}.</summary>
    public void AddHyperlink(Arg<FusionSpreadsheetHyperlinkModel> hyperlink, Arg<string> address) => Method([hyperlink, address]);

    /// <summary>To add the hyperlink in the cell {% codeBlock src='spreadsheet/addHyperlink/index.md' %}{% endcodeBlock %}.</summary>
    public void AddHyperlink(Arg<string> hyperlink, Arg<string> address) => Method([hyperlink, address]);

    /// <summary>This method is used to highlight the invalid data.</summary>
    public void AddInvalidHighlight(Arg<string> range) => Method([range]);

    /// <summary>This method is used to highlight the invalid data.</summary>
    public void AddInvalidHighlight() => Method();

    /// <summary>To add custom ribbon tabs.</summary>
    public void AddRibbonTabs(Arg<IReadOnlyList<FusionSpreadsheetRibbonItemModel>> items, Arg<string> insertBefore) => Method([items, insertBefore]);

    /// <summary>To add custom ribbon tabs.</summary>
    public void AddRibbonTabs(Arg<IReadOnlyList<FusionSpreadsheetRibbonItemModel>> items) => Method([items]);

    /// <summary>Triggers when the Hyperlink function gets completed.</summary>
    public Event<AfterHyperlinkArgs> AfterHyperlinkClick => Event<AfterHyperlinkArgs>();

    /// <summary>Triggers after the hyperlink inserted.</summary>
    public Event<AfterHyperlinkArgs> AfterHyperlinkCreate => Event<AfterHyperlinkArgs>();

    /// <summary>It allows to enable/disable AutoFill functionalities.</summary>
    public Property<bool> AllowAutoFill => Property<bool>();

    /// <summary>It allows you to apply styles (font size, font weight, font family, fill color, and more) to the spreadsheet cells.</summary>
    public Property<bool> AllowCellFormatting => Property<bool>();

    /// <summary>It allows you to insert the chart in a spreadsheet.</summary>
    public Property<bool> AllowChart => Property<bool>();

    /// <summary>It allows you to apply conditional formatting to the sheet.</summary>
    public Property<bool> AllowConditionalFormat => Property<bool>();

    /// <summary>It allows you to apply data validation to the spreadsheet cells.</summary>
    public Property<bool> AllowDataValidation => Property<bool>();

    /// <summary>It allows you to delete rows, columns, and sheets from a spreadsheet.</summary>
    public Property<bool> AllowDelete => Property<bool>();

    /// <summary>It allows you to add new data or update existing cell data.</summary>
    public Property<bool> AllowEditing => Property<bool>();

    /// <summary>It allows to enable/disable filter and its functionalities.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>It allows to enable/disable find and replace with its functionalities.</summary>
    public Property<bool> AllowFindAndReplace => Property<bool>();

    /// <summary>It allows to enable/disable freeze pane functionality in spreadsheet.</summary>
    public Property<bool> AllowFreezePane => Property<bool>();

    /// <summary>It allows to enable/disable Hyperlink and its functionalities.</summary>
    public Property<bool> AllowHyperlink => Property<bool>();

    /// <summary>It allows you to insert the image in a spreadsheet.</summary>
    public Property<bool> AllowImage => Property<bool>();

    /// <summary>It allows you to insert rows, columns, and sheets into the spreadsheet.</summary>
    public Property<bool> AllowInsert => Property<bool>();

    /// <summary>It allows you to merge the range of cells.</summary>
    public Property<bool> AllowMerge => Property<bool>();

    /// <summary>It allows formatting a raw number into different types of formats (number, currency, accounting, percentage, short date, long date, time, fraction, scientific, and text) with built-in format codes.</summary>
    public Property<bool> AllowNumberFormatting => Property<bool>();

    /// <summary>It allows you to open an Excel file (.xlsx, .xls, and .csv) in Spreadsheet.</summary>
    public Property<bool> AllowOpen => Property<bool>();

    /// <summary>Enables or disables the printing functionality in the spreadsheet.</summary>
    public Property<bool> AllowPrint => Property<bool>();

    /// <summary>If allowResizing is set to true, spreadsheet columns and rows can be resized.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>It allows you to save Spreadsheet with all data as Excel file (.xlsx, .xls, and .csv).</summary>
    public Property<bool> AllowSave => Property<bool>();

    /// <summary>It specifies whether the Spreadsheet should be rendered with scrolling or not.</summary>
    public Property<bool> AllowScrolling => Property<bool>();

    /// <summary>It allows to enable/disable sort and its functionalities.</summary>
    public Property<bool> AllowSorting => Property<bool>();

    /// <summary>It allows to enable/disable undo and redo functionalities.</summary>
    public Property<bool> AllowUndoRedo => Property<bool>();

    /// <summary>It allows to enable/disable wrap text feature.</summary>
    public Property<bool> AllowWrap => Property<bool>();

    /// <summary>Applies the filter UI in the range of cells in the sheet.</summary>
    public void ApplyFilter(Arg<IReadOnlyList<FusionSpreadsheetPredicateModel>> predicates, Arg<string> range) => MethodAsync([predicates, range]);

    /// <summary>Applies the filter UI in the range of cells in the sheet.</summary>
    public void ApplyFilter(Arg<IReadOnlyList<FusionSpreadsheetPredicateModel>> predicates) => MethodAsync([predicates]);

    /// <summary>Applies the filter UI in the range of cells in the sheet.</summary>
    public void ApplyFilter() => MethodAsync();

    /// <summary>Defines the display name of the author used for new notes, comments, or replies in the spreadsheet.</summary>
    public Property<string?> Author => Property<string?>();

    /// <summary>Used to perform autofill action based on the specified range in spreadsheet.</summary>
    public void AutoFill(Arg<string> fillRange, Arg<string> dataRange, Arg<FusionSpreadsheetAutoFillDirection> direction, Arg<FusionSpreadsheetAutoFillType> fillType) => Method([fillRange, dataRange, direction, fillType]);

    /// <summary>Used to perform autofill action based on the specified range in spreadsheet.</summary>
    public void AutoFill(Arg<string> fillRange, Arg<string> dataRange, Arg<FusionSpreadsheetAutoFillDirection> direction) => Method([fillRange, dataRange, direction]);

    /// <summary>Used to perform autofill action based on the specified range in spreadsheet.</summary>
    public void AutoFill(Arg<string> fillRange, Arg<string> dataRange) => Method([fillRange, dataRange]);

    /// <summary>Used to perform autofill action based on the specified range in spreadsheet.</summary>
    public void AutoFill(Arg<string> fillRange) => Method([fillRange]);

    /// <summary>Configures the auto fill settings.</summary>
    public AutoFillSettingsModel AutoFillSettings => LiveObject<AutoFillSettingsModel>();

    /// <summary>This method is used to autofit the range of rows or columns {% codeBlock src='spreadsheet/autoFit/index.md' %}{% endcodeBlock %}.</summary>
    public void AutoFit(Arg<string> range) => Method([range]);

    /// <summary>Triggers before the cell format applied to the cell.</summary>
    public Event<BeforeCellFormatArgs> BeforeCellFormat => Event<BeforeCellFormatArgs>();

    /// <summary>Triggers before the cell appended to the DOM.</summary>
    public Event<CellRenderEventArgs> BeforeCellRender => Event<CellRenderEventArgs>();

    /// <summary>Triggers when before the cell is saved.</summary>
    public Event<CellEditEventArgs> BeforeCellSave => Event<CellEditEventArgs>();

    /// <summary>Triggers before changing any cell properties.</summary>
    public Event<BeforeCellUpdateArgs> BeforeCellUpdate => Event<BeforeCellUpdateArgs>();

    /// <summary>Triggers before apply or remove the conditional format from a cell in a range.</summary>
    public Event<ConditionalFormatEventArgs> BeforeConditionalFormat => Event<ConditionalFormatEventArgs>();

    /// <summary>Triggers before the data is populated to the worksheet.</summary>
    public Event<BeforeDataBoundEventArgs> BeforeDataBound => Event<BeforeDataBoundEventArgs>();

    /// <summary>Triggers when the Hyperlink is clicked.</summary>
    public Event<BeforeHyperlinkArgs> BeforeHyperlinkClick => Event<BeforeHyperlinkArgs>();

    /// <summary>Triggers before insert a hyperlink.</summary>
    public Event<BeforeHyperlinkArgs> BeforeHyperlinkCreate => Event<BeforeHyperlinkArgs>();

    /// <summary>Triggers before opening an Excel file.</summary>
    public Event<BeforeOpenEventArgs> BeforeOpen => Event<BeforeOpenEventArgs>();

    /// <summary>Triggers before saving the Spreadsheet as Excel file.</summary>
    public Event<BeforeSaveEventArgs> BeforeSave => Event<BeforeSaveEventArgs>();

    /// <summary>Triggers before the cell or range of cells being selected.</summary>
    public Event<BeforeSelectEventArgs> BeforeSelect => Event<BeforeSelectEventArgs>();

    /// <summary>Triggers before sorting the specified range.</summary>
    public Event<BeforeSortEventArgs> BeforeSort => Event<BeforeSortEventArgs>();

    /// <summary>The calculateNow method is used to calculate any uncalculated formulas in a spreadsheet.</summary>
    public void CalculateNow(Arg<string> scope, Arg<double> sheet) => MethodAsync([scope, sheet]);

    /// <summary>The calculateNow method is used to calculate any uncalculated formulas in a spreadsheet.</summary>
    public void CalculateNow(Arg<string> scope, Arg<string> sheet) => MethodAsync([scope, sheet]);

    /// <summary>The calculateNow method is used to calculate any uncalculated formulas in a spreadsheet.</summary>
    public void CalculateNow(Arg<string> scope) => MethodAsync([scope]);

    /// <summary>The calculateNow method is used to calculate any uncalculated formulas in a spreadsheet.</summary>
    public void CalculateNow() => MethodAsync();

    /// <summary>Specifies the mode of calculation within the spreadsheet.</summary>
    public Property<FusionSpreadsheetCalculationMode> CalculationMode => Property<FusionSpreadsheetCalculationMode>();

    /// <summary>Triggers when the cell is being edited.</summary>
    public Event<CellEditEventArgs> CellEdit => Event<CellEditEventArgs>();

    /// <summary>Triggers when the cell has been edited.</summary>
    public Event<CellEditEventArgs> CellEdited => Event<CellEditEventArgs>();

    /// <summary>Triggers every time a request is made to access cell information.</summary>
    public Event<CellEditEventArgs> CellEditing => Event<CellEditEventArgs>();

    /// <summary>Applies the style (font family, font weight, background color, etc...) to the specified range of cells.</summary>
    public void CellFormat(Arg<FusionSpreadsheetCellStyleModel> style, Arg<string> range) => Method([style, range]);

    /// <summary>Applies the style (font family, font weight, background color, etc...) to the specified range of cells.</summary>
    public void CellFormat(Arg<FusionSpreadsheetCellStyleModel> style) => Method([style]);

    /// <summary>Triggers when the edited cell is saved.</summary>
    public Event<CellSaveEventArgs> CellSave => Event<CellSaveEventArgs>();

    /// <summary>Specifies the cell style options.</summary>
    public CellStyleModel CellStyle => LiveObject<CellStyleModel>();

    /// <summary>This method is used to Clear contents, formats and hyperlinks in spreadsheet.</summary>
    public void Clear(Arg<FusionSpreadsheetClearOptions> options) => Method([options]);

    /// <summary>This method is used for remove conditional formatting.</summary>
    public void ClearConditionalFormat(Arg<string> range) => Method([range]);

    /// <summary>This method is used for remove conditional formatting.</summary>
    public void ClearConditionalFormat() => Method();

    /// <summary>Clears the filter changes of the sheet.</summary>
    public void ClearFilter(Arg<Field> field, Arg<int> sheetIndex) => Method([field, sheetIndex]);

    /// <summary>Clears the filter changes of the sheet.</summary>
    public void ClearFilter(Arg<Field> field) => Method([field]);

    /// <summary>Clears the filter changes of the sheet.</summary>
    public void ClearFilter() => Method();

    /// <summary>Cancels the edited state, this will not update any value in the cell.</summary>
    public void CloseEdit() => Method();

    /// <summary>This method is used to add conditional formatting.</summary>
    public void ConditionalFormat(Arg<FusionSpreadsheetConditionalFormatModel> conditionalFormat) => Method([conditionalFormat]);

    /// <summary>Triggers before closing the context menu.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> ContextMenuBeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers before opening the context menu and it allows customizing the menu items.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> ContextMenuBeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers when the context menu item is selected.</summary>
    public Event<MenuSelectEventArgs> ContextMenuItemSelect => Event<MenuSelectEventArgs>();

    /// <summary>To copy the specified cell or cells properties such as value, format, style etc...</summary>
    public void Copy(Arg<string> address) => MethodAsync([address]);

    /// <summary>To copy the specified cell or cells properties such as value, format, style etc...</summary>
    public void Copy() => MethodAsync();

    /// <summary>To specify a CSS class or multiple CSS class separated by a space, add it in the Spreadsheet root element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>To cut the specified cell or cells properties such as value, format, style etc...</summary>
    public void Cut(Arg<string> address) => MethodAsync([address]);

    /// <summary>To cut the specified cell or cells properties such as value, format, style etc...</summary>
    public void Cut() => MethodAsync();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers when the data is populated in the worksheet.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Triggers during data changes when the data is provided as dataSource in the Spreadsheet.</summary>
    public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

    /// <summary>Specifies the name of a range and uses it in a formula for calculation.</summary>
    public LiveObjects<DefineNameModel> DefinedNames => LiveObjects<DefineNameModel>();

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete(Arg<int> startIndex, Arg<int> endIndex, Arg<FusionSpreadsheetModelType> model, Arg<double> sheet) => Method([startIndex, endIndex, model, sheet]);

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete(Arg<int> startIndex, Arg<int> endIndex, Arg<FusionSpreadsheetModelType> model, Arg<string> sheet) => Method([startIndex, endIndex, model, sheet]);

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete(Arg<int> startIndex, Arg<int> endIndex, Arg<FusionSpreadsheetModelType> model) => Method([startIndex, endIndex, model]);

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete(Arg<int> startIndex) => Method([startIndex]);

    /// <summary>Used to delete rows, columns and sheets from the spreadsheet.</summary>
    public void Delete() => Method();

    /// <summary>Used to delete the chart from spreadsheet.</summary>
    public void DeleteChart(Arg<string> id) => Method([id]);

    /// <summary>Used to delete the chart from spreadsheet.</summary>
    public void DeleteChart() => Method();

    /// <summary>Used to delete the image in spreadsheet.</summary>
    public void DeleteImage(Arg<string> id, Arg<string> range) => Method([id, range]);

    /// <summary>Used to delete the image in spreadsheet.</summary>
    public void DeleteImage(Arg<string> id) => Method([id]);

    /// <summary>Allows you to remove a selection from the active chart.</summary>
    public void DeselectChart() => Method();

    /// <summary>Allows you to remove a selection from the active image.</summary>
    public void DeselectImage() => Method();

    /// <summary>Destroys the component (detaches/removes all event handlers, attributes, classes, and empties the component element).</summary>
    public void Destroy() => Method();

    /// <summary>Triggers before opening the dialog box.</summary>
    public Event<DialogBeforeOpenEventArgs> DialogBeforeOpen => Event<DialogBeforeOpenEventArgs>();

    /// <summary>Used to make a duplicate/copy of the sheet in the spreadsheet.</summary>
    public void DuplicateSheet(Arg<int> sheetIndex) => Method([sheetIndex]);

    /// <summary>Used to make a duplicate/copy of the sheet in the spreadsheet.</summary>
    public void DuplicateSheet() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>It enables or disables the clipboard operations (cut, copy, and paste) of the Spreadsheet.</summary>
    public Property<bool> EnableClipboard => Property<bool>();

    /// <summary>It enables or disables the context menu option of spreadsheet.</summary>
    public Property<bool> EnableContextMenu => Property<bool>();

    /// <summary>To enable / disable context menu items.</summary>
    public void EnableContextMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isUniqueId) => Method([items, enable, isUniqueId]);

    /// <summary>To enable / disable context menu items.</summary>
    public void EnableContextMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

    /// <summary>To enable / disable context menu items.</summary>
    public void EnableContextMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>To enable / disable file menu items.</summary>
    public void EnableFileMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isUniqueId) => Method([items, enable, isUniqueId]);

    /// <summary>To enable / disable file menu items.</summary>
    public void EnableFileMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

    /// <summary>To enable / disable file menu items.</summary>
    public void EnableFileMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>It allows you to interact with cell, sheet tabs, formula bar, and ribbon through the keyboard device.</summary>
    public Property<bool> EnableKeyboardNavigation => Property<bool>();

    /// <summary>It enables shortcut keys to perform Spreadsheet operations like open, save, copy, paste, and more.</summary>
    public Property<bool> EnableKeyboardShortcut => Property<bool>();

    /// <summary>Enables or disables the ability to add or show notes in the Spreadsheet.</summary>
    public Property<bool> EnableNotes => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>To enable / disable the existing ribbon tabs.</summary>
    public void EnableRibbonTabs(Arg<IReadOnlyList<string>> tabs, Arg<bool> enable) => Method([tabs, enable]);

    /// <summary>To enable / disable the existing ribbon tabs.</summary>
    public void EnableRibbonTabs(Arg<IReadOnlyList<string>> tabs) => Method([tabs]);

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables or disables the specified ribbon toolbar items or all ribbon items.</summary>
    public void EnableToolbarItems(Arg<string> tab, Arg<IReadOnlyList<double>> items, Arg<bool> enable) => Method([tab, items, enable]);

    /// <summary>Enables or disables the specified ribbon toolbar items or all ribbon items.</summary>
    public void EnableToolbarItems(Arg<string> tab, Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([tab, items, enable]);

    /// <summary>Enables or disables the specified ribbon toolbar items or all ribbon items.</summary>
    public void EnableToolbarItems(Arg<string> tab, Arg<IReadOnlyList<double>> items) => Method([tab, items]);

    /// <summary>Enables or disables the specified ribbon toolbar items or all ribbon items.</summary>
    public void EnableToolbarItems(Arg<string> tab, Arg<IReadOnlyList<string>> items) => Method([tab, items]);

    /// <summary>Enables or disables the specified ribbon toolbar items or all ribbon items.</summary>
    public void EnableToolbarItems(Arg<string> tab) => Method([tab]);

    /// <summary>If Spreadsheet is in editable state, you can save the cell by invoking endEdit.</summary>
    public void EndEdit() => Method();

    /// <summary>Triggers before closing the file menu.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> FileMenuBeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers before opening the file menu.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> FileMenuBeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Triggers when the file menu item is selected.</summary>
    public Event<MenuSelectEventArgs> FileMenuItemSelect => Event<MenuSelectEventArgs>();

    /// <summary>To find the specified cell value.</summary>
    public MethodResult<string> Find(Arg<FusionSpreadsheetFindOptions> args) => Method<string>([args]);

    /// <summary>To Find All the Match values Address within Sheet or Workbook.</summary>
    public MethodResult<IReadOnlyList<string>> FindAll(Arg<string> value, Arg<string> mode, Arg<bool> isCSen, Arg<bool> isEMatch, Arg<int> sheetIndex) => Method<IReadOnlyList<string>>([value, mode, isCSen, isEMatch, sheetIndex]);

    /// <summary>To Find All the Match values Address within Sheet or Workbook.</summary>
    public MethodResult<IReadOnlyList<string>> FindAll(Arg<string> value, Arg<string> mode, Arg<bool> isCSen, Arg<bool> isEMatch) => Method<IReadOnlyList<string>>([value, mode, isCSen, isEMatch]);

    /// <summary>To Find All the Match values Address within Sheet or Workbook.</summary>
    public MethodResult<IReadOnlyList<string>> FindAll(Arg<string> value, Arg<string> mode, Arg<bool> isCSen) => Method<IReadOnlyList<string>>([value, mode, isCSen]);

    /// <summary>To Find All the Match values Address within Sheet or Workbook.</summary>
    public MethodResult<IReadOnlyList<string>> FindAll(Arg<string> value, Arg<string> mode) => Method<IReadOnlyList<string>>([value, mode]);

    /// <summary>To Find All the Match values Address within Sheet or Workbook.</summary>
    public MethodResult<IReadOnlyList<string>> FindAll(Arg<string> value) => Method<IReadOnlyList<string>>([value]);

    /// <summary>This method is used to freeze rows and columns after the specified cell in the Spreadsheet.</summary>
    public void FreezePanes(Arg<double> row, Arg<double> column, Arg<double> sheet) => Method([row, column, sheet]);

    /// <summary>This method is used to freeze rows and columns after the specified cell in the Spreadsheet.</summary>
    public void FreezePanes(Arg<double> row, Arg<double> column, Arg<string> sheet) => Method([row, column, sheet]);

    /// <summary>This method is used to freeze rows and columns after the specified cell in the Spreadsheet.</summary>
    public void FreezePanes(Arg<double> row, Arg<double> column) => Method([row, column]);

    /// <summary>This method is used to freeze rows and columns after the specified cell in the Spreadsheet.</summary>
    public void FreezePanes(Arg<double> row) => Method([row]);

    /// <summary>This method is used to freeze rows and columns after the specified cell in the Spreadsheet.</summary>
    public void FreezePanes() => Method();

    /// <summary>Gets the range of data as JSON from the specified address.</summary>
    public void GetData(Arg<string> address) => MethodAsync([address]);

    /// <summary>Gets the formatted text of the cell.</summary>
    public MethodResult<string> GetDisplayText(Arg<FusionSpreadsheetCellModel> cell) => Method<string>([cell]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Used to get a row data from the data source with updated cell value.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetRowData<TRow>(Arg<int> index, Arg<int> sheetIndex) => Method<IReadOnlyList<TRow>>([index, sheetIndex]);

    /// <summary>Used to get a row data from the data source with updated cell value.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetRowData<TRow>(Arg<int> index) => Method<IReadOnlyList<TRow>>([index]);

    /// <summary>Used to get a row data from the data source with updated cell value.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetRowData<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Get the select all div of spreadsheet.</summary>
    public HTMLElement GetSelectAllContent() => ReturnedObject<HTMLElement>();

    /// <summary>Used to navigate to cell address within workbook.</summary>
    public void GoTo(Arg<string> address) => Method([address]);

    /// <summary>Defines the height of the Spreadsheet.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the Spreadsheet.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Used to hide/show the columns in spreadsheet.</summary>
    public void HideColumn(Arg<int> startIndex, Arg<int> endIndex, Arg<bool> hide) => Method([startIndex, endIndex, hide]);

    /// <summary>Used to hide/show the columns in spreadsheet.</summary>
    public void HideColumn(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Used to hide/show the columns in spreadsheet.</summary>
    public void HideColumn(Arg<int> startIndex) => Method([startIndex]);

    /// <summary>To show/hide the file menu items in Spreadsheet ribbon.</summary>
    public void HideFileMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> hide, Arg<bool> isUniqueId) => Method([items, hide, isUniqueId]);

    /// <summary>To show/hide the file menu items in Spreadsheet ribbon.</summary>
    public void HideFileMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> hide) => Method([items, hide]);

    /// <summary>To show/hide the file menu items in Spreadsheet ribbon.</summary>
    public void HideFileMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>To show/hide the existing ribbon tabs.</summary>
    public void HideRibbonTabs(Arg<IReadOnlyList<string>> tabs, Arg<bool> hide) => Method([tabs, hide]);

    /// <summary>To show/hide the existing ribbon tabs.</summary>
    public void HideRibbonTabs(Arg<IReadOnlyList<string>> tabs) => Method([tabs]);

    /// <summary>Used to hide/show the rows in spreadsheet.</summary>
    public void HideRow(Arg<int> startIndex, Arg<int> endIndex, Arg<bool> hide) => Method([startIndex, endIndex, hide]);

    /// <summary>Used to hide/show the rows in spreadsheet.</summary>
    public void HideRow(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Used to hide/show the rows in spreadsheet.</summary>
    public void HideRow(Arg<int> startIndex) => Method([startIndex]);

    /// <summary>To hide showed spinner manually.</summary>
    public void HideSpinner() => Method();

    /// <summary>To show/hide the existing Spreadsheet ribbon toolbar items.</summary>
    public void HideToolbarItems(Arg<string> tab, Arg<IReadOnlyList<double>> indexes, Arg<bool> hide) => Method([tab, indexes, hide]);

    /// <summary>To show/hide the existing Spreadsheet ribbon toolbar items.</summary>
    public void HideToolbarItems(Arg<string> tab, Arg<IReadOnlyList<double>> indexes) => Method([tab, indexes]);

    /// <summary>Used to set the chart in spreadsheet.</summary>
    public void InsertChart(Arg<IReadOnlyList<FusionSpreadsheetChartModel>> chart) => Method([chart]);

    /// <summary>Used to set the chart in spreadsheet.</summary>
    public void InsertChart() => Method();

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<IReadOnlyList<FusionSpreadsheetColumnModel>> startColumn, Arg<double> endColumn, Arg<double> sheet) => Method([startColumn, endColumn, sheet]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<IReadOnlyList<FusionSpreadsheetColumnModel>> startColumn, Arg<double> endColumn, Arg<string> sheet) => Method([startColumn, endColumn, sheet]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<double> startColumn, Arg<double> endColumn, Arg<double> sheet) => Method([startColumn, endColumn, sheet]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<double> startColumn, Arg<double> endColumn, Arg<string> sheet) => Method([startColumn, endColumn, sheet]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<IReadOnlyList<FusionSpreadsheetColumnModel>> startColumn, Arg<double> endColumn) => Method([startColumn, endColumn]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<double> startColumn, Arg<double> endColumn) => Method([startColumn, endColumn]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<IReadOnlyList<FusionSpreadsheetColumnModel>> startColumn) => Method([startColumn]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn(Arg<double> startColumn) => Method([startColumn]);

    /// <summary>Used to insert columns in to the spreadsheet.</summary>
    public void InsertColumn() => Method();

    /// <summary>Used to set the image in spreadsheet.</summary>
    public void InsertImage(Arg<IReadOnlyList<FusionSpreadsheetImageModel>> images, Arg<string> range) => Method([images, range]);

    /// <summary>Used to set the image in spreadsheet.</summary>
    public void InsertImage(Arg<IReadOnlyList<FusionSpreadsheetImageModel>> images) => Method([images]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<IReadOnlyList<FusionSpreadsheetRowModel>> startRow, Arg<double> endRow, Arg<double> sheet) => Method([startRow, endRow, sheet]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<IReadOnlyList<FusionSpreadsheetRowModel>> startRow, Arg<double> endRow, Arg<string> sheet) => Method([startRow, endRow, sheet]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<double> startRow, Arg<double> endRow, Arg<double> sheet) => Method([startRow, endRow, sheet]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<double> startRow, Arg<double> endRow, Arg<string> sheet) => Method([startRow, endRow, sheet]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<IReadOnlyList<FusionSpreadsheetRowModel>> startRow, Arg<double> endRow) => Method([startRow, endRow]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<double> startRow, Arg<double> endRow) => Method([startRow, endRow]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<IReadOnlyList<FusionSpreadsheetRowModel>> startRow) => Method([startRow]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow(Arg<double> startRow) => Method([startRow]);

    /// <summary>Used to insert rows in to the spreadsheet.</summary>
    public void InsertRow() => Method();

    /// <summary>Used to insert sheets in to the spreadsheet.</summary>
    public void InsertSheet(Arg<IReadOnlyList<FusionSpreadsheetSheetModel>> startSheet, Arg<double> endSheet) => Method([startSheet, endSheet]);

    /// <summary>Used to insert sheets in to the spreadsheet.</summary>
    public void InsertSheet(Arg<double> startSheet, Arg<double> endSheet) => Method([startSheet, endSheet]);

    /// <summary>Used to insert sheets in to the spreadsheet.</summary>
    public void InsertSheet(Arg<IReadOnlyList<FusionSpreadsheetSheetModel>> startSheet) => Method([startSheet]);

    /// <summary>Used to insert sheets in to the spreadsheet.</summary>
    public void InsertSheet(Arg<double> startSheet) => Method([startSheet]);

    /// <summary>Used to insert sheets in to the spreadsheet.</summary>
    public void InsertSheet() => Method();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies to protect the workbook.</summary>
    public Property<bool> IsProtected => Property<bool>();

    /// <summary>To determine whether the cell value in a data validation applied cell is valid or not.</summary>
    public MethodResult<bool> IsValidCell(Arg<string> cellAddress) => Method<bool>([cellAddress]);

    /// <summary>To determine whether the cell value in a data validation applied cell is valid or not.</summary>
    public MethodResult<bool> IsValidCell() => Method<bool>();

    /// <summary>Specifies the list separator which is used as the formula argument separator.</summary>
    public Property<string> ListSeparator => Property<string>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Applies cell lock to the specified range of cells.</summary>
    public void LockCells(Arg<string> range, Arg<bool> isLocked) => Method([range, isLocked]);

    /// <summary>Applies cell lock to the specified range of cells.</summary>
    public void LockCells(Arg<string> range) => Method([range]);

    /// <summary>Applies cell lock to the specified range of cells.</summary>
    public void LockCells() => Method();

    /// <summary>Used to merge the range of cells.</summary>
    public void Merge(Arg<string> range, Arg<FusionSpreadsheetMergeType> type) => Method([range, type]);

    /// <summary>Used to merge the range of cells.</summary>
    public void Merge(Arg<string> range) => Method([range]);

    /// <summary>Used to merge the range of cells.</summary>
    public void Merge() => Method();

    /// <summary>Used to move the sheets to the specified position in the list of sheets.</summary>
    public void MoveSheet(Arg<double> position, Arg<IReadOnlyList<int>> sheetIndexes) => Method([position, sheetIndexes]);

    /// <summary>Used to move the sheets to the specified position in the list of sheets.</summary>
    public void MoveSheet(Arg<double> position) => Method([position]);

    /// <summary>Applies the number format (number, currency, percentage, short date, etc...) to the specified range of cells.</summary>
    public void NumberFormat(Arg<string> format, Arg<string> range) => Method([format, range]);

    /// <summary>Applies the number format (number, currency, percentage, short date, etc...) to the specified range of cells.</summary>
    public void NumberFormat(Arg<string> format) => Method([format]);

    /// <summary>Opens the Excel file.</summary>
    public void Open(Arg<FusionSpreadsheetOpenOptions> options) => Method([options]);

    /// <summary>Triggers when the opened Excel file fails to load.</summary>
    public Event<OpenFailureArgs> OpenFailure => Event<OpenFailureArgs>();

    /// <summary>Specifies the options for configuration when opening a document.</summary>
    public OpenSettingsModel OpenSettings => LiveObject<OpenSettingsModel>();

    /// <summary>Specifies the service URL to open excel file in spreadsheet.</summary>
    public Property<string> OpenUrl => Property<string>();

    /// <summary>Specifies the password.</summary>
    public Property<string> Password => Property<string>();

    /// <summary>This method is used to paste the cut or copied cells in to specified address.</summary>
    public void Paste(Arg<string> address, Arg<FusionSpreadsheetPasteSpecialType> type) => Method([address, type]);

    /// <summary>This method is used to paste the cut or copied cells in to specified address.</summary>
    public void Paste(Arg<string> address) => Method([address]);

    /// <summary>This method is used to paste the cut or copied cells in to specified address.</summary>
    public void Paste() => Method();

    /// <summary>This method is used to print the active sheet or the entire workbook.</summary>
    public void Print(Arg<FusionSpreadsheetPrintOptions> printOptions) => Method([printOptions]);

    /// <summary>This method is used to print the active sheet or the entire workbook.</summary>
    public void Print() => Method();

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<double> sheet, Arg<FusionSpreadsheetProtectSettingsModel> protectSettings, Arg<string> password) => Method([sheet, protectSettings, password]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<string> sheet, Arg<FusionSpreadsheetProtectSettingsModel> protectSettings, Arg<string> password) => Method([sheet, protectSettings, password]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<double> sheet, Arg<FusionSpreadsheetProtectSettingsModel> protectSettings) => Method([sheet, protectSettings]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<string> sheet, Arg<FusionSpreadsheetProtectSettingsModel> protectSettings) => Method([sheet, protectSettings]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<double> sheet) => Method([sheet]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet(Arg<string> sheet) => Method([sheet]);

    /// <summary>To protect the particular sheet.</summary>
    public void ProtectSheet() => Method();

    /// <summary>Triggered every time a request is made to access cell information.</summary>
    public Event<CellInfoEventArgs> QueryCellInfo => Event<CellInfoEventArgs>();

    /// <summary>To perform the redo operation in spreadsheet.</summary>
    public void Redo() => Method();

    /// <summary>Used to refresh the spreadsheet in UI level.</summary>
    public void Refresh(Arg<bool> isNew) => Method([isNew]);

    /// <summary>Used to refresh the spreadsheet in UI level.</summary>
    public void Refresh() => Method();

    /// <summary>To remove existing context menu items.</summary>
    public void RemoveContextMenuItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

    /// <summary>To remove existing context menu items.</summary>
    public void RemoveContextMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>This method is used for remove validation.</summary>
    public void RemoveDataValidation(Arg<string> range) => Method([range]);

    /// <summary>This method is used for remove validation.</summary>
    public void RemoveDataValidation() => Method();

    /// <summary>Removes the defined name from the Spreadsheet.</summary>
    public MethodResult<bool> RemoveDefinedName(Arg<string> definedName, Arg<string> scope) => Method<bool>([definedName, scope]);

    /// <summary>To remove the hyperlink in the cell {% codeBlock src='spreadsheet/removeHyperlink/index.md' %}{% endcodeBlock %}.</summary>
    public void RemoveHyperlink(Arg<string> range) => Method([range]);

    /// <summary>This method is used for remove highlight from invalid data.</summary>
    public void RemoveInvalidHighlight(Arg<string> range) => Method([range]);

    /// <summary>This method is used for remove highlight from invalid data.</summary>
    public void RemoveInvalidHighlight() => Method();

    /// <summary>To replace the specified cell value.</summary>
    public void Replace(Arg<FusionSpreadsheetFindOptions> args) => Method([args]);

    /// <summary>Used to resize the Spreadsheet.</summary>
    public void Resize() => Method();

    /// <summary>Saves the Spreadsheet data to Excel file.</summary>
    public void Save(Arg<FusionSpreadsheetSaveOptions> saveOptions, Arg<FusionSpreadsheetSerializationOptions> jsonConfig) => Method([saveOptions, jsonConfig]);

    /// <summary>Saves the Spreadsheet data to Excel file.</summary>
    public void Save(Arg<FusionSpreadsheetSaveOptions> saveOptions) => Method([saveOptions]);

    /// <summary>Saves the Spreadsheet data to Excel file.</summary>
    public void Save() => Method();

    /// <summary>Saves the Spreadsheet data as JSON object.</summary>
    public void SaveAsJson(Arg<FusionSpreadsheetSerializationOptions> jsonConfig) => MethodAsync([jsonConfig]);

    /// <summary>Saves the Spreadsheet data as JSON object.</summary>
    public void SaveAsJson() => MethodAsync();

    /// <summary>Triggers after saving the Spreadsheet as Excel file.</summary>
    public Event<SaveCompleteEventArgs> SaveComplete => Event<SaveCompleteEventArgs>();

    /// <summary>Specifies the service URL to save spreadsheet as Excel file.</summary>
    public Property<string> SaveUrl => Property<string>();

    /// <summary>Configures the scroll settings.</summary>
    public ScrollSettingsModel ScrollSettings => LiveObject<ScrollSettingsModel>();

    /// <summary>Triggers after the cell or range of cells is selected.</summary>
    public Event<SelectEventArgs> Select => Event<SelectEventArgs>();

    /// <summary>Allows you to select a chart from the active sheet.</summary>
    public void SelectChart(Arg<string> id) => Method([id]);

    /// <summary>Allows you to select a chart from the active sheet.</summary>
    public void SelectChart() => Method();

    /// <summary>Allows you to select an image from the active sheet.</summary>
    public void SelectImage(Arg<string> id) => Method([id]);

    /// <summary>Allows you to select an image from the active sheet.</summary>
    public void SelectImage() => Method();

    /// <summary>Selects the cell / range of cells with specified address.</summary>
    public void SelectRange(Arg<string> address) => Method([address]);

    /// <summary>Configures the selection settings.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>Sets the border to specified range of cells.</summary>
    public void SetBorder(Arg<FusionSpreadsheetCellStyleModel> style, Arg<string> range, Arg<FusionSpreadsheetBorderType> type, Arg<bool> isUndoRedo) => Method([style, range, type, isUndoRedo]);

    /// <summary>Sets the border to specified range of cells.</summary>
    public void SetBorder(Arg<FusionSpreadsheetCellStyleModel> style, Arg<string> range, Arg<FusionSpreadsheetBorderType> type) => Method([style, range, type]);

    /// <summary>Sets the border to specified range of cells.</summary>
    public void SetBorder(Arg<FusionSpreadsheetCellStyleModel> style, Arg<string> range) => Method([style, range]);

    /// <summary>Sets the border to specified range of cells.</summary>
    public void SetBorder(Arg<FusionSpreadsheetCellStyleModel> style) => Method([style]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<double> width, Arg<int> colIndex, Arg<int> sheetIndex) => Method([width, colIndex, sheetIndex]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<string> width, Arg<int> colIndex, Arg<int> sheetIndex) => Method([width, colIndex, sheetIndex]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<double> width, Arg<int> colIndex) => Method([width, colIndex]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<string> width, Arg<int> colIndex) => Method([width, colIndex]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<double> width) => Method([width]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth(Arg<string> width) => Method([width]);

    /// <summary>Set the width of column.</summary>
    public void SetColWidth() => Method();

    /// <summary>Allows you to set the width to the single or multiple columns.</summary>
    public void SetColumnsWidth(Arg<double> width, Arg<IReadOnlyList<string>> ranges) => Method([width, ranges]);

    /// <summary>Allows you to set the width to the single or multiple columns.</summary>
    public void SetColumnsWidth(Arg<double> width) => Method([width]);

    /// <summary>Allows you to set the width to the single or multiple columns.</summary>
    public void SetColumnsWidth() => Method();

    /// <summary>Sets or releases the read-only status for a specified range in the given sheet.</summary>
    public void SetRangeReadOnly(Arg<bool> readOnly, Arg<string> range, Arg<int> sheetIndex) => Method([readOnly, range, sheetIndex]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<double> height, Arg<int> rowIndex, Arg<int> sheetIndex, Arg<bool> edited, Arg<bool> skipCustomRow) => Method([height, rowIndex, sheetIndex, edited, skipCustomRow]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<string> height, Arg<int> rowIndex, Arg<int> sheetIndex, Arg<bool> edited, Arg<bool> skipCustomRow) => Method([height, rowIndex, sheetIndex, edited, skipCustomRow]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<double> height, Arg<int> rowIndex, Arg<int> sheetIndex, Arg<bool> edited) => Method([height, rowIndex, sheetIndex, edited]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<string> height, Arg<int> rowIndex, Arg<int> sheetIndex, Arg<bool> edited) => Method([height, rowIndex, sheetIndex, edited]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<double> height, Arg<int> rowIndex, Arg<int> sheetIndex) => Method([height, rowIndex, sheetIndex]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<string> height, Arg<int> rowIndex, Arg<int> sheetIndex) => Method([height, rowIndex, sheetIndex]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<double> height, Arg<int> rowIndex) => Method([height, rowIndex]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<string> height, Arg<int> rowIndex) => Method([height, rowIndex]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<double> height) => Method([height]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight(Arg<string> height) => Method([height]);

    /// <summary>Set the height of row.</summary>
    public void SetRowHeight() => Method();

    /// <summary>Allows you to set the height to the single or multiple rows.</summary>
    public void SetRowsHeight(Arg<double> height, Arg<IReadOnlyList<string>> ranges, Arg<bool> skipCustomRows) => Method([height, ranges, skipCustomRows]);

    /// <summary>Allows you to set the height to the single or multiple rows.</summary>
    public void SetRowsHeight(Arg<double> height, Arg<IReadOnlyList<string>> ranges) => Method([height, ranges]);

    /// <summary>Allows you to set the height to the single or multiple rows.</summary>
    public void SetRowsHeight(Arg<double> height) => Method([height]);

    /// <summary>Allows you to set the height to the single or multiple rows.</summary>
    public void SetRowsHeight() => Method();

    /// <summary>Configures sheets and its options.</summary>
    public LiveObjects<SheetModel> Sheets => LiveObjects<SheetModel>();

    /// <summary>If showAggregate is set to true, spreadsheet will show the AVERAGE, SUM, COUNT, MIN and MAX values based on the selected cells.</summary>
    public Property<bool> ShowAggregate => Property<bool>();

    /// <summary>Determines whether the comments pane is visible in the spreadsheet.</summary>
    public Property<bool> ShowCommentsPane => Property<bool>();

    /// <summary>It shows or hides the formula bar and its features.</summary>
    public Property<bool> ShowFormulaBar => Property<bool>();

    /// <summary>It shows or hides the ribbon in spreadsheet.</summary>
    public Property<bool> ShowRibbon => Property<bool>();

    /// <summary>It shows or hides the sheets tabs, this is used to navigate among the sheets and create or delete sheets by UI interaction.</summary>
    public Property<bool> ShowSheetTabs => Property<bool>();

    /// <summary>By default, Spreadsheet shows the spinner for all its actions.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Sorts the range of cells in the active sheet.</summary>
    public MethodResult<FusionSpreadsheetSortEventArgs> Sort(Arg<FusionSpreadsheetSortOptions> sortOptions, Arg<string> range) => MethodAsync<FusionSpreadsheetSortEventArgs>([sortOptions, range]);

    /// <summary>Sorts the range of cells in the active sheet.</summary>
    public MethodResult<FusionSpreadsheetSortEventArgs> Sort(Arg<FusionSpreadsheetSortOptions> sortOptions) => MethodAsync<FusionSpreadsheetSortEventArgs>([sortOptions]);

    /// <summary>Sorts the range of cells in the active sheet.</summary>
    public MethodResult<FusionSpreadsheetSortEventArgs> Sort() => MethodAsync<FusionSpreadsheetSortEventArgs>();

    /// <summary>Triggers after sorting action is completed.</summary>
    public Event<SortEventArgs> SortComplete => Event<SortEventArgs>();

    /// <summary>Start edit the active cell.</summary>
    public void StartEdit() => Method();

    /// <summary>Used to split the merged cell into multiple cells.</summary>
    public void UnMerge(Arg<string> range) => Method([range]);

    /// <summary>Used to split the merged cell into multiple cells.</summary>
    public void UnMerge() => Method();

    /// <summary>To perform the undo operation in spreadsheet.</summary>
    public void Undo() => Method();

    /// <summary>This method is used to unfreeze the frozen rows and columns from spreadsheet.</summary>
    public void UnfreezePanes(Arg<double> sheet) => Method([sheet]);

    /// <summary>This method is used to unfreeze the frozen rows and columns from spreadsheet.</summary>
    public void UnfreezePanes(Arg<string> sheet) => Method([sheet]);

    /// <summary>This method is used to unfreeze the frozen rows and columns from spreadsheet.</summary>
    public void UnfreezePanes() => Method();

    /// <summary>To unprotect the particular sheet.</summary>
    public void UnprotectSheet(Arg<double> sheet) => Method([sheet]);

    /// <summary>To unprotect the particular sheet.</summary>
    public void UnprotectSheet(Arg<string> sheet) => Method([sheet]);

    /// <summary>To unprotect the particular sheet.</summary>
    public void UnprotectSheet() => Method();

    /// <summary>To update the action which need to perform.</summary>
    public void UpdateAction(TypedSource<CollaborativeEditArgs> options) => Method([(Arg<CollaborativeEditArgs>)options]);

    /// <summary>Updates the properties of a specified cell.</summary>
    public void UpdateCell(Arg<FusionSpreadsheetCellModel> cell, Arg<string> address, Arg<bool> enableDependentCellUpdate) => Method([cell, address, enableDependentCellUpdate]);

    /// <summary>Updates the properties of a specified cell.</summary>
    public void UpdateCell(Arg<FusionSpreadsheetCellModel> cell, Arg<string> address) => Method([cell, address]);

    /// <summary>Updates the properties of a specified cell.</summary>
    public void UpdateCell(Arg<FusionSpreadsheetCellModel> cell) => Method([cell]);

    /// <summary>This method is used to update the Range property in specified sheet index.</summary>
    public void UpdateRange(TypedSource<RangeModel> range, Arg<int> sheetIndex) => Method([(Arg<RangeModel>)range, sheetIndex]);

    /// <summary>This method is used to update the Range property in specified sheet index.</summary>
    public void UpdateRange(TypedSource<RangeModel> range) => Method([(Arg<RangeModel>)range]);

    /// <summary>Defines the width of the Spreadsheet.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the Spreadsheet.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>This method is used to wrap/unwrap the text content of the cell.</summary>
    public void Wrap(Arg<string> address, Arg<bool> wrap) => Method([address, wrap]);

    /// <summary>This method is used to wrap/unwrap the text content of the cell.</summary>
    public void Wrap(Arg<string> address) => Method([address]);

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets args, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsArgs Args => LiveObject<ActionBeginEventArgsArgs>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets eventArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsEventArgs EventArgs => LiveObject<ActionCompleteEventArgsEventArgs>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies arguments after a hyperlink is created or clicked.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "AfterHyperlinkArgs")]
    public sealed class AfterHyperlinkArgs : JsObject
    {
        /// <summary>Specifies the range of cells where the hyperlink was added.</summary>
        public Property<string> Address => Property<string>(optional: true);

        /// <summary>Specifies the text displayed for the hyperlink.</summary>
        public ReadOnly<string?> DisplayText => ReadOnly<string?>(optional: true);

        /// <summary>Specifies the hyperlink reference.</summary>
        public WriteOnly<string> Hyperlink => WriteOnly<string>(optional: true);

        /// <summary>Specifies the hyperlink reference.</summary>
        public WriteOnly<FusionSpreadsheetHyperlinkModel> HyperlinkObject => WriteOnly<FusionSpreadsheetHyperlinkModel>(name: "hyperlink", optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class AutoFillSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "AutoFillSettingsModel")]
    public sealed class AutoFillSettingsModel : JsObject
    {
        /// <summary>Specifies the auto fill settings.</summary>
        public Property<FusionSpreadsheetAutoFillType> FillType => Property<FusionSpreadsheetAutoFillType>(optional: true);

        /// <summary>Specifies whether fill options need to shown or not.</summary>
        public Property<bool> ShowFillOptions => Property<bool>(optional: true);
    }

    /// <summary>Specifies the event arguments triggered before applying cell formatting in the spreadsheet.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeCellFormatArgs")]
    public sealed class BeforeCellFormatArgs : JsObject
    {
        /// <summary>Specifies the border type to be applied during the cell formatting.</summary>
        public Property<FusionSpreadsheetBorderType> BorderType => Property<FusionSpreadsheetBorderType>(optional: true);

        /// <summary>Specifies whether to cancel the cell or number formatting.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the format to be applied when applying number formatting.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Specifies the range of cells to which the cell formatting should be applied.</summary>
        public Property<string> Range => Property<string>();

        /// <summary>Specifies the type of request: whether it is a cell format or a number format.</summary>
        public Property<FusionSpreadsheetFormatType> RequestType => Property<FusionSpreadsheetFormatType>();

        /// <summary>Specifies the sheet index where the cell formatting is to be applied.</summary>
        public Property<int> SheetIndex => Property<int>(optional: true);

        /// <summary>Specifies the styles to be applied during cell formatting.</summary>
        public CellStyleModel Style => LiveObject<CellStyleModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>CellRender EventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellRenderEventArgs")]
    public sealed class CellRenderEventArgs : JsObject
    {
        /// <summary>Defines the address of the cell.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Defines the cell model object.</summary>
        public CellModel Cell => LiveObject<CellModel>(nullable: true);

        /// <summary>Defines the column index of the cell.</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Defines the cell element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's needHeightCheck.</summary>
        public Property<bool> NeedHeightCheck => Property<bool>(optional: true);

        /// <summary>Defines the HTML element for the row in which the cell exists.</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Defines the row index of the cell.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>CellEditEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellEditEventArgs")]
    public sealed class CellEditEventArgs : JsObject
    {
        /// <summary>Defines the address.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the display text of the cell.</summary>
        public Property<string> DisplayText => Property<string>();

        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines the old value.</summary>
        public Property<string> OldValue => Property<string>();

        /// <summary>Apply the number format and display the formatted value in the editor.</summary>
        public Property<bool> ShowFormattedText => Property<bool>(optional: true);

        /// <summary>Defines the value.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for before cell update event.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeCellUpdateArgs")]
    public sealed class BeforeCellUpdateArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the cell update.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the cell to be updated.</summary>
        public CellModel Cell => LiveObject<CellModel>();

        /// <summary>Specifies the column index of the cell.</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Specifies the row index of the cell.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Specifies the name of the sheet.</summary>
        public Property<string> Sheet => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>CellSaveEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ConditionalFormatEventArgs")]
    public sealed class ConditionalFormatEventArgs : JsObject
    {
        /// <summary>Defines the address.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Defines whether the formatting is applied to a cell or not.</summary>
        public Property<bool> Apply => Property<bool>();

        /// <summary>Defines the cell model.</summary>
        public CellModel Cell => LiveObject<CellModel>();

        /// <summary>Defines the applied conditional format.</summary>
        public ConditionalFormatModel ConditionalFormat => LiveObject<ConditionalFormatModel>();

        /// <summary>Defines the cell element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.beforeDataBound.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.beforeDataBound")]
    public sealed class BeforeDataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies arguments before a hyperlink is created or clicked.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeHyperlinkArgs")]
    public sealed class BeforeHyperlinkArgs : JsObject
    {
        /// <summary>Specifies the range of cells where the hyperlink should be added.</summary>
        public Property<string> Address => Property<string>(optional: true);

        /// <summary>Specifies whether the action of opening the hyperlink should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the text to be displayed for the hyperlink.</summary>
        public ReadOnly<string?> DisplayText => ReadOnly<string?>(optional: true);

        /// <summary>Specifies the hyperlink reference.</summary>
        public WriteOnly<string> Hyperlink => WriteOnly<string>(optional: true);

        /// <summary>Specifies the hyperlink reference.</summary>
        public WriteOnly<FusionSpreadsheetHyperlinkModel> HyperlinkObject => WriteOnly<FusionSpreadsheetHyperlinkModel>(name: "hyperlink", optional: true);

        /// <summary>Specifies the target window or frame where the hyperlink will open.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>BeforeOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public BrowserFile File => LiveObject<BrowserFile>();

        /// <summary>Defines the parsing options that control how the Excel file is loaded.</summary>
        public WorkbookParseOptions ParseOptions => LiveObject<WorkbookParseOptions>(optional: true);

        /// <summary>Defines the password.</summary>
        public Property<string> Password => Property<string>(optional: true);

        /// <summary>Gets requestData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenEventArgsRequestData RequestData => LiveObject<BeforeOpenEventArgsRequestData>();

        /// <summary>Specifies the type of open request that triggered the beforeOpen event.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Represents the event arguments triggered before the save action is performed.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeSaveEventArgs")]
    public sealed class BeforeSaveEventArgs : JsObject
    {
        /// <summary>Automatically detects the number format for cells, if enabled.</summary>
        public Property<bool> AutoDetectFormat => Property<bool>(optional: true);

        /// <summary>Specifies whether the save action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The name of the file to be saved.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Determines whether a full post-back is required for the save action.</summary>
        public Property<bool> IsFullPost => Property<bool>();

        /// <summary>Defines the serialization options applied when the Spreadsheet is saved as an Excel file.</summary>
        public SerializationOptions JsonConfig => LiveObject<SerializationOptions>(optional: true);

        /// <summary>Specifies whether the spreadsheet should be generated as blobData or not.</summary>
        public Property<bool> NeedBlobData => Property<bool>();

        /// <summary>The layout settings to use when saving a document as a PDF.</summary>
        public PdfLayoutSettings PdfLayoutSettings => LiveObject<PdfLayoutSettings>(optional: true);

        /// <summary>The type of the file to be saved.</summary>
        public Property<FusionSpreadsheetSaveType> SaveType => Property<FusionSpreadsheetSaveType>(optional: true);

        /// <summary>Specify the URL where the document will be sent for saving.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>BeforeSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeSelectEventArgs")]
    public sealed class BeforeSelectEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's range.</summary>
        public Property<string> Range => Property<string>();
    }

    /// <summary>Specifies the event arguments before the sorting operation begins.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeSortEventArgs")]
    public sealed class BeforeSortEventArgs : JsObject
    {
        /// <summary>Specifies whether the sorting operation should be prevented.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the previous sort collection model.</summary>
        public WriteOnly<FusionSpreadsheetSortCollectionModel> PreviousSort => WriteOnly<FusionSpreadsheetSortCollectionModel>(optional: true);

        /// <summary>Specifies the previous sort collection model.</summary>
        public WriteOnly<IReadOnlyList<FusionSpreadsheetSortCollectionModel>> PreviousSortObjects => WriteOnly<IReadOnlyList<FusionSpreadsheetSortCollectionModel>>(name: "previousSort", optional: true);

        /// <summary>Specifies the range of cells that were sorted.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Specifies the sorting options that were used.</summary>
        public SortOptions SortOptions => LiveObject<SortOptions>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>CellSaveEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellSaveEventArgs")]
    public sealed class CellSaveEventArgs : JsObject
    {
        /// <summary>Defines the address.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Defines the display text of the cell.</summary>
        public Property<string> DisplayText => Property<string>(optional: true);

        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines the formula.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isSpill.</summary>
        public Property<bool> IsSpill => Property<bool>(optional: true);

        /// <summary>Defines the old value.</summary>
        public Property<string> OldValue => Property<string>();

        /// <summary>Defines the value.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CellStyle.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellStyleModel")]
    public sealed class CellStyleModel : JsObject
    {
        /// <summary>Specifies background color to the cell.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Specifies border of the cell.</summary>
        public Property<string> Border => Property<string>(optional: true);

        /// <summary>Specifies bottom border of the cell.</summary>
        public Property<string> BorderBottom => Property<string>(optional: true);

        /// <summary>Specifies left border of the cell.</summary>
        public Property<string> BorderLeft => Property<string>(optional: true);

        /// <summary>Specifies right border of the cell.</summary>
        public Property<string> BorderRight => Property<string>(optional: true);

        /// <summary>Specifies top border of the cell.</summary>
        public Property<string> BorderTop => Property<string>(optional: true);

        /// <summary>Specifies font color to the cell.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies font size to the cell.</summary>
        public Property<string> FontSize => Property<string>(optional: true);

        /// <summary>Specifies font style to the cell.</summary>
        public Property<FusionSpreadsheetFontStyle> FontStyle => Property<FusionSpreadsheetFontStyle>(optional: true);

        /// <summary>Specifies font weight to the cell.</summary>
        public Property<FusionSpreadsheetFontWeight> FontWeight => Property<FusionSpreadsheetFontWeight>(optional: true);

        /// <summary>Specifies text align style to the cell.</summary>
        public Property<FusionSpreadsheetTextAlign> TextAlign => Property<FusionSpreadsheetTextAlign>(optional: true);

        /// <summary>Specifies text decoration to the cell.</summary>
        public Property<FusionSpreadsheetTextDecoration> TextDecoration => Property<FusionSpreadsheetTextDecoration>(optional: true);

        /// <summary>Specifies text indent style to the cell.</summary>
        public Property<string> TextIndent => Property<string>(optional: true);

        /// <summary>Specifies vertical align to the cell.</summary>
        public Property<FusionSpreadsheetVerticalAlign> VerticalAlign => Property<FusionSpreadsheetVerticalAlign>(optional: true);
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
        public Property<FusionSpreadsheetMenuOpenType> ShowSubMenuOn => Property<FusionSpreadsheetMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Target => Property<string>(optional: true);
    }

    /// <summary>MenuSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "MenuSelectEventArgs")]
    public sealed class MenuSelectEventArgs : JsObject
    {
        /// <summary>Defines the cancel option.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies event arguments when the datasource changes.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgs : JsObject
    {
        /// <summary>Specifies the action performed to change the datasource, such as add, edit, or delete.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Specifies the range index of the changed datasource.</summary>
        public Property<int> RangeIndex => Property<int>(optional: true);

        /// <summary>Specifies the index of the sheet where the datasource change occurred.</summary>
        public Property<int> SheetIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class DefineName.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "DefineNameModel")]
    public sealed class DefineNameModel : JsObject
    {
        /// <summary>Provides a comment or description for the defined name.</summary>
        public Property<string> Comment => Property<string>(optional: true);

        /// <summary>Specifies a unique name for the defined name, which can be used in formulas.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the cell or range reference associated with the defined name.</summary>
        public Property<string> RefersTo => Property<string>(optional: true);

        /// <summary>Defines the scope of the name.</summary>
        public Property<string> Scope => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DialogBeforeOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "DialogBeforeOpenEventArgs")]
    public sealed class DialogBeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the cell address.</summary>
        public Property<string> CellAddress => Property<string>(optional: true);

        /// <summary>Defines the value that can be displayed in dialog’s content area, you can override it with your own custom message.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Returns the name of the dialog.</summary>
        public Property<string> DialogName => Property<string>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the target element of the dialog.</summary>
        public WriteOnly<string> Target => WriteOnly<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target");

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

    /// <summary>OpenFailureArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "OpenFailureArgs")]
    public sealed class OpenFailureArgs : JsObject
    {
        /// <summary>Defines the message.</summary>
        public Property<string> Message => Property<string>(optional: true);

        /// <summary>Defines the stack.</summary>
        public Property<string> Stack => Property<string>(optional: true);

        /// <summary>Defines the status.</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Defines the status text.</summary>
        public Property<string> StatusText => Property<string>();
    }

    /// <summary>Interface for a class OpenSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "OpenSettingsModel")]
    public sealed class OpenSettingsModel : JsObject
    {
        /// <summary>Specifies the size of the chunk for the server response when opening a document.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Specifies the delay before retrying a failed server request when opening the document, provided that the server response is returned in chunks.</summary>
        public Property<double> RetryAfterDelay => Property<double>(optional: true);

        /// <summary>Specifies the number of retry attempts for a failed server request when opening the document, provided that the server response is returned in chunks.</summary>
        public Property<int> RetryCount => Property<int>(optional: true);
    }

    /// <summary>Specifies the arguments for querying cell information in the spreadsheet.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellInfoEventArgs")]
    public sealed class CellInfoEventArgs : JsObject
    {
        /// <summary>Defines the address of the cell.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Defines the cell model object.</summary>
        public CellModel Cell => LiveObject<CellModel>(nullable: true);

        /// <summary>Defines the column index of the cell.</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Defines the HTML element for the row in which the cell exists.</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the row index of the cell.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Represents the event arguments triggered after the save action completes.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SaveCompleteEventArgs")]
    public sealed class SaveCompleteEventArgs : JsObject
    {
        /// <summary>The name of the file to be saved.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Specifies the message returned after the save action completes.</summary>
        public Property<string> Message => Property<string>();

        /// <summary>The layout settings to use when saving a document as a PDF.</summary>
        public PdfLayoutSettings PdfLayoutSettings => LiveObject<PdfLayoutSettings>(optional: true);

        /// <summary>The type of the file to be saved.</summary>
        public Property<FusionSpreadsheetSaveType> SaveType => Property<FusionSpreadsheetSaveType>(optional: true);

        /// <summary>Specifies the status of the save action after it completes.</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Specify the URL where the document will be sent for saving.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ScrollSettingsModel")]
    public sealed class ScrollSettingsModel : JsObject
    {
        /// <summary>If enableVirtualization is set to true, then the spreadsheet will render only the rows and columns visible within the view-port and load subsequent rows and columns based on scrolling.</summary>
        public Property<bool> EnableVirtualization => Property<bool>(optional: true);

        /// <summary>By default, the scroll mode is infinite.</summary>
        public Property<bool> IsFinite => Property<bool>(optional: true);
    }

    /// <summary>SelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SelectEventArgs")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's range.</summary>
        public Property<string> Range => Property<string>();
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Specifies the selection mode.</summary>
        public Property<FusionSpreadsheetSelectionMode> Mode => Property<FusionSpreadsheetSelectionMode>(optional: true);
    }

    /// <summary>Interface for a class Sheet.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SheetModel")]
    public sealed class SheetModel : JsObject
    {
        /// <summary>Specifies active cell within selectedRange in the sheet.</summary>
        public Property<string> ActiveCell => Property<string>(optional: true);

        /// <summary>Defines the number of columns to be rendered in the sheet.</summary>
        public Property<int> ColCount => Property<int>(optional: true);

        /// <summary>Configures column and its properties for the sheet.</summary>
        public LiveObjects<ColumnModel> Columns => LiveObjects<ColumnModel>(optional: true, nullable: true);

        /// <summary>Specifies the conditional formatting for the sheet.</summary>
        public LiveObjects<ConditionalFormatModel> ConditionalFormats => LiveObjects<ConditionalFormatModel>(optional: true);

        /// <summary>Gets or sets the number of frozen columns.</summary>
        public Property<double> FrozenColumns => Property<double>(optional: true);

        /// <summary>Gets or sets the number of frozen rows.</summary>
        public Property<double> FrozenRows => Property<double>(optional: true);

        /// <summary>Specifies index of the sheet.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Specifies to protect the cells in the sheet.</summary>
        public Property<bool> IsProtected => Property<bool>(optional: true);

        /// <summary>Specifies the name of the sheet, the name will show in the sheet tabs.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Represents the freeze pane top left cell.</summary>
        public Property<string> PaneTopLeftCell => Property<string>(optional: true);

        /// <summary>Specifies the password.</summary>
        public Property<string> Password => Property<string>(optional: true);

        /// <summary>Configures protect and its options.</summary>
        public ProtectSettingsModel ProtectSettings => LiveObject<ProtectSettingsModel>(optional: true);

        /// <summary>Specifies the collection of range for the sheet.</summary>
        public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>(optional: true);

        /// <summary>Defines the number of rows to be rendered in the sheet.</summary>
        public Property<int> RowCount => Property<int>(optional: true);

        /// <summary>Configures row and its properties for the sheet.</summary>
        public LiveObjects<RowModel> Rows => LiveObjects<RowModel>(optional: true, nullable: true);

        /// <summary>Specifies selected range in the sheet.</summary>
        public Property<string> SelectedRange => Property<string>(optional: true);

        /// <summary>Specifies to show / hide grid lines in the sheet.</summary>
        public Property<bool> ShowGridLines => Property<bool>(optional: true);

        /// <summary>Specifies to show / hide column and row headers in the sheet.</summary>
        public Property<bool> ShowHeaders => Property<bool>(optional: true);

        /// <summary>Represents the standard height of the sheet.</summary>
        public Property<double?> StandardHeight => Property<double?>(optional: true);

        /// <summary>Specifies the sheet visibility state.</summary>
        public Property<FusionSpreadsheetSheetState> State => Property<FusionSpreadsheetSheetState>(optional: true);

        /// <summary>Specified cell will be positioned at the upper-left corner of the sheet.</summary>
        public Property<string> TopLeftCell => Property<string>(optional: true);

        /// <summary>Defines the used range of the sheet.</summary>
        public UsedRangeModel UsedRange => LiveObject<UsedRangeModel>(optional: true);
    }

    /// <summary>Specifies the event arguments after sorting completes.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SortEventArgs")]
    public sealed class SortEventArgs : JsObject
    {
        /// <summary>Specifies the previous sort collection model.</summary>
        public WriteOnly<FusionSpreadsheetSortCollectionModel> PreviousSort => WriteOnly<FusionSpreadsheetSortCollectionModel>(optional: true);

        /// <summary>Specifies the previous sort collection model.</summary>
        public WriteOnly<IReadOnlyList<FusionSpreadsheetSortCollectionModel>> PreviousSortObjects => WriteOnly<IReadOnlyList<FusionSpreadsheetSortCollectionModel>>(name: "previousSort", optional: true);

        /// <summary>Specifies the range of cells that were sorted.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Specifies the sorting options that were used.</summary>
        public SortOptions SortOptions => LiveObject<SortOptions>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as CollaborativeEditArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CollaborativeEditArgs")]
    public sealed class CollaborativeEditArgs : JsObject
    {
        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's eventArgs.</summary>
        public UndoRedoEventArgs EventArgs => LiveObject<UndoRedoEventArgs>();

        /// <summary>Mirrors EJ2's isClearAction.</summary>
        public Property<bool> IsClearAction => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Range.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "RangeModel")]
    public sealed class RangeModel : JsObject
    {
        /// <summary>Specifies the address for updating the dataSource or template.</summary>
        public Property<string> Address => Property<string>(optional: true);

        /// <summary>Specifies the data as JSON / Data manager to the sheet.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>(optional: true);

        /// <summary>By default, when a sheet is bound to a data source, columns are assigned to data source fields sequentially.</summary>
        public Property<IReadOnlyList<string>?> FieldsOrder => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/data/api-query.html) that will be executed along with data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Show/Hide the field of the datasource as header.</summary>
        public Property<bool> ShowFieldAsHeader => Property<bool>(optional: true);

        /// <summary>Specifies the start cell from which the datasource will be populated.</summary>
        public Property<string> StartCell => Property<string>(optional: true);

        /// <summary>Template helps to compiles the given HTML String (or HTML Element ID) into HtML Element and append to the Cell.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionBegin.args.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionBegin.args")]
    public sealed class ActionBeginEventArgsArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets copiedRange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CopiedRange => Property<string>(optional: true);

        /// <summary>Gets eventArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsArgsEventArgs EventArgs => LiveObject<ActionBeginEventArgsArgsEventArgs>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionComplete.eventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionComplete.eventArgs")]
    public sealed class ActionCompleteEventArgsEventArgs : JsObject
    {
        /// <summary>Gets address, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Address => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets displayText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> DisplayText => Property<string?>(optional: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets hyperlink, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsEventArgsHyperlink Hyperlink => LiveObject<ActionCompleteEventArgsEventArgsHyperlink>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> OldValue => Property<string>(optional: true);

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public KeyboardEvent OriginalEvent => LiveObject<KeyboardEvent>(optional: true);

        /// <summary>Gets range, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets sortOptions, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsEventArgsSortOptions SortOptions => LiveObject<ActionCompleteEventArgsEventArgsSortOptions>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsEventArgsStyle Style => LiveObject<ActionCompleteEventArgsEventArgsStyle>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Cell.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellModel")]
    public sealed class CellModel : JsObject
    {
        /// <summary>Specifies the chart of the cell.</summary>
        public LiveObjects<ChartModel> Chart => LiveObjects<ChartModel>(optional: true);

        /// <summary>Specifies the column-wise cell merge count.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Represents the threaded comment associated with the cell.</summary>
        public ThreadedCommentModel Comment => LiveObject<ThreadedCommentModel>(optional: true, nullable: true);

        /// <summary>Specifies the number format code to display value in specified number format.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Defines the formula or expression of the cell.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>Specifies the hyperlink of the cell.</summary>
        public WriteOnly<string> Hyperlink => WriteOnly<string>(optional: true);

        /// <summary>Specifies the hyperlink of the cell.</summary>
        public WriteOnly<FusionSpreadsheetHyperlinkModel> HyperlinkObject => WriteOnly<FusionSpreadsheetHyperlinkModel>(name: "hyperlink", optional: true);

        /// <summary>Specifies the image of the cell.</summary>
        public LiveObjects<ImageModel> Image => LiveObjects<ImageModel>(optional: true);

        /// <summary>Specifies the index of the cell.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Specifies the cell is locked or not, for allow edit range in spreadsheet protect option.</summary>
        public Property<bool> IsLocked => Property<bool>(optional: true);

        /// <summary>Represents whether a cell in the sheet is read-only or not.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>Specifies the note of the cell.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Specifies the note of the cell.</summary>
        public WriteOnly<FusionSpreadsheetNoteModel> NotesObject => WriteOnly<FusionSpreadsheetNoteModel>(name: "notes", optional: true);

        /// <summary>Specifies the row-wise cell merge count.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Specifies the cell style options.</summary>
        public CellStyleModel Style => LiveObject<CellStyleModel>(optional: true);

        /// <summary>Specifies the validation of the cell.</summary>
        public ValidationModel Validation => LiveObject<ValidationModel>(optional: true);

        /// <summary>Defines the value of the cell which can be text or number.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Wraps the cell text to the next line, if the text width exceeds the column width.</summary>
        public Property<bool> Wrap => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ConditionalFormat.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ConditionalFormatModel")]
    public sealed class ConditionalFormatModel : JsObject
    {
        /// <summary>Specifies Conditional formatting Highlight Color.</summary>
        public Property<FusionSpreadsheetCFColor> CFColor => Property<FusionSpreadsheetCFColor>(name: "cFColor", optional: true);

        /// <summary>Specifies format.</summary>
        public FormatModel Format => LiveObject<FormatModel>(optional: true);

        /// <summary>Specifies Conditional formatting range.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Specifies Conditional formatting Type.</summary>
        public Property<FusionSpreadsheetType> Type => Property<FusionSpreadsheetType>(optional: true);

        /// <summary>Specifies Conditional formatting Value.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Provides options to control how an Excel file is parsed and loaded into the Spreadsheet during open operations.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "WorkbookParseOptions")]
    public sealed class WorkbookParseOptions : JsObject
    {
        /// <summary>Indicates whether to ignore charts during file open.</summary>
        public Property<bool> IgnoreChart => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore conditional formatting during file open.</summary>
        public Property<bool> IgnoreConditionalFormat => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore number and date/time formats.</summary>
        public Property<bool> IgnoreFormat => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore formulas during file open.</summary>
        public Property<bool> IgnoreFormula => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore images during file open.</summary>
        public Property<bool> IgnoreImage => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore merged cells during file open.</summary>
        public Property<bool> IgnoreMergedCell => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore cell styles (fonts, colors, borders, etc.) during file open.</summary>
        public Property<bool> IgnoreStyle => Property<bool>(optional: true);

        /// <summary>Indicates whether to ignore data validations during file open.</summary>
        public Property<bool> IgnoreValidation => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.BeforeOpenEventArgs.requestData.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.BeforeOpenEventArgs.requestData")]
    public sealed class BeforeOpenEventArgsRequestData : JsObject
    {
        /// <summary>Gets body, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenEventArgsRequestDataBody Body => LiveObject<BeforeOpenEventArgsRequestDataBody>();

        /// <summary>Gets method, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MethodValue => Property<string>(name: "method");
    }

    /// <summary>Defines options to exclude specific features from the JSON data during loading or saving.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SerializationOptions")]
    public sealed class SerializationOptions : JsObject
    {
        /// <summary>Specifies whether to exclude charts when loading or saving JSON data.</summary>
        public Property<bool> IgnoreChart => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude conditional formatting when loading or saving JSON data.</summary>
        public Property<bool> IgnoreConditionalFormat => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude number formats when loading or saving JSON data.</summary>
        public Property<bool> IgnoreFormat => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude formula when loading or saving JSON data.</summary>
        public Property<bool> IgnoreFormula => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude freeze panes when loading or saving JSON data.</summary>
        public Property<bool> IgnoreFreezePane => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude images when loading or saving JSON data.</summary>
        public Property<bool> IgnoreImage => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude notes when loading or saving JSON data.</summary>
        public Property<bool> IgnoreNote => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude styles when loading or saving JSON data.</summary>
        public Property<bool> IgnoreStyle => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude data validation rules when loading or saving JSON data.</summary>
        public Property<bool> IgnoreValidation => Property<bool>(optional: true);

        /// <summary>Specifies whether to exclude text wrap settings when loading or saving JSON data.</summary>
        public Property<bool> IgnoreWrap => Property<bool>(optional: true);

        /// <summary>Specifies whether to include only values when loading or saving JSON data.</summary>
        public Property<bool> OnlyValues => Property<bool>(optional: true);
    }

    /// <summary>Represents layout options for PDF export.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "pdfLayoutSettings")]
    public sealed class PdfLayoutSettings : JsObject
    {
        /// <summary>Determines whether the content should fit into a single page in the PDF.</summary>
        public Property<bool> FitSheetOnOnePage => Property<bool>(optional: true);

        /// <summary>Specifies the page orientation for the PDF.</summary>
        public Property<FusionSpreadsheetPdfPageOrientation> Orientation => Property<FusionSpreadsheetPdfPageOrientation>(optional: true);
    }

    /// <summary>Specifies the options for sorting in a spreadsheet.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SortOptions")]
    public sealed class SortOptions : JsObject
    {
        /// <summary>Specifies whether the sorting operation should be case-sensitive.</summary>
        public Property<bool> CaseSensitive => Property<bool>(optional: true);

        /// <summary>Specifies whether the range being sorted contains headers.</summary>
        public Property<bool> ContainsHeader => Property<bool>(optional: true);

        /// <summary>Specifies the descriptors (criteria) for sorting.</summary>
        public SortDescriptor SortDescriptors => LiveObject<SortDescriptor>(optional: true);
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

    /// <summary>Interface for a class Column.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ColumnModel")]
    public sealed class ColumnModel : JsObject
    {
        /// <summary>specifies custom width of the column.</summary>
        public Property<bool> CustomWidth => Property<bool>(optional: true);

        /// <summary>Specifies format of the column.</summary>
        public FormatModel Format => LiveObject<FormatModel>(optional: true);

        /// <summary>To hide/show the column in spreadsheet.</summary>
        public Property<bool> Hidden => Property<bool>(optional: true);

        /// <summary>Specifies index of the column.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>To lock/unlock the column in the protected sheet.</summary>
        public Property<bool> IsLocked => Property<bool>(optional: true);

        /// <summary>Represents whether a column in the sheet is read-only or not.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>Specifies the validation of the column.</summary>
        public ValidationModel Validation => LiveObject<ValidationModel>(optional: true);

        /// <summary>Specifies width of the column.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ProtectSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ProtectSettingsModel")]
    public sealed class ProtectSettingsModel : JsObject
    {
        /// <summary>specifies to allow formating in cells.</summary>
        public Property<bool> FormatCells => Property<bool>(optional: true);

        /// <summary>Specifies to allow format columns in spreadsheet.</summary>
        public Property<bool> FormatColumns => Property<bool>(optional: true);

        /// <summary>Specifies to allow format rows in spreadsheet.</summary>
        public Property<bool> FormatRows => Property<bool>(optional: true);

        /// <summary>Specifies to allow insert Hyperlink in Spreadsheet.</summary>
        public Property<bool> InsertLink => Property<bool>(optional: true);

        /// <summary>Specifies to allow selection in spreadsheet.</summary>
        public Property<bool> SelectCells => Property<bool>(optional: true);

        /// <summary>Specifies to allow selection only for unlocked cells in spreadsheet.</summary>
        public Property<bool> SelectUnLockedCells => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Row.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "RowModel")]
    public sealed class RowModel : JsObject
    {
        /// <summary>Specifies cell and its properties for the row.</summary>
        public LiveObjects<CellModel> Cells => LiveObjects<CellModel>(optional: true);

        /// <summary>specifies custom height of the row.</summary>
        public Property<bool> CustomHeight => Property<bool>(optional: true);

        /// <summary>Specifies format of the row.</summary>
        public FormatModel Format => LiveObject<FormatModel>(optional: true);

        /// <summary>Specifies height of the row.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>To hide/show the row in spreadsheet.</summary>
        public Property<bool> Hidden => Property<bool>(optional: true);

        /// <summary>Specifies the index to the row.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Represents whether a row in the sheet is read-only or not.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class UsedRange.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "UsedRangeModel")]
    public sealed class UsedRangeModel : JsObject
    {
        /// <summary>Specifies the last used column index of the sheet.</summary>
        public Property<int> ColIndex => Property<int>(optional: true);

        /// <summary>Specifies the last used row index of the sheet.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as UndoRedoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "UndoRedoEventArgs")]
    public sealed class UndoRedoEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Mirrors EJ2's activeSheetIndex.</summary>
        public Property<int> ActiveSheetIndex => Property<int>(optional: true);

        /// <summary>Defines the address.</summary>
        public Property<string> Address => Property<string>();

        /// <summary>Mirrors EJ2's beforeActionData.</summary>
        public BeforeActionData BeforeActionData => LiveObject<BeforeActionData>();

        /// <summary>Mirrors EJ2's cFColor.</summary>
        public Property<FusionSpreadsheetCFColor> CFColor => Property<FusionSpreadsheetCFColor>(name: "cFColor", optional: true);

        /// <summary>Specifies whether the sorting operation should be prevented.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the previous sorted cells.</summary>
        public LiveObjects<PreviousCellDetails> CellDetails => LiveObjects<PreviousCellDetails>(optional: true);

        /// <summary>Mirrors EJ2's comment.</summary>
        public ThreadedCommentModel Comment => LiveObject<ThreadedCommentModel>(optional: true);

        /// <summary>Mirrors EJ2's comments.</summary>
        public LiveObjects<ExtendedThreadedCommentModel> Comments => LiveObjects<ExtendedThreadedCommentModel>();

        /// <summary>Mirrors EJ2's conditionalFormats.</summary>
        public LiveObjects<ConditionalFormatModel> ConditionalFormats => LiveObjects<ConditionalFormatModel>();

        /// <summary>Mirrors EJ2's copiedRange.</summary>
        public Property<string> CopiedRange => Property<string>();

        /// <summary>Mirrors EJ2's currentColIdx.</summary>
        public Property<double> CurrentColIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentHeight.</summary>
        public Property<double> CurrentHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentLeft.</summary>
        public Property<double> CurrentLeft => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentRowIdx.</summary>
        public Property<double> CurrentRowIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentTop.</summary>
        public Property<double> CurrentTop => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's currentWidth.</summary>
        public Property<double> CurrentWidth => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's dataRange.</summary>
        public Property<string> DataRange => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's definedNames.</summary>
        public LiveObjects<DefineNameModel> DefinedNames => LiveObjects<DefineNameModel>(optional: true);

        /// <summary>Mirrors EJ2's deletedCellsModel.</summary>
        public LiveObjects<RowModel> DeletedCellsModel => LiveObjects<RowModel>(optional: true);

        /// <summary>Mirrors EJ2's direction.</summary>
        public Property<FusionSpreadsheetAutoFillDirection> Direction => Property<FusionSpreadsheetAutoFillDirection>(optional: true);

        /// <summary>Defines the display text of the cell.</summary>
        public Property<string> DisplayText => Property<string>(optional: true);

        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's endIndex.</summary>
        public Property<int> EndIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's fillRange.</summary>
        public Property<string> FillRange => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's fillType.</summary>
        public Property<FusionSpreadsheetAutoFillType> FillType => Property<FusionSpreadsheetAutoFillType>(optional: true);

        /// <summary>Mirrors EJ2's forceUpdate.</summary>
        public Property<bool> ForceUpdate => Property<bool>(optional: true);

        /// <summary>Defines the formula.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's freezePane.</summary>
        public Property<bool> FreezePane => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's hide.</summary>
        public Property<bool> Hide => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's imageData.</summary>
        public Property<string> ImageData => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's imageHeight.</summary>
        public Property<double> ImageHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's imageLeft.</summary>
        public Property<double> ImageLeft => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's imageTop.</summary>
        public Property<double> ImageTop => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's imageWidth.</summary>
        public Property<double> ImageWidth => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's insertType.</summary>
        public Property<string> InsertType => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isAction.</summary>
        public Property<bool> IsAction => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isCol.</summary>
        public Property<bool> IsCol => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isColSelected.</summary>
        public Property<bool> IsColSelected => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isDelete.</summary>
        public Property<bool> IsDelete => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isInsert.</summary>
        public Property<bool> IsInsert => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isMethod.</summary>
        public Property<bool> IsMethod => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isSpill.</summary>
        public Property<bool> IsSpill => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isUndoRedo.</summary>
        public Property<bool> IsUndoRedo => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's merge.</summary>
        public Property<bool> Merge => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's mergeCollection.</summary>
        public LiveObjects<MergeArgs> MergeCollection => LiveObjects<MergeArgs>(optional: true);

        /// <summary>Mirrors EJ2's modelType.</summary>
        public Property<FusionSpreadsheetModelType> ModelType => Property<FusionSpreadsheetModelType>(optional: true);

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's notes.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's notes.</summary>
        public WriteOnly<FusionSpreadsheetNoteModel> NotesObject => WriteOnly<FusionSpreadsheetNoteModel>(name: "notes", optional: true);

        /// <summary>Mirrors EJ2's notesCol.</summary>
        public LiveObjects<ExtendedNoteModel> NotesCol => LiveObjects<ExtendedNoteModel>();

        /// <summary>Mirrors EJ2's oldHeight.</summary>
        public Property<string> OldHeight => Property<string>(optional: true);

        /// <summary>Defines the old value.</summary>
        public Property<string> OldValue => Property<string>();

        /// <summary>Mirrors EJ2's oldWidth.</summary>
        public Property<string> OldWidth => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's pasteSheetIndex.</summary>
        public Property<int> PasteSheetIndex => Property<int>();

        /// <summary>Mirrors EJ2's pastedPictureElement.</summary>
        public HTMLElement PastedPictureElement => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's pastedRange.</summary>
        public Property<string> PastedRange => Property<string>();

        /// <summary>Mirrors EJ2's preservePos.</summary>
        public Property<bool> PreservePos => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's prevColIdx.</summary>
        public Property<double> PrevColIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's prevHeight.</summary>
        public Property<double> PrevHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's prevLeft.</summary>
        public Property<double> PrevLeft => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's prevRowIdx.</summary>
        public Property<double> PrevRowIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's prevTop.</summary>
        public Property<double> PrevTop => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's prevWidth.</summary>
        public Property<double> PrevWidth => Property<double>(optional: true);

        /// <summary>Defines the old display text value.</summary>
        public WriteOnly<double> PreviousFormulaValueNumber => WriteOnly<double>(name: "previousFormulaValue", optional: true);

        /// <summary>Defines the old display text value.</summary>
        public WriteOnly<string> PreviousFormulaValue => WriteOnly<string>(optional: true);

        /// <summary>Specifies the previous sort collection model.</summary>
        public SortCollectionModel PreviousSort => LiveObject<SortCollectionModel>(optional: true);

        /// <summary>Specifies the range of cells that were sorted.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's refreshSheet.</summary>
        public Property<bool> RefreshSheet => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's repeatOnPaste.</summary>
        public Property<bool> RepeatOnPaste => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's requestType.</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Mirrors EJ2's selectedRange.</summary>
        public Property<string> SelectedRange => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's sheet.</summary>
        public SheetModel Sheet => LiveObject<SheetModel>(optional: true);

        /// <summary>Mirrors EJ2's sheetCount.</summary>
        public Property<int> SheetCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's sheetIdx.</summary>
        public Property<double> SheetIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's sheetIndex.</summary>
        public Property<int> SheetIndex => Property<int>(optional: true);

        /// <summary>Specifies the sorting options that were used.</summary>
        public SortOptions SortOptions => LiveObject<SortOptions>(optional: true);

        /// <summary>Mirrors EJ2's startIndex.</summary>
        public Property<int> StartIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's style.</summary>
        public CellStyleModel Style => LiveObject<CellStyleModel>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Mirrors EJ2's validation.</summary>
        public CellValidationEventArgs Validation => LiveObject<CellValidationEventArgs>(optional: true);

        /// <summary>Defines the value.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<string> Width => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's wrap.</summary>
        public Property<bool> Wrap => Property<bool>();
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

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionBegin.args.eventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionBegin.args.eventArgs")]
    public sealed class ActionBeginEventArgsArgsEventArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionComplete.eventArgs.hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionComplete.eventArgs.hyperlink")]
    public sealed class ActionCompleteEventArgsEventArgsHyperlink : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionComplete.eventArgs.sortOptions.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionComplete.eventArgs.sortOptions")]
    public sealed class ActionCompleteEventArgsEventArgsSortOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.actionComplete.eventArgs.style.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.actionComplete.eventArgs.style")]
    public sealed class ActionCompleteEventArgsEventArgsStyle : JsObject
    {
    }

    /// <summary>Interface for a class Chart.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ChartModel")]
    public sealed class ChartModel : JsObject
    {
        /// <summary>The data label for the series.</summary>
        public DataLabelSettingsModel DataLabelSettings => LiveObject<DataLabelSettingsModel>(optional: true);

        /// <summary>Specifies the height of the chart.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies chart element id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies to switch the row or a column.</summary>
        public Property<bool> IsSeriesInRows => Property<bool>(optional: true);

        /// <summary>Options for customizing the legend of the chart.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>(optional: true);

        /// <summary>Options to configure the marker.</summary>
        public MarkerSettingsModel MarkerSettings => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>Options to configure the horizontal axis.</summary>
        public AxisModel PrimaryXAxis => LiveObject<AxisModel>(optional: true);

        /// <summary>Options to configure the vertical axis.</summary>
        public AxisModel PrimaryYAxis => LiveObject<AxisModel>(optional: true);

        /// <summary>Specifies the selected range or specified range.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Specifies the theme of a chart.</summary>
        public Property<FusionSpreadsheetChartTheme> Theme => Property<FusionSpreadsheetChartTheme>(optional: true);

        /// <summary>Title of the chart.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Specifies the type of a chart.</summary>
        public Property<FusionSpreadsheetChartType> Type => Property<FusionSpreadsheetChartType>(optional: true);

        /// <summary>Specifies the width of the chart.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ThreadedComment.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ThreadedCommentModel")]
    public sealed class ThreadedCommentModel : JsObject
    {
        /// <summary>Specifies the author of the comment.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Indicates the date and time when the comment was created.</summary>
        public WriteOnly<DateTime> CreatedTimeDate => WriteOnly<DateTime>(name: "createdTime", optional: true);

        /// <summary>Indicates the date and time when the comment was created.</summary>
        public WriteOnly<string> CreatedTime => WriteOnly<string>(optional: true);

        /// <summary>Indicates whether the comment thread is marked as resolved.</summary>
        public Property<bool> IsResolved => Property<bool>(optional: true);

        /// <summary>Contains the collection of replies associated with the comment.</summary>
        public LiveObjects<CommentReplyModel> Replies => LiveObjects<CommentReplyModel>(optional: true);

        /// <summary>Defines the text content of the comment.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Image.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ImageModel")]
    public sealed class ImageModel : JsObject
    {
        /// <summary>Specifies the height of the image.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies image element id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the width of the image.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the image source.</summary>
        public Property<string> Src => Property<string>(optional: true);

        /// <summary>Specifies the height of the image.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Specifies the width of the image.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Validation.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ValidationModel")]
    public sealed class ValidationModel : JsObject
    {
        /// <summary>Specifies IgnoreBlank option in Data Validation.</summary>
        public Property<bool> IgnoreBlank => Property<bool>(optional: true);

        /// <summary>Specifies InCellDropDown option in Data Validation.</summary>
        public Property<bool> InCellDropDown => Property<bool>(optional: true);

        /// <summary>specifies to allow Highlight Invalid Data.</summary>
        public Property<bool> IsHighlighted => Property<bool>(optional: true);

        /// <summary>Specifies Validation Operator.</summary>
        public Property<FusionSpreadsheetValidationOperator> Operator => Property<FusionSpreadsheetValidationOperator>(optional: true);

        /// <summary>Specifies Validation Type.</summary>
        public Property<FusionSpreadsheetValidationType> Type => Property<FusionSpreadsheetValidationType>(optional: true);

        /// <summary>Specifies Validation Minimum Value.</summary>
        public Property<string> Value1 => Property<string>(optional: true);

        /// <summary>Specifies Validation Maximum Value.</summary>
        public Property<string> Value2 => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Format.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "FormatModel")]
    public sealed class FormatModel : JsObject
    {
        /// <summary>Specifies the number format code to display value in specified number format.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Specifies the range is locked or not, for allow edit range in spreadsheet protect option.</summary>
        public Property<bool> IsLocked => Property<bool>(optional: true);

        /// <summary>Specifies the cell style options.</summary>
        public CellStyleModel Style => LiveObject<CellStyleModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Spreadsheet.BeforeOpenEventArgs.requestData.body.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "Spreadsheet.BeforeOpenEventArgs.requestData.body")]
    public sealed class BeforeOpenEventArgsRequestDataBody : JsObject
    {
    }

    /// <summary>Specifies the criteria for sorting in a spreadsheet.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SortDescriptor")]
    public sealed class SortDescriptor : JsObject
    {
        /// <summary>Specifies the column by which to sort.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Specifies the sort order.</summary>
        public Property<FusionSpreadsheetSortOrder> Order => Property<FusionSpreadsheetSortOrder>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeActionData.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BeforeActionData")]
    public sealed class BeforeActionData : JsObject
    {
        /// <summary>Mirrors EJ2's cellDetails.</summary>
        public LiveObjects<PreviousCellDetails> CellDetails => LiveObjects<PreviousCellDetails>();

        /// <summary>Mirrors EJ2's cutCellDetails.</summary>
        public LiveObjects<PreviousCellDetails> CutCellDetails => LiveObjects<PreviousCellDetails>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PreviousCellDetails.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "PreviousCellDetails")]
    public sealed class PreviousCellDetails : JsObject
    {
        /// <summary>Mirrors EJ2's autoFillText.</summary>
        public WriteOnly<double> AutoFillTextNumber => WriteOnly<double>(name: "autoFillText", optional: true);

        /// <summary>Mirrors EJ2's autoFillText.</summary>
        public WriteOnly<string> AutoFillText => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's chart.</summary>
        public LiveObjects<ChartModel> Chart => LiveObjects<ChartModel>(optional: true);

        /// <summary>Mirrors EJ2's colIndex.</summary>
        public Property<int> ColIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's colSpan.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's comment.</summary>
        public ThreadedCommentModel Comment => LiveObject<ThreadedCommentModel>(optional: true);

        /// <summary>Mirrors EJ2's copyCellValue.</summary>
        public WriteOnly<double> CopyCellValueNumber => WriteOnly<double>(name: "copyCellValue", optional: true);

        /// <summary>Mirrors EJ2's copyCellValue.</summary>
        public WriteOnly<string> CopyCellValue => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's format.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's formattedText.</summary>
        public Property<string> FormattedText => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's formula.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's hyperlink.</summary>
        public Property<string> Hyperlink => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's hyperlink.</summary>
        public WriteOnly<FusionSpreadsheetHyperlinkModel> HyperlinkObject => WriteOnly<FusionSpreadsheetHyperlinkModel>(name: "hyperlink", optional: true);

        /// <summary>Mirrors EJ2's image.</summary>
        public LiveObjects<ImageModel> Image => LiveObjects<ImageModel>(optional: true);

        /// <summary>Mirrors EJ2's isLocked.</summary>
        public Property<bool> IsLocked => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isReadOnly.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's notes.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's notes.</summary>
        public WriteOnly<FusionSpreadsheetNoteModel> NotesObject => WriteOnly<FusionSpreadsheetNoteModel>(name: "notes", optional: true);

        /// <summary>Mirrors EJ2's rowHeight.</summary>
        public Property<double> RowHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's rowSpan.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's validation.</summary>
        public CellValidationEventArgs Validation => LiveObject<CellValidationEventArgs>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's wrap.</summary>
        public Property<bool> Wrap => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExtendedThreadedCommentModel.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ExtendedThreadedCommentModel")]
    public sealed class ExtendedThreadedCommentModel : JsObject
    {
        /// <summary>Mirrors EJ2's address.</summary>
        public Property<IReadOnlyList<double>> Address => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Specifies the author of the comment.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Indicates the date and time when the comment was created.</summary>
        public WriteOnly<DateTime> CreatedTimeDate => WriteOnly<DateTime>(name: "createdTime", optional: true);

        /// <summary>Indicates the date and time when the comment was created.</summary>
        public WriteOnly<string> CreatedTime => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Indicates whether the comment thread is marked as resolved.</summary>
        public Property<bool> IsResolved => Property<bool>(optional: true);

        /// <summary>Contains the collection of replies associated with the comment.</summary>
        public LiveObjects<CommentReplyModel> Replies => LiveObjects<CommentReplyModel>(optional: true);

        /// <summary>Defines the text content of the comment.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MergeArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "MergeArgs")]
    public sealed class MergeArgs : JsObject
    {
        /// <summary>Mirrors EJ2's activeCell.</summary>
        public Property<IReadOnlyList<double>> ActiveCell => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's deleteCount.</summary>
        public Property<int> DeleteCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's insertCount.</summary>
        public Property<int> InsertCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's insertModel.</summary>
        public Property<FusionSpreadsheetModelType> InsertModel => Property<FusionSpreadsheetModelType>(optional: true);

        /// <summary>Mirrors EJ2's isAction.</summary>
        public Property<bool> IsAction => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isActiveCell.</summary>
        public Property<bool> IsActiveCell => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's merge.</summary>
        public Property<bool> Merge => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's model.</summary>
        public LiveObjects<RowModel> Model => LiveObjects<RowModel>(optional: true);

        /// <summary>Mirrors EJ2's preventRefresh.</summary>
        public Property<bool> PreventRefresh => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's range.</summary>
        public Property<string> Range => Property<string>();

        /// <summary>Mirrors EJ2's range.</summary>
        public Property<IReadOnlyList<double>> RangeList => Property<IReadOnlyList<double>>(name: "range");

        /// <summary>Mirrors EJ2's refreshRibbon.</summary>
        public Property<bool> RefreshRibbon => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's selectedRange.</summary>
        public Property<IReadOnlyList<double>> SelectedRange => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's sheetIndex.</summary>
        public Property<int> SheetIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's skipChecking.</summary>
        public Property<bool> SkipChecking => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<FusionSpreadsheetMergeType> Type => Property<FusionSpreadsheetMergeType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExtendedNoteModel.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "ExtendedNoteModel")]
    public sealed class ExtendedNoteModel : JsObject
    {
        /// <summary>Mirrors EJ2's address.</summary>
        public Property<IReadOnlyList<double>> Address => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's colIdx.</summary>
        public Property<double> ColIdx => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Indicates whether the note pop-up container is visible.</summary>
        public Property<bool> IsVisible => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's rowIdx.</summary>
        public Property<double> RowIdx => Property<double>(optional: true);

        /// <summary>Defines the text content of the note.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SortCollection.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "SortCollectionModel")]
    public sealed class SortCollectionModel : JsObject
    {
        /// <summary>Specifies the sorted column collection.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Specifies the order for sorting.</summary>
        public Property<string> Order => Property<string>(optional: true);

        /// <summary>Specifies the order for sorting.</summary>
        public Property<int> SheetIndex => Property<int>(optional: true);

        /// <summary>Specifies the range of the sort collection.</summary>
        public Property<string> SortRange => Property<string>(optional: true);
    }

    /// <summary>CellValidationEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CellValidationEventArgs")]
    public sealed class CellValidationEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's ignoreBlank.</summary>
        public Property<bool> IgnoreBlank => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's inCellDropDown.</summary>
        public Property<bool> InCellDropDown => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's operator.</summary>
        public Property<FusionSpreadsheetValidationOperator> Operator => Property<FusionSpreadsheetValidationOperator>(optional: true);

        /// <summary>Mirrors EJ2's range.</summary>
        public Property<string> Range => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<FusionSpreadsheetValidationType> Type => Property<FusionSpreadsheetValidationType>(optional: true);

        /// <summary>Mirrors EJ2's value1.</summary>
        public Property<string> Value1 => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's value2.</summary>
        public Property<string> Value2 => Property<string>(optional: true);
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

    /// <summary>Interface for a class DataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "DataLabelSettingsModel")]
    public sealed class DataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the position of the data label.</summary>
        public Property<FusionSpreadsheetLabelPosition> Position => Property<FusionSpreadsheetLabelPosition>(optional: true);

        /// <summary>If set true, data label for series renders.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Position of the legend in the chart are, Auto: Places the legend based on area type.</summary>
        public Property<FusionSpreadsheetLegendPosition> Position => Property<FusionSpreadsheetLegendPosition>(optional: true);

        /// <summary>If set to true, legend will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class MarkerSettings.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "MarkerSettingsModel")]
    public sealed class MarkerSettingsModel : JsObject
    {
        /// <summary>Options for customizing the border of a marker.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The fill color of the marker that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>By default, the marker gets filled with the fill color.</summary>
        public Property<bool> IsFilled => Property<bool>(optional: true);

        /// <summary>The different shape of a marker: Circle Triangle Diamond Plus None.</summary>
        public Property<FusionSpreadsheetChartShape> Shape => Property<FusionSpreadsheetChartShape>(optional: true);

        /// <summary>The size of the marker in pixels.</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>If set to true the marker for series is rendered.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Axis.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "AxisModel")]
    public sealed class AxisModel : JsObject
    {
        /// <summary>Options for customizing major grid lines.</summary>
        public MajorGridLinesModel MajorGridLines => LiveObject<MajorGridLinesModel>(optional: true);

        /// <summary>Options for customizing minor grid lines.</summary>
        public MinorGridLinesModel MinorGridLines => LiveObject<MinorGridLinesModel>(optional: true);

        /// <summary>Specifies the title of an axis.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>If set to true, axis label will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class CommentReply.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "CommentReplyModel")]
    public sealed class CommentReplyModel : JsObject
    {
        /// <summary>Specifies the author of the reply.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Indicates the date and time when the reply was created.</summary>
        public WriteOnly<DateTime> CreatedTimeDate => WriteOnly<DateTime>(name: "createdTime", optional: true);

        /// <summary>Indicates the date and time when the reply was created.</summary>
        public WriteOnly<string> CreatedTime => WriteOnly<string>(optional: true);

        /// <summary>Defines the text content of the reply.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MajorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "MajorGridLinesModel")]
    public sealed class MajorGridLinesModel : JsObject
    {
        /// <summary>The width of the line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MinorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-spreadsheet", "MinorGridLinesModel")]
    public sealed class MinorGridLinesModel : JsObject
    {
        /// <summary>The width of the line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }
}

/// <summary>Interface for a class Axis.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "AxisModel")]
public sealed class FusionSpreadsheetAxisModel
{
    /// <summary>Options for customizing major grid lines.</summary>
    [JsonPropertyName("majorGridLines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetMajorGridLinesModel? MajorGridLines { get; init; }

    /// <summary>Options for customizing minor grid lines.</summary>
    [JsonPropertyName("minorGridLines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetMinorGridLinesModel? MinorGridLines { get; init; }

    /// <summary>Specifies the title of an axis.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>If set to true, axis label will be visible.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }
}

/// <summary>A value EJ2 takes or answers as BeforeActionData, built in C#.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "BeforeActionData")]
public sealed class FusionSpreadsheetBeforeActionData
{
    /// <summary>EJ2's cellDetails.</summary>
    [JsonPropertyName("cellDetails")]
    public required IReadOnlyList<FusionSpreadsheetPreviousCellDetails> CellDetails { get; init; }

    /// <summary>EJ2's cutCellDetails.</summary>
    [JsonPropertyName("cutCellDetails")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetPreviousCellDetails>? CutCellDetails { get; init; }
}

/// <summary>Interface for a class Border.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "BorderModel")]
public sealed class FusionSpreadsheetBorderModel
{
    /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>The width of the border in pixels.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Cell.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "CellModel")]
public sealed class FusionSpreadsheetCellModel
{
    /// <summary>Specifies the chart of the cell.</summary>
    [JsonPropertyName("chart")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetChartModel>? Chart { get; init; }

    /// <summary>Specifies the column-wise cell merge count.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>Represents the threaded comment associated with the cell.</summary>
    [JsonPropertyName("comment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetThreadedCommentModel? Comment { get; init; }

    /// <summary>Specifies the number format code to display value in specified number format.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the formula or expression of the cell.</summary>
    [JsonPropertyName("formula")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Formula { get; init; }

    /// <summary>Specifies the image of the cell.</summary>
    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetImageModel>? Image { get; init; }

    /// <summary>Specifies the index of the cell.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Specifies the cell is locked or not, for allow edit range in spreadsheet protect option.</summary>
    [JsonPropertyName("isLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLocked { get; init; }

    /// <summary>Represents whether a cell in the sheet is read-only or not.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }

    /// <summary>Specifies the row-wise cell merge count.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>Specifies the cell style options.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetCellStyleModel? Style { get; init; }

    /// <summary>Specifies the validation of the cell.</summary>
    [JsonPropertyName("validation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationModel? Validation { get; init; }

    /// <summary>Defines the value of the cell which can be text or number.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>Wraps the cell text to the next line, if the text width exceeds the column width.</summary>
    [JsonPropertyName("wrap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Wrap { get; init; }
}

/// <summary>Interface for a class CellStyle.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "CellStyleModel")]
public sealed class FusionSpreadsheetCellStyleModel
{
    /// <summary>Specifies background color to the cell.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Specifies border of the cell.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Border { get; init; }

    /// <summary>Specifies bottom border of the cell.</summary>
    [JsonPropertyName("borderBottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderBottom { get; init; }

    /// <summary>Specifies left border of the cell.</summary>
    [JsonPropertyName("borderLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderLeft { get; init; }

    /// <summary>Specifies right border of the cell.</summary>
    [JsonPropertyName("borderRight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderRight { get; init; }

    /// <summary>Specifies top border of the cell.</summary>
    [JsonPropertyName("borderTop")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderTop { get; init; }

    /// <summary>Specifies font color to the cell.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies font size to the cell.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontSize { get; init; }

    /// <summary>Specifies font style to the cell.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetFontStyle? FontStyle { get; init; }

    /// <summary>Specifies font weight to the cell.</summary>
    [JsonPropertyName("fontWeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetFontWeight? FontWeight { get; init; }

    /// <summary>Specifies text align style to the cell.</summary>
    [JsonPropertyName("textAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetTextAlign? TextAlign { get; init; }

    /// <summary>Specifies text decoration to the cell.</summary>
    [JsonPropertyName("textDecoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetTextDecoration? TextDecoration { get; init; }

    /// <summary>Specifies text indent style to the cell.</summary>
    [JsonPropertyName("textIndent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextIndent { get; init; }

    /// <summary>Specifies vertical align to the cell.</summary>
    [JsonPropertyName("verticalAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetVerticalAlign? VerticalAlign { get; init; }
}

/// <summary>CellValidationEventArgs.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "CellValidationEventArgs")]
public sealed class FusionSpreadsheetCellValidationEventArgs
{
    /// <summary>EJ2's cancel.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>EJ2's ignoreBlank.</summary>
    [JsonPropertyName("ignoreBlank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreBlank { get; init; }

    /// <summary>EJ2's inCellDropDown.</summary>
    [JsonPropertyName("inCellDropDown")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InCellDropDown { get; init; }

    /// <summary>EJ2's operator.</summary>
    [JsonPropertyName("operator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationOperator? Operator { get; init; }

    /// <summary>EJ2's range.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Range { get; init; }

    /// <summary>EJ2's type.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationType? Type { get; init; }

    /// <summary>EJ2's value1.</summary>
    [JsonPropertyName("value1")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value1 { get; init; }

    /// <summary>EJ2's value2.</summary>
    [JsonPropertyName("value2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value2 { get; init; }
}

/// <summary>Interface for a class Chart.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ChartModel")]
public sealed class FusionSpreadsheetChartModel
{
    /// <summary>The data label for the series.</summary>
    [JsonPropertyName("dataLabelSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetDataLabelSettingsModel? DataLabelSettings { get; init; }

    /// <summary>Specifies the height of the chart.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies chart element id.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies to switch the row or a column.</summary>
    [JsonPropertyName("isSeriesInRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSeriesInRows { get; init; }

    /// <summary>Options for customizing the legend of the chart.</summary>
    [JsonPropertyName("legendSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetLegendSettingsModel? LegendSettings { get; init; }

    /// <summary>Options to configure the marker.</summary>
    [JsonPropertyName("markerSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetMarkerSettingsModel? MarkerSettings { get; init; }

    /// <summary>Options to configure the horizontal axis.</summary>
    [JsonPropertyName("primaryXAxis")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetAxisModel? PrimaryXAxis { get; init; }

    /// <summary>Options to configure the vertical axis.</summary>
    [JsonPropertyName("primaryYAxis")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetAxisModel? PrimaryYAxis { get; init; }

    /// <summary>Specifies the selected range or specified range.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Range { get; init; }

    /// <summary>Specifies the theme of a chart.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetChartTheme? Theme { get; init; }

    /// <summary>Title of the chart.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Specifies the type of a chart.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetChartType? Type { get; init; }

    /// <summary>Specifies the width of the chart.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Specifies the options to clear contents, formats, and hyperlinks in the spreadsheet.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ClearOptions")]
public sealed class FusionSpreadsheetClearOptions
{
    /// <summary>Specifies the range of cells to be cleared in the spreadsheet.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Range { get; init; }

    /// <summary>Specifies the type of clearing action to be performed.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetClearType? Type { get; init; }
}

/// <summary>Interface for a class Column.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ColumnModel")]
public sealed class FusionSpreadsheetColumnModel
{
    /// <summary>specifies custom width of the column.</summary>
    [JsonPropertyName("customWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CustomWidth { get; init; }

    /// <summary>Specifies format of the column.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetFormatModel? Format { get; init; }

    /// <summary>To hide/show the column in spreadsheet.</summary>
    [JsonPropertyName("hidden")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hidden { get; init; }

    /// <summary>Specifies index of the column.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>To lock/unlock the column in the protected sheet.</summary>
    [JsonPropertyName("isLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLocked { get; init; }

    /// <summary>Represents whether a column in the sheet is read-only or not.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }

    /// <summary>Specifies the validation of the column.</summary>
    [JsonPropertyName("validation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationModel? Validation { get; init; }

    /// <summary>Specifies width of the column.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class CommentReply.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "CommentReplyModel")]
public sealed class FusionSpreadsheetCommentReplyModel
{
    /// <summary>Specifies the author of the reply.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Defines the text content of the reply.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>Interface for a class ConditionalFormat.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ConditionalFormatModel")]
public sealed class FusionSpreadsheetConditionalFormatModel
{
    /// <summary>Specifies Conditional formatting Highlight Color.</summary>
    [JsonPropertyName("cFColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetCFColor? CFColor { get; init; }

    /// <summary>Specifies format.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetFormatModel? Format { get; init; }

    /// <summary>Specifies Conditional formatting range.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Range { get; init; }

    /// <summary>Specifies Conditional formatting Type.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetType? Type { get; init; }

    /// <summary>Specifies Conditional formatting Value.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }
}

/// <summary>Interface for a class DataLabelSettings.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "DataLabelSettingsModel")]
public sealed class FusionSpreadsheetDataLabelSettingsModel
{
    /// <summary>Specifies the position of the data label.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetLabelPosition? Position { get; init; }

    /// <summary>If set true, data label for series renders.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionSpreadsheetDateFormatOptions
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

/// <summary>Interface for a class DefineName.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "DefineNameModel")]
public sealed class FusionSpreadsheetDefineNameModel
{
    /// <summary>Provides a comment or description for the defined name.</summary>
    [JsonPropertyName("comment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Comment { get; init; }

    /// <summary>Specifies a unique name for the defined name, which can be used in formulas.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Specifies the cell or range reference associated with the defined name.</summary>
    [JsonPropertyName("refersTo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RefersTo { get; init; }

    /// <summary>Defines the scope of the name.</summary>
    [JsonPropertyName("scope")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Scope { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExtendedThreadedCommentModel, built in C#.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ExtendedThreadedCommentModel")]
public sealed class FusionSpreadsheetExtendedThreadedCommentModel
{
    /// <summary>EJ2's address.</summary>
    [JsonPropertyName("address")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? Address { get; init; }

    /// <summary>Specifies the author of the comment.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>EJ2's id.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Indicates whether the comment thread is marked as resolved.</summary>
    [JsonPropertyName("isResolved")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsResolved { get; init; }

    /// <summary>Contains the collection of replies associated with the comment.</summary>
    [JsonPropertyName("replies")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetCommentReplyModel>? Replies { get; init; }

    /// <summary>Defines the text content of the comment.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>Specifies the options for performing a find and replace action in the spreadsheet.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "FindOptions")]
public sealed class FusionSpreadsheetFindOptions
{
    /// <summary>Specifies the count of occurrences of the found value.</summary>
    [JsonPropertyName("findCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FindCount { get; init; }

    /// <summary>Specifies the option to find the previous or next match of the value.</summary>
    [JsonPropertyName("findOpt")]
    public required string FindOpt { get; init; }

    /// <summary>Specifies whether to return the match after the find action.</summary>
    [JsonPropertyName("isAction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAction { get; init; }

    /// <summary>Specifies whether to match the case when finding the value.</summary>
    [JsonPropertyName("isCSen")]
    public required bool IsCSen { get; init; }

    /// <summary>Specifies whether to match the entire cell content or a substring of the cell content.</summary>
    [JsonPropertyName("isEMatch")]
    public required bool IsEMatch { get; init; }

    /// <summary>Specifies whether to search for the value within the current sheet or the entire workbook.</summary>
    [JsonPropertyName("mode")]
    public required string Mode { get; init; }

    /// <summary>Specifies whether to replace the first match or all matches of the found value.</summary>
    [JsonPropertyName("replaceBy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReplaceBy { get; init; }

    /// <summary>Specifies the value to replace the found value with.</summary>
    [JsonPropertyName("replaceValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReplaceValue { get; init; }

    /// <summary>Specifies whether to search for the value by row or by column.</summary>
    [JsonPropertyName("searchBy")]
    public required string SearchBy { get; init; }

    /// <summary>Specifies the index of the sheet to search for the value.</summary>
    [JsonPropertyName("sheetIndex")]
    public required int SheetIndex { get; init; }

    /// <summary>Specifies whether to display the find and replace dialog.</summary>
    [JsonPropertyName("showDialog")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowDialog { get; init; }

    /// <summary>Specifies the value to find in the spreadsheet.</summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }
}

/// <summary>Interface for a class Format.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "FormatModel")]
public sealed class FusionSpreadsheetFormatModel
{
    /// <summary>Specifies the number format code to display value in specified number format.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies the range is locked or not, for allow edit range in spreadsheet protect option.</summary>
    [JsonPropertyName("isLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLocked { get; init; }

    /// <summary>Specifies the cell style options.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetCellStyleModel? Style { get; init; }
}

/// <summary>Interface for a class Hyperlink.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "HyperlinkModel")]
public sealed class FusionSpreadsheetHyperlinkModel
{
    /// <summary>Specifies Hyperlink Address.</summary>
    [JsonPropertyName("address")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Address { get; init; }
}

/// <summary>Interface for a class Image.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ImageModel")]
public sealed class FusionSpreadsheetImageModel
{
    /// <summary>Specifies the height of the image.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies image element id.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the width of the image.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Specifies the image source.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Specifies the height of the image.</summary>
    [JsonPropertyName("top")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Top { get; init; }

    /// <summary>Specifies the width of the image.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class LegendSettings.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "LegendSettingsModel")]
public sealed class FusionSpreadsheetLegendSettingsModel
{
    /// <summary>Position of the legend in the chart are, Auto: Places the legend based on area type.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetLegendPosition? Position { get; init; }

    /// <summary>If set to true, legend will be visible.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }
}

/// <summary>Interface for a class MajorGridLines.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "MajorGridLinesModel")]
public sealed class FusionSpreadsheetMajorGridLinesModel
{
    /// <summary>The width of the line in pixels.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class MarkerSettings.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "MarkerSettingsModel")]
public sealed class FusionSpreadsheetMarkerSettingsModel
{
    /// <summary>Options for customizing the border of a marker.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetBorderModel? Border { get; init; }

    /// <summary>The fill color of the marker that accepts value in hex and rgba as a valid CSS color string.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>By default, the marker gets filled with the fill color.</summary>
    [JsonPropertyName("isFilled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsFilled { get; init; }

    /// <summary>The different shape of a marker: Circle Triangle Diamond Plus None.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetChartShape? Shape { get; init; }

    /// <summary>The size of the marker in pixels.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Size { get; init; }

    /// <summary>If set to true the marker for series is rendered.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionSpreadsheetMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Interface for a class MinorGridLines.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "MinorGridLinesModel")]
public sealed class FusionSpreadsheetMinorGridLinesModel
{
    /// <summary>The width of the line in pixels.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Defines the structure of a note associated with a cell.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "NoteModel")]
public sealed class FusionSpreadsheetNoteModel
{
    /// <summary>Indicates whether the note pop-up container is visible.</summary>
    [JsonPropertyName("isVisible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsVisible { get; init; }

    /// <summary>Defines the text content of the note.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionSpreadsheetNumberFormatOptions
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

/// <summary>OpenOptions.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "OpenOptions")]
public sealed class FusionSpreadsheetOpenOptions
{
    /// <summary>Defines the password.</summary>
    [JsonPropertyName("password")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Password { get; init; }

    /// <summary>Defines the sheetIndex.</summary>
    [JsonPropertyName("sheetIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SheetIndex { get; init; }

    /// <summary>Defines the sheet password.</summary>
    [JsonPropertyName("sheetPassword")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SheetPassword { get; init; }
}

/// <summary>Interface for a class Predicate.</summary>
[Mirrors("@syncfusion/ej2-grids", "PredicateModel")]
public sealed class FusionSpreadsheetPredicateModel
{
    /// <summary>Defines the condition to add the new predicates on existing predicate with "and"/"or" operator.</summary>
    [JsonPropertyName("condition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Condition { get; init; }

    /// <summary>Defines the field name of the filter column.</summary>
    [JsonPropertyName("field")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>If ignoreAccent is set to true, then filter ignores the diacritic characters or accents while filtering.</summary>
    [JsonPropertyName("ignoreAccent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreAccent { get; init; }

    /// <summary>If match case set to true, then filter records with exact match or else filter records with case insensitive(uppercase and lowercase letters treated as same).</summary>
    [JsonPropertyName("matchCase")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MatchCase { get; init; }

    /// <summary>Defines the operator to filter records.</summary>
    [JsonPropertyName("operator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Operator { get; init; }

    /// <summary>Defines the relationship between one filter query and another by using AND or OR predicate.</summary>
    [JsonPropertyName("predicate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Predicate { get; init; }

    /// <summary>Defines the UID of filter column.</summary>
    [JsonPropertyName("uid")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Uid { get; init; }
}

/// <summary>A value EJ2 takes or answers as PreviousCellDetails, built in C#.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "PreviousCellDetails")]
public sealed class FusionSpreadsheetPreviousCellDetails
{
    /// <summary>EJ2's chart.</summary>
    [JsonPropertyName("chart")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetChartModel>? Chart { get; init; }

    /// <summary>EJ2's colIndex.</summary>
    [JsonPropertyName("colIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ColIndex { get; init; }

    /// <summary>EJ2's colSpan.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>EJ2's comment.</summary>
    [JsonPropertyName("comment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetThreadedCommentModel? Comment { get; init; }

    /// <summary>EJ2's format.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>EJ2's formattedText.</summary>
    [JsonPropertyName("formattedText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FormattedText { get; init; }

    /// <summary>EJ2's formula.</summary>
    [JsonPropertyName("formula")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Formula { get; init; }

    /// <summary>EJ2's image.</summary>
    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetImageModel>? Image { get; init; }

    /// <summary>EJ2's isLocked.</summary>
    [JsonPropertyName("isLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLocked { get; init; }

    /// <summary>EJ2's isReadOnly.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }

    /// <summary>EJ2's rowHeight.</summary>
    [JsonPropertyName("rowHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowHeight { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowIndex { get; init; }

    /// <summary>EJ2's rowSpan.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>EJ2's validation.</summary>
    [JsonPropertyName("validation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetCellValidationEventArgs? Validation { get; init; }

    /// <summary>EJ2's value.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>EJ2's wrap.</summary>
    [JsonPropertyName("wrap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Wrap { get; init; }
}

/// <summary>Represents the options available for printing functionality in the spreadsheet.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "PrintOptions")]
public sealed class FusionSpreadsheetPrintOptions
{
    /// <summary>Specifies whether to include gridlines in the printed output.</summary>
    [JsonPropertyName("allowGridLines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowGridLines { get; init; }

    /// <summary>Specifies whether to include row and column headers (like A, B, C for columns and 1, 2, 3 for rows) in the printed output.</summary>
    [JsonPropertyName("allowRowColumnHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowRowColumnHeader { get; init; }

    /// <summary>Determines what part of the spreadsheet should be printed.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetPrintType? Type { get; init; }
}

/// <summary>Interface for a class ProtectSettings.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ProtectSettingsModel")]
public sealed class FusionSpreadsheetProtectSettingsModel
{
    /// <summary>specifies to allow formating in cells.</summary>
    [JsonPropertyName("formatCells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FormatCells { get; init; }

    /// <summary>Specifies to allow format columns in spreadsheet.</summary>
    [JsonPropertyName("formatColumns")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FormatColumns { get; init; }

    /// <summary>Specifies to allow format rows in spreadsheet.</summary>
    [JsonPropertyName("formatRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FormatRows { get; init; }

    /// <summary>Specifies to allow insert Hyperlink in Spreadsheet.</summary>
    [JsonPropertyName("insertLink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InsertLink { get; init; }

    /// <summary>Specifies to allow selection in spreadsheet.</summary>
    [JsonPropertyName("selectCells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SelectCells { get; init; }

    /// <summary>Specifies to allow selection only for unlocked cells in spreadsheet.</summary>
    [JsonPropertyName("selectUnLockedCells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SelectUnLockedCells { get; init; }
}

/// <summary>Interface for a class RibbonHeader.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "RibbonHeaderModel")]
public sealed class FusionSpreadsheetRibbonHeaderModel
{
    /// <summary>Specifies the icon class that is used to render an icon in the Ribbon tab header.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Options for positioning the icon in the Ribbon tab header.</summary>
    [JsonPropertyName("iconPosition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconPosition { get; init; }

    /// <summary>Specifies the display text of the Ribbon tab header.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>Interface for a class RibbonItem.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "RibbonItemModel")]
public sealed class FusionSpreadsheetRibbonItemModel
{
    /// <summary>Sets the CSS classes to the Tab item to customize its styles.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Sets true to disable user interactions of the Tab item.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Disabled { get; init; }

    /// <summary>The object used for configuring the Tab item header properties.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetRibbonHeaderModel? Header { get; init; }
}

/// <summary>Interface for a class Row.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "RowModel")]
public sealed class FusionSpreadsheetRowModel
{
    /// <summary>Specifies cell and its properties for the row.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetCellModel>? Cells { get; init; }

    /// <summary>specifies custom height of the row.</summary>
    [JsonPropertyName("customHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CustomHeight { get; init; }

    /// <summary>Specifies format of the row.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetFormatModel? Format { get; init; }

    /// <summary>Specifies height of the row.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>To hide/show the row in spreadsheet.</summary>
    [JsonPropertyName("hidden")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hidden { get; init; }

    /// <summary>Specifies the index to the row.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Represents whether a row in the sheet is read-only or not.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }
}

/// <summary>Represents the options used to save a document.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SaveOptions")]
public sealed class FusionSpreadsheetSaveOptions
{
    /// <summary>The name of the file to be saved.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>The layout settings to use when saving a document as a PDF.</summary>
    [JsonPropertyName("pdfLayoutSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetpdfLayoutSettings? PdfLayoutSettings { get; init; }

    /// <summary>The type of the file to be saved.</summary>
    [JsonPropertyName("saveType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetSaveType? SaveType { get; init; }

    /// <summary>Specify the URL where the document will be sent for saving.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Defines options to exclude specific features from the JSON data during loading or saving.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SerializationOptions")]
public sealed class FusionSpreadsheetSerializationOptions
{
    /// <summary>Specifies whether to exclude charts when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreChart")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreChart { get; init; }

    /// <summary>Specifies whether to exclude conditional formatting when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreConditionalFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreConditionalFormat { get; init; }

    /// <summary>Specifies whether to exclude number formats when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreFormat { get; init; }

    /// <summary>Specifies whether to exclude formula when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreFormula")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreFormula { get; init; }

    /// <summary>Specifies whether to exclude freeze panes when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreFreezePane")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreFreezePane { get; init; }

    /// <summary>Specifies whether to exclude images when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreImage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreImage { get; init; }

    /// <summary>Specifies whether to exclude notes when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreNote")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreNote { get; init; }

    /// <summary>Specifies whether to exclude styles when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreStyle { get; init; }

    /// <summary>Specifies whether to exclude data validation rules when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreValidation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreValidation { get; init; }

    /// <summary>Specifies whether to exclude text wrap settings when loading or saving JSON data.</summary>
    [JsonPropertyName("ignoreWrap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreWrap { get; init; }

    /// <summary>Specifies whether to include only values when loading or saving JSON data.</summary>
    [JsonPropertyName("onlyValues")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OnlyValues { get; init; }
}

/// <summary>Interface for a class Sheet.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SheetModel")]
public sealed class FusionSpreadsheetSheetModel
{
    /// <summary>Specifies active cell within selectedRange in the sheet.</summary>
    [JsonPropertyName("activeCell")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ActiveCell { get; init; }

    /// <summary>Defines the number of columns to be rendered in the sheet.</summary>
    [JsonPropertyName("colCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ColCount { get; init; }

    /// <summary>Configures column and its properties for the sheet.</summary>
    [JsonPropertyName("columns")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetColumnModel>? Columns { get; init; }

    /// <summary>Specifies the conditional formatting for the sheet.</summary>
    [JsonPropertyName("conditionalFormats")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetConditionalFormatModel>? ConditionalFormats { get; init; }

    /// <summary>Gets or sets the number of frozen columns.</summary>
    [JsonPropertyName("frozenColumns")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FrozenColumns { get; init; }

    /// <summary>Gets or sets the number of frozen rows.</summary>
    [JsonPropertyName("frozenRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FrozenRows { get; init; }

    /// <summary>Specifies index of the sheet.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Specifies to protect the cells in the sheet.</summary>
    [JsonPropertyName("isProtected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsProtected { get; init; }

    /// <summary>Specifies the name of the sheet, the name will show in the sheet tabs.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Represents the freeze pane top left cell.</summary>
    [JsonPropertyName("paneTopLeftCell")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PaneTopLeftCell { get; init; }

    /// <summary>Specifies the password.</summary>
    [JsonPropertyName("password")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Password { get; init; }

    /// <summary>Configures protect and its options.</summary>
    [JsonPropertyName("protectSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetProtectSettingsModel? ProtectSettings { get; init; }

    /// <summary>Defines the number of rows to be rendered in the sheet.</summary>
    [JsonPropertyName("rowCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowCount { get; init; }

    /// <summary>Configures row and its properties for the sheet.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetRowModel>? Rows { get; init; }

    /// <summary>Specifies selected range in the sheet.</summary>
    [JsonPropertyName("selectedRange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SelectedRange { get; init; }

    /// <summary>Specifies to show / hide grid lines in the sheet.</summary>
    [JsonPropertyName("showGridLines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowGridLines { get; init; }

    /// <summary>Specifies to show / hide column and row headers in the sheet.</summary>
    [JsonPropertyName("showHeaders")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowHeaders { get; init; }

    /// <summary>Represents the standard height of the sheet.</summary>
    [JsonPropertyName("standardHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StandardHeight { get; init; }

    /// <summary>Specifies the sheet visibility state.</summary>
    [JsonPropertyName("state")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetSheetState? State { get; init; }

    /// <summary>Specified cell will be positioned at the upper-left corner of the sheet.</summary>
    [JsonPropertyName("topLeftCell")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TopLeftCell { get; init; }

    /// <summary>Defines the used range of the sheet.</summary>
    [JsonPropertyName("usedRange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetUsedRangeModel? UsedRange { get; init; }
}

/// <summary>Interface for a class SortCollection.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SortCollectionModel")]
public sealed class FusionSpreadsheetSortCollectionModel
{
    /// <summary>Specifies the sorted column collection.</summary>
    [JsonPropertyName("columnIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ColumnIndex { get; init; }

    /// <summary>Specifies the order for sorting.</summary>
    [JsonPropertyName("order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Order { get; init; }

    /// <summary>Specifies the order for sorting.</summary>
    [JsonPropertyName("sheetIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SheetIndex { get; init; }

    /// <summary>Specifies the range of the sort collection.</summary>
    [JsonPropertyName("sortRange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SortRange { get; init; }
}

/// <summary>Specifies the event arguments after sorting completes.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SortEventArgs")]
public sealed class FusionSpreadsheetSortEventArgs
{
    /// <summary>Specifies the range of cells that were sorted.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Range { get; init; }

    /// <summary>Specifies the sorting options that were used.</summary>
    [JsonPropertyName("sortOptions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetSortOptions? SortOptions { get; init; }
}

/// <summary>Specifies the options for sorting in a spreadsheet.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "SortOptions")]
public sealed class FusionSpreadsheetSortOptions
{
    /// <summary>Specifies whether the sorting operation should be case-sensitive.</summary>
    [JsonPropertyName("caseSensitive")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CaseSensitive { get; init; }

    /// <summary>Specifies whether the range being sorted contains headers.</summary>
    [JsonPropertyName("containsHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ContainsHeader { get; init; }
}

/// <summary>Interface for a class ThreadedComment.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ThreadedCommentModel")]
public sealed class FusionSpreadsheetThreadedCommentModel
{
    /// <summary>Specifies the author of the comment.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Indicates whether the comment thread is marked as resolved.</summary>
    [JsonPropertyName("isResolved")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsResolved { get; init; }

    /// <summary>Contains the collection of replies associated with the comment.</summary>
    [JsonPropertyName("replies")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSpreadsheetCommentReplyModel>? Replies { get; init; }

    /// <summary>Defines the text content of the comment.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>Interface for a class UsedRange.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "UsedRangeModel")]
public sealed class FusionSpreadsheetUsedRangeModel
{
    /// <summary>Specifies the last used column index of the sheet.</summary>
    [JsonPropertyName("colIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ColIndex { get; init; }

    /// <summary>Specifies the last used row index of the sheet.</summary>
    [JsonPropertyName("rowIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowIndex { get; init; }
}

/// <summary>Interface for a class Validation.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "ValidationModel")]
public sealed class FusionSpreadsheetValidationModel
{
    /// <summary>Specifies IgnoreBlank option in Data Validation.</summary>
    [JsonPropertyName("ignoreBlank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreBlank { get; init; }

    /// <summary>Specifies InCellDropDown option in Data Validation.</summary>
    [JsonPropertyName("inCellDropDown")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InCellDropDown { get; init; }

    /// <summary>specifies to allow Highlight Invalid Data.</summary>
    [JsonPropertyName("isHighlighted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsHighlighted { get; init; }

    /// <summary>Specifies Validation Operator.</summary>
    [JsonPropertyName("operator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationOperator? Operator { get; init; }

    /// <summary>Specifies Validation Type.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetValidationType? Type { get; init; }

    /// <summary>Specifies Validation Minimum Value.</summary>
    [JsonPropertyName("value1")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value1 { get; init; }

    /// <summary>Specifies Validation Maximum Value.</summary>
    [JsonPropertyName("value2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value2 { get; init; }
}

/// <summary>Represents layout options for PDF export.</summary>
[Mirrors("@syncfusion/ej2-spreadsheet", "pdfLayoutSettings")]
public sealed class FusionSpreadsheetpdfLayoutSettings
{
    /// <summary>Determines whether the content should fit into a single page in the PDF.</summary>
    [JsonPropertyName("fitSheetOnOnePage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FitSheetOnOnePage { get; init; }

    /// <summary>Specifies the page orientation for the PDF.</summary>
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSpreadsheetPdfPageOrientation? Orientation { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetAutoFillDirection>))]
public enum FusionSpreadsheetAutoFillDirection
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetAutoFillType>))]
public enum FusionSpreadsheetAutoFillType
{
    /// <summary>EJ2's CopyCells.</summary>
    [JsonStringEnumMemberName("CopyCells")]
    CopyCells,

    /// <summary>EJ2's FillFormattingOnly.</summary>
    [JsonStringEnumMemberName("FillFormattingOnly")]
    FillFormattingOnly,

    /// <summary>EJ2's FillSeries.</summary>
    [JsonStringEnumMemberName("FillSeries")]
    FillSeries,

    /// <summary>EJ2's FillWithoutFormatting.</summary>
    [JsonStringEnumMemberName("FillWithoutFormatting")]
    FillWithoutFormatting,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetBorderType>))]
public enum FusionSpreadsheetBorderType
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Inner.</summary>
    [JsonStringEnumMemberName("Inner")]
    Inner,

    /// <summary>EJ2's Outer.</summary>
    [JsonStringEnumMemberName("Outer")]
    Outer,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetCFColor>))]
public enum FusionSpreadsheetCFColor
{
    /// <summary>EJ2's GreenFT.</summary>
    [JsonStringEnumMemberName("GreenFT")]
    GreenFT,

    /// <summary>EJ2's RedF.</summary>
    [JsonStringEnumMemberName("RedF")]
    RedF,

    /// <summary>EJ2's RedFT.</summary>
    [JsonStringEnumMemberName("RedFT")]
    RedFT,

    /// <summary>EJ2's RedT.</summary>
    [JsonStringEnumMemberName("RedT")]
    RedT,

    /// <summary>EJ2's YellowFT.</summary>
    [JsonStringEnumMemberName("YellowFT")]
    YellowFT,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetCalculationMode>))]
public enum FusionSpreadsheetCalculationMode
{
    /// <summary>EJ2's Automatic.</summary>
    [JsonStringEnumMemberName("Automatic")]
    Automatic,

    /// <summary>EJ2's Manual.</summary>
    [JsonStringEnumMemberName("Manual")]
    Manual,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetChartShape>))]
public enum FusionSpreadsheetChartShape
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Plus.</summary>
    [JsonStringEnumMemberName("Plus")]
    Plus,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetChartTheme>))]
public enum FusionSpreadsheetChartTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetChartType>))]
public enum FusionSpreadsheetChartType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Doughnut.</summary>
    [JsonStringEnumMemberName("Doughnut")]
    Doughnut,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's StackingArea.</summary>
    [JsonStringEnumMemberName("StackingArea")]
    StackingArea,

    /// <summary>EJ2's StackingArea100.</summary>
    [JsonStringEnumMemberName("StackingArea100")]
    StackingArea100,

    /// <summary>EJ2's StackingBar.</summary>
    [JsonStringEnumMemberName("StackingBar")]
    StackingBar,

    /// <summary>EJ2's StackingBar100.</summary>
    [JsonStringEnumMemberName("StackingBar100")]
    StackingBar100,

    /// <summary>EJ2's StackingColumn.</summary>
    [JsonStringEnumMemberName("StackingColumn")]
    StackingColumn,

    /// <summary>EJ2's StackingColumn100.</summary>
    [JsonStringEnumMemberName("StackingColumn100")]
    StackingColumn100,

    /// <summary>EJ2's StackingLine.</summary>
    [JsonStringEnumMemberName("StackingLine")]
    StackingLine,

    /// <summary>EJ2's StackingLine100.</summary>
    [JsonStringEnumMemberName("StackingLine100")]
    StackingLine100,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetClearType>))]
public enum FusionSpreadsheetClearType
{
    /// <summary>EJ2's Clear All.</summary>
    [JsonStringEnumMemberName("Clear All")]
    ClearAll,

    /// <summary>EJ2's Clear Contents.</summary>
    [JsonStringEnumMemberName("Clear Contents")]
    ClearContents,

    /// <summary>EJ2's Clear Formats.</summary>
    [JsonStringEnumMemberName("Clear Formats")]
    ClearFormats,

    /// <summary>EJ2's Clear Hyperlinks.</summary>
    [JsonStringEnumMemberName("Clear Hyperlinks")]
    ClearHyperlinks,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetFontStyle>))]
public enum FusionSpreadsheetFontStyle
{
    /// <summary>EJ2's italic.</summary>
    [JsonStringEnumMemberName("italic")]
    Italic,

    /// <summary>EJ2's normal.</summary>
    [JsonStringEnumMemberName("normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetFontWeight>))]
public enum FusionSpreadsheetFontWeight
{
    /// <summary>EJ2's bold.</summary>
    [JsonStringEnumMemberName("bold")]
    Bold,

    /// <summary>EJ2's normal.</summary>
    [JsonStringEnumMemberName("normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetFormatType>))]
public enum FusionSpreadsheetFormatType
{
    /// <summary>EJ2's CellFormat.</summary>
    [JsonStringEnumMemberName("CellFormat")]
    CellFormat,

    /// <summary>EJ2's NumberFormat.</summary>
    [JsonStringEnumMemberName("NumberFormat")]
    NumberFormat,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetItemAlign>))]
public enum FusionSpreadsheetItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetLabelPosition>))]
public enum FusionSpreadsheetLabelPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Outer.</summary>
    [JsonStringEnumMemberName("Outer")]
    Outer,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetLegendPosition>))]
public enum FusionSpreadsheetLegendPosition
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetMenuOpenType>))]
public enum FusionSpreadsheetMenuOpenType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetMergeType>))]
public enum FusionSpreadsheetMergeType
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Horizontally.</summary>
    [JsonStringEnumMemberName("Horizontally")]
    Horizontally,

    /// <summary>EJ2's Vertically.</summary>
    [JsonStringEnumMemberName("Vertically")]
    Vertically,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetModelType>))]
public enum FusionSpreadsheetModelType
{
    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,

    /// <summary>EJ2's Sheet.</summary>
    [JsonStringEnumMemberName("Sheet")]
    Sheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetPasteSpecialType>))]
public enum FusionSpreadsheetPasteSpecialType
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Formats.</summary>
    [JsonStringEnumMemberName("Formats")]
    Formats,

    /// <summary>EJ2's Formulas.</summary>
    [JsonStringEnumMemberName("Formulas")]
    Formulas,

    /// <summary>EJ2's Values.</summary>
    [JsonStringEnumMemberName("Values")]
    Values,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetPdfPageOrientation>))]
public enum FusionSpreadsheetPdfPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetPrintType>))]
public enum FusionSpreadsheetPrintType
{
    /// <summary>EJ2's ActiveSheet.</summary>
    [JsonStringEnumMemberName("ActiveSheet")]
    ActiveSheet,

    /// <summary>EJ2's Workbook.</summary>
    [JsonStringEnumMemberName("Workbook")]
    Workbook,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetSaveType>))]
public enum FusionSpreadsheetSaveType
{
    /// <summary>EJ2's Csv.</summary>
    [JsonStringEnumMemberName("Csv")]
    Csv,

    /// <summary>EJ2's Pdf.</summary>
    [JsonStringEnumMemberName("Pdf")]
    Pdf,

    /// <summary>EJ2's Xls.</summary>
    [JsonStringEnumMemberName("Xls")]
    Xls,

    /// <summary>EJ2's Xlsx.</summary>
    [JsonStringEnumMemberName("Xlsx")]
    Xlsx,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetSelectionMode>))]
public enum FusionSpreadsheetSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetSheetState>))]
public enum FusionSpreadsheetSheetState
{
    /// <summary>EJ2's Hidden.</summary>
    [JsonStringEnumMemberName("Hidden")]
    Hidden,

    /// <summary>EJ2's VeryHidden.</summary>
    [JsonStringEnumMemberName("VeryHidden")]
    VeryHidden,

    /// <summary>EJ2's Visible.</summary>
    [JsonStringEnumMemberName("Visible")]
    Visible,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetSortOrder>))]
public enum FusionSpreadsheetSortOrder
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetTextAlign>))]
public enum FusionSpreadsheetTextAlign
{
    /// <summary>EJ2's center.</summary>
    [JsonStringEnumMemberName("center")]
    Center,

    /// <summary>EJ2's left.</summary>
    [JsonStringEnumMemberName("left")]
    Left,

    /// <summary>EJ2's right.</summary>
    [JsonStringEnumMemberName("right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetTextDecoration>))]
public enum FusionSpreadsheetTextDecoration
{
    /// <summary>EJ2's line-through.</summary>
    [JsonStringEnumMemberName("line-through")]
    LineThrough,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's underline.</summary>
    [JsonStringEnumMemberName("underline")]
    Underline,

    /// <summary>EJ2's underline line-through.</summary>
    [JsonStringEnumMemberName("underline line-through")]
    UnderlineLineThrough,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetType>))]
public enum FusionSpreadsheetType
{
    /// <summary>EJ2's AboveAverage.</summary>
    [JsonStringEnumMemberName("AboveAverage")]
    AboveAverage,

    /// <summary>EJ2's BWRColorScale.</summary>
    [JsonStringEnumMemberName("BWRColorScale")]
    BWRColorScale,

    /// <summary>EJ2's BelowAverage.</summary>
    [JsonStringEnumMemberName("BelowAverage")]
    BelowAverage,

    /// <summary>EJ2's Between.</summary>
    [JsonStringEnumMemberName("Between")]
    Between,

    /// <summary>EJ2's BlueDataBar.</summary>
    [JsonStringEnumMemberName("BlueDataBar")]
    BlueDataBar,

    /// <summary>EJ2's Bottom10Items.</summary>
    [JsonStringEnumMemberName("Bottom10Items")]
    Bottom10Items,

    /// <summary>EJ2's Bottom10Percentage.</summary>
    [JsonStringEnumMemberName("Bottom10Percentage")]
    Bottom10Percentage,

    /// <summary>EJ2's ContainsText.</summary>
    [JsonStringEnumMemberName("ContainsText")]
    ContainsText,

    /// <summary>EJ2's DateOccur.</summary>
    [JsonStringEnumMemberName("DateOccur")]
    DateOccur,

    /// <summary>EJ2's Duplicate.</summary>
    [JsonStringEnumMemberName("Duplicate")]
    Duplicate,

    /// <summary>EJ2's EqualTo.</summary>
    [JsonStringEnumMemberName("EqualTo")]
    EqualTo,

    /// <summary>EJ2's FiveArrows.</summary>
    [JsonStringEnumMemberName("FiveArrows")]
    FiveArrows,

    /// <summary>EJ2's FiveArrowsGray.</summary>
    [JsonStringEnumMemberName("FiveArrowsGray")]
    FiveArrowsGray,

    /// <summary>EJ2's FiveBoxes.</summary>
    [JsonStringEnumMemberName("FiveBoxes")]
    FiveBoxes,

    /// <summary>EJ2's FiveQuarters.</summary>
    [JsonStringEnumMemberName("FiveQuarters")]
    FiveQuarters,

    /// <summary>EJ2's FiveRating.</summary>
    [JsonStringEnumMemberName("FiveRating")]
    FiveRating,

    /// <summary>EJ2's FourArrows.</summary>
    [JsonStringEnumMemberName("FourArrows")]
    FourArrows,

    /// <summary>EJ2's FourArrowsGray.</summary>
    [JsonStringEnumMemberName("FourArrowsGray")]
    FourArrowsGray,

    /// <summary>EJ2's FourRating.</summary>
    [JsonStringEnumMemberName("FourRating")]
    FourRating,

    /// <summary>EJ2's FourRedToBlack.</summary>
    [JsonStringEnumMemberName("FourRedToBlack")]
    FourRedToBlack,

    /// <summary>EJ2's FourTrafficLights.</summary>
    [JsonStringEnumMemberName("FourTrafficLights")]
    FourTrafficLights,

    /// <summary>EJ2's GWColorScale.</summary>
    [JsonStringEnumMemberName("GWColorScale")]
    GWColorScale,

    /// <summary>EJ2's GWRColorScale.</summary>
    [JsonStringEnumMemberName("GWRColorScale")]
    GWRColorScale,

    /// <summary>EJ2's GYColorScale.</summary>
    [JsonStringEnumMemberName("GYColorScale")]
    GYColorScale,

    /// <summary>EJ2's GYRColorScale.</summary>
    [JsonStringEnumMemberName("GYRColorScale")]
    GYRColorScale,

    /// <summary>EJ2's GreaterThan.</summary>
    [JsonStringEnumMemberName("GreaterThan")]
    GreaterThan,

    /// <summary>EJ2's GreenDataBar.</summary>
    [JsonStringEnumMemberName("GreenDataBar")]
    GreenDataBar,

    /// <summary>EJ2's LessThan.</summary>
    [JsonStringEnumMemberName("LessThan")]
    LessThan,

    /// <summary>EJ2's LightBlueDataBar.</summary>
    [JsonStringEnumMemberName("LightBlueDataBar")]
    LightBlueDataBar,

    /// <summary>EJ2's OrangeDataBar.</summary>
    [JsonStringEnumMemberName("OrangeDataBar")]
    OrangeDataBar,

    /// <summary>EJ2's PurpleDataBar.</summary>
    [JsonStringEnumMemberName("PurpleDataBar")]
    PurpleDataBar,

    /// <summary>EJ2's RWBColorScale.</summary>
    [JsonStringEnumMemberName("RWBColorScale")]
    RWBColorScale,

    /// <summary>EJ2's RWColorScale.</summary>
    [JsonStringEnumMemberName("RWColorScale")]
    RWColorScale,

    /// <summary>EJ2's RWGColorScale.</summary>
    [JsonStringEnumMemberName("RWGColorScale")]
    RWGColorScale,

    /// <summary>EJ2's RYGColorScale.</summary>
    [JsonStringEnumMemberName("RYGColorScale")]
    RYGColorScale,

    /// <summary>EJ2's RedDataBar.</summary>
    [JsonStringEnumMemberName("RedDataBar")]
    RedDataBar,

    /// <summary>EJ2's ThreeArrows.</summary>
    [JsonStringEnumMemberName("ThreeArrows")]
    ThreeArrows,

    /// <summary>EJ2's ThreeArrowsGray.</summary>
    [JsonStringEnumMemberName("ThreeArrowsGray")]
    ThreeArrowsGray,

    /// <summary>EJ2's ThreeFlags.</summary>
    [JsonStringEnumMemberName("ThreeFlags")]
    ThreeFlags,

    /// <summary>EJ2's ThreeSigns.</summary>
    [JsonStringEnumMemberName("ThreeSigns")]
    ThreeSigns,

    /// <summary>EJ2's ThreeStars.</summary>
    [JsonStringEnumMemberName("ThreeStars")]
    ThreeStars,

    /// <summary>EJ2's ThreeSymbols.</summary>
    [JsonStringEnumMemberName("ThreeSymbols")]
    ThreeSymbols,

    /// <summary>EJ2's ThreeSymbols2.</summary>
    [JsonStringEnumMemberName("ThreeSymbols2")]
    ThreeSymbols2,

    /// <summary>EJ2's ThreeTrafficLights1.</summary>
    [JsonStringEnumMemberName("ThreeTrafficLights1")]
    ThreeTrafficLights1,

    /// <summary>EJ2's ThreeTrafficLights2.</summary>
    [JsonStringEnumMemberName("ThreeTrafficLights2")]
    ThreeTrafficLights2,

    /// <summary>EJ2's ThreeTriangles.</summary>
    [JsonStringEnumMemberName("ThreeTriangles")]
    ThreeTriangles,

    /// <summary>EJ2's Top10Items.</summary>
    [JsonStringEnumMemberName("Top10Items")]
    Top10Items,

    /// <summary>EJ2's Top10Percentage.</summary>
    [JsonStringEnumMemberName("Top10Percentage")]
    Top10Percentage,

    /// <summary>EJ2's Unique.</summary>
    [JsonStringEnumMemberName("Unique")]
    Unique,

    /// <summary>EJ2's WGColorScale.</summary>
    [JsonStringEnumMemberName("WGColorScale")]
    WGColorScale,

    /// <summary>EJ2's WRColorScale.</summary>
    [JsonStringEnumMemberName("WRColorScale")]
    WRColorScale,

    /// <summary>EJ2's YGColorScale.</summary>
    [JsonStringEnumMemberName("YGColorScale")]
    YGColorScale,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetValidationOperator>))]
public enum FusionSpreadsheetValidationOperator
{
    /// <summary>EJ2's Between.</summary>
    [JsonStringEnumMemberName("Between")]
    Between,

    /// <summary>EJ2's EqualTo.</summary>
    [JsonStringEnumMemberName("EqualTo")]
    EqualTo,

    /// <summary>EJ2's GreaterThan.</summary>
    [JsonStringEnumMemberName("GreaterThan")]
    GreaterThan,

    /// <summary>EJ2's GreaterThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("GreaterThanOrEqualTo")]
    GreaterThanOrEqualTo,

    /// <summary>EJ2's LessThan.</summary>
    [JsonStringEnumMemberName("LessThan")]
    LessThan,

    /// <summary>EJ2's LessThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("LessThanOrEqualTo")]
    LessThanOrEqualTo,

    /// <summary>EJ2's NotBetween.</summary>
    [JsonStringEnumMemberName("NotBetween")]
    NotBetween,

    /// <summary>EJ2's NotEqualTo.</summary>
    [JsonStringEnumMemberName("NotEqualTo")]
    NotEqualTo,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetValidationType>))]
public enum FusionSpreadsheetValidationType
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Decimal.</summary>
    [JsonStringEnumMemberName("Decimal")]
    Decimal,

    /// <summary>EJ2's List.</summary>
    [JsonStringEnumMemberName("List")]
    List,

    /// <summary>EJ2's TextLength.</summary>
    [JsonStringEnumMemberName("TextLength")]
    TextLength,

    /// <summary>EJ2's Time.</summary>
    [JsonStringEnumMemberName("Time")]
    Time,

    /// <summary>EJ2's WholeNumber.</summary>
    [JsonStringEnumMemberName("WholeNumber")]
    WholeNumber,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpreadsheetVerticalAlign>))]
public enum FusionSpreadsheetVerticalAlign
{
    /// <summary>EJ2's bottom.</summary>
    [JsonStringEnumMemberName("bottom")]
    Bottom,

    /// <summary>EJ2's middle.</summary>
    [JsonStringEnumMemberName("middle")]
    Middle,

    /// <summary>EJ2's top.</summary>
    [JsonStringEnumMemberName("top")]
    Top,
}
