---- MODULE Subscribe ----
EXTENDS Naturals, Sequences, FiniteSets

CONSTANT Mutant

Mutants == {"none", "DeliversBeforeTheReturn", "DeliversBeforeTheOwnerHolds", "DropsAHeldRaise", "DeliversAfterAThrow",
            "TakesTheObjectAfterTheSubscribe", "TakesBackBeforeThePromiseSettles"}

ASSUME Mutant \in Mutants

MaxRaises == 3
MaxHeld == 2

VARIABLES phase, taken, listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, promise, tookBack, late, reached

vars == <<phase, taken, listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, promise, tookBack, late, reached>>

promised == <<promise, tookBack, late>>

Range(s) == {s[i] : i \in 1..Len(s)}

Init ==
    /\ phase = "idle"
    /\ taken = FALSE
    /\ listeners = 0
    /\ held = <<>>
    /\ heard = <<>>
    /\ raised = 0
    /\ lost = {}
    /\ ownerLive = TRUE
    /\ ownerHolds = FALSE
    /\ threw = FALSE
    /\ promise = "none"
    /\ tookBack = FALSE
    /\ late = 0
    /\ reached = FALSE

Runs(n, rest, made, ends, more, again) ==
    LET waiting == IF ~more THEN rest
                   ELSE IF Mutant = "DropsAHeldRaise" THEN <<made + 1>> ELSE Append(rest, made + 1)
        released == ends /\ ownerHolds
    IN
    /\ heard' = Append(heard, n)
    /\ raised' = IF more THEN made + 1 ELSE made
    /\ reached' = (reached \/ (again /\ taken))
    /\ ownerLive' = (ownerLive /\ ~ends)
    /\ ownerHolds' = (ownerHolds /\ ~ends)
    /\ listeners' = IF released THEN 0 ELSE IF again /\ ~taken THEN listeners + 1 ELSE listeners
    /\ held' = IF released THEN <<>> ELSE waiting
    /\ phase' = IF released THEN "released" ELSE phase

Takes ==
    /\ phase = "idle"
    /\ ownerLive
    /\ ~taken
    /\ phase' = "subscribing"
    /\ taken' = (Mutant # "TakesTheObjectAfterTheSubscribe")
    /\ UNCHANGED <<listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, reached>>
    /\ UNCHANGED promised

RaisesAsItSubscribes ==
    /\ phase = "subscribing"
    /\ raised < MaxHeld
    /\ IF Mutant = "DeliversBeforeTheReturn"
         THEN \E ends, again \in BOOLEAN : Runs(raised + 1, held, raised + 1, ends, FALSE, again)
         ELSE /\ held' = IF Mutant = "DropsAHeldRaise" THEN <<raised + 1>> ELSE Append(held, raised + 1)
              /\ raised' = raised + 1
              /\ UNCHANGED <<phase, listeners, heard, ownerLive, ownerHolds, reached>>
    /\ UNCHANGED <<taken, lost, threw>>
    /\ UNCHANGED promised

Returns ==
    /\ phase = "subscribing"
    /\ phase' = "returned"
    /\ listeners' = listeners + 1
    /\ UNCHANGED <<taken, held, heard, raised, lost, ownerLive, ownerHolds, threw, reached>>
    /\ UNCHANGED promised

Refused ==
    /\ phase' = "idle"
    /\ taken' = FALSE
    /\ held' = <<>>
    /\ lost' = lost \cup Range(held)
    /\ heard' = IF Mutant = "DeliversAfterAThrow" THEN heard \o held ELSE heard
    /\ UNCHANGED <<listeners, raised, ownerLive, ownerHolds, reached>>

Throws ==
    /\ phase = "subscribing"
    /\ ~threw
    /\ threw' = TRUE
    /\ Refused
    /\ UNCHANGED promised

ReturnsAPromise ==
    /\ phase = "subscribing"
    /\ promise = "none"
    /\ promise' = "pending"
    /\ tookBack' = (Mutant = "TakesBackBeforeThePromiseSettles")
    /\ Refused
    /\ UNCHANGED <<threw, late>>

Keeps ==
    /\ phase = "returned"
    /\ (Mutant = "DeliversBeforeTheOwnerHolds" => held = <<>>)
    /\ phase' = "delivering"
    /\ ownerHolds' = ownerLive
    /\ UNCHANGED <<taken, listeners, held, heard, raised, lost, ownerLive, threw, reached>>
    /\ UNCHANGED promised

Delivers ==
    /\ held # <<>>
    /\ \/ phase = "delivering"
       \/ phase = "returned" /\ Mutant = "DeliversBeforeTheOwnerHolds"
    /\ \E ends, more, again \in BOOLEAN :
         /\ (more => raised < MaxRaises)
         /\ Runs(Head(held), Tail(held), raised, ends, more, again)
    /\ UNCHANGED <<taken, lost, threw>>
    /\ UNCHANGED promised

Listens ==
    /\ phase = "delivering"
    /\ held = <<>>
    /\ phase' = "active"
    /\ taken' = TRUE
    /\ UNCHANGED <<listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, reached>>
    /\ UNCHANGED promised

Raises ==
    /\ phase = "active"
    /\ raised < MaxRaises
    /\ \E ends, again \in BOOLEAN : Runs(raised + 1, held, raised + 1, ends, FALSE, again)
    /\ UNCHANGED <<taken, lost, threw>>
    /\ UNCHANGED promised

OwnerEnds ==
    /\ phase \in {"idle", "active"}
    /\ ownerLive
    /\ ownerLive' = FALSE
    /\ ownerHolds' = FALSE
    /\ listeners' = IF ownerHolds THEN 0 ELSE listeners
    /\ phase' = "released"
    /\ UNCHANGED <<taken, held, heard, raised, lost, threw, reached>>
    /\ UNCHANGED promised

Between == phase \in {"idle", "active", "released"}

PromiseSettles ==
    /\ Between
    /\ promise = "pending"
    /\ promise' = "settled"
    /\ late' = late + 1
    /\ UNCHANGED <<phase, taken, listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, tookBack, reached>>

TakesBack ==
    /\ Between
    /\ promise = "settled"
    /\ ~tookBack
    /\ tookBack' = TRUE
    /\ late' = 0
    /\ UNCHANGED <<phase, taken, listeners, held, heard, raised, lost, ownerLive, ownerHolds, threw, promise, reached>>

Next == Takes \/ RaisesAsItSubscribes \/ Returns \/ Throws \/ ReturnsAPromise \/ Keeps \/ Delivers \/ Listens \/ Raises
        \/ OwnerEnds \/ PromiseSettles \/ TakesBack

Spec == Init /\ [][Next]_vars

Made == [i \in 1..raised |-> i]

Kept(s) == SelectSeq(s, LAMBDA n : n \notin lost)

AnEndedOwnerLeavesNoListener == ~ownerLive => listeners = 0

EveryRaiseIsHeardOnceInTheOrderRaised == phase = "active" => Kept(heard) = Kept(Made)

ARefusedSubscribeDeliversNone == Range(heard) \cap lost = {}

OneListenerPerObjectAndStep == listeners <= 1

APromisedSubscribesListenerIsTakenBack == (promise = "settled" /\ tookBack) => late = 0

ReachARaiseMadeWhileDeliveringWaits == ~(phase = "delivering" /\ heard = <<1>> /\ held = <<2, 3>>)

ReachAHandlerEndsItsOwnerAsItIsDelivered == ~(phase = "released" /\ heard = <<1>> /\ raised = 2 /\ listeners = 0)

ReachListenedAgainAfterAThrow == ~(threw /\ lost # {} /\ phase = "active" /\ heard # <<>>)

ReachAPromisedSubscribeTakenBack == ~(promise = "settled" /\ tookBack /\ late = 0)

ReachTheStepReachedAgainAsItDelivers == ~(reached /\ phase = "delivering")
====
