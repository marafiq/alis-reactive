#!/usr/bin/env python3
import json
import re
import sys
from collections import Counter
from pathlib import Path

SPEC = Path(__file__).resolve().parent.parent
REPO = SPEC.parent
APP = SPEC / "Reference" / "app.json"
WORLD_CONTRACT = REPO / "tests" / "Alis.Reactive.Conformance.World"
WORLD_NAMESPACE = "Alis.Reactive.Conformance.World"
ACTION_NAME = re.compile(r"([A-Z][A-Za-z]+)(?=\(|\s*\\/|\s*$)", re.M)


def tla_file(name):
    found = sorted(SPEC.glob(f"*/{name}.tla"))
    return found[0] if len(found) == 1 else SPEC / "Core" / f"{name}.tla"


def spec_actions(spec):
    text = tla_file(spec).read_text()
    start = text.find("\nNext ==")
    end = text.find("\nSpec ==", start)
    return list(dict.fromkeys(ACTION_NAME.findall(text[start + len("\nNext =="):end])))


def csharp_name(text):
    return re.sub(r"\W", "_", text)


def promise_value(entry):
    if "feature" in entry:
        return f"{entry['feature']} {entry['for']} {entry['index']}"
    return f"cell {entry['cell']}" if "cell" in entry else f"own {entry['own']}"


def held_gates(entry):
    gates = [step["action"].replace(".tla:", "Gate.") for step in entry.get("held", []) if step["verb"] == "gate" and step["action"]]
    return list(dict.fromkeys(gates))


def promise_constants(app):
    groups = {}
    for placement in app["placements"]:
        named = (csharp_name(f"{placement['for']}_{placement['index']}"), promise_value(placement), held_gates(placement))
        groups.setdefault(placement["feature"], []).append(named)
    features = sorted(groups, key=lambda feature: [int(number) for number in re.findall(r"\d+", feature)])
    ordered = {csharp_name(feature): groups[feature] for feature in features}
    ordered["Cells"] = [(csharp_name(cell["cell"]), promise_value(cell), held_gates(cell)) for cell in app["cells"] if "cell" in cell]
    ordered["OwnCells"] = [(csharp_name(cell["own"]), promise_value(cell), held_gates(cell)) for cell in app["cells"] if "own" in cell]
    ordered["Harness"] = [(f"{test['fixture']}_{test['test']}", f"harness {test['fixture']}.{test['test']}", held_gates(test)) for test in app["harnessTests"]]
    return ordered


def generated_promises(app):
    groups = promise_constants(app)
    twice = [f"{group}.{name}" for group, constants in groups.items() for name, count in Counter(name for name, _, _ in constants).items() if count > 1]
    if twice:
        raise SystemExit("generate.py: two tests of the spec take one constant: " + ", ".join(twice))
    classes = [f"    public static class {group}\n    {{\n"
               + "".join("".join(f"        [Holds({gate})]\n" for gate in gates) + f"        public const string {name} = \"{value}\";\n" for name, value, gates in constants)
               + "    }\n"
               for group, constants in groups.items()]
    return f"namespace {WORLD_NAMESPACE};\n\npublic static class Promises\n{{\n" + "\n".join(classes) + "}\n"


def generated_gates(app):
    held = [step["action"] for group in ("placements", "cells", "harnessTests") for entry in app[group] for step in entry.get("held", []) if step["action"]]
    specs = sorted({action.split(".tla:")[0] for action in held})
    enums = [f"public enum {spec}Gate\n{{\n" + "".join(f"    {action},\n" for action in spec_actions(spec)) + "}\n" for spec in specs]
    return f"namespace {WORLD_NAMESPACE};\n\n" + "\n".join(enums)


def main():
    app = json.loads(APP.read_text())
    written = {"Gates.g.cs": generated_gates(app), "Promises.g.cs": generated_promises(app)}
    for name, text in written.items():
        (WORLD_CONTRACT / name).write_text(text)
    print("generated " + " and ".join(str((WORLD_CONTRACT / name).relative_to(REPO)) for name in written) + " from " + str(APP.relative_to(REPO)))
    return 0


if __name__ == "__main__":
    sys.exit(main())
