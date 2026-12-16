import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-barcode-generator", name: "BarcodeGenerator", global: "ej.barcodegenerator.BarcodeGenerator" },
  summary: "A barcode: EJ2's BarcodeGenerator, a linear barcode drawn from a value, which a person scans.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { type: "Code39", value: "ALIS1024", width: "200px", height: "150px" },
  gestures: {
    invalid: (_page, probe) => probe.call("setProperties", { value: "alis~1024" }),
  },
});
