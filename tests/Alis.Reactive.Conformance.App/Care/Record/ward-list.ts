const held = ["A"];

interface WardList {
  readonly codes: string[];
  addCode(code: string): void;
}

const wardList: WardList = {
  get codes(): string[] {
    return held;
  },
  addCode(code: string): void {
    held.push(code);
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

provide("ward-list", wardList);
