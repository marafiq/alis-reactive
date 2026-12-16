import path from "node:path";

export const repository = path.resolve(import.meta.dirname, "../..");
export const fusion = path.join(repository, "Alis.Reactive.Fusion");
export const components = path.join(fusion, "FusionComponents");
export const work = path.join(repository, ".work", "onboard");
export const editorconfig = path.join(fusion, ".editorconfig");
