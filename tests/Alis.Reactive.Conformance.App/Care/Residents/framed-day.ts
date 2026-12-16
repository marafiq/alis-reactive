interface FramedCalendar {
  readonly day: Date;
}

interface DaySheet {
  takeDay(day: Date): void;
}

const frame = document.createElement("iframe");
frame.hidden = true;
document.body.append(frame);
const framed = frame.contentWindow as (Window & typeof globalThis) | null;
if (framed === null) throw new Error("The framed calendar has no window.");
const framedDay = new framed.Date(2026, 11, 7, 9, 0, 0);

const framedCalendar: FramedCalendar = {
  get day(): Date {
    return framedDay;
  },
};

const daySheet: DaySheet = {
  takeDay(day: Date): void {
    day.setTime(0);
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

provide("framed-calendar", framedCalendar);
provide("day-sheet", daySheet);
