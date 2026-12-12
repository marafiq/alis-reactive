import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "SpeechToText", global: "ej.inputs.SpeechToText" },
  summary: "A speech-to-text button: EJ2's SpeechToText, a button a person presses to speak and presses again to stop, which writes what it heard.",
  generic: null,
  html: "<button id=\"subject\"></button>",
  options: {},
  speech: "Mrs Patel would like tea at four",
  gestures: {
    onStart: (page) => page.locator("#subject").click(),
    transcriptChanged: (page) => page.locator("#subject").click(),
    onStop: async (page, probe) => {
      await page.locator("#subject").click();
      await probe.seen("onStart");
      await page.locator("#subject").click();
    },
  },
  unraisable: {
    onError: "EJ2 raises it in the recognition's onerror (speech-to-text.js:353-376) and in triggerUnSupportedError (:300-305) for a browser with no SpeechRecognition; the scripted recognition hears its words, and EJ2 aborts it only for an onStart a listener cancelled (:330-338)",
  },
});
