const filterOperator = {
  from: "data.DataUtil.fnOperators",
  values: {
    Equal: "equal", NotEqual: "notequal", LessThan: "lessthan", GreaterThan: "greaterthan", LessThanOrEqual: "lessthanorequal",
    GreaterThanOrEqual: "greaterthanorequal", Contains: "contains", DoesNotContain: "doesnotcontain", StartsWith: "startswith",
    DoesNotStartWith: "doesnotstartwith", EndsWith: "endswith", DoesNotEndWith: "doesnotendwith", Like: "like", Wildcard: "wildcard",
    IsNull: "isnull", IsNotNull: "isnotnull", IsEmpty: "isempty", IsNotEmpty: "isnotempty", In: "in", NotIn: "notin",
  },
};

export default {
  root: { module: "@syncfusion/ej2-grids", name: "Grid", global: "ej.grids.Grid" },
  summary: "A grid: EJ2's Grid, rows of data a person sorts, filters, pages, selects and edits.",
  generic: null,
  input: null,
  inject: ["grids.Page", "grids.Sort", "grids.Filter", "grids.Edit", "grids.Toolbar", "grids.Group", "grids.Search", "grids.Reorder", "grids.Resize", "grids.Selection"],
  returns: { getBatchChanges: "BatchChanges" },
  fixed: { "hideColumns.hideBy": "field", "showColumns.showBy": "field" },
  literals: { "filterByColumn.filterOperator": filterOperator, "filterByColumnAsync.filterOperator": filterOperator },
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: [
      { id: 1, name: "Ada", ward: "North", age: 70 },
      { id: 2, name: "Ben", ward: "South", age: 81 },
      { id: 3, name: "Cy", ward: "North", age: 64 },
    ],
    columns: [
      { field: "id", headerText: "Id", isPrimaryKey: true, width: 80 },
      { field: "name", headerText: "Name", width: 120 },
      { field: "ward", headerText: "Ward", width: 120 },
      { field: "age", headerText: "Age", width: 80 },
    ],
    allowPaging: true,
    pageSettings: { pageSize: 2 },
    allowSorting: true,
    allowFiltering: true,
    allowGrouping: true,
    allowReordering: true,
    allowResizing: true,
    editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, mode: "Normal" },
    toolbar: ["Add", "Edit", "Delete", "Update", "Cancel", "Search"],
  },
  gestures: {
    rowSelected: (page) => page.getByRole("gridcell", { name: "Ada" }).click(),
    actionComplete: (page) => page.getByRole("columnheader", { name: "Name" }).click(),
    recordDoubleClick: (page) => page.getByRole("gridcell", { name: "Ada" }).dblclick(),
    actionBegin: (page) => page.keyboard.press("Escape"),
    toolbarClick: (page) => page.getByRole("button", { name: "Add" }).click(),
    beforeBatchSave: (page) => page.keyboard.press("Escape"),
  },
};
