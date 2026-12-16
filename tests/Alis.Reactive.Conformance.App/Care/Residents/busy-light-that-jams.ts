interface BusyLight {
  show(target?: string): void;
  hide(target?: string): void;
}

const busyLight: BusyLight = {
  show(): void {
    throw new Error("The busy light's bulb is out.");
  },
  hide(): void {
    throw new Error("The busy light's switch is stuck.");
  },
};

function provide(name: string, instance: unknown): void {
  const queue: unknown = Reflect.get(window, "__alisPlugins");
  if (Array.isArray(queue)) {
    queue.push({ name, instance });
    return;
  }
  Reflect.set(window, "__alisPlugins", [{ name, instance }]);
}

provide("busy", busyLight);
