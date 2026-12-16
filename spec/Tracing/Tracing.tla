---- MODULE Tracing ----
EXTENDS Naturals, FiniteSets

CONSTANT Mutant

Mutants == {"none", "RecordsWhenOff", "ReplacedRunLeftOpen", "DisposeEndsRunFirst", "AttemptHeaderFromRun",
            "HeaderToEveryOrigin", "SinkErrorStopsRun", "HeaderNeedsSink", "RetryUntracedWhenOff", "ResendCountMissing",
            "SlotLoadEndsAtTheCall", "SlotUnloadEndsAtTheCall", "TracedAttemptStopsAtRedirect"}

ASSUME Mutant \in Mutants

SpanNames == {"run", "send", "attempt1", "attempt2", "slotLoad", "slotUnload"}

Parent(s) == IF s = "run" THEN "plan" ELSE IF s \in {"send", "slotLoad", "slotUnload"} THEN "run" ELSE "send"

Children(s) == {c \in SpanNames : Parent(c) = s}

AttemptName(n) == IF n = 1 THEN "attempt1" ELSE "attempt2"

VARIABLES traceOn, origin, sinkFails, status, pc, attempts, spans, sent, outcome, slotOp, slot, moves, allows, hops

vars == <<traceOn, origin, sinkFails, status, pc, attempts, spans, sent, outcome, slotOp, slot, moves, allows, hops>>

Init ==
    /\ traceOn \in BOOLEAN
    /\ origin \in {"own", "other"}
    /\ sinkFails \in BOOLEAN
    /\ status = "idle"
    /\ pc = "idle"
    /\ attempts = 0
    /\ spans = [s \in SpanNames |-> "unstarted"]
    /\ sent = {}
    /\ outcome = "none"
    /\ slotOp \in {"none", "load", "unload"}
    /\ slot = "idle"
    /\ moves \in {"none", "own", "other"}
    /\ allows \in BOOLEAN
    /\ hops = {}

Records == traceOn \/ Mutant = "RecordsWhenOff"

Started(s) == IF Records THEN [spans EXCEPT ![s] = "open"] ELSE spans

StartedAll(names) == IF Records THEN [s \in SpanNames |-> IF s \in names THEN "open" ELSE spans[s]] ELSE spans

Ended(s) == IF spans[s] = "open" THEN [spans EXCEPT ![s] = "ended"] ELSE spans

EndAll == [s \in SpanNames |-> IF spans[s] = "open" THEN "ended" ELSE spans[s]]

StartedAndEnded(s) == IF Records THEN [spans EXCEPT ![s] = "ended"] ELSE spans

SlotSpan == IF slotOp = "load" THEN "slotLoad" ELSE "slotUnload"

EndsAtTheCall == (slotOp = "load" /\ Mutant = "SlotLoadEndsAtTheCall") \/ (slotOp = "unload" /\ Mutant = "SlotUnloadEndsAtTheCall")

FilledAtItsReturn == IF slot = "waiting" THEN "filledAtItsReturn" ELSE slot

Header(n, failing) ==
    IF origin = "other" /\ Mutant # "HeaderToEveryOrigin" THEN "none"
    ELSE IF Records /\ (Mutant # "HeaderNeedsSink" \/ ~failing) THEN (IF Mutant = "AttemptHeaderFromRun" THEN "run" ELSE AttemptName(n))
    ELSE IF n >= 2 /\ Mutant # "RetryUntracedWhenOff" THEN "minted"
    ELSE "none"

Resend(n) == IF Mutant = "ResendCountMissing" THEN 0 ELSE n - 1

Carried(n) == (CHOOSE r \in sent : r.n = n).parent

HopRead(to, carried) ==
    IF Mutant = "TracedAttemptStopsAtRedirect" /\ carried # "none" THEN "opaque"
    ELSE IF to = "other" /\ carried # "none" /\ ~allows THEN "network"
    ELSE IF to = "other" THEN "redirect"
    ELSE "followed"

UntracedRead(h) == IF h.to = "other" THEN "redirect" ELSE "followed"

Trigger ==
    /\ status = "idle"
    /\ IF Records /\ sinkFails /\ Mutant = "SinkErrorStopsRun"
       THEN status' = "ended" /\ outcome' = "sinkError" /\ UNCHANGED <<pc, spans>>
       ELSE status' = "running" /\ pc' = "check" /\ spans' = Started("run") /\ UNCHANGED outcome
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, attempts, sent, slotOp, slot>>

Attempt ==
    /\ status = "running"
    /\ pc \in {"check", "attempt"}
    /\ attempts < 2
    /\ LET n == attempts + 1 IN
        /\ attempts' = n
        /\ spans' = StartedAll(IF n = 1 THEN {"send", AttemptName(n)} ELSE {AttemptName(n)})
        /\ sent' = sent \cup {[n |-> n, to |-> origin, parent |-> Header(n, sinkFails), resend |-> Resend(n)]}
    /\ pc' = "attempt"
    /\ status' = "waiting"
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, outcome, slotOp, slot>>

Respond ==
    /\ status = "waiting"
    /\ pc = "attempt"
    /\ \E retry \in IF attempts < 2 THEN BOOLEAN ELSE {FALSE} :
        IF retry
        THEN /\ spans' = Ended(AttemptName(attempts))
             /\ UNCHANGED pc
        ELSE /\ spans' = [Ended(AttemptName(attempts)) EXCEPT !["send"] = IF @ = "open" THEN "ended" ELSE @]
             /\ pc' = "route"
    /\ status' = "running"
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, attempts, sent, outcome, slotOp, slot>>

Redirect ==
    /\ status = "waiting"
    /\ pc = "attempt"
    /\ origin = "own"
    /\ moves # "none"
    /\ ~\E h \in hops : h.n = attempts
    /\ hops' = hops \cup {[n |-> attempts, to |-> moves, parent |-> Carried(attempts), read |-> HopRead(moves, Carried(attempts))]}
    /\ UNCHANGED <<traceOn, origin, sinkFails, status, pc, attempts, spans, sent, outcome, slotOp, slot, moves, allows>>

SlotCall ==
    /\ status = "running"
    /\ pc = "route"
    /\ slotOp # "none"
    /\ \E waits \in BOOLEAN :
        IF waits
        THEN /\ slot' = "waiting"
             /\ spans' = IF EndsAtTheCall THEN StartedAndEnded(SlotSpan) ELSE Started(SlotSpan)
        ELSE /\ slot' = "filled"
             /\ spans' = StartedAndEnded(SlotSpan)
    /\ pc' = "slotted"
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, status, attempts, sent, outcome, slotOp>>

Route ==
    /\ status = "running"
    /\ \/ pc = "route" /\ slotOp = "none"
       \/ pc = "slotted"
    /\ \E how \in {"completed", "stopped"} : outcome' = how
    /\ spans' = EndAll
    /\ slot' = FilledAtItsReturn
    /\ pc' = "done"
    /\ status' = "ended"
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, attempts, sent, slotOp>>

Abort ==
    /\ status \in {"running", "waiting"}
    /\ pc # "done"
    /\ pc' = "done"
    /\ \E why \in {"replaced", "disposed"} :
        /\ outcome' = why
        /\ IF why = "replaced" /\ Mutant = "ReplacedRunLeftOpen"
           THEN spans' = spans /\ status' = "ended"
           ELSE IF why = "disposed" /\ Mutant = "DisposeEndsRunFirst"
           THEN spans' = Ended("run") /\ status' = "running"
           ELSE spans' = EndAll /\ status' = "ended"
    /\ slot' = FilledAtItsReturn
    /\ UNCHANGED <<moves, allows, hops, traceOn, origin, sinkFails, attempts, sent, slotOp>>

Next == Trigger \/ Attempt \/ Redirect \/ Respond \/ SlotCall \/ Route \/ Abort

Spec == Init /\ [][Next]_vars

NothingRecordedWhenOff == ~traceOn => ((\A s \in SpanNames : spans[s] = "unstarted") /\ (\A r \in sent : r.n = 1 => r.parent = "none"))

EveryStartedSpanEnds == status = "ended" => \A s \in SpanNames : spans[s] # "open"

ChildEndsBeforeParent == \A s \in SpanNames : spans[s] = "ended" => \A c \in Children(s) : spans[c] # "open"

AttemptsJoinTheTrace == \A r \in sent : (traceOn /\ ~sinkFails /\ r.to = "own") => r.parent = AttemptName(r.n)

TraceHeadersStayHome == \A r \in sent : r.to = "other" => r.parent = "none"

SinkFailureChangesNothing == outcome # "sinkError"

SinkFailureKeepsHeaders == \A r \in sent : r.parent = Header(r.n, FALSE)

RetriesAlwaysTraced == \A r \in sent : (r.n >= 2 /\ r.to = "own") => r.parent # "none"

ResendCountSent == \A r \in sent : r.parent # "none" => r.resend = r.n - 1

TracingChangesOnlyARefusedHop == \A h \in hops : h.read # UntracedRead(h) => (h.to = "other" /\ h.parent # "none" /\ ~allows /\ h.read = "network")

SlotLoadEndsAfterItsContent == spans["slotLoad"] = "ended" => slot # "waiting" \/ spans["run"] = "ended"

SlotUnloadEndsAfterItsEmpty == spans["slotUnload"] = "ended" => slot # "waiting" \/ spans["run"] = "ended"

ReachRetriedAttemptTraced == ~(traceOn /\ ~sinkFails /\ spans["attempt2"] = "ended" /\ outcome = "completed")

ReachDisposedInFlight == ~(traceOn /\ ~sinkFails /\ outcome = "disposed" /\ spans["attempt1"] = "ended" /\ status = "ended")

ReachRetryTracedWhileOff == ~(~traceOn /\ \E r \in sent : r.n = 2 /\ r.parent = "minted" /\ r.resend = 1)

ReachRefusedHopReadsNetwork == ~(traceOn /\ \E h \in hops : h.read = "network")

ReachSlotFilledAtItsRunsReturn == ~(traceOn /\ slotOp = "unload" /\ slot = "filledAtItsReturn" /\ outcome = "disposed" /\ spans["slotUnload"] = "ended")

====
