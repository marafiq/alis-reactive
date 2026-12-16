import type { EmitType } from "@syncfusion/ej2-base";
import type { Uploader } from "@syncfusion/ej2-inputs";
import type { FilesChangedEventArgs } from "@syncfusion/ej2-inputs/src/uploader/uploader";
import { mountsEach } from "../mounted";

declare module "@syncfusion/ej2-inputs/src/uploader/uploader" {
  interface FilesChangedEventArgs {
    filesData: FileInfo[];
  }

  interface Uploader {
    filesChanged: EmitType<FilesChangedEventArgs>;
  }
}

const marker = "data-fusion-uploader";

const filesChanged = "filesChanged" satisfies keyof Uploader;

type Handler = (...args: unknown[]) => void;

type GetComponent = (element: HTMLElement, moduleName: string) => unknown;

function memberOf(holder: unknown, member: string): unknown {
  return typeof holder === "object" && holder !== null ? Reflect.get(holder, member) : undefined;
}

function uploaderOn(input: HTMLInputElement): Uploader {
  const getComponent = memberOf(memberOf(memberOf(window, "ej"), "base"), "getComponent");
  if (typeof getComponent !== "function") throw new Error("The uploader '" + input.id + "' finds no EJ2 getComponent: link ej2.min.js before alis-reactive-fusion.js.");
  const uploader = (getComponent as GetComponent)(input, "uploader");
  if (uploader === undefined) throw new Error("The element '" + input.id + "' carries " + marker + " and holds no EJ2 Uploader.");
  return uploader as Uploader;
}

function isHandler(value: unknown): value is Handler {
  return typeof value === "function";
}

function holdsFilesChanged(uploader: Uploader): void {
  let held: Handler | undefined;
  Object.defineProperty(uploader, filesChanged, {
    configurable: true,
    enumerable: true,
    get: (): Handler | undefined => held,
    set: (handler: unknown): void => {
      if (handler !== undefined && !isHandler(handler)) throw new Error("The uploader '" + uploader.element.id + "' takes a function or undefined as its " + filesChanged + ", and was handed " + typeof handler + ".");
      if (handler === held) return;
      if (held !== undefined) uploader.removeEventListener(filesChanged, held);
      held = handler;
      if (held !== undefined) uploader.addEventListener(filesChanged, held);
    },
  });
}

function raisesFilesChanged(uploader: Uploader): () => void {
  return () => {
    queueMicrotask(() => {
      const changed: FilesChangedEventArgs = { filesData: [...uploader.getFilesData()] };
      uploader.trigger(filesChanged, changed);
    });
  };
}

function mountsUploader(input: HTMLInputElement): void {
  const uploader = uploaderOn(input);
  holdsFilesChanged(uploader);
  const raises = raisesFilesChanged(uploader);
  uploader.addEventListener("selected", raises);
  uploader.addEventListener("removing", raises);
  uploader.addEventListener("clearing", raises);
}

export function mountsUploaders(): void {
  mountsEach(marker, HTMLInputElement, mountsUploader);
}
