import type { Recipe, Surface } from "./contract.ts";

function textField(name: "input" | "textarea", type: string): Recipe {
  const attributes: Record<string, string> = { "default-value": "string" };
  if (name === "textarea") attributes["auto-resize"] = "boolean";
  return { name, type, contracts: { ["ui-" + name]: {
    members: { value: "string" }, attributes,
    events: { valuechange: "UiChangeEvent<string, InputValueChangeReason>" },
  } } };
}

const select: Surface = {
  members: { value: "unknown", items: "ListData<unknown>", disabled: "boolean", query: "string" },
  attributes: { name: "string", placeholder: "string", disabled: "boolean", "default-value": "string", filter: 'false | "startsWith" | "contains"' },
  events: {
    valuechange: "UiChangeEvent<unknown, SelectValueChangeReason>", openchange: "UiChangeEvent<boolean, Reason>",
    querychange: "UiDetailedChangeEvent< string, TextChangeDetails<SelectQueryChangeReason> >",
    loadmore: "UiLoadMoreEvent", highlight: "UiHighlightEvent",
  },
};

export const recipes: readonly Recipe[] = [
  textField("input", "NativeWebInput"),
  textField("textarea", "NativeWebTextArea"),
  { name: "select", type: "NativeWebSelect", contracts: {
    "ui-select": select, "ui-select-trigger": {}, "ui-select-value": {}, "ui-select-label": {}, "ui-select-content": {},
    "ui-select-input": {}, "ui-select-list": {}, "ui-select-item": { attributes: { index: "number", label: "string", value: "string" } },
  } },
  { name: "switch", type: "NativeWebSwitch", contracts: {
    "ui-switch": { members: { checked: "boolean" }, events: { checkedchange: "UiChangeEvent<boolean, SwitchCheckedChangeReason>" } },
    "ui-switch-thumb": {},
  } },
  { name: "toggle", type: "NativeWebToggle", contracts: {
    "ui-toggle": { members: { pressed: "boolean" }, events: { pressedchange: "UiChangeEvent<boolean, TogglePressedChangeReason>" } },
  } },
  { name: "pagination", type: "NativeWebPagination", contracts: {
    "ui-pagination": { members: { page: "number" }, attributes: { "page-count": "number" }, events: { pagechange: "UiChangeEvent<number, PaginationPageChangeReason>" } },
    "ui-pagination-list": {}, "ui-pagination-item": {}, "ui-pagination-previous": {}, "ui-pagination-next": {}, "ui-pagination-link": {},
  } },
];
