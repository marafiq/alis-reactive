import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const open: Gesture = (page) => page.locator(".e-editable-value").click();

const cancel: Gesture = async (page, probe) => {
  await open(page, probe);
  await page.getByTitle("Cancel").click();
};

const save: Gesture = async (page, probe) => {
  await open(page, probe);
  await page.getByRole("textbox").fill("Lena Ortiz-Ruiz");
  await page.getByTitle("Save").click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inplace-editor", name: "InPlaceEditor", global: "ej.inplaceeditor.InPlaceEditor" },
  summary: "An in-place editor: EJ2's InPlaceEditor, a value shown as text that a person clicks to edit and saves.",
  generic: "TValue",
  input: { value: "value", committedBy: "endEdit" },
  html: "<div id=\"subject\"></div>",
  options: { value: "Lena Ortiz", name: "resident", mode: "Inline", type: "Text", emptyText: "No resident", validationRules: { resident: { required: true } } },
  gestures: {
    beginEdit: cancel,
    cancelClick: cancel,
    submitClick: save,
    validating: save,
    actionBegin: save,
    actionSuccess: save,
    endEdit: save,
    change: save,
    beforeSanitizeHtml: (_page, probe) => probe.call("setProperties", { value: "Lena Ortiz-Ruiz" }),
    destroyed: (_page, probe) => probe.call("destroy"),
    actionFailure: {
      options: { url: "http://probe.test/save", primaryKey: "lena", adaptor: "UrlAdaptor" },
      act: async (page, probe) => {
        await save(page, probe);
        await probe.seen("actionFailure");
      },
    },
  },
});
