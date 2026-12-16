---- MODULE Lanes ----
EXTENDS Naturals, Sequences

CONSTANT Mutant

Mutants == {"none", "DisposeLeavesRunsGoing", "ReplaceKeepsOld", "SkipStartsAnyway", "AllSettledEarly",
            "BranchStopStopsOthers", "ReleaseBeforeFinally", "JoinAtTheBranchAwait", "ReplaceSparesTheFinally",
            "ErrorRunsTheTail", "RaisedRunBeginsInTheRaise", "ReleaseAtTheBranchReturn", "ClosesLaneByLane"}

ASSUME Mutant \in Mutants

Runs == {"first", "second"}
Branches == {"one", "two"}

VARIABLES policy, owner, pc, completion, routeRan, finallyRan, decided, ranWhileDisposed, branch,
          branchCompletion, stoppedItself, allSettled, parallelDone, released, finallyAfterRelease, tail, tailPending,
          routeAfterReplace, afterAfterReplace, tailed, afterAfterError, byABranch, otherLane, other

trigger == <<policy, owner, pc, completion, routeRan, finallyRan, decided, ranWhileDisposed, tail, tailPending,
             routeAfterReplace, afterAfterReplace, afterAfterError>>
parallel == <<branch, branchCompletion, stoppedItself, allSettled, parallelDone, tailed>>

admission == <<otherLane, other>>

vars == <<trigger, byABranch, parallel, released, finallyAfterRelease, admission>>

Init ==
    /\ policy \in {"overlap", "replace", "skip"}
    /\ owner = "live"
    /\ pc = [r \in Runs |-> "idle"]
    /\ completion = [r \in Runs |-> "none"]
    /\ routeRan = [r \in Runs |-> FALSE]
    /\ finallyRan = [r \in Runs |-> 0]
    /\ decided = "none"
    /\ ranWhileDisposed = FALSE
    /\ branch = [b \in Branches |-> "attempt"]
    /\ branchCompletion = [b \in Branches |-> "none"]
    /\ stoppedItself = [b \in Branches |-> FALSE]
    /\ allSettled = 0
    /\ parallelDone = FALSE
    /\ released = FALSE
    /\ finallyAfterRelease = FALSE
    /\ tail \in [Runs -> BOOLEAN]
    /\ tailPending = [r \in Runs |-> FALSE]
    /\ routeAfterReplace = FALSE
    /\ afterAfterReplace = FALSE
    /\ tailed = [b \in Branches |-> FALSE]
    /\ afterAfterError = FALSE
    /\ byABranch = "none"
    /\ otherLane = "open"
    /\ other = "none"

OwnerCloses == IF Mutant = "ClosesLaneByLane" THEN otherLane ELSE "closed"

InFlight(r) ==
    IF Mutant = "ReplaceSparesTheFinally" THEN pc[r] = "attempt" \/ (pc[r] = "route" /\ tailPending[r])
    ELSE pc[r] \notin {"idle", "done"}

Cut == {"attempt", "route", "finally", "after"}

EndOnCut(s) ==
    CASE s \in {"attempt", "route"} -> "finally"
      [] s = "after" -> "done"
      [] OTHER -> s

FireFirst ==
    /\ pc["first"] = "idle"
    /\ owner = "live"
    /\ pc' = [pc EXCEPT !["first"] = "attempt"]
    /\ UNCHANGED <<policy, owner, completion, routeRan, finallyRan, decided, ranWhileDisposed, tail, tailPending,
                   routeAfterReplace, afterAfterReplace, afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

FireSecond ==
    /\ decided = "none"
    /\ pc["first"] # "idle"
    /\ owner = "live"
    /\ CASE policy = "skip" /\ InFlight("first") /\ Mutant # "SkipStartsAnyway" ->
              /\ decided' = "skip"
              /\ UNCHANGED <<pc, completion>>
         [] policy = "replace" /\ InFlight("first") ->
              /\ decided' = "replace"
              /\ IF Mutant = "ReplaceKeepsOld" /\ pc["first"] \in {"attempt", "route"}
                   THEN pc' = [pc EXCEPT !["second"] = "attempt"] /\ UNCHANGED completion
                   ELSE /\ pc' = [pc EXCEPT !["second"] = "attempt", !["first"] = EndOnCut(pc["first"])]
                        /\ completion' = [completion EXCEPT !["first"] = "aborted"]
         [] OTHER ->
              /\ pc' = [pc EXCEPT !["second"] = "attempt"]
              /\ decided' = IF policy = "skip" /\ InFlight("first") THEN "skip" ELSE "overlap"
              /\ UNCHANGED completion
    /\ UNCHANGED <<policy, owner, routeRan, finallyRan, ranWhileDisposed, tail, tailPending, routeAfterReplace, afterAfterReplace,
                   afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

Respond(r) ==
    /\ pc[r] = "attempt"
    /\ owner = "live" \/ Mutant = "DisposeLeavesRunsGoing"
    /\ pc' = [pc EXCEPT ![r] = "route"]
    /\ UNCHANGED <<policy, owner, completion, routeRan, finallyRan, decided, ranWhileDisposed, tail, tailPending,
                   routeAfterReplace, afterAfterReplace, afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

Route(r) ==
    /\ pc[r] = "route"
    /\ ~tailPending[r]
    /\ owner = "live" \/ Mutant = "DisposeLeavesRunsGoing"
    /\ routeRan' = [routeRan EXCEPT ![r] = TRUE]
    /\ ranWhileDisposed' = (ranWhileDisposed \/ owner = "disposed")
    /\ routeAfterReplace' = (routeAfterReplace \/ (decided = "replace" /\ r = "first"))
    /\ tailPending' = [tailPending EXCEPT ![r] = tail[r]]
    /\ pc' = [pc EXCEPT ![r] = IF tail[r] THEN "route" ELSE "finally"]
    /\ completion' = IF tail[r] THEN completion ELSE [completion EXCEPT ![r] = "completed"]
    /\ UNCHANGED <<policy, owner, finallyRan, decided, tail, afterAfterReplace, afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

SettleTheTail(r) ==
    /\ pc[r] = "route"
    /\ tailPending[r]
    /\ owner = "live" \/ Mutant = "DisposeLeavesRunsGoing"
    /\ tailPending' = [tailPending EXCEPT ![r] = FALSE]
    /\ ranWhileDisposed' = (ranWhileDisposed \/ owner = "disposed")
    /\ routeAfterReplace' = (routeAfterReplace \/ (decided = "replace" /\ r = "first"))
    /\ pc' = [pc EXCEPT ![r] = "finally"]
    /\ completion' = [completion EXCEPT ![r] = "completed"]
    /\ UNCHANGED <<policy, owner, routeRan, finallyRan, decided, tail, afterAfterReplace, afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

Throws(r) ==
    /\ pc[r] = "route"
    /\ owner = "live" \/ Mutant = "DisposeLeavesRunsGoing"
    /\ routeRan' = [routeRan EXCEPT ![r] = TRUE]
    /\ ranWhileDisposed' = (ranWhileDisposed \/ owner = "disposed")
    /\ routeAfterReplace' = (routeAfterReplace \/ (decided = "replace" /\ r = "first"))
    /\ tailPending' = [tailPending EXCEPT ![r] = FALSE]
    /\ pc' = [pc EXCEPT ![r] = "finally"]
    /\ completion' = [completion EXCEPT ![r] = "stopped"]
    /\ UNCHANGED <<policy, owner, finallyRan, decided, tail, afterAfterReplace, afterAfterError, byABranch, parallel, released, finallyAfterRelease, admission>>

EndsAtItsFinally(r) == completion[r] = "aborted" \/ (completion[r] = "stopped" /\ Mutant # "ErrorRunsTheTail")

Finally(r) ==
    LET due == r = "first" /\ byABranch = "raised"
    IN /\ pc[r] = "finally"
       /\ finallyRan' = [finallyRan EXCEPT ![r] = @ + 1]
       /\ finallyAfterRelease' = (finallyAfterRelease \/ released)
       /\ pc' = [pc EXCEPT ![r] = IF EndsAtItsFinally(r) THEN "done" ELSE "after",
                           !["second"] = IF due /\ owner = "live" THEN "attempt" ELSE @]
       /\ byABranch' = IF due THEN (IF owner = "live" THEN "begun" ELSE "dropped") ELSE byABranch
       /\ UNCHANGED <<policy, owner, completion, routeRan, decided, ranWhileDisposed, tail, tailPending, routeAfterReplace, afterAfterReplace,
                      afterAfterError, parallel, released, admission>>

After(r) ==
    /\ pc[r] = "after"
    /\ owner = "live" \/ Mutant = "DisposeLeavesRunsGoing"
    /\ ranWhileDisposed' = (ranWhileDisposed \/ owner = "disposed")
    /\ afterAfterReplace' = (afterAfterReplace \/ (policy = "replace" /\ pc["second"] # "idle" /\ r = "first"))
    /\ afterAfterError' = (afterAfterError \/ completion[r] = "stopped")
    /\ pc' = [pc EXCEPT ![r] = "done"]
    /\ UNCHANGED <<policy, owner, completion, routeRan, finallyRan, decided, tail, tailPending, routeAfterReplace,
                   byABranch, parallel, released, finallyAfterRelease, admission>>

Dispose ==
    /\ owner = "live"
    /\ owner' = "disposed"
    /\ IF Mutant = "DisposeLeavesRunsGoing"
         THEN UNCHANGED <<pc, completion>>
         ELSE /\ pc' = [r \in Runs |-> EndOnCut(pc[r])]
              /\ completion' = [r \in Runs |-> IF pc[r] \in Cut THEN "aborted" ELSE completion[r]]
    /\ otherLane' = OwnerCloses
    /\ UNCHANGED <<policy, routeRan, finallyRan, decided, ranWhileDisposed, tail, tailPending, routeAfterReplace, afterAfterReplace,
                   afterAfterError, byABranch, parallel, released, finallyAfterRelease, other>>

Settle(b) ==
    /\ branch[b] \in {"attempt", "route"}
    /\ \E how \in (IF branch[b] = "attempt" THEN {"completed", "stopped", "tail"} ELSE {"completed", "stopped"}) :
         LET stopsOthers == how = "stopped" /\ Mutant = "BranchStopStopsOthers"
             ends(c) == how # "tail" /\ (c = b \/ (stopsOthers /\ branch[c] \in {"attempt", "route"}))
         IN /\ branch' = [c \in Branches |-> IF c = b /\ how = "tail" THEN "route" ELSE IF ends(c) THEN "done" ELSE branch[c]]
            /\ branchCompletion' = [c \in Branches |-> IF ends(c) THEN how ELSE branchCompletion[c]]
            /\ stoppedItself' = [stoppedItself EXCEPT ![b] = (how = "stopped")]
            /\ tailed' = [tailed EXCEPT ![b] = @ \/ how = "tail"]
    /\ UNCHANGED <<trigger, byABranch, released, finallyAfterRelease, allSettled, parallelDone, admission>>

Release ==
    /\ owner = "disposed"
    /\ ~released
    /\ \A r \in Runs : pc[r] # "finally" \/ Mutant = "ReleaseBeforeFinally"
    /\ released' = TRUE
    /\ otherLane' = "closed"
    /\ UNCHANGED <<trigger, byABranch, parallel, finallyAfterRelease, other>>

AllSettled ==
    /\ ~parallelDone
    /\ CASE Mutant = "AllSettledEarly" -> \A b \in Branches : branch[b] # "route"
         [] Mutant = "JoinAtTheBranchAwait" -> \A b \in Branches : branch[b] # "attempt"
         [] OTHER -> \A b \in Branches : branch[b] = "done"
    /\ allSettled' = allSettled + 1
    /\ parallelDone' = TRUE
    /\ UNCHANGED <<trigger, byABranch, released, finallyAfterRelease, branch, branchCompletion, stoppedItself, tailed, admission>>

InItsStep(b) ==
    /\ pc["first"] = "route"
    /\ tailPending["first"]
    /\ branch[b] \in {"attempt", "route"}
    /\ ~parallelDone
    /\ owner = "live"
    /\ byABranch = "none"

CutsEveryBranch ==
    /\ branch' = [c \in Branches |-> IF branch[c] \in {"attempt", "route"} THEN "done" ELSE branch[c]]
    /\ branchCompletion' = [c \in Branches |-> IF branch[c] \in {"attempt", "route"} THEN "aborted" ELSE branchCompletion[c]]
    /\ allSettled' = allSettled + 1
    /\ parallelDone' = TRUE
    /\ tailPending' = [tailPending EXCEPT !["first"] = FALSE]
    /\ UNCHANGED <<stoppedItself, tailed>>

BranchRaises(b) ==
    /\ InItsStep(b)
    /\ policy = "replace"
    /\ decided = "none"
    /\ CutsEveryBranch
    /\ decided' = "replace"
    /\ pc' = [pc EXCEPT !["first"] = "finally", !["second"] = IF Mutant = "RaisedRunBeginsInTheRaise" THEN "attempt" ELSE @]
    /\ completion' = [completion EXCEPT !["first"] = "aborted"]
    /\ byABranch' = IF Mutant = "RaisedRunBeginsInTheRaise" THEN "begun" ELSE "raised"
    /\ UNCHANGED <<policy, owner, routeRan, finallyRan, ranWhileDisposed, tail, routeAfterReplace, afterAfterReplace, afterAfterError,
                   released, finallyAfterRelease, admission>>

BranchReleases(b) ==
    /\ InItsStep(b)
    /\ CutsEveryBranch
    /\ owner' = "disposed"
    /\ pc' = [r \in Runs |-> EndOnCut(pc[r])]
    /\ completion' = [r \in Runs |-> IF pc[r] \in Cut THEN "aborted" ELSE completion[r]]
    /\ released' = (Mutant = "ReleaseAtTheBranchReturn")
    /\ byABranch' = "released"
    /\ otherLane' = OwnerCloses
    /\ UNCHANGED <<policy, routeRan, finallyRan, decided, ranWhileDisposed, tail, routeAfterReplace, afterAfterReplace, afterAfterError,
                   finallyAfterRelease, other>>

RaiseTheOther ==
    /\ \E r \in Runs : pc[r] = "finally"
    /\ other = "none"
    /\ other' = IF otherLane = "open" THEN owner ELSE "dropped"
    /\ UNCHANGED <<trigger, byABranch, parallel, released, finallyAfterRelease, otherLane>>

Next ==
    \/ FireFirst \/ FireSecond \/ Dispose \/ Release \/ AllSettled \/ RaiseTheOther
    \/ \E r \in Runs : Respond(r) \/ Route(r) \/ SettleTheTail(r) \/ Throws(r) \/ Finally(r) \/ After(r)
    \/ \E b \in Branches : Settle(b) \/ BranchRaises(b) \/ BranchReleases(b)

Spec == Init /\ [][Next]_vars

FinallyRunsBeforeRelease == ~finallyAfterRelease

DisposedRunsNothingMore == ~ranWhileDisposed

ReplacedRunRunsNoRoute == ~routeAfterReplace

ReplacedRunRunsNothingAfter == ~afterAfterReplace

SkippedTriggerStartsNothing == decided = "skip" => pc["second"] = "idle"

AllSettledAfterEveryRequest == allSettled > 0 => (allSettled = 1 /\ \A b \in Branches : branch[b] # "attempt")

BranchStopEndsOnlyItself == \A b \in Branches : branchCompletion[b] = "stopped" => stoppedItself[b]

JoinAfterEveryBranchTail == parallelDone => \A b \in Branches : branch[b] # "route"

ErrorRunsNothingAfter == ~afterAfterError

TheOldFinallyRunsBeforeTheNewRun == byABranch = "begun" => finallyRan["first"] > 0

DisposedOwnerAdmitsNoRaise == other # "disposed"

ReachReplaced == ~(decided = "replace" /\ pc["first"] = "done" /\ completion["first"] = "aborted" /\ finallyRan["first"] = 1
                   /\ routeRan["second"])

ReachDisposedInFlight == ~(owner = "disposed" /\ completion["first"] = "aborted" /\ ~routeRan["first"] /\ finallyRan["first"] = 1)

ReachAllSettledAfterAStop == ~(parallelDone /\ \E b \in Branches : branchCompletion[b] = "stopped")

ReachJoinAfterABranchTail == ~(parallelDone /\ \E b \in Branches : tailed[b])

ReachReplacedInItsFinally == ~(decided = "replace" /\ owner = "live" /\ routeRan["first"] /\ ~tail["first"]
                                /\ pc["first"] = "finally" /\ completion["first"] = "aborted")

ReachSkippedInTheTail == ~(decided = "skip" /\ pc["first"] = "route" /\ tailPending["first"])

FiredAgainAfterAnError == completion["first"] = "stopped" /\ finallyRan["first"] = 1 /\ pc["first"] = "done" /\ routeRan["second"]

ReachFiredAgainAfterAnErrorUnderSkip == ~(policy = "skip" /\ FiredAgainAfterAnError)

ReachFiredAgainAfterAnErrorUnderReplace == ~(policy = "replace" /\ FiredAgainAfterAnError)

ReachRaisedByABranch == ~(byABranch = "begun" /\ pc["first"] = "done" /\ routeRan["second"])

ReachReleasedByABranch == ~(byABranch = "released" /\ released /\ finallyRan["first"] = 1)

ReachRaisedFromALiveFinally == ~(other = "live")

ReachRaisedFromADisposedFinally == ~(other = "dropped" /\ owner = "disposed" /\ completion["first"] = "aborted")

====
