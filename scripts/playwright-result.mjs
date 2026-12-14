#!/usr/bin/env node
import { existsSync, readFileSync } from "node:fs";

const usage = `usage: node scripts/playwright-result.mjs --selection <file> --trx <file> [--servers-left <n>] [--fresh-servers-left <n>]
       node scripts/playwright-result.mjs --proof --full <selection file> <run folder>...

Reads what one run of the browser tests wrote and prints its result line:
  [playwright:result] <selection> <i>/<k>: N selected, N ran, N passed, 0 failed, slowest <s>s <test>
It exits 1 when the run wrote no TRX, selected no test, ran other than it selected, failed a test, or left a server
alive, of the conformance app or of a fresh app, each said on a line of its own before the result line. The slowest
test is named and fails nothing.

--proof reads many runs against the full list, the selection --full names: each run folder holds its selection.json
and its run.trx. It exits 1 when a run is no green run, when a test of the full list ran in no run or in more than
one, or when a run ran a test the full list lacks, and prints
  [playwright:proof] <k> runs: N of the full list, N ran, each once`;

function refuse(message) {
  console.error(`[playwright:result] ${message}`);
  process.exit(2);
}

function parse(argv) {
  const options = { "servers-left": "0", "fresh-servers-left": "0", proof: false, folders: [] };
  for (let index = 0; index < argv.length; index += 1) {
    const word = argv[index];
    if (word === "--proof") options.proof = true;
    else if (["--selection", "--trx", "--full", "--servers-left", "--fresh-servers-left"].includes(word)) {
      if (index + 1 >= argv.length) refuse(`${word} takes a value.\n${usage}`);
      options[word.slice(2)] = argv[(index += 1)];
    } else if (word.startsWith("-")) refuse(`${word} is no option.\n${usage}`);
    else options.folders.push(word);
  }
  for (const name of options.proof ? ["full"] : ["selection", "trx"]) {
    if (options[name] === undefined) refuse(`--${name} is missing.\n${usage}`);
  }
  for (const count of ["servers-left", "fresh-servers-left"]) {
    if (!/^[0-9]+$/.test(options[count])) refuse(`--${count} takes a count, and '${options[count]}' is not one.`);
  }
  return options;
}

function attribute(tag, name) {
  const read = new RegExp(`\\s${name}="([^"]*)"`).exec(tag);
  return read === null ? undefined : read[1].replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&lt;/g, "<").replace(/&gt;/g, ">").replace(/&amp;/g, "&");
}

function seconds(duration) {
  if (duration === undefined) return 0;
  const [hours, minutes, rest] = duration.split(":");
  return Number(hours) * 3600 + Number(minutes) * 60 + Number(rest);
}

function resultsOf(trxPath) {
  const xml = readFileSync(trxPath, "utf8");
  const idOf = new Map();
  for (const test of xml.matchAll(/<UnitTest\s[^>]*>[\s\S]*?<\/UnitTest>/g)) {
    const method = /<TestMethod\s[^>]*>/.exec(test[0]);
    const testId = attribute(/<UnitTest\s[^>]*>/.exec(test[0])[0], "id");
    if (method !== null) idOf.set(testId, `${attribute(method[0], "className")}.${attribute(method[0], "name")}`);
  }
  return [...xml.matchAll(/<UnitTestResult\s[^>]*>/g)].map(result => ({
    id: idOf.get(attribute(result[0], "testId")) ?? attribute(result[0], "testName"),
    outcome: attribute(result[0], "outcome"),
    seconds: seconds(attribute(result[0], "duration")),
  }));
}

function read(selection, trxPath, serversLeft, freshServersLeft) {
  const said = [];
  if (!existsSync(trxPath)) return { said: [`no TRX at ${trxPath}; the test process wrote no result`], counts: undefined, ran: [] };

  const results = resultsOf(trxPath);
  const ran = results.filter(result => result.outcome !== "NotExecuted");
  const selected = new Set(selection.cases);
  const timesRan = new Map();
  for (const result of ran) timesRan.set(result.id, (timesRan.get(result.id) ?? 0) + 1);

  if (selected.size === 0) said.push("the run selected no test");
  for (const id of selection.cases.filter(one => !timesRan.has(one))) said.push(`selected and not run: ${id}`);
  for (const [id, times] of timesRan) {
    if (!selected.has(id)) said.push(`run and not selected: ${id}`);
    else if (times > 1) said.push(`run ${times} times: ${id}`);
  }
  const failed = ran.filter(result => result.outcome !== "Passed");
  for (const result of failed) said.push(`failed (${result.outcome}): ${result.id}`);
  if (serversLeft > 0) said.push(`${serversLeft} server of the conformance app left alive after the run`);
  if (freshServersLeft > 0) said.push(`${freshServersLeft} server of a fresh app left alive after the run`);

  const slowest = ran.reduce((slow, result) => (result.seconds > slow.seconds ? result : slow), { seconds: 0, id: "no test" });
  return { said, counts: { selected: selected.size, ran: ran.length, passed: ran.length - failed.length, failed: failed.length, slowest }, ran };
}

function resultLine(label, shard, counts) {
  return `[playwright:result] ${label} ${shard}: ${counts.selected} selected, ${counts.ran} ran, ${counts.passed} passed, ${counts.failed} failed, `
    + `slowest ${counts.slowest.seconds.toFixed(2)}s ${counts.slowest.id}`;
}

function prove(options) {
  if (options.folders.length === 0) refuse(`a proof reads at least one run folder.\n${usage}`);
  if (!existsSync(options.full)) refuse(`no full list at ${options.full}; scripts/playwright-select.mjs --all --every-host writes it.`);
  const full = JSON.parse(readFileSync(options.full, "utf8")).cases;
  const said = [];
  const ranIn = new Map();
  for (const folder of options.folders) {
    const selectionPath = `${folder}/selection.json`;
    if (!existsSync(selectionPath)) {
      said.push(`${folder}: no selection.json; the run selected nothing`);
      continue;
    }
    const run = read(JSON.parse(readFileSync(selectionPath, "utf8")), `${folder}/run.trx`, 0, 0);
    for (const line of run.said) said.push(`${folder}: ${line}`);
    for (const result of run.ran) ranIn.set(result.id, [...(ranIn.get(result.id) ?? []), folder]);
  }
  const ofTheFullList = new Set(full);
  for (const id of full.filter(one => !ranIn.has(one))) said.push(`in no run: ${id}`);
  for (const [id, folders] of ranIn) {
    if (!ofTheFullList.has(id)) said.push(`run in ${folders[0]} and not of the full list: ${id}`);
    else if (folders.length > 1) said.push(`run in ${folders.length} runs, ${folders.join(" and ")}: ${id}`);
  }
  for (const line of said) console.log(`[playwright:proof] ${line}`);
  const ran = [...ranIn.keys()].filter(id => ofTheFullList.has(id)).length;
  console.log(`[playwright:proof] ${options.folders.length} runs: ${full.length} of the full list, ${ran} ran${said.length === 0 ? ", each once" : ""}`);
  process.exit(said.length === 0 ? 0 : 1);
}

const options = parse(process.argv.slice(2));
if (options.proof) prove(options);
if (!existsSync(options.selection)) refuse(`no selection at ${options.selection}; scripts/playwright-select.mjs writes it.`);
const selection = JSON.parse(readFileSync(options.selection, "utf8"));

const { said, counts } = read(selection, options.trx, Number(options["servers-left"]), Number(options["fresh-servers-left"]));
for (const line of said) console.log(`[playwright:result] ${line}`);
if (counts === undefined) {
  console.log(`[playwright:result] ${selection.label} ${selection.shard}: no result`);
  process.exit(1);
}
console.log(resultLine(selection.label, selection.shard, counts));
process.exit(said.length === 0 ? 0 : 1);
