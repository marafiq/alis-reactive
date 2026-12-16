import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Stepper", global: "ej.navigations.Stepper" },
  summary: "A stepper: EJ2's Stepper, the steps of a process and which one a person is on.",
  generic: null,
  html: "<nav id=\"subject\"></nav>",
  options: { steps: [{ label: "Identity" }, { label: "Clinical" }, { label: "Consent" }] },
  gestures: {
    stepClick: (page) => page.getByText("Clinical", { exact: true }).click(),
    stepChanging: (page) => page.getByText("Consent", { exact: true }).click(),
    tooltipTemplate: { options: { showTooltip: true }, act: (page) => page.getByText("Clinical", { exact: true }).hover() },
    stepChanged: (page) => page.getByText("Identity", { exact: true }).click(),
    beforeStepRender: (_page, probe) => probe.call("setProperties", { steps: [{ label: "Identity" }, { label: "Clinical" }, { label: "Consent" }, { label: "Discharge" }] }),
  },
});
