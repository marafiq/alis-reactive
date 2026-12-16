import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-barcode-generator", name: "DataMatrixGenerator", global: "ej.barcodegenerator.DataMatrixGenerator" },
  summary: "A Data Matrix code: EJ2's DataMatrixGenerator, a square code of dots drawn from a value, which a person scans.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { value: "ALIS1024", width: "200px", height: "200px" },
  gestures: {
    invalid: (_page, probe) => probe.call("setProperties", { encoding: "ASCIINumeric", value: "ward" }),
  },
});
