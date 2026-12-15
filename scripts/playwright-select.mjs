#!/usr/bin/env node
import { existsSync, readFileSync, writeFileSync } from "node:fs";

const usage = `usage: node scripts/playwright-select.mjs --spec <file> --assembly <file> --weights <file> --out <file> <selector> [--host <name> | --every-host] [--shard <i>/<k>]

Joins the tests the spec lands (spec/tools/landings.py) with the tests an assembly holds (scripts/list-tests.cs, each with
its fixture's folder), writes the cases one run must run to --out, with the Fusion fixtures' cases among them, and prints
the VSTest filter that selects them. A [TestCase] row is selected alone: by its method's name and the words of its
promise, and without each other test of its fixture that holds those words.

Selectors, one a run:
  --all                 every test the assembly holds
  --unit U<n>           the tests the spec lands in that unit
  --through U<n>        the tests the spec lands in that unit and in every unit before it
  --feature M<n>.F<n>   the tests of that feature
  --screen <id>         the tests app.json places on that screen
  --test <constant>     one test, by its promise constant as a test writes it after Promises. (M3_F1.X8_27_2)
  --promises <file>     the tests of the promises a file lists, one a line, as scripts/affected.mjs writes them
  --pool <name>         one pool of the tests the assembly holds: fusion, the Fusion module folders; hosts, every
                        other test under a host variant; core, every other test under net10
  <name>                a folder or a fixture of the test project, by its name

--host <name> takes that host alone. Without it a run takes the hosts the conformance app serves on this machine.
--every-host takes every host the spec lands a test under, the twin's and a fresh app's among them: the full list
CI's proof reads its runs against.
The selection names, as freshApps, the folder of each fresh app its cases run on, which the runner builds on the packs.
--shard <i>/<k> takes the i-th of a pool's k shards. A shard unit is a module folder, a slice's folder under FusionComponents,
and the hosts pool whole; units go longest first, each onto the lightest shard, by the seconds --weights holds.`;

const selectorsWithAValue = ["--unit", "--through", "--feature", "--screen", "--test", "--promises", "--pool"];
const pools = ["core", "hosts", "fusion"];
const fusionFolders = ["FusionComponents", "FusionTemplates", "FusionAppLevelObjects"];
const folderPartedBySlice = "FusionComponents";
const theAppsOwnHost = "net10";
const freshAppOf = { consumerNet10: "tests/Alis.Reactive.Consumer.Net10", consumerNet48: "tests/Alis.Reactive.Consumer.Net48" };

function refuse(message) {
  console.error(`[playwright:select] ${message}`);
  process.exit(2);
}

function refuseAConstantOfNoPromise(constant, landed) {
  const meant = [...new Set(landed.map(row => row.constant).filter(whole => whole.endsWith(`.${constant}`)))];
  if (meant.length === 0) refuse(`'${constant}' is no promise constant of the spec.`);
  refuse(`'${constant}' is no promise constant of the spec; a constant names its feature first: ${meant.join(", ")}.`);
}

function parse(argv) {
  const options = { selectors: [] };
  for (let index = 0; index < argv.length; index += 1) {
    const word = argv[index];
    const valued = ["--spec", "--assembly", "--weights", "--out", "--host", "--shard", ...selectorsWithAValue].includes(word);
    if (valued && index + 1 >= argv.length) refuse(`${word} takes a value.\n${usage}`);
    if (["--spec", "--assembly", "--weights", "--out", "--host", "--shard"].includes(word)) options[word.slice(2)] = argv[(index += 1)];
    else if (selectorsWithAValue.includes(word)) options.selectors.push({ kind: word.slice(2), value: argv[(index += 1)] });
    else if (word === "--all") options.selectors.push({ kind: "all", value: "all" });
    else if (word === "--every-host") options.everyHost = true;
    else if (word.startsWith("-")) refuse(`${word} is no option.\n${usage}`);
    else options.selectors.push({ kind: "name", value: word });
  }
  for (const needed of ["spec", "assembly", "weights", "out"]) {
    if (options[needed] === undefined) refuse(`--${needed} is missing.\n${usage}`);
  }
  if (options.selectors.length !== 1) refuse(`a run takes one selector, and ${options.selectors.length} were given.\n${usage}`);
  if (options.everyHost === true && options.host !== undefined) refuse(`--every-host and --host '${options.host}' name two sets of hosts; a selection takes one.`);
  return options;
}

function shardOf(options, selector) {
  if (options.shard === undefined) return { index: 1, count: 1 };
  if (selector.kind !== "pool") refuse(`--shard parts a pool, and '${selector.value}' is none; a shard is taken with --pool.`);
  const read = /^([1-9][0-9]*)\/([1-9][0-9]*)$/.exec(options.shard);
  if (read === null || Number(read[1]) > Number(read[2])) refuse(`--shard takes <i>/<k>, the i-th of k shards, and '${options.shard}' is not that.`);
  return { index: Number(read[1]), count: Number(read[2]) };
}

function unitsOnShard(units, weights, shard) {
  const shards = Array.from({ length: shard.count }, () => ({ seconds: 0, units: [] }));
  const longestFirst = [...units].sort((one, other) => (weights[other] ?? 0) - (weights[one] ?? 0) || (one < other ? -1 : 1));
  for (const unit of longestFirst) {
    const lightest = shards.reduce((light, other) => (other.seconds < light.seconds ? other : light), shards[0]);
    lightest.units.push(unit);
    lightest.seconds += weights[unit] ?? 0;
  }
  return new Set(shards[shard.index - 1].units);
}

function partsOf(test) {
  return test.folder.split("/");
}

function rows(path, columns) {
  return readFileSync(path, "utf8").split("\n").filter(line => line !== "").map(line => {
    const cells = line.split("\t");
    if (cells.length !== columns.length) refuse(`${path} holds a line of ${cells.length} cells where ${columns.length} are read: ${line}`);
    return Object.fromEntries(columns.map((column, index) => [column, cells[index]]));
  });
}

function unitNumber(unit) {
  const read = /^U([1-9][0-9]*)$/.exec(unit);
  if (read === null) refuse(`'${unit}' is no unit; a unit is written U and its number.`);
  return Number(read[1]);
}

function wanted(selector, landed, written) {
  switch (selector.kind) {
    case "all":
      return new Set(written.keys());
    case "unit":
      unitNumber(selector.value);
      return new Set(landed.filter(row => row.unit === selector.value).map(row => row.promise));
    case "through": {
      const last = unitNumber(selector.value);
      return new Set(landed.filter(row => unitNumber(row.unit) <= last).map(row => row.promise));
    }
    case "feature":
      return new Set(landed.filter(row => row.promise.startsWith(`${selector.value} `)).map(row => row.promise));
    case "screen":
      return new Set(landed.filter(row => row.screen === selector.value).map(row => row.promise));
    case "test": {
      const named = landed.filter(row => row.constant === selector.value);
      if (named.length === 0) refuseAConstantOfNoPromise(selector.value, landed);
      return new Set(named.map(row => row.promise));
    }
    case "promises": {
      if (!existsSync(selector.value)) refuse(`'${selector.value}' is no file of promises.`);
      const listed = readFileSync(selector.value, "utf8").split("\n").filter(line => line !== "");
      const ofTheSpec = new Set(landed.map(row => row.promise));
      const foreign = listed.filter(promise => !ofTheSpec.has(promise));
      if (foreign.length > 0) refuse(`'${selector.value}' lists '${foreign[0]}', no promise of the spec, ${foreign.length} such in all.`);
      return new Set(listed);
    }
    case "pool":
      if (!pools.includes(selector.value)) refuse(`'${selector.value}' is no pool; the pools are ${pools.join(", ")}.`);
      return new Set(written.keys());
    default:
      return new Set([...written].filter(([, test]) => [...partsOf(test), test.fixture.slice(test.fixture.lastIndexOf(".") + 1)].includes(selector.value)).map(([promise]) => promise));
  }
}

const options = parse(process.argv.slice(2));
const selector = options.selectors[0];
const landed = rows(options.spec, ["promise", "constant", "unit", "screen", "host", "served"]);
const written = new Map();
for (const test of rows(options.assembly, ["promise", "fixture", "method", "folder"])) {
  if (written.has(test.promise)) refuse(`two tests of the assembly carry '${test.promise}': ${written.get(test.promise).method} and ${test.method}.`);
  written.set(test.promise, test);
}

const ofTheSpec = new Set(landed.map(row => row.promise));
const unknown = [...written.keys()].filter(promise => !ofTheSpec.has(promise));
if (unknown.length > 0) refuse(`the assembly holds a test on '${unknown[0]}', no promise of the spec, ${unknown.length} such in all; build the test project again.`);

const selected = wanted(selector, landed, written);
if (selected.size === 0) refuse(`'${selector.value}' selects no test.`);
const unwritten = [...selected].filter(promise => !written.has(promise));
if (unwritten.length > 0) {
  refuse(`'${selector.value}' selects ${selected.size} tests of the spec; the assembly holds no test for ${unwritten.length} of them, the first '${unwritten[0]}'.`);
}

const poolOf = (row, test) => (fusionFolders.includes(partsOf(test)[0]) ? "fusion" : row.host === theAppsOwnHost ? "core" : "hosts");
const unitOf = (row, test) => {
  if (row.served !== "pool") return row.served;
  if (poolOf(row, test) === "hosts") return "hosts";
  const [folder, slice] = partsOf(test);
  return folder === folderPartedBySlice ? `${folder}.${slice}` : folder;
};
const shard = shardOf(options, selector);
const served = row => options.everyHost === true || (options.host === undefined ? row.served === "pool" : row.host === options.host);
const ofThePool = row => selector.kind !== "pool" || poolOf(row, written.get(row.promise)) === selector.value;
const inReach = landed.filter(row => selected.has(row.promise) && served(row) && ofThePool(row));
const weights = existsSync(options.weights) ? JSON.parse(readFileSync(options.weights, "utf8")) : {};
const onShard = unitsOnShard(new Set(inReach.map(row => unitOf(row, written.get(row.promise)))), weights, shard);
const taken = inReach.filter(row => onShard.has(unitOf(row, written.get(row.promise))));
const cases = taken.map(row => {
  const test = written.get(row.promise);
  return { fixture: test.fixture, method: test.method, host: row.host, unit: unitOf(row, test), fusion: poolOf(row, test) === "fusion", id: `${test.fixture}("${row.host}").${test.method}` };
});
if (cases.length === 0) {
  if (selector.kind === "pool") {
    refuse(inReach.length === 0
      ? `the pool '${selector.value}' holds no test of the assembly.`
      : `shard ${shard.index}/${shard.count} of the pool '${selector.value}' takes no unit; the pool holds ${new Set(inReach.map(row => unitOf(row, written.get(row.promise)))).size}.`);
  }
  const where = options.host === undefined ? "a host the conformance app serves on this machine" : `the host '${options.host}'`;
  refuse(`'${selector.value}' selects no test under ${where}; the spec runs what it selects, ${selected.size}, under other hosts.`);
}

function wordsOf(text) {
  return text.replace(/\\./g, " ").match(/[A-Za-z0-9_.-]*[A-Za-z0-9][A-Za-z0-9_.-]*/g) ?? [];
}

function nameClause(fixture, method) {
  if (!method.includes("(")) return `Name=${method}`;
  const test = [...written.values()].find(one => one.fixture === fixture && one.method === method);
  const within = text => method.toLowerCase().includes(text.toLowerCase());
  const named = [...new Set([method.slice(0, method.indexOf("(")), ...wordsOf(test.promise)])];
  const unnamed = [];
  const fits = other => named.every(word => other.toLowerCase().includes(word.toLowerCase())) && !unnamed.some(word => other.toLowerCase().includes(word.toLowerCase()));
  for (const other of [...written.values()].filter(one => one.fixture === fixture && one.method !== method).map(one => one.method)) {
    if (!fits(other)) continue;
    const apart = wordsOf(other).filter(word => !within(word)).sort((one, two) => two.length - one.length || (one < two ? -1 : 1));
    if (apart.length > 0) {
      unnamed.push(apart[0]);
      continue;
    }
    const own = wordsOf(method).filter(word => !other.toLowerCase().includes(word.toLowerCase())).sort((one, two) => two.length - one.length || (one < two ? -1 : 1));
    if (own.length === 0) refuse(`the row of '${test.promise}' in ${fixture} holds every word of the test ${other}, so no filter runs the row without it; give the row an argument the other lacks.`);
    named.push(own[0]);
  }
  return [...named.map(word => `Name~${word}`), ...unnamed.map(word => `Name!~${word}`)].join("&");
}

const methodsOf = new Map();
for (const test of written.values()) methodsOf.set(test.fixture, (methodsOf.get(test.fixture) ?? 0) + 1);
const selectedOf = new Map();
for (const test of new Map(cases.map(one => [`${one.fixture}.${one.method}`, one])).values()) {
  selectedOf.set(test.fixture, [...(selectedOf.get(test.fixture) ?? []), test.method]);
}
const clauses = [...selectedOf].sort(([one], [other]) => (one < other ? -1 : 1)).flatMap(([fixture, methods]) => {
  const namedLonger = [...methodsOf.keys()].filter(other => other !== fixture && other.includes(fixture)).sort();
  const ofTheFixture = [`FullyQualifiedName~${fixture}`, ...namedLonger.map(other => `FullyQualifiedName!~${other}`)].join("&");
  if (methods.length < methodsOf.get(fixture)) return methods.sort().map(method => `(${ofTheFixture}&${nameClause(fixture, method)})`);
  return [namedLonger.length === 0 ? ofTheFixture : `(${ofTheFixture})`];
});
const everyTest = [...methodsOf].every(([fixture, methods]) => (selectedOf.get(fixture) ?? []).length === methods);
const hostsTaken = new Set(cases.map(one => one.host));
const otherHosts = [...new Set(landed.filter(row => selected.has(row.promise) && !hostsTaken.has(row.host)).map(row => row.host))].sort();
const hosts = options.host === undefined ? otherHosts.map(host => `TestCategory!=${host}`) : [`TestCategory=${options.host}`];
const tests = everyTest ? [] : [clauses.length === 1 ? clauses[0] : `(${clauses.join("|")})`];
const filter = [...tests, ...hosts].join("&");

const selection = selector.kind === "through" ? `through ${selector.value}` : selector.kind === "promises" ? `${selected.size} promises` : selector.value;
const label = options.everyHost === true ? `${selection}@every host` : options.host === undefined ? selection : `${selection}@${options.host}`;
const units = Object.fromEntries(cases.map(one => [one.id, one.unit]).sort(([one], [other]) => (one < other ? -1 : 1)));
const freshApps = [...new Set(taken.filter(row => row.served === "fresh").map(row => freshAppOf[row.host]))].sort();
const prepareMoveIn = [...new Set(taken.filter(row => row.screen === "moveIn" && (row.host === theAppsOwnHost || row.host === "admissions")).map(row => row.host))].sort();
writeFileSync(options.out, `${JSON.stringify({ label, shard: `${shard.index}/${shard.count}`, filter, cases: cases.map(one => one.id).sort(), units, fusion: cases.filter(one => one.fusion).map(one => one.id).sort(), freshApps, prepareMoveIn }, null, 2)}\n`);
console.log(filter);
