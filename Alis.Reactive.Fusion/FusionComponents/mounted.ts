export function announcedRoot(event: Event): HTMLElement {
  if (!(event instanceof CustomEvent)) throw new Error(event.type + " reached the Fusion components as no CustomEvent.");
  const detail: unknown = event.detail;
  if (typeof detail !== "object" || detail === null || !("root" in detail) || !(detail.root instanceof HTMLElement)) {
    throw new Error(event.type + " reached the Fusion components naming no root element.");
  }
  return detail.root;
}

const componentClass = "e-control";

const anchorMarker = "data-fusion-anchor";

interface Ej2Component {
  destroy(): void;
}

interface Thrown {
  readonly element: Element;
  readonly error: unknown;
}

function controlsIn(within: ParentNode): Element[] {
  return [...within.querySelectorAll("." + componentClass)];
}

function ej2Component(element: Element, instance: unknown): Ej2Component {
  if (typeof instance !== "object" || instance === null || !("destroy" in instance) || typeof instance.destroy !== "function") {
    throw new Error("The element '" + element.id + "' holds an object among its ej2_instances that is no EJ2 component.");
  }
  return instance as Ej2Component;
}

function componentsOn(element: Element): Ej2Component[] {
  const instances: unknown = Reflect.get(element, "ej2_instances");
  if (!Array.isArray(instances)) throw new Error("The element '" + element.id + "' carries " + componentClass + " and holds no EJ2 component.");
  return instances.map((instance: unknown) => ej2Component(element, instance));
}

function destroysOn(element: Element): void {
  for (const component of componentsOn(element)) component.destroy();
}

function destroysEach(elements: readonly Element[]): Thrown[] {
  return elements.flatMap((element) => {
    try {
      destroysOn(element);
      return [];
    } catch (error) {
      return [{ element, error }];
    }
  });
}

function described(thrown: Thrown): string {
  return "'" + thrown.element.id + "' (" + (thrown.error instanceof Error ? thrown.error.message : String(thrown.error)) + ")";
}

function anchoredElement(anchor: Element): Element {
  const id = anchor.getAttribute(anchorMarker);
  if (id === null) throw new Error("An element under the mounted root carries no " + anchorMarker + ".");
  const element = document.getElementById(id);
  if (element === null) throw new Error("The Fusion anchor of '" + id + "' finds no element with that id.");
  return element;
}

export function destroysComponentsOnUnmount(): void {
  const anchors = new WeakMap<Element, Element>();
  document.addEventListener("alis:mount", (event) => {
    for (const anchor of announcedRoot(event).querySelectorAll("[" + anchorMarker + "]")) anchors.set(anchoredElement(anchor), anchor);
  });
  document.addEventListener("alis:unmount", (event) => {
    const root = announcedRoot(event);
    const belongs = (element: Element): boolean => {
      const anchor = anchors.get(element);
      return (element !== root && root.contains(element)) || (anchor !== undefined && root.contains(anchor));
    };
    const thrown = destroysEach(controlsIn(document).filter(belongs));
    if (thrown.length > 0) {
      throw new AggregateError(thrown.map(({ error }) => error), "Unmounting '" + root.id + "' threw while destroying the EJ2 components " + thrown.map(described).join(", ") + ".");
    }
  });
}

export function mountsEach<TElement extends Element>(marker: string, kind: new () => TElement, mount: (element: TElement) => void): void {
  const mounted = new WeakSet<Element>();
  document.addEventListener("alis:mount", (event) => {
    for (const element of announcedRoot(event).querySelectorAll("[" + marker + "]")) {
      if (mounted.has(element)) continue;
      if (!(element instanceof kind)) throw new Error("The element '" + element.id + "' carries " + marker + " and is no " + kind.name + ".");
      mounted.add(element);
      mount(element);
    }
  });
}
