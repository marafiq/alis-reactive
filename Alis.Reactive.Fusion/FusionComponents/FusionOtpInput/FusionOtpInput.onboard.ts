import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "OtpInput", global: "ej.inputs.OtpInput" },
  summary: "A one-time code input: EJ2's OtpInput, a row of boxes a person types a code into.",
  generic: null,
  input: { value: "value", committedBy: "valueChanged" },
  html: "<div id=\"subject\"></div>",
  options: { length: 4, value: "12" },
  gestures: {
    focus: (page) => page.locator(".e-otp-input-field").nth(2).click(),
    input: (page) => page.locator(".e-otp-input-field").nth(2).pressSequentially("3"),
    valueChanged: async (page, probe) => {
      await page.locator(".e-otp-input-field").nth(3).pressSequentially("4");
      await page.locator(".e-otp-input-field").nth(3).blur();
      await probe.call("setProperties", { value: "5678" });
    },
    blur: (page) => page.locator(".e-otp-input-field").nth(0).blur(),
  },
});
