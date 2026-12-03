# Decisions: the process, the team and the skills

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-26 (verbatim in `spec/NOTES.md`): the mistakes log stays short enough to stay in context, each kind
  of mistake with what stops it and no count. A mistake is fixed where it is found, a kind no row names gets a row, and
  no rule line is written for each mistake. It replaces the counts and the holder's rung of 2026-11-12, 2026-11-14 and
  2026-11-23, and `scripts/land-unit.sh` carries and checks no count.
- The owner, 2026-11-05: work survives compaction. A correction is written here and in `spec/NOTES.md` the
  turn it is given, and the compact hook prints this section.
- The owner, 2026-11-10: "u made it look like serval time that it was easy and SF will work without any issues". A
  new direction is put to the owner with its cost and its risks beside its evidence, never with the evidence alone.
- The owner, 2026-11-10, at gate 2: "run few experiments with software devs about their authoring experience and
  consider but core design don't take 90 degree turn - it's about bringing more finished and polished questions to
  me". A form goes to the owner after authoring experiments have polished it, and no experiment turns the core design.
- The owner, 2026-11-10, gate 2's G13: a form the spec deferred to gate 2 is approved at what its line writes, the form
  or default it states, else the door as the POC or spec/api compiles it; an item with neither comes back to the owner
  with a form before the unit that builds it.
- The owner, 2026-11-06, said several times: never just agree. An example the owner gives is an example, not the
  rule ("my 500 was an example"). Think each piece of advice and each gap through against the evidence, and
  disagree with the reason where it does not hold: that is the job. This feedback is never lost.
- The owner, 2026-11-07, on 17a's report: "when you say not exercise, this is a hatchword to make mistakes or drift". A
  unit's report carries no "not exercised" line: what the spec decides for the unit's door is built and proven in that
  unit, or the unit is not reported done. 17a reported done with `Set` taking text only; unit 17b builds the members
  D9.6, D9.10, D9.19 and D9.4 decide. An environment the POC lacks (net48) is a work item with its unit, not a caveat.
- The owner, 2026-11-08, on schema.md left behind the HTTP decisions and N10.7 drifted from D10.14's retry: a drift is a
  big mistake, caught or not. A decision changes in one commit with every place that carries its meaning: its D and N
  lines, its question's schema nodes, `spec/Core/schema.md`, the TLA+ specs, `spec/api` and this file; the unit's report
  names each one it touched, and why each other one stands. A green check proves only what it compares.
- The owner, 2026-11-11, ending a session that lost the owner's trust (verbatim in `spec/NOTES.md`): "you have TLA plus.
  You have proved everything"; "no low quality and low confidence even medium stuff goes through"; an analyzer is
  written at the highest quality, "not a throw against the wall"; "this whole weeks of effort is to produce quality", so
  the spec's work is used "unless there is bug fix with the knowledge and quality bar being held"; "i can not repeat all
  the feedback i have given over the days"; the rewrite goes on "but not like this". That session put 4,307 of the 4,828
  lines it added into `spec/tools/check.py` and its plants, wrote three of U2's four harness tests against rules the
  same file states, and called a question the specs answer low confidence. So: the spec's work is used as it stands, and
  a change to it is a bug fix made with its knowledge and at its bar; an analyzer and a test rule are written to the
  highest bar, as 2026-11-06's decision states it; the owner's feedback is read from this section, `spec/NOTES.md` and
  the lead's memory, and is never asked for again. The lead's rules from it, each the owner's to change: a line enters a
  spec file or a test only after the rules its file states are read against it; a question the TLA+ specs, the
  principles or the owner's decisions answer is decided from them and held; `spec/tools/check.py` and its plants change
  only where a check reports wrongly on correct content or passes a defect met in content, each fix with a refused and
  an accepted plant, and a new check waits for the owner's yes; no agent words a rule, and an agent decides only the
  forms its own task meets, by quality (the owner's words of 2026-11-14, root CLAUDE.md's forks section); a fork takes
  one bounded task and is landed or dropped in its session; a unit is committed on its own full check and its own
  rules test; progress is the open queue shrinking toward U1's cut.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): "put these in project local claude.md as per best practice,
  tighten the quality repeatable loop". A rule for one kind of file lives in a path-scoped file under `.claude/rules`,
  loaded where it applies (`.claude/rules/analyzers.md`); what every unit keeps is root CLAUDE.md's, which a session
  re-reads after a compaction: the pins rule, and one loop of seven steps in its Spec-first section, each exit a
  line a tool printed. The loop replaces Workflow's five states and holds what a prompt had to repeat: read before
  writing, decide from the proof in hand, one meaning with every carrier, a rule proven by a refused and an accepted
  case, the full check at the committed head before the push, a mistake said in one line. The cut rewrites that file
  within Claude Code's 200-line guide; until then it holds the redesign's sections too.
- The owner, 2026-11-11 (five messages, verbatim in `spec/NOTES.md`): the rewrite states its standards so that each
  question has one answer in one place. For each kind of test: what it is, what it proves, what it prevents, its
  quality standard, the one repeatable command that runs it and when it applies. The kinds are the architecture tests,
  the Playwright tests with their project's own enforced standard, and "a module level pure tests for public surface";
  "Tests will never ever test implementation or internals (intenal exposure is forbidden)." The TypeScript runtime
  answers the same: its standards, its lint rules, its pure tests, its folder's own rule file. "every project is
  vertically sliced namespaced logically." "TLA+ proved it, it is central governing pience of re-write." Root
  CLAUDE.md says how it governs encapsulation, TLA+, the map and the doors, and how each bad practice is stopped; the
  tree's view from above shows the architecture on one screen; each standard says how drift is stopped and how the
  confidence of a piece of work is determined. "now all these things are not meant to cause paranoie and waste and
  un-necessery waits and fear based engineering": a standard is held by the tool on its rung, a piece of work is
  proven once on the rung that holds it, and no guard is added for a defect nobody met. A module's pure tests take
  the place the plan gave PlanTests and vitest as feedback. The plan's first page, `spec/REWRITE.md` section 1, root
  CLAUDE.md and each project's own rule file state it. The owner's order for it, the same hour: "Please write a structured list of every aspect of
  re-write, with project, quality enforcement, session handof when and why, how to begin..how to reorient", and
  "Answer every single question with certainity and have the setup in place, test the whole govervance of re-write
  then only talk to me. You are 100% allowed to disagree with me when you have a genuine argument". So the lead
  answers each question in the tree, puts each standard's enforcement in place, proves each enforcement by a refused
  and an accepted case, and reports to the owner once, when all of it stands; a disagreement is stated with its
  argument where it arises.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): governance is closed in a session of its own. "Prepare a
  handoff for a dedicated session where the govervance become a closed topic. Governance must establish feedback look
  as in flip notes, u corrected forks mistakes", each "linked to claude. so that we are not going in circles". So
  every correction has one home where the work happens: a reversal of the lead's ("flips must be linked to
  claude.mds...as in if flip apply to tests then there..."), a fork's or an agent's mistake the lead corrected, a
  mistake of a session and an owner's correction each become a rule line in the rule file that owns the subject, and
  the record of it names that file. The framework's projects hold one simple rule for code that compiles for net48
  and net10.0 in their own rule file ("a simple rule will solve that for ever in local project"). When and where a
  fork is used is stated once, since "all of that is known at this point after extensive sessions, pocs, tla+ work".
  A gap is closed and proven, or it is open: "do not read closing the gaps as if you can or use this an execure as
  best effort. Prove your goverance work". The delivery loop is this Mac's: "you will use local mac for faster
  delivery loop, once rewrite is done CI can pass its results, no need to hedge and buy time into that"; a run of CI
  and a number measured there gate no unit. A fork's result is proven by the command its task names, run once where
  it lands, and of a check that costs what the work costs: "if you going to spend same amount of time checking then
  do it yourself".
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`), on the governance session's cold read and on every review:
  "don't make it so that every review or whatever the strategy you are using keep bringing issues and becomes an
  infinite loop, and then it drift, and then it becomes its own work." A review is bounded before it starts: a
  fixed list of questions, each with the answer that passes. A finding is an answer that fails, and nothing else. A
  failed answer is fixed in the page it was read from and asked once more; after that second reading the review
  ends, and what still fails goes to the owner in one line. What a reviewer raises outside its list is not worked:
  it is one line to the owner. The governance session's work list closes when its inventory is written; an item
  joins it after that only for a defect met while doing a listed item. The one round is no net for the writer: "tell
  the first agent, either you or fork whoever writes that don't throw over the wall to one round we have, because
  that is all bad behaviors that that agent will check and I will fix. I expect quality work on the first run."
  Whoever writes a page or a piece of code, the lead or a fork, finishes it to the full bar before it is read.
- The owner, 2026-11-12 (verbatim in `spec/NOTES.md`): "keep the log of mistaks sir, and make sure u have a way a to
  continusuly improve as we progress". So every mistake is an entry of `spec/MISTAKES.md`, written the turn it is
  found: what was written or done, where it was caught, what it cost, its cause as a class, and what holds the
  class. The way the work improves is the class: a class met a second time is held too low, so in that unit it moves
  up a rung, from a rule line to a step whose result a commit shows, from that step to a tool with its cases, and a
  rung that needs the owner's yes goes to the owner in one line with its cost. A piece begins by reading the
  classes, and a handoff reports the entries since the last one by class. It replaces the line of root CLAUDE.md
  that let a correction a rule already stated add nothing: two mistakes of 2026-11-11 and 2026-11-12 had one cause,
  and that line recorded the second as no news.
- The owner, 2026-11-12 (verbatim in `spec/NOTES.md`), after the lead had called the conformance app many sessions
  of work: "My expectation is that TLA plus proves the schema, POCs, main, everything is in place, and you sort of
  taking hell of a time." Then: "Quality has to stay. Quality comes from action, not too much thinking. Too much
  thinking just slows you down. That is what fear-based behavior is." The design is in place and what is left is
  execution: a line is read, the code is written and its proof is run. No status counts sessions or calls the size
  of the work a problem, and a question the lines answer is not turned over twice. The gate, the proofs and the
  commit's discipline stay as they are.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), leaving for eight to ten hours: "if a decision is needed,
  Quality and fable xhigh will decide with tla+ - step back and do the right - never do the hack". A decision the work
  needs while the owner is away goes to a Fable agent at xhigh and is decided by quality from the TLA+ specs, the lead
  landing it from the answer read at the source, as root CLAUDE.md's forks section states, and none is taken by a
  shortcut around the spec. The lead's reading, the owner's to overrule: a decision on a principle, a closed rule or
  the scope still goes to the owner as one line, as root CLAUDE.md's loop states.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), on a status and on the hedges check's stop: "you can keep
  reporting [TLA+], but you gotta be specific what you're saying and how many units are left", and "Replace it with
  must." A status says what works, how many of the plan's units are left and what of the unit in work is left, each by
  its count, and a TLA+ run by its spec, what it reads and its count (root CLAUDE.md's Sessions). `should` in the
  spec's prose, a quote of the owner's among it, is written `must`; `spec/NOTES.md` keeps the owner's words as said.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), on the pace: "you are using it as an excuse to just slow the
  delivery", "I'll go with your recommendations", and "Mistakes are supposed to be caught very quickly, not that they
  become their own maintenance." The lead's faults, measured since the cut: 134 of 323 commits were STATE commits, a
  morning went to the isolation of TLA+ mutants, and the log of mistakes grew to 903 lines; one working behavior, the
  thin path. Decided: a push lands a unit or ends a session, behind the full check; the isolation is run no more;
  `spec/MISTAKES.md` counts each mistake in its kind; a decision that follows from a yes of the owner's is the lead's,
  stated as done.
- The lead, 2026-11-15, on the owner's words of 2026-11-14 ("I'll go with your recommendation ... you keep bringing up
  these issues which you can decide for yourself pretty easily. The quality must hold.") and of 2026-11-15 ("But
  exactly wait on my direction after all this time."): a form, a wording or a harness setting no line writes, which
  G13 sent back to the owner, is the lead's, decided from the spec, the POCs and the TLA+ specs by quality and
  recorded as one line; only a principle, a closed rule or the scope goes to the owner, as root CLAUDE.md states.
- The owner, 2026-11-18, after the lead reported that the hook a compaction runs printed a file of the lead's private
  folder (verbatim in `spec/NOTES.md`): "It shouldn't be reading your private files, sir." It reads inside the repo:
  "That's not the right way." And of the process: a "state machine, so that it is crystal clear". So nothing
  a session reads to resume lives outside the repo: `HANDOFF.md` is the handoff, the tracked `.claude/settings.json`
  holds the hook that prints it after a compaction, and the survival check reads both. The process is one state
  machine, the table of `.claude/rules/process.md`, which `scripts/state.py` reads as its data: each state, what
  holds in it, what is read first, the one command that leaves it, its exit line and where a failure goes. The
  lead's line within it, the owner's to change: the lane's scripts leave a changed `HANDOFF.md` alone, so its queue
  is edited while a unit lands and goes out with the next push.
- The owner, 2026-11-18, of that machine (both verbatim in `spec/NOTES.md`): "Is there a mistake read part of the state
  machine? How it gets logged, how it gets read, what is read by you, what is read by agents, is there any
  difference? Document that whole process", and "If you are handing out work to agents, have it that as a part of the
  state machine. Is the scope and the outcomes defined? Definition of done is clear. And then when it returns work,
  what is the steps?" So a unit's landing folder holds the files the machine reads: "brief.md" before any work, its
  six parts Scope, Rules, Outcome, Done, Commands and Reply, the one thing an agent is handed beside its definition and the
  lead's own for a unit of its own; an agent's "reply.md"; and the lead's "read.md", its steps when work returns,
  ending in a verdict to land, to send back or to drop. `scripts/land-unit.sh` lands a unit only while the script
  reads it as ready. A mistake is logged on a failure and at a return, one count in its kind, and read at every
  start, where the hook prints each kind with its count; `HANDOFF.md` lists each kind that grew since the last push.
  The process file states who reads what, the lead, a Claude agent and Codex, and what shows it.
- The owner, 2026-11-18, the same hour (verbatim in `spec/NOTES.md`): "What other steps are missing? How about quality
  rules? Do they matter to you? how my nodes are gonna be followed up, how you're gonna apply them to quality rules if
  they belong to it, where you're gonna keep the decisions. So it cannot be one bulky file. So state machine has to be
  accurate and optimized, not a hellhole." So the machine names each step that was missing. A note of the owner's is
  an entry of the notes block of `HANDOFF.md` the turn it arrives, with its kind, its home and its follow-up, and the
  script prints one that lacks any; a quality rule's home is the rule file of its kind of file and a tool on its
  rung. A brief names, under "Rules", the rule files and the decisions its unit reads. CI's jobs at the pushed
  commit are a state, read by `scripts/ci.py`. Each file a reader is given has one job and a limit of lines, and
  the script prints one that is over: this file among them, 2,000 lines whose newest decisions the harness does
  not show a reader, so its decisions are split by module, word for word, by the unit that follows this one.
- The owner, 2026-11-18, on the machine as built (verbatim in `spec/NOTES.md`): the mistakes are condensed past a
  threshold "so that LLMs can comply with it"; "The quality rules must be read"; "TLA plus is the central piece, but
  don't waste time in process and get nothing done"; "Leave some room for agents to work and for yourself to work";
  "If it doesn't work in the state machine, then change it. Don't wait for my commands as long as it doesn't lower
  the quality of the framework"; and of a fault in an agent's work, "clearly you gave a task and you didn't give the
  instructions. If that happens, that's on you", and it goes into the process. So: `spec/MISTAKES.md` has a
  limit of lines and of ten kinds, and past it a unit condenses it; a brief's "Rules" name, by path, the rule
  files, the decisions and the TLA+ spec of each ordering its unit meets, and the script reads a brief that names
  no file the repo holds as unbriefed; the machine holds the hand-offs alone and adds no step that proves nothing;
  the lead re-evaluates the machine when ten units have landed since it changed, or when a state fails the work,
  and changes it without waiting for the owner, never lowering the framework's quality bar; and a fault in
  returned work is held against the brief first, the lead's mistake where the brief did not give the instruction,
  with the missing line added to the process file, the agent's definition or the rule file that owns it.
- The owner, 2026-11-18, after a unit's delivery proof stopped before its browser step (verbatim in `spec/NOTES.md`):
  "the browser never ran because your process was wrong ... Get it into the process." Mistakes are to be few. The
  unit had been built on a base where its own proof command was red for a cause another unit fixes. So a brief's
  "Done" holds a line "At the base:", what each proof command printed at the base before any work, and the script
  reads a brief without it as unbriefed; a unit whose command is red there for a cause outside it names the unit
  that fixes the cause on a line "After:", is read as waiting, and is landed only once that unit has landed and its
  own proof has run on the new head.
- The owner, 2026-11-18, on the machine as the lead had written it, one table with sentences around it and checks
  hidden in its script (verbatim in `spec/NOTES.md`): "I thought you were doing state machine. You are back to writing
  plain instructions again." So `.claude/rules/process.md` is tables alone: six tracks whose rows are states in the
  order they are tested, each with its guard by name, what is read first, the command that leaves it, its exit line,
  the state it goes to and where a failure goes; and one table that says what the script checks for each guard.
  `scripts/state.py` interprets those tables, runs each guard by the function of its name, and stops where a guard
  stands on one side alone. A rule of the process is a row or a guard, never a sentence beside the table.
- The owner, 2026-11-18 (verbatim in `spec/NOTES.md`): "I want you to build a skill out of that TLA plus and schema,
  which will be used by every consumer as well", and of what it is, "a guiding principle for any developer to write any
  complex app by simple decisions, because it has a map, right? It has clear names, right?" The skill is
  `.claude/skills/build-a-screen/SKILL.md`: a decision map, section by section a question a developer asks, each
  answered by one door as the PublicAPI text names it, the meaning that decides between two doors, the TLA+
  invariant that fixes an ordering and a landed view that shows it. It holds no feature of any one app and no list
  of combinations, which are an app's own spec. Its examples are copied whole from views a browser test runs.
