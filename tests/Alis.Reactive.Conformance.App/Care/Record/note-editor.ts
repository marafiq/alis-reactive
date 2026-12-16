interface EditedNote {
  name: string;
}

let held: EditedNote = { name: "" };

interface NoteEditor {
  note: EditedNote;
}

const editor: NoteEditor = {
  get note(): EditedNote {
    return held;
  },
  set note(given: EditedNote) {
    given.name = "Ben";
    held = given;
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

provide("note-editor", editor);
