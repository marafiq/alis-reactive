import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-notifications", name: "Skeleton", global: "ej.notifications.Skeleton" },
  summary: "A skeleton: EJ2's Skeleton, a grey shape that holds the place of content a person waits for.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { shape: "Rectangle", width: "240px", height: "20px", shimmerEffect: "Wave" },
  gestures: {},
});
