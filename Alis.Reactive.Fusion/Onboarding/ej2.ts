interface Construct {
  readonly global: string;
  readonly samples: Readonly<Record<string, readonly unknown[]>>;
}

export const PLUMBING: ReadonlySet<string> = new Set([
  "addEventListener",
  "allowServerDataBinding",
  "appendTo",
  "created",
  "currentContext",
  "ej2StatePersistenceVersion",
  "ignoreCollectionWatch",
  "isAngular",
  "isReact",
  "isServerRendered",
  "isVue",
  "portals",
  "removeEventListener",
  "root",
  "serverDataBind",
]);

export const ROWS: ReadonlySet<string> = new Set([
  "addedRecords",
  "changedRecords",
  "data",
  "dataSource",
  "deletedRecords",
  "item",
  "itemData",
  "items",
  "previousItemData",
  "previousRowData",
  "record",
  "records",
  "result",
  "rowData",
]);

export const FIELDS: ReadonlySet<string> = new Set(["columnName", "field", "fieldName", "fieldNames", "fieldname", "fromFName", "keys", "toFName"]);

export const BROWSER_FILE = "BrowserFile";

export const FILE_TYPES: readonly string[] = ["Blob", "File"];

export const ROW_OPTIONS: readonly string[] = ["dataSource", "eventSettings.dataSource"];

export const FIELD_MODELS: ReadonlySet<string> = new Set(["@syncfusion/ej2-dropdowns|FieldSettingsModel", "@syncfusion/ej2-lists|Fields"]);

export const INTEGERS: ReadonlySet<string> = new Set(["activeStep", "count", "currentPage", "day", "hour", "index", "length", "minute", "month", "page", "pageNo", "pageSize", "second", "skip", "take", "year"]);

export const SHARED: ReadonlySet<string> = new Set(["@syncfusion/ej2-data|DataManager"]);

export const COMPONENT = "@syncfusion/ej2-base|Component";

export const CONSTRUCT: Readonly<Record<string, Construct>> = { "@syncfusion/ej2-data|Query": { global: "data.Query", samples: { where: ["a", "equal", 1] } } };

export const TEMPLATE_ARGUMENTS: readonly string[] = ["data", "component", "propName"];

export const TEMPLATE_ANSWER = "EJ2 renders the callback's answer as HTML, not as text.";

export const ELEMENT_MEMBERS: readonly string[] = [
  "blur",
  "className",
  "click",
  "clientHeight",
  "clientWidth",
  "focus",
  "getAttribute",
  "hasAttribute",
  "id",
  "innerText",
  "nodeName",
  "nodeType",
  "offsetHeight",
  "offsetLeft",
  "offsetTop",
  "offsetWidth",
  "scrollHeight",
  "scrollLeft",
  "scrollTop",
  "scrollWidth",
  "tagName",
  "textContent",
  "title",
];

export const EVENT_MEMBERS: readonly string[] = ["altKey", "button", "clientX", "clientY", "code", "ctrlKey", "isTrusted", "key", "metaKey", "pageX", "pageY", "preventDefault", "shiftKey", "stopPropagation", "type"];

export const TWIN = "a type EJ2 declares twice under one name in one module, which the vendor contract cannot tell apart";

export const HIDDEN_LIVE = "a live object of a type EJ2 marks @hidden";
