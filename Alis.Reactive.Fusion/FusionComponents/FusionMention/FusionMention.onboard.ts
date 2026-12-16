import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "Mention", global: "ej.dropdowns.Mention" },
  summary: "A mention: EJ2's Mention, which suggests items when a person types its trigger character in an editable element and writes the one chosen there.",
  generic: "TValue",
  html: "<label for=\"note\">Note</label><textarea id=\"note\"></textarea><div id=\"remark\" contenteditable=\"true\"></div><div id=\"subject\"></div>",
  options: {
    target: "#note",
    dataSource: [{ code: "ann", name: "Ann Shaw", role: "Nurse" }, { code: "dev", name: "Dev Patel", role: "Doctor" }, { code: "carey", name: "Carey Lin", role: "Nurse" }],
    fields: { text: "name", value: "code", groupBy: "role" },
    debounceDelay: 0,
  },
  gestures: {
    beforeOpen: async (page) => {
      await page.locator("#note").click();
      await page.keyboard.type("Ask @");
    },
    filtering: async (page) => {
      await page.locator("#note:focus").waitFor();
      await page.keyboard.type("De");
    },
    select: (page) => page.getByRole("option", { name: "Dev Patel" }).click(),
    closed: async (page) => {
      await page.locator("#note:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    destroyed: { options: { target: "#remark" }, act: (_page, probe) => probe.call("destroy") },
  },
  unraisable: {
    actionFailure: "DropDownBase.onActionFailure raises it from setListData when a DataManager's query fails, and a DataManager has no door on a component",
    actionFailureTemplate: "DropDownBase.l10nUpdate shows it from onActionFailure when a DataManager's query fails, and a DataManager has no door on a component",
    spinnerTemplate: "Mention.setSpinnerTemplate shows it from showWaitingSpinner, which onKeyUp calls only while a DataManager data source loads, and a DataManager has no door on a component",
  },
});
