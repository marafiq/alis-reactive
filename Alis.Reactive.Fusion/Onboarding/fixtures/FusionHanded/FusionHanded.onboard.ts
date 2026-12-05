import { slice } from "../../slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Handed", global: "ej.inputs.Handed" },
  summary: "A slice script whose hand part its folder lacks, so a run refuses it.",
  generic: null,
  html: "<input id=\"subject\" />",
  options: {},
  gestures: {},
  handPart: "FusionHanded.Input.cs",
});
