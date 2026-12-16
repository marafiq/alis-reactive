import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-diagrams", name: "Overview", global: "ej.diagrams.Overview" },
  summary: "An overview: EJ2's Overview, a small view of a whole diagram whose frame a person moves to scroll the diagram.",
  generic: null,
  html: "<div id=\"pathway\"></div><div id=\"subject\"></div>",
  options: { width: "300px", height: "200px", sourceID: "pathway" },
  source: {
    root: { module: "@syncfusion/ej2-diagrams", name: "Diagram", global: "ej.diagrams.Diagram" },
    id: "pathway",
    options: {
      width: "700px",
      height: "400px",
      nodes: [
        { id: "admission", offsetX: 150, offsetY: 120, width: 140, height: 50, annotations: [{ content: "Admission" }] },
        { id: "discharge", offsetX: 1400, offsetY: 900, width: 140, height: 50, annotations: [{ content: "Discharge" }] },
      ],
    },
  },
  gestures: {},
});
