
export function emptyProbe() {
  return { types: new Set(), members: new Map(), unraised: new Set(), arguments: new Map(), takesNull: new Set(), fluent: new Set(), threw: new Set() };
}

export function unraisedProblems(watched, seen, reasons) {
  const unraised = watched.filter((name) => !seen.includes(name));
  return [
    ...unraised.filter((name) => !Object.hasOwn(reasons, name)).map((name) => name + " was not raised, and unraisable gives no reason"),
    ...Object.keys(reasons).filter((name) => !unraised.includes(name)).map((name) => name + (watched.includes(name) ? " was raised, so unraisable cannot name it" : " is no event or template the probe watches")),
  ];
}

export function readProbe(text) {
  const probe = emptyProbe();
  const lines = text.split("\n");
  if (lines[0] !== "probe\t1") throw new Error("a probe file opens with the line probe\\t1");
  for (const line of lines.slice(1)) {
    const c = line.split("\t");
    if (c[0] === "type") probe.types.add(c[1] + "|" + c[2]);
    if (c[0] === "member") {
      const key = c[1] + "|" + c[2];
      const list = probe.members.get(key) ?? [];
      if (list.some((other) => other.name === c[3])) throw new Error("the probe file states " + c[2] + "." + c[3] + " twice");
      list.push({ name: c[3], kind: c[4], optional: c[5] === "true", readsNull: c[6] === "true", callable: c[7] === "true", observed: c[8] });
      probe.members.set(key, list);
    }
    if (c[0] === "unraised") probe.unraised.add(c[1]);
    if (c[0] === "takes-null") probe.takesNull.add(c[1] + "|" + c[2] + "|" + c[3]);
    if (c[0] === "fluent" && c[4] === "true") probe.fluent.add(c[1] + "|" + c[2] + "|" + c[3]);
    if (c[0] === "fluent" && c[4] === "threw") probe.threw.add(c[1] + "|" + c[2] + "|" + c[3]);
    if (c[0] === "argument") { const list = probe.arguments.get(c[1]) ?? []; list.push({ position: Number(c[2]), observed: c[3], readsNull: c[4] === "true" }); probe.arguments.set(c[1], list); }
  }
  return probe;
}
