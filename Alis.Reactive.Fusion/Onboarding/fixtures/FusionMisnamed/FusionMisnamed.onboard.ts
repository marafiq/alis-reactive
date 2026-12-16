import { slice } from "../../slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Rating", global: "ej.inputs.Rating" },
  summary: "A slice script whose name and root disagree, so a run refuses it.",
  generic: null,
  html: "<input id=\"subject\" />",
  options: {},
  gestures: {},
});
