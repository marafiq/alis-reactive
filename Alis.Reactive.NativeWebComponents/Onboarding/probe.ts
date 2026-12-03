import { build } from "esbuild";
import { chromium } from "playwright-core";
import type { Family } from "./catalog.ts";

export interface Descriptor {
  readonly readable: boolean;
  readonly writable: boolean;
}
export type Runtime = Readonly<Record<string, Readonly<Record<string, Descriptor>>>>;

export async function probe(root: string, families: readonly Family[], members: Readonly<Record<string, readonly string[]>>): Promise<Runtime> {
  const bundle = await build({ stdin: { contents: families.map(f => "import " + JSON.stringify(f.entry) + ";").join("\n"), resolveDir: root }, bundle: true, format: "iife", write: false });
  const script = bundle.outputFiles[0];
  if (script === undefined) throw new Error("The SDK registration bundle was empty.");
  const browser = await chromium.launch();
  try {
    const page = await browser.newPage();
    const errors: string[] = [];
    page.on("pageerror", error => { errors.push(error.message); });
    await page.route("**/*", route => route.abort());
    await page.addScriptTag({ content: script.text });
    const runtime = await page.evaluate(requested => {
      const result: Record<string, Record<string, { readable: boolean; writable: boolean }>> = {};
      for (const [tag, names] of Object.entries(requested)) {
        if (customElements.get(tag) === undefined) throw new Error("The SDK bundle did not register " + tag);
        const element = document.createElement(tag);
        const descriptors: Record<string, { readable: boolean; writable: boolean }> = {};
        for (const name of names) {
          let owner: object | null = element;
          while (owner !== null) {
            const property = Object.getOwnPropertyDescriptor(owner, name);
            if (property !== undefined) {
              descriptors[name] = { readable: "value" in property || property.get !== undefined, writable: property.writable === true || property.set !== undefined };
              break;
            }
            owner = Object.getPrototypeOf(owner) as object | null;
          }
        }
        result[tag] = descriptors;
      }
      return result;
    }, members);
    if (errors.length > 0) throw new Error(errors.join("\n"));
    return runtime;
  } finally {
    await browser.close();
  }
}
