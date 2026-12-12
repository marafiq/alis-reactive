const marked: Date[] = [];

interface VisitCalendar {
  mark(visit: Date): void;
}

const visitCalendar: VisitCalendar = {
  mark(visit: Date): void {
    visit.setDate(visit.getDate() - visit.getDay());
    marked.push(visit);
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

provide("visit-calendar", visitCalendar);
