import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-diagrams", name: "SymbolPalette", global: "ej.diagrams.SymbolPalette" },
  summary: "A symbol palette: EJ2's SymbolPalette, groups of shapes a person picks or drags onto a diagram.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    width: "240px",
    height: "360px",
    expandMode: "Multiple",
    symbolHeight: 60,
    symbolWidth: 60,
    palettes: [
      {
        id: "rooms",
        title: "Rooms",
        expanded: true,
        symbols: [
          { id: "bedroom", shape: { type: "Basic", shape: "Rectangle" }, width: 50, height: 40 },
          { id: "lounge", shape: { type: "Basic", shape: "Ellipse" }, width: 50, height: 40 },
        ],
      },
      {
        id: "steps",
        title: "Steps",
        expanded: true,
        symbols: [
          { id: "decision", shape: { type: "Flow", shape: "Decision" }, width: 50, height: 40 },
          { id: "card", shape: { type: "HTML" }, width: 50, height: 40 },
        ],
      },
    ],
  },
  gestures: {
    paletteSelectionChange: (page) => page.locator("#bedroom_container").click(),
    paletteExpanding: (page) => page.getByText("Steps", { exact: true }).click(),
  },
  unraisable: {
    filterSymbols: "SymbolPalette takes its answer as the symbols a search keeps (symbol-palette.js:1911), a list, and the probe answers a template with HTML, so no probe page sets it",
    getConnectorDefaults: "SymbolPalette merges its answer into each connector symbol as its defaults (symbol-palette.js:713), an object, and the probe answers a template with HTML, so no probe page sets it",
    getNodeDefaults: "SymbolPalette merges its answer into each node symbol as its defaults (symbol-palette.js:707), an object, and the probe answers a template with HTML, so no probe page sets it",
    getSymbolInfo: "SymbolPalette takes its answer as a symbol's size and text (symbol-palette.js:891), an object, and the probe answers a template with HTML, so no probe page sets it",
    getSymbolTemplate: "SymbolPalette measures its answer as a diagram element (symbol-palette.js:856), and the probe answers a template with HTML, so no probe page sets it",
  },
});
