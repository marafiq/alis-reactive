---- MODULE Run ----
EXTENDS Naturals, Sequences, FiniteSets

CONSTANT Mutant

Mutants == {"none", "EnclosingRunsOn", "AlwaysYields", "ChainHandlers", "AfterIfReadsBefore", "StopSkipsFinally",
            "StopRunsOn", "AbortRunsTheRoute", "AbortRunsUnloadedFinally", "UnwindRestartsFinally",
            "DefaultFinallyFirst", "DisposeSkipsRelease", "DisposeAwaitsFinally",
            "CutAtTheNextWait", "TopOnlyFinallyAtTheAbort", "TopOnlyFinallyAtTheAwait", "DisposeReadsTheFirstReason",
            "DisposedAttemptSends", "ReplaceCutsTheFinallysRequest", "SecondBeginsInTheRaise", "ErrorEscapesRun",
            "ErrorSparesItsFinally", "BranchRaiseBeginsAtOnce", "ReplacedJoinAwaitsItsSettle", "DisposedJoinAwaitsItsSettle",
            "ForkGoesOnAfterTheCut", "BranchRunsOnAfterItsCut"}

ASSUME Mutant \in Mutants

Stmt(k, y, n, l, r, f, d) == [k |-> k, yes |-> y, no |-> n, loading |-> l, route |-> r, finally |-> f, defaults |-> d]

Leaf(k) == Stmt(k, <<>>, <<>>, <<>>, <<>>, <<>>, FALSE)

Leaves == {Leaf("write"), Leaf("await"), Leaf("stop")}

Short == {<<>>} \cup {<<s>> : s \in Leaves}

Quiet == {<<>>, <<Leaf("write")>>, <<Leaf("await")>>, <<Leaf("stop")>>,
          <<Stmt("if", <<Leaf("await")>>, <<>>, <<>>, <<>>, <<>>, FALSE), Leaf("write")>>,
          <<Stmt("request", <<>>, <<>>, <<>>, <<Leaf("write")>>, <<>>, FALSE), Leaf("write")>>}

InnerLoading == {<<>>, <<Leaf("await")>>, <<Leaf("stop")>>}

Inner == Leaves
    \cup {Stmt("if", y, n, <<>>, <<>>, <<>>, FALSE) : y \in Short, n \in Short}
    \cup {Stmt("request", <<>>, <<>>, l, r, f, d) : l \in InnerLoading, r \in Short, f \in Quiet, d \in BOOLEAN}

Body == {<<>>} \cup {<<s>> : s \in Inner} \cup {<<s, t>> : s \in Inner, t \in Leaves}

Outer == {Stmt("if", y, n, <<>>, <<>>, <<>>, FALSE) : y \in Body, n \in Short}
    \cup {Stmt("request", <<>>, <<>>, l, r, f, d) : l \in Short, r \in Body, f \in Quiet, d \in BOOLEAN}

Programs == {<<s, Leaf("write")>> : s \in Outer}

Seconds == {<<Leaf("write")>>, <<Leaf("await"), Leaf("write")>>}

DefaultFinally == <<Leaf("await"), Leaf("write")>>

Throw == Leaf("error")

Throwing == {<<Throw, Leaf("write")>>, <<Leaf("await"), Throw, Leaf("write")>>}

Fragile == {<<Leaf("write")>>} \cup Throwing

ThrowsWhileLoading == {Stmt("request", <<>>, <<>>, <<Throw, Leaf("write")>>, <<Leaf("write")>>, <<Leaf("write")>>, d) : d \in BOOLEAN}

FailingInner == ThrowsWhileLoading
    \cup {Stmt("request", <<>>, <<>>, <<>>, r, f, d) : r \in Fragile, f \in Fragile, d \in BOOLEAN}

FailingBody == Fragile
    \cup {<<s, Leaf("write")>> : s \in FailingInner}
    \cup {<<Stmt("if", y, <<>>, <<>>, <<>>, <<>>, FALSE), Leaf("write")>> : y \in Throwing}

FailingFinally == Fragile
    \cup {<<Stmt("request", <<>>, <<>>, <<>>, <<Throw, Leaf("write")>>, <<>>, FALSE), Leaf("write")>>}

FailingOuter == ThrowsWhileLoading
    \cup {Stmt("request", <<>>, <<>>, <<>>, r, f, d) : r \in FailingBody, f \in FailingFinally, d \in BOOLEAN}

Failing == {<<s, Leaf("write")>> : s \in FailingOuter}

BranchBodies == {<<Leaf("write")>>, <<Leaf("await"), Leaf("write")>>,
                 <<Stmt("request", <<>>, <<>>, <<>>, <<Leaf("write")>>, <<Leaf("await"), Leaf("write")>>, FALSE), Leaf("write")>>}

Forks == {<<Stmt("request", <<>>, <<>>, <<>>, <<Stmt("all", one, two, <<>>, <<>>, <<>>, FALSE), Leaf("write")>>, f, FALSE), Leaf("write")>> :
              one \in BranchBodies, two \in BranchBodies, f \in {<<Leaf("write")>>, <<Leaf("await"), Leaf("write")>>}}

Handlers == {1, 2}

Branches == {3, 4}

Drivers == Handlers \cup Branches

Parts(h) == IF h = 1 THEN {1} \cup Branches ELSE {h}

RunOf(d) == IF d \in Branches THEN 1 ELSE d

NoStmt == Leaf("none")

FinallyRoles == {"finally", "defaultFinally"}

FirstRole == IF Mutant = "DefaultFinallyFirst" THEN "defaultFinally" ELSE "finally"

Frame(k, body, path, role, node, state) ==
    [k |-> k, body |-> body, i |-> 1, path |-> path, role |-> role, state |-> state, abrupt |-> FALSE, node |-> node,
     loadedOwn |-> FALSE, loadedDefaults |-> FALSE, holds |-> FALSE]

BlockFrame(body, path, role) == Frame("block", body, path, role, NoStmt, "none")

RequestFrame(node, path) == Frame("request", <<>>, path, "none", node, IF node.defaults THEN "defaultLoading" ELSE "loading")

AllFrame(node, path) == Frame("all", <<>>, path, "none", node, "fork")

VARIABLES prog, defaultLoading, defaultFinally, stack, status, turn, active, writes, awaitsRan, stopped, ranAfterStop, ranAfterAbort,
          ranWhilePending, pending, loaded, finallies, held, aborted, cutDefaultFinally, abortNesting, deepest, innerStopped,
          finallyEnded, cutInStep, escalated, keptInBranch, cutInBranch, attemptCut, finallysRequestRouted,
          newRun, owed, early, erred, branchCut

vars == <<prog, defaultLoading, defaultFinally, stack, status, turn, active, writes, awaitsRan, stopped, ranAfterStop, ranAfterAbort,
          ranWhilePending, pending, loaded, finallies, held, aborted, cutDefaultFinally, abortNesting, deepest, innerStopped,
          finallyEnded, cutInStep, escalated, keptInBranch, cutInBranch, attemptCut, finallysRequestRouted,
          newRun, owed, early, erred, branchCut>>

RECURSIVE MarkFrom(_, _, _, _), MarkStmt(_, _, _)

MarkFrom(b, i, p, f) ==
    IF i > Len(b) THEN [marked |-> {}, flag |-> f]
    ELSE LET s == MarkStmt(b[i], p \o <<i>>, f)
             rest == MarkFrom(b, i + 1, p, s.flag)
         IN [marked |-> s.marked \cup rest.marked, flag |-> rest.flag]

MarkStmt(s, p, f) ==
    CASE s.k = "write" -> [marked |-> IF f THEN {p} ELSE {}, flag |-> f]
      [] s.k = "await" -> [marked |-> {}, flag |-> TRUE]
      [] s.k = "stop" -> [marked |-> {}, flag |-> f]
      [] s.k = "error" -> [marked |-> {}, flag |-> f]
      [] s.k = "if" ->
           LET y == MarkFrom(s.yes, 1, p \o <<1>>, f)
               n == MarkFrom(s.no, 1, p \o <<2>>, f)
           IN [marked |-> y.marked \cup n.marked, flag |-> IF Mutant = "AfterIfReadsBefore" THEN f ELSE y.flag \/ n.flag]
      [] s.k = "all" ->
           LET y == MarkFrom(s.yes, 1, p \o <<1>>, f)
               n == MarkFrom(s.no, 1, p \o <<2>>, f)
           IN [marked |-> y.marked \cup n.marked, flag |-> y.flag \/ n.flag]
      [] OTHER ->
           LET d == MarkFrom(IF s.defaults THEN defaultLoading ELSE <<>>, 1, p \o <<4>>, f)
               l == MarkFrom(s.loading, 1, p \o <<1>>, d.flag)
               r == MarkFrom(s.route, 1, p \o <<2>>, TRUE)
               z == MarkFrom(s.finally, 1, p \o <<3>>, TRUE)
               y == MarkFrom(IF s.defaults THEN defaultFinally ELSE <<>>, 1, p \o <<5>>, TRUE)
           IN [marked |-> d.marked \cup l.marked \cup r.marked \cup z.marked \cup y.marked, flag |-> TRUE]

Marked(program) == MarkFrom(program, 1, <<>>, FALSE).marked

Init ==
    /\ \/ /\ prog \in {[h \in Handlers |-> IF h = 1 THEN first ELSE second] : first \in Programs, second \in Seconds}
          /\ defaultFinally = DefaultFinally
          /\ defaultLoading \in {<<>>, <<Leaf("await")>>}
       \/ /\ prog \in {[h \in Handlers |-> IF h = 1 THEN first ELSE second] : first \in Failing, second \in Seconds}
          /\ defaultFinally \in {DefaultFinally} \cup Throwing
          /\ defaultLoading \in {<<>>, <<Leaf("await")>>}
       \/ /\ prog \in {[h \in Handlers |-> IF h = 1 THEN first ELSE <<Leaf("write")>>] : first \in Forks}
          /\ defaultFinally = DefaultFinally
          /\ defaultLoading = <<>>
    /\ stack = [d \in Drivers |-> <<>>]
    /\ status = [d \in Drivers |-> "idle"]
    /\ turn = "idle"
    /\ active = 0
    /\ writes = {}
    /\ awaitsRan = [h \in Handlers |-> 0]
    /\ stopped = [d \in Drivers |-> FALSE]
    /\ ranAfterStop = [d \in Drivers |-> FALSE]
    /\ ranAfterAbort = FALSE
    /\ ranWhilePending = [d \in Drivers |-> FALSE]
    /\ pending = [d \in Drivers |-> FALSE]
    /\ loaded = [h \in Handlers |-> {}]
    /\ finallies = [h \in Handlers |-> <<>>]
    /\ held = [h \in Handlers |-> 0]
    /\ aborted = "no"
    /\ cutDefaultFinally = FALSE
    /\ abortNesting = 0
    /\ deepest = 0
    /\ innerStopped = FALSE
    /\ finallyEnded = [h \in Handlers |-> {}]
    /\ cutInStep = FALSE
    /\ escalated = FALSE
    /\ keptInBranch = FALSE
    /\ cutInBranch = FALSE
    /\ attemptCut = FALSE
    /\ finallysRequestRouted = FALSE
    /\ newRun = "none"
    /\ owed = {}
    /\ early = FALSE
    /\ erred = {}
    /\ branchCut = FALSE

InTurn == turn \in {"h1", "h2"}

Top(h) == stack[h][Len(stack[h])]

Below(h) == SubSeq(stack[h], 1, Len(stack[h]) - 1)

Unwinding(s) == \E j \in 1..Len(s) : s[j].role \in FinallyRoles \/ s[j].abrupt

TopIsFinally(s) == s # <<>> /\ s[Len(s)].k = "block" /\ s[Len(s)].role \in FinallyRoles

InFinally(s, place) ==
    IF (place = "abort" /\ Mutant = "TopOnlyFinallyAtTheAbort") \/ (place = "await" /\ Mutant = "TopOnlyFinallyAtTheAwait")
      THEN TopIsFinally(s)
      ELSE \E j \in 1..Len(s) : s[j].k = "block" /\ s[j].role \in FinallyRoles

IsFinallyBlock(s, j) == s[j].k = "block" /\ s[j].role \in FinallyRoles

OutermostFinally(s) ==
    IF \E j \in 1..Len(s) : IsFinallyBlock(s, j)
      THEN CHOOSE j \in 1..Len(s) : IsFinallyBlock(s, j) /\ \A i \in 1..(j - 1) : ~IsFinallyBlock(s, i)
      ELSE Len(s) + 1

Abrupt(s) == [j \in 1..Len(s) |-> IF s[j].k = "request" /\ (j < OutermostFinally(s) \/ Mutant = "ReplaceCutsTheFinallysRequest")
                                    THEN [s[j] EXCEPT !.abrupt = TRUE] ELSE s[j]]

Owed(s) == {[node |-> s[j].path, layer |-> "own"] : j \in {i \in 1..Len(s) : s[i].k = "request" /\ s[i].loadedOwn}}
    \cup {[node |-> s[j].path, layer |-> "defaults"] : j \in {i \in 1..Len(s) : s[i].k = "request" /\ s[i].loadedDefaults}}

Begun(layers, ran) == \E i \in 1..Len(ran) : ran[i] \in layers

RECURSIVE Unwound(_, _)

Unwound(s, byAbort) ==
    IF s = <<>> THEN <<>>
    ELSE LET t == s[Len(s)]
             rest == SubSeq(s, 1, Len(s) - 1)
             at(state) == Append(rest, [t EXCEPT !.state = state, !.abrupt = TRUE])
         IN IF t.k = "block" \/ t.state = "defaultLoadingRunning" THEN Unwound(rest, byAbort)
            ELSE CASE t.state \in {"loadingRunning", "route", "routeRunning"} ->
                        IF Mutant = "StopSkipsFinally" /\ ~byAbort THEN at("after")
                        ELSE Append(rest, [t EXCEPT !.state = "finally", !.abrupt = TRUE,
                                              !.loadedOwn = @ \/ (byAbort /\ t.state = "loadingRunning"
                                                                   /\ Mutant = "AbortRunsUnloadedFinally")])
                   [] t.state = "finallyRunning" ->
                        at(IF Mutant = "UnwindRestartsFinally" /\ ~t.abrupt THEN "finally" ELSE "defaultFinally")
                   [] t.state = "defaultFinallyRunning" /\ Mutant = "UnwindRestartsFinally" /\ ~t.abrupt -> at("defaultFinally")
                   [] OTHER -> at("after")

Stopped(s) == IF Mutant = "StopRunsOn" THEN SubSeq(s, 1, Len(s) - 1) ELSE Unwound(s, FALSE)

Following(role) ==
    CASE role = "defaultLoading" -> "loading"
      [] role = "loading" -> "attempt"
      [] role = "route" -> "finally"
      [] role = FirstRole -> "defaultFinally"
      [] OTHER -> "after"

Ended(f, rest) ==
    IF rest = <<>> \/ f.role = "branch" THEN rest
    ELSE LET r == rest[Len(rest)]
         IN Append(SubSeq(rest, 1, Len(rest) - 1),
                   [r EXCEPT !.state = Following(f.role), !.loadedOwn = @ \/ f.role = "loading",
                             !.loadedDefaults = @ \/ f.role = "defaultLoading"])

Drivable(st) ==
    LET running == {d \in Parts(1) : st[d] = "running"}
    IN IF running = {} THEN {0} ELSE IF running \cap Branches # {} THEN running \cap Branches ELSE running

Joined(st) == \A b \in Branches : st[b] \in {"idle", "ended"}

WaitsAtItsJoin == status[1] = "waiting" /\ stack[1] # <<>> /\ Top(1).k = "all"

JoinAwaitsItsSettle(cause) ==
    \/ Mutant = "ReplacedJoinAwaitsItsSettle" /\ cause = "replace"
    \/ Mutant = "DisposedJoinAwaitsItsSettle" /\ cause = "dispose"

StepsOut(d, s, st) ==
    LET left == [status EXCEPT ![d] = st]
        resumes == d \in Branches /\ st = "ended" /\ WaitsAtItsJoin /\ Top(1).abrupt /\ Joined(left) /\ ~JoinAwaitsItsSettle(aborted)
        after == IF resumes THEN [left EXCEPT ![1] = "running"] ELSE left
    IN /\ stack' = [stack EXCEPT ![d] = s]
       /\ status' = after
       /\ \E next \in Drivable(after) : active' = next

Settled(h, s) ==
    IF s = <<>> THEN StepsOut(h, s, "ended")
    ELSE /\ stack' = [stack EXCEPT ![h] = s]
         /\ UNCHANGED <<status, active>>

Ran(h) ==
    /\ ranAfterStop' = [ranAfterStop EXCEPT ![h] = @ \/ (stopped[h] /\ ~Unwinding(stack[h]))]
    /\ ranAfterAbort' = (ranAfterAbort \/ (RunOf(h) = 1 /\ aborted # "no" /\ ~Unwinding(stack[h])))
    /\ ranWhilePending' = [ranWhilePending EXCEPT ![h] = @ \/ pending[h]]

Wait(h, s) ==
    IF Mutant = "EnclosingRunsOn" /\ Len(s) > 1 /\ s[Len(s)].k = "request"
      THEN /\ stack' = [stack EXCEPT ![h] = SubSeq(s, 1, Len(s) - 2)
                                             \o <<[s[Len(s) - 1] EXCEPT !.i = Len(s[Len(s) - 1].body) + 1], s[Len(s)],
                                                  [s[Len(s) - 1] EXCEPT !.role = "branch"]>>]
           /\ pending' = [pending EXCEPT ![h] = TRUE]
           /\ UNCHANGED <<status, active>>
      ELSE /\ StepsOut(h, s, "waiting")
           /\ UNCHANGED pending

Push(h, s, frame) ==
    IF Mutant = "AlwaysYields"
      THEN StepsOut(h, Append(s, frame), "waiting")
      ELSE /\ stack' = [stack EXCEPT ![h] = Append(s, frame)]
           /\ UNCHANGED <<status, active>>

Statement(h) ==
    LET f == Top(h)
        s == f.body[f.i]
        p == f.path \o <<f.i>>
        moved == Append(Below(h), [f EXCEPT !.i = @ + 1])
    IN /\ Ran(h)
       /\ CASE s.k = "write" ->
                 /\ writes' = writes \cup {[h |-> RunOf(h), path |-> p, role |-> f.role, inTurn |-> InTurn]}
                 /\ Settled(h, moved)
                 /\ UNCHANGED <<awaitsRan, stopped, pending, loaded, finallies, held, cutDefaultFinally, innerStopped, cutInBranch>>
            [] s.k = "await" ->
                 /\ awaitsRan' = [awaitsRan EXCEPT ![RunOf(h)] = @ + 1]
                 /\ IF RunOf(h) = 1 /\ aborted = "dispose" /\ InFinally(moved, "await") /\ Mutant # "DisposeAwaitsFinally"
                      THEN /\ Settled(h, Unwound(moved, FALSE))
                           /\ cutDefaultFinally' = (cutDefaultFinally \/ f.role = "defaultFinally")
                           /\ cutInBranch' = (cutInBranch \/ f.role = "branch")
                           /\ UNCHANGED pending
                      ELSE /\ Wait(h, moved)
                           /\ UNCHANGED <<cutDefaultFinally, cutInBranch>>
                 /\ UNCHANGED <<writes, stopped, loaded, finallies, held, innerStopped>>
            [] s.k = "stop" ->
                 /\ stopped' = [stopped EXCEPT ![h] = TRUE]
                 /\ innerStopped' = (innerStopped \/ (Len(p) = 5 /\ p[2] = 2 /\ p[4] = 2))
                 /\ Settled(h, Stopped(moved))
                 /\ UNCHANGED <<writes, awaitsRan, pending, loaded, finallies, held, cutDefaultFinally, cutInBranch>>
            [] s.k = "error" ->
                 /\ stopped' = [stopped EXCEPT ![h] = TRUE]
                 /\ CASE Mutant = "ErrorEscapesRun" ->
                           /\ stack' = [stack EXCEPT ![h] = moved]
                           /\ active' = 0
                           /\ UNCHANGED status
                      [] Mutant = "ErrorSparesItsFinally" /\ f.role \in FinallyRoles ->
                           Settled(h, [moved EXCEPT ![Len(moved) - 1].abrupt = TRUE])
                      [] OTHER -> Settled(h, Stopped(moved))
                 /\ UNCHANGED <<writes, awaitsRan, pending, loaded, finallies, held, cutDefaultFinally, innerStopped, cutInBranch>>
            [] s.k = "if" ->
                 /\ \E c \in {1, 2} : Push(h, moved, BlockFrame(IF c = 1 THEN s.yes ELSE s.no, p \o <<c>>, "branch"))
                 /\ UNCHANGED <<writes, awaitsRan, stopped, pending, loaded, finallies, held, cutDefaultFinally, innerStopped, cutInBranch>>
            [] s.k = "all" ->
                 /\ Push(h, moved, AllFrame(s, p))
                 /\ UNCHANGED <<writes, awaitsRan, stopped, pending, loaded, finallies, held, cutDefaultFinally, innerStopped, cutInBranch>>
            [] OTHER ->
                 /\ Push(h, moved, RequestFrame(s, p))
                 /\ UNCHANGED <<writes, awaitsRan, stopped, pending, loaded, finallies, held, cutDefaultFinally, innerStopped, cutInBranch>>
       /\ deepest' = IF s.k = "await" /\ Len(p) > deepest THEN Len(p) ELSE deepest
       /\ erred' = IF s.k = "error" THEN erred \cup {[h |-> RunOf(h), path |-> p, role |-> f.role, cut |-> IF RunOf(h) = 1 THEN aborted ELSE "no"]} ELSE erred
       /\ UNCHANGED <<finallyEnded, attemptCut, finallysRequestRouted>>

BlockEnds(h) ==
    LET f == Top(h)
        rest == Below(h)
    IN /\ Ran(h)
       /\ Settled(h, Ended(f, rest))
       /\ loaded' = IF f.role \in {"loading", "defaultLoading"}
                      THEN [loaded EXCEPT ![RunOf(h)] = @ \cup {[node |-> rest[Len(rest)].path,
                                                                 layer |-> IF f.role = "loading" THEN "own" ELSE "defaults"]}]
                      ELSE loaded
       /\ finallyEnded' = IF f.role \in FinallyRoles
                            THEN [finallyEnded EXCEPT ![RunOf(h)] = @ \cup {[node |-> rest[Len(rest)].path,
                                                                     layer |-> IF f.role = "finally" THEN "own" ELSE "defaults"]}]
                            ELSE finallyEnded
       /\ UNCHANGED <<writes, awaitsRan, stopped, pending, finallies, held, cutDefaultFinally, deepest, innerStopped, cutInBranch,
                      attemptCut, finallysRequestRouted, erred>>

RequestStep(h) ==
    LET r == Top(h)
        below == Below(h)
        run == RunOf(h)
        opened(state, body, role, n) ==
            Push(h, Append(below, [r EXCEPT !.state = state]), BlockFrame(body, r.path \o <<n>>, role))
        layer == IF (r.state = "finally") = (FirstRole = "finally") THEN "own" ELSE "defaults"
        layerLoaded == IF layer = "own" THEN r.loadedOwn ELSE r.loadedDefaults
    IN /\ Ran(h)
       /\ CASE r.state = "defaultLoading" ->
                 /\ opened("defaultLoadingRunning", defaultLoading, "defaultLoading", 4)
                 /\ UNCHANGED <<awaitsRan, finallies, held, deepest, pending>>
            [] r.state = "loading" ->
                 /\ opened("loadingRunning", r.node.loading, "loading", 1)
                 /\ UNCHANGED <<awaitsRan, finallies, held, deepest, pending>>
            [] r.state = "attempt" /\ run = 1 /\ aborted = "dispose" /\ Mutant # "DisposedAttemptSends" ->
                 /\ Settled(h, Unwound(Append(below, [r EXCEPT !.state = "route"]), TRUE))
                 /\ UNCHANGED <<awaitsRan, finallies, held, deepest, pending>>
            [] r.state = "attempt" /\ ~(run = 1 /\ aborted = "dispose" /\ Mutant # "DisposedAttemptSends") ->
                 /\ awaitsRan' = [awaitsRan EXCEPT ![run] = @ + 1]
                 /\ held' = [held EXCEPT ![run] = @ + (IF r.node.defaults THEN 1 ELSE 0)]
                 /\ Wait(h, Append(below, [r EXCEPT !.state = "route", !.holds = r.node.defaults]))
                 /\ deepest' = IF Len(r.path) > deepest THEN Len(r.path) ELSE deepest
                 /\ UNCHANGED finallies
            [] r.state = "route" ->
                 /\ opened("routeRunning", r.node.route, "route", 2)
                 /\ UNCHANGED <<awaitsRan, finallies, held, deepest, pending>>
            [] r.state \in {"finally", "defaultFinally"} ->
                 /\ IF layerLoaded
                      THEN /\ opened(IF r.state = "finally" THEN "finallyRunning" ELSE "defaultFinallyRunning",
                                     IF layer = "own" THEN r.node.finally ELSE defaultFinally,
                                     IF layer = "own" THEN "finally" ELSE "defaultFinally",
                                     IF layer = "own" THEN 3 ELSE 5)
                           /\ finallies' = [finallies EXCEPT ![run] = Append(@, [node |-> r.path, layer |-> layer])]
                      ELSE /\ Settled(h, Append(below, [r EXCEPT !.state = IF r.state = "finally" THEN "defaultFinally" ELSE "after"]))
                           /\ UNCHANGED finallies
                 /\ UNCHANGED <<awaitsRan, held, deepest, pending>>
            [] OTHER ->
                 /\ held' = [held EXCEPT ![run] = @ - (IF r.holds /\ ~(Mutant = "DisposeSkipsRelease" /\ aborted = "dispose")
                                                        THEN 1 ELSE 0)]
                 /\ Settled(h, IF r.abrupt THEN Unwound(below, FALSE) ELSE below)
                 /\ UNCHANGED <<awaitsRan, finallies, deepest, pending>>
       /\ attemptCut' = (attemptCut \/ (r.state = "attempt" /\ run = 1 /\ aborted = "dispose" /\ Mutant # "DisposedAttemptSends"))
       /\ finallysRequestRouted' = (finallysRequestRouted \/ (r.state = "route" /\ run = 1 /\ aborted = "replace" /\ InFinally(below, "abort")))
       /\ UNCHANGED <<writes, stopped, loaded, cutDefaultFinally, innerStopped, finallyEnded, cutInBranch, erred>>

ForkStep(h) ==
    LET a == Top(h)
        rest == Below(h)
        begun == {b \in Branches : b - 2 < a.i}
    IN /\ Ran(h)
       /\ IF a.i <= 2 /\ (~a.abrupt \/ Mutant = "ForkGoesOnAfterTheCut")
            THEN /\ stack' = [stack EXCEPT ![h] = Append(rest, [a EXCEPT !.i = @ + 1]),
                                           ![a.i + 2] = <<BlockFrame(IF a.i = 1 THEN a.node.yes ELSE a.node.no, a.path \o <<a.i>>, "top")>>]
                 /\ status' = [status EXCEPT ![a.i + 2] = "running"]
                 /\ active' = a.i + 2
            ELSE IF \E b \in begun : status[b] # "ended"
            THEN StepsOut(h, stack[h], "waiting")
            ELSE Settled(h, IF a.abrupt THEN Unwound(rest, TRUE) ELSE rest)
       /\ UNCHANGED <<writes, awaitsRan, stopped, pending, loaded, finallies, held, cutDefaultFinally, deepest, innerStopped,
                      finallyEnded, cutInBranch, attemptCut, finallysRequestRouted, erred>>

RequestStates == {"defaultLoading", "loading", "attempt", "route", "finally", "defaultFinally", "after"}

Step(h) ==
    /\ active = h
    /\ status[h] = "running"
    /\ stack[h] # <<>>
    /\ \/ Top(h).k = "block" /\ Top(h).i <= Len(Top(h).body) /\ Statement(h)
       \/ Top(h).k = "block" /\ Top(h).i > Len(Top(h).body) /\ BlockEnds(h)
       \/ Top(h).k = "request" /\ Top(h).state \in RequestStates /\ RequestStep(h)
       \/ Top(h).k = "all" /\ ForkStep(h)
    /\ UNCHANGED <<prog, defaultLoading, defaultFinally, turn, aborted, abortNesting, cutInStep, escalated, keptInBranch, branchCut>>
    /\ LET returned == RunOf(h) = 1 /\ newRun = "due" /\ \A d \in Parts(1) : status'[d] # "running"
       IN /\ newRun' = IF returned THEN "begun" ELSE newRun
          /\ owed' = IF returned THEN {} ELSE owed
          /\ early' = (early \/ (returned /\ owed # {} /\ ~Begun(owed, finallies'[1])))

quiet == <<prog, defaultLoading, defaultFinally, writes, awaitsRan, stopped, ranAfterStop, ranAfterAbort, ranWhilePending, pending, loaded,
           finallies, held, aborted, cutDefaultFinally, abortNesting, deepest, innerStopped, finallyEnded, cutInStep, escalated,
           keptInBranch, cutInBranch, attemptCut, finallysRequestRouted, newRun, owed, early, erred, branchCut>>

Begin(h, t) ==
    /\ status' = [status EXCEPT ![h] = "running"]
    /\ stack' = [stack EXCEPT ![h] = <<BlockFrame(prog[h], <<>>, "top")>>]
    /\ active' = h
    /\ turn' = t

Fire ==
    /\ turn = "idle"
    /\ Begin(1, "h1")
    /\ UNCHANGED quiet

Returned(h) == status[h] \in {"waiting", "ended"} /\ active = 0

FirstReturns ==
    /\ turn = "h1"
    /\ Returned(1)
    /\ IF Mutant = "ChainHandlers" /\ status[1] # "ended"
         THEN turn' = "read" /\ UNCHANGED <<stack, status, active>>
         ELSE Begin(2, "h2")
    /\ UNCHANGED quiet

SecondReturns ==
    /\ turn = "h2"
    /\ Returned(2)
    /\ turn' = "read"
    /\ UNCHANGED <<stack, status, active>>
    /\ UNCHANGED quiet

VendorReads ==
    /\ turn = "read"
    /\ turn' = "done"
    /\ UNCHANGED <<stack, status, active>>
    /\ UNCHANGED quiet

Settle(h) ==
    /\ turn = "done"
    /\ active = 0
    /\ status[h] = "waiting"
    /\ (stack[h] # <<>> /\ Top(h).k = "all") => Joined(status)
    /\ status' = [status EXCEPT ![h] = "running"]
    /\ active' = h
    /\ UNCHANGED <<stack, turn>>
    /\ UNCHANGED quiet

Landing(s, cause) ==
    LET inFinally == InFinally(s, "abort")
        readsReplace == aborted = "replace" /\ Mutant = "DisposeReadsTheFirstReason"
        keepsWaiting == inFinally /\ (cause = "replace" \/ readsReplace) /\ Mutant # "UnwindRestartsFinally"
        runsOn == ~inFinally /\ cause = "replace" /\ Mutant = "AbortRunsTheRoute"
        next == IF keepsWaiting THEN Abrupt(s) ELSE IF runsOn THEN s ELSE Unwound(s, TRUE)
    IN [next |-> next, keeps |-> keepsWaiting, status |-> IF keepsWaiting THEN "waiting" ELSE IF next = <<>> THEN "ended" ELSE "running"]

Abort(cause) ==
    /\ turn # "idle"
    /\ \/ aborted = "no"
       \/ aborted = "replace" /\ cause = "dispose"
    /\ status[1] = "waiting"
    /\ active = 0
    /\ LET s == stack[1]
           t == s[Len(s)]
           own == Landing(s, cause)
           landed(b) == Landing(stack[b], cause)
           branchStatus == [b \in Branches |-> IF status[b] = "waiting" THEN landed(b).status ELSE status[b]]
           atJoin == t.k = "all"
           parentStatus == IF ~atJoin THEN own.status ELSE IF Joined(branchStatus) THEN "running" ELSE "waiting"
           after == [d \in Drivers |-> IF d = 1 THEN parentStatus ELSE IF d \in Branches THEN branchStatus[d] ELSE status[d]]
       IN /\ stack' = [d \in Drivers |-> CASE d = 1 /\ atJoin -> Append(Below(1), [t EXCEPT !.abrupt = TRUE])
                                            [] d = 1 -> own.next
                                            [] d \in Branches /\ status[d] = "waiting" -> landed(d).next
                                            [] OTHER -> stack[d]]
          /\ status' = after
          /\ \E next \in Drivable(after) : active' = next
          /\ cutDefaultFinally' = (cutDefaultFinally \/ (cause = "dispose" /\ InFinally(s, "abort") /\ t.role = "defaultFinally"))
          /\ abortNesting' = IF aborted = "no" THEN Cardinality({j \in 1..Len(s) : s[j].k = "request"}) ELSE abortNesting
          /\ keptInBranch' = (keptInBranch \/ (own.keeps /\ t.role = "branch"))
    /\ aborted' = cause
    /\ escalated' = (escalated \/ aborted = "replace")
    /\ UNCHANGED <<prog, defaultLoading, defaultFinally, turn, writes, awaitsRan, stopped, ranAfterStop, ranAfterAbort, ranWhilePending,
                   pending, loaded, finallies, held, deepest, innerStopped, finallyEnded, cutInStep, cutInBranch, attemptCut,
                   finallysRequestRouted, newRun, owed, early, erred, branchCut>>

CutInItsStep(cause) ==
    /\ \/ aborted = "no"
       \/ aborted = "replace" /\ cause = "dispose"
    /\ \E d \in Parts(1) :
         /\ active = d
         /\ status[d] = "running"
         /\ stack[d] # <<>>
         /\ Top(d).k = "block"
         /\ LET s == stack[d]
                forking == d \in Branches /\ status[1] = "running"
                next == IF Mutant = "CutAtTheNextWait" \/ (forking /\ Mutant = "BranchRunsOnAfterItsCut") THEN s
                        ELSE IF InFinally(s, "abort") THEN Abrupt(s) ELSE Unwound(s, TRUE)
                sibling(b) == b \in Branches /\ b # d /\ status[b] = "waiting"
                landed(b) == Landing(stack[b], cause)
                branchStatus == [b \in Branches |-> IF b = d THEN (IF next = <<>> THEN "ended" ELSE "running")
                                                    ELSE IF sibling(b) THEN landed(b).status ELSE status[b]]
                resumes == d \in Branches /\ status[1] = "waiting" /\ Joined(branchStatus) /\ ~JoinAwaitsItsSettle(cause)
                parentStatus == IF d = 1 THEN (IF next = <<>> THEN "ended" ELSE "running") ELSE IF resumes THEN "running" ELSE status[1]
                after == [e \in Drivers |-> IF e = 1 THEN parentStatus ELSE IF e \in Branches THEN branchStatus[e] ELSE status[e]]
                owedAll == Owed(stack[1]) \cup Owed(stack[3]) \cup Owed(stack[4])
                returnedNow == \A e \in Parts(1) : after[e] # "running"
                atOnce == cause = "replace" /\ (Mutant = "SecondBeginsInTheRaise" \/ returnedNow
                                                \/ (Mutant = "BranchRaiseBeginsAtOnce" /\ d \in Branches /\ status[1] = "waiting"))
            IN /\ stack' = [e \in Drivers |-> CASE e = d -> next
                                                [] e = 1 -> Append(Below(1), [Top(1) EXCEPT !.abrupt = TRUE])
                                                [] sibling(e) -> landed(e).next
                                                [] OTHER -> stack[e]]
               /\ status' = after
               /\ \E driver \in Drivable(after) : active' = driver
               /\ newRun' = IF cause = "dispose" THEN "none" ELSE IF atOnce THEN "begun" ELSE "due"
               /\ owed' = IF cause = "replace" /\ ~atOnce THEN owedAll ELSE {}
               /\ early' = (early \/ (atOnce /\ owedAll # {} /\ ~Begun(owedAll, finallies[1])))
               /\ branchCut' = (branchCut \/ d \in Branches)
    /\ aborted' = cause
    /\ cutInStep' = TRUE
    /\ escalated' = (escalated \/ aborted = "replace")
    /\ UNCHANGED <<prog, defaultLoading, defaultFinally, turn, writes, awaitsRan, stopped, ranAfterStop, ranAfterAbort, ranWhilePending,
                   pending, loaded, finallies, held, cutDefaultFinally, abortNesting, deepest, innerStopped, finallyEnded,
                   keptInBranch, cutInBranch, attemptCut, finallysRequestRouted, erred>>

Next ==
    \/ Fire \/ FirstReturns \/ SecondReturns \/ VendorReads
    \/ \E h \in Drivers : Step(h) \/ Settle(h)
    \/ \E cause \in {"replace", "dispose"} : Abort(cause) \/ CutInItsStep(cause)

Spec == Init /\ [][Next]_vars

Range(f) == {f[i] : i \in 1..Len(f)}

Encloses(outer, inner) == Len(outer) < Len(inner) /\ SubSeq(inner, 1, Len(outer)) = outer

WritesAfterTheTurnAreRefused == \A w \in writes : ~w.inTurn => w.path \in Marked(prog[w.h])

NothingRunsWhileItWaits == \A d \in Drivers : ~ranWhilePending[d]

SyncRunEndsInItsTurn == \A h \in Handlers : (turn \in {"read", "done"} /\ awaitsRan[h] = 0 /\ status[h] # "idle") => status[h] = "ended"

SecondHandlerStartsInTheTurn == turn \in {"read", "done"} => status[2] # "idle"

NothingRunsAfterAStop == \A d \in Drivers : ~ranAfterStop[d]

NothingRunsAfterAnAbort == ~ranAfterAbort

FinallyRunsWhenLoaded == \A h \in Handlers : status[h] = "ended" => loaded[h] \subseteq Range(finallies[h])

FinallyOnlyWhenLoaded == \A h \in Handlers : Range(finallies[h]) \subseteq loaded[h]

FinallyRunsOnce == \A h \in Handlers : Len(finallies[h]) = Cardinality(Range(finallies[h]))

InsideItsFinally(outer, inner) == inner[Len(outer) + 1] \in {3, 5}

InnerFinallyFirst == \A h \in Handlers : \A i, j \in 1..Len(finallies[h]) :
    i < j => /\ ~(finallies[h][i].node = finallies[h][j].node /\ finallies[h][i].layer = "defaults")
             /\ ~(Encloses(finallies[h][i].node, finallies[h][j].node)
                  /\ ~InsideItsFinally(finallies[h][i].node, finallies[h][j].node))

ReleasedWhenEnded == \A h \in Handlers : status[h] = "ended" => held[h] = 0

DisposedRunNeverWaits == aborted = "dispose" => (\E d \in Parts(1) : status[d] = "running") \/ \A d \in Parts(1) : status[d] # "waiting"

RunningHasADriver == \A d \in Drivers : status[d] = "running" => active \in Parts(RunOf(d))

StandsAfter(error, step) == \E k \in 1..Len(error) : /\ k % 2 = 1
                                                       /\ Len(step) >= k
                                                       /\ SubSeq(step, 1, k - 1) = SubSeq(error, 1, k - 1)
                                                       /\ step[k] > error[k]

NothingRunsAfterAnError == \A e \in erred : ~\E w \in writes : w.h = e.h /\ StandsAfter(e.path, w.path)

ReachAwaitDeepInARoute == deepest < 5

ReachStopInAnInnerRoute == ~(innerStopped /\ \E h \in Handlers : status[h] = "ended" /\ Len(finallies[h]) = 4)

ReachAbortInAnInnerRequest == ~(abortNesting = 2 /\ status[1] = "ended" /\ Len(finallies[1]) = 4)

ReachReleaseAfterACut == ~(cutDefaultFinally /\ status[1] = "ended")

ReachLoadingWriteAfterTheDefaultsAwait == ~(\E w \in writes : w.role = "loading" /\ Len(w.path) = 3 /\ ~w.inTurn)

ReplacedFinallyGoesOn == \A h \in Handlers :
    (status[h] = "ended" /\ ~(\E d \in Parts(h) : stopped[d]) /\ ~(h = 1 /\ aborted = "dispose")) => Range(finallies[h]) \subseteq finallyEnded[h]

TheOldFinallyRunsBeforeTheNewRun == ~early

ReachCutInItsOwnStep == ~(cutInStep /\ status[1] = "ended" /\ finallies[1] # <<>>)

ReachDisposeAfterAReplace == ~(escalated /\ status[1] = "ended")

ReachReplaceInAFinallysBranch == ~(keptInBranch /\ status[1] = "ended")

ReachDisposeCutsAFinallysBranch == ~(cutInBranch /\ status[1] = "ended")

ReachFinallysRequestRoutesUnderReplace == ~(finallysRequestRouted /\ status[1] = "ended")

ReachDisposedAttemptCut == ~(attemptCut /\ status[1] = "ended")

ReachErrorInAFinally == ~(/\ \A role \in FinallyRoles : \E e \in erred : e.role = role /\ e.cut = "no"
                          /\ ~\E w \in writes : w.h = 1 /\ w.role \in FinallyRoles
                          /\ aborted = "no"
                          /\ status[1] = "ended")

ReachErrorUnderAReplace == ~((\E e \in erred : e.cut = "replace") /\ aborted = "replace" /\ newRun = "begun" /\ status[1] = "ended")

ReachErrorUnderADispose == ~((\E e \in erred : e.cut = "dispose") /\ cutInStep /\ status[1] = "ended")

ReachCutInABranchsStep == ~(branchCut /\ aborted = "replace" /\ newRun = "begun" /\ status[1] = "ended" /\ finallies[1] # <<>>)

====
