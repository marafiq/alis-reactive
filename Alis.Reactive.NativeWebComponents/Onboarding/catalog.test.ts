import assert from "node:assert/strict";
import test from "node:test";
import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import { Projection } from "./projection.ts";
import { sdkTypes } from "./vendor-types.ts";
import { catalog, object } from "./contract.ts";
import { composition, childBuilders } from "./composition.ts";
import { discover, choose, elementName, list, word } from "./catalog.ts";
import { attributes } from "./attributes.ts";

test("a newly installed module, its independent roots and its parts need no local recipe", () => {
  const modules = [{ path: "dist/new.js", declarations: ["ui-counter", "ui-dial", "ui-counter-label"].map(tagName => ({ tagName })) }];
  const result = discover({ modules }, { "./counters": { default: "./dist/new.js" } });
  assert.deepEqual(choose(result, "counters")[0]?.tags, ["ui-counter", "ui-counter-label", "ui-dial"]);
  assert.equal(choose(result, "ui-dial")[0]?.name, "counters");
  assert.throws(() => choose(result, "missing"), /Unknown/);
  assert.throws(() => discover({ modules }, {}), /export/);
});

test("attribute generation retains the distinction between presence and explicit false", () => {
  const field = (name: string) => ({ name, type: { text: "boolean" } });
  const api = attributes("NativeWebCounter", [field("disabled"), field("loop")]);
  assert.match(api.methods, /Presence\("disabled", value\)/);
  assert.match(api.methods, /Boolean\("loop", value\)/);
  assert.throws(() => attributes("NativeWebCounter", [{ name: "policy", type: { text: "NewEncoding" } }]), /NewEncoding/);
});

test("the documented hierarchy preserves the intermediate native heading and the typed Razor child", () => {
  const family = { name: "accordion", entry: "@ui-sdk/web/accordion", tags: ["ui-accordion", "ui-accordion-header", "ui-accordion-trigger"] };
  const docs = new Map([["ui-accordion", { description: "\x60\x60\x60text\nui-accordion\n└── ui-accordion-header\n    └── h3\n        └── ui-accordion-trigger\n            └── button\n\x60\x60\x60" }]]);
  const parts = composition(family, docs, new Map());
  assert.deepEqual([...parts.get("ui-accordion-header") ?? []], ["h3"]);
  assert.deepEqual([...parts.get("h3") ?? []], ["ui-accordion-trigger"]);
  assert.match(childBuilders("ui-accordion", family, parts.get("ui-accordion") ?? new Set()).join(""), /Header\(Action<NativeWebAccordionHeaderMarkup>/);
});

test("each installed tag has both Razor hosts and every manifest declaration has its own verdict", () => {
  const root = new URL("../../", import.meta.url);
  const read = (file: string) => readFileSync(new URL(file, root), "utf8");
  const manifest: unknown = JSON.parse(read("node_modules/@ui-sdk/web/custom-elements.json"));
  const pkg = object(JSON.parse(read("node_modules/@ui-sdk/web/package.json")));
  const installed = catalog(manifest);
  for (const family of discover(manifest, pkg["exports"])) {
    const stem = elementName("ui-" + family.name);
    const folder = "Alis.Reactive.NativeWebComponents/Components/" + stem + "/Generated/" + stem + "Elements";
    const hosts = [read(folder + ".Net48.cs"), read(folder + ".Net10.cs")];
    const report = new Set(read("spec/NativeWebComponents/coverage/" + family.name + ".tsv").split("\n").map(line => line.split("\t")[0]));
    for (const tag of family.tags) {
      for (const host of hosts) assert.ok(host.includes(" " + elementName(tag) + "<TModel>("), tag);
      const element = installed.get(tag);
      assert.notEqual(element, undefined);
      if (element === undefined) throw new Error(tag);
      for (const [section, prefix] of [["members", "."], ["events", ".event."], ["attributes", ".attribute."]] as const) {
        const contracts: readonly Record<string, unknown>[] = list(element[section] ?? [], tag);
        for (const row of contracts) {
          const identity: string = tag + prefix + word(row["name"], tag);
          assert.ok(report.has(identity), identity);
        }
      }
    }
  }
});

test("a zero-argument subscription has no payload while a value subscription keeps its argument", () => {
  const signatures = ["(listener: () => void) => () => void", "(listener: (value: string) => void) => () => void"];
  const contract = new Map([["ui-store", { members: signatures.map(text => ({ kind: "field", type: { text } })) }]]);
  const sdk = sdkTypes(fileURLToPath(new URL("../../", import.meta.url)), contract);
  const generated = signatures.map(signature => {
    const type = sdk.fallback(signature);
    assert.ok(type !== undefined);
    const model = new Projection(sdk, "ui-store");
    const member = model.property("subscribe", type, "ui-store.subscribe", { optional: false, readonly: true, method: true, hint: "Subscribe", summary: "" });
    assert.match(member, /ReturnedObject</);
    assert.match(member, /Subscribe\(TypedSource<SubscribeListenerFunctionObject>/);
    return model.declarations.join("\n");
  });
  assert.match(generated[0] ?? "", /public Event Invoked => Event\(name: "invoked"\)/);
  assert.match(generated[1] ?? "", /public Event<SubscribeListenerInvocation> Invoked/);
  assert.match(generated[1] ?? "", /ReadOnly<string> Value => ReadOnly<string>\("0"\)/);
});
