#!/usr/bin/env node
let raw = "";
process.stdin.on("data", (chunk) => (raw += chunk));
process.stdin.on("end", () => {
  const input = JSON.parse(raw);
  const command = input.tool_input?.command ?? "";
  const refusal = [
    gitGrepsWithAClassTheMachineLacks,
    gitGrepsWithAnOptionAfterItsPattern,
    handsAPrivateIndexToTheCheck,
    runsTheBrowserTestsByAFilter,
    searchesWithGrepInclude,
    startsCodexWithItsInputOpen,
    splitsAVariableIntoWordsAsBashDoes,
    readsAModifierAfterABareName,
    restoresAFileFromTheIndex,
    substitutesABacktickedText,
    assignsTheVariablePath,
    readsAMachinesCredentials,
  ]
    .map((trap) => trap(command))
    .find((reason) => reason !== undefined);
  if (refusal !== undefined) {
    console.log(
      JSON.stringify({ hookSpecificOutput: { hookEventName: "PreToolUse", permissionDecision: "deny", permissionDecisionReason: refusal } }),
    );
  }
  process.exit(0);
});

function invocationsOf(command, program) {
  const found = [];
  let from = command.indexOf(program);
  while (from !== -1) {
    let quote = "";
    let end = from;
    for (; end < command.length; end += 1) {
      const character = command[end];
      if (quote !== "") {
        if (character === quote) quote = "";
        continue;
      }
      if (character === "'" || character === '"') quote = character;
      else if (character === "|" || character === ";" || character === "&" || character === "\n") break;
    }
    found.push(command.slice(from, end));
    from = command.indexOf(program, end);
  }
  return found;
}

function gitGrepsWithAClassTheMachineLacks(command) {
  const lacksTheClass = invocationsOf(command, "git grep")
    .concat(invocationsOf(command, "git -C").filter((invocation) => / grep /.test(invocation)))
    .some((invocation) => /\s-[A-Za-z]*E/.test(invocation) && /\\[bsdw]/.test(invocation));
  return lacksTheClass
    ? "git grep's extended expressions take no \\b, \\s, \\d or \\w on this machine: write a bracket, [[:space:]], [0-9] or ([^A-Za-z]|$) (CLAUDE.md, How you work)."
    : undefined;
}

function wordsOf(invocation) {
  const words = [];
  let word = null;
  let quote = "";
  for (const character of invocation) {
    if (quote !== "") {
      if (character === quote) quote = "";
      else word += character;
      continue;
    }
    if (character === "'" || character === '"') {
      quote = character;
      word ??= "";
    } else if (/\s/.test(character)) {
      if (word !== null) words.push(word);
      word = null;
    } else word = (word ?? "") + character;
  }
  if (word !== null) words.push(word);
  return words;
}

const gitGrepOptionsWithAnArgument = new Set(["-A", "-B", "-C", "-m", "-e", "-f", "-O", "--max-depth", "--threads", "--max-count", "--after-context", "--before-context", "--context", "--open-files-in-pager"]);

function grepWordsOf(words) {
  let at = 1;
  while (at < words.length && words[at].startsWith("-")) at += words[at] === "-C" || words[at] === "-c" ? 2 : 1;
  return words[at] === "grep" ? words.slice(at + 1) : undefined;
}

function hasAnOptionAfterItsPattern(arguments_) {
  let positional = false;
  for (let at = 0; at < arguments_.length; at += 1) {
    const word = arguments_[at];
    if (word === "--") return false;
    if (word.startsWith("-") && word.length > 1) {
      if (positional) return true;
      if (gitGrepOptionsWithAnArgument.has(word)) at += 1;
    } else positional = true;
  }
  return false;
}

function gitGrepsWithAnOptionAfterItsPattern(command) {
  const optionAfter = invocationsOf(outsideHeredocsAndSingleQuotes(command), "git ")
    .map((invocation) => grepWordsOf(wordsOf(invocation)))
    .some((arguments_) => arguments_ !== undefined && hasAnOptionAfterItsPattern(arguments_));
  return optionAfter
    ? "git grep reads its options before its pattern: an option after the pattern is read as a revision. Write every option before the pattern (CLAUDE.md, What is forbidden)."
    : undefined;
}

function handsAPrivateIndexToTheCheck(command) {
  const shell = outsideHeredocsAndSingleQuotes(command);
  return /(^|[\s;&|(])(export\s+)?GIT_INDEX_FILE=/.test(shell) && /(scripts\/check\.sh|spec\/tools\/check\.py)/.test(shell)
    ? "scripts/check.sh and spec/tools/check.py write the index they run on, so a private index handed to them comes back holding HEAD's entries. Run them on the worktree's own index, and the private index on git add -N and the rules test alone (.claude/agents/builder.md, Limits)."
    : undefined;
}

function runsTheBrowserTestsByAFilter(command) {
  return invocationsOf(command, "scripts/playwright.sh").some((invocation) => /\s--filter(\s|=|$)/.test(invocation))
    ? "scripts/playwright.sh takes --test <constant> or --all and no --filter (CLAUDE.md, How you work)."
    : undefined;
}

function searchesWithGrepInclude(command) {
  return /(^|[\s;&|(])grep\s[^\n|;&]*--include/.test(command)
    ? "A search of the repository is git grep, its options before the pattern, never grep --include (CLAUDE.md, How you work)."
    : undefined;
}

function startsCodexWithItsInputOpen(command) {
  const starts = /(^|[;&|]\s*|\bcaffeinate\s+(-\w+\s+)*)codex exec\b/.test(command);
  return starts && !/<\s*\/dev\/null/.test(command)
    ? "codex exec reads its input and waits on it: start it with < /dev/null (CLAUDE.md, How you work)."
    : undefined;
}

function outsideHeredocsAndSingleQuotes(command) {
  const lines = command.split("\n");
  const kept = [];
  let until = "";
  for (const line of lines) {
    if (until !== "") {
      if (line.trim() === until) until = "";
      continue;
    }
    kept.push(line.replace(/'[^']*'/g, "''"));
    const heredoc = /<<-?\s*['"]?([A-Za-z_][A-Za-z0-9_]*)['"]?/.exec(line);
    if (heredoc !== null) until = heredoc[1];
  }
  return kept.join("\n");
}

function splitsAVariableIntoWordsAsBashDoes(command) {
  const shell = outsideHeredocsAndSingleQuotes(command);
  const splits =
    /(^|[\s;&|(])set\s+--\s+\$\{?[A-Za-z_]/.test(shell) ||
    /(^|[\s;&|(])for\s+[A-Za-z_][A-Za-z0-9_]*\s+in\s+\$\{?[A-Za-z_]/.test(shell) ||
    /(^|[;&|]\s*|\n\s*)\$\{?[A-Za-z_][A-Za-z0-9_]*\}?[ \t]+[^=\s]/.test(shell);
  return splits
    ? "zsh does not split a variable into words as bash does: `set -- $name`, `for x in $name` and a command held in a variable each run as one word here. Write the words out, or run it as a bash script (CLAUDE.md, How you work)."
    : undefined;
}

function restoresAFileFromTheIndex(command) {
  const fromTheIndex = invocationsOf(outsideHeredocsAndSingleQuotes(command), "git ").some(
    (invocation) =>
      /^git(\s+-C\s+\S+)?\s+checkout(\s+-[A-Za-z-]+)*\s+--(\s|$)/.test(invocation) ||
      (/^git(\s+-C\s+\S+)?\s+restore(\s|$)/.test(invocation) && !/\s(--source|-s|--staged|-S)(\s|=|$)/.test(invocation)),
  );
  return fromTheIndex
    ? "git checkout -- <path> and git restore <path> take the file from the index, not from HEAD, so a file staged since keeps its staged text. Name the commit: git checkout HEAD -- <path> (CLAUDE.md, What is forbidden)."
    : undefined;
}

function substitutesABacktickedText(command) {
  return outsideHeredocsAndSingleQuotes(command).replace(/\\`/g, "").includes("`")
    ? "A backtick outside single quotes runs the text it holds as a command. Write $(...) for a substitution, and put Markdown with backticks in single quotes or a file (CLAUDE.md, What is forbidden)."
    : undefined;
}

function assignsTheVariablePath(command) {
  const shell = outsideHeredocsAndSingleQuotes(command);
  const start = String.raw`(^|[;&|(]\s*|\n\s*|\b(do|then|else|while|until)\s+)`;
  const assigns =
    new RegExp(start + String.raw`((export|local|typeset|declare|readonly)\s+)?path=`).test(shell) ||
    new RegExp(start + String.raw`for\s+path\s+in(\s|$)`).test(shell) ||
    new RegExp(start + String.raw`(IFS=\S*\s+)?read(\s+-[A-Za-z]+)*(\s+[A-Za-z_][A-Za-z0-9_]*)*\s+path(\s|;|$)`).test(shell);
  return assigns
    ? "zsh ties the variable path to PATH: an assignment to path, a loop over it or a read into it leaves the shell finding no command. Name the variable file or entry (CLAUDE.md, What is forbidden)."
    : undefined;
}

function readsAMachinesCredentials(command) {
  return /(~|\$\{?HOME\}?|\/Users\/[^/\s'"]+)\/(\.nuget\/NuGet\/|\.config\/NuGet\/|\.npmrc([^A-Za-z0-9_-]|$))/.test(command)
    ? "A machine's NuGet and npm configuration hold clear-text tokens, and an agent read one into its transcript on 2026-11-11 (spec/NOTES.md). Read the repository's nuget.config instead (CLAUDE.md, What is forbidden)."
    : undefined;
}

function readsAModifierAfterABareName(command) {
  return /\$(?:[A-Za-z_][A-Za-z0-9_]*|[0-9]):(?:[aAehlPrstu&]|g[s&])/.test(outsideHeredocsAndSingleQuotes(command))
    ? "zsh reads a letter after a bare $name and a colon as a modifier: $c:spec is a substitution and $c:h the head. Write ${name}: (CLAUDE.md, How you work)."
    : undefined;
}
