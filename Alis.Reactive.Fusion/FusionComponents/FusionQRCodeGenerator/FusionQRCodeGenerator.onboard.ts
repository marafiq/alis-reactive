import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-barcode-generator", name: "QRCodeGenerator", global: "ej.barcodegenerator.QRCodeGenerator" },
  summary: "A QR code: EJ2's QRCodeGenerator, a square code drawn from a value, which a person scans.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { value: "ALIS1024", width: "200px", height: "200px" },
  gestures: {
    invalid: (_page, probe) => probe.call("setProperties", { value: "Ward 中" }),
  },
});
