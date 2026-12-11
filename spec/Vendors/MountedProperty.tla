---- MODULE MountedProperty ----
EXTENDS Naturals

CONSTANT Mutant

Mutants == {"none", "ListenBeforeMount", "PlainProperty"}

ASSUME Mutant \in Mutants

Contents == 1..3
MaxChanges == 3

VARIABLES built, mounted, started, gone, holds, listening, stopped, changes, heard, missed

vars == <<built, mounted, started, gone, holds, listening, stopped, changes, heard, missed>>

Init ==
    /\ built = [c \in Contents |-> FALSE]
    /\ mounted = [c \in Contents |-> FALSE]
    /\ started = [c \in Contents |-> FALSE]
    /\ gone = [c \in Contents |-> FALSE]
    /\ holds = [c \in Contents |-> "absent"]
    /\ listening = [c \in Contents |-> FALSE]
    /\ stopped = [c \in Contents |-> FALSE]
    /\ changes = 0
    /\ heard = [c \in Contents |-> 0]
    /\ missed = [c \in Contents |-> 0]

Arrives(c) ==
    CASE c = 1 -> TRUE
      [] c = 2 -> started[1]
      [] OTHER -> gone[c - 1]

Build(c) ==
    /\ ~built[c]
    /\ Arrives(c)
    /\ built' = [built EXCEPT ![c] = TRUE]
    /\ UNCHANGED <<mounted, started, gone, holds, listening, stopped, changes, heard, missed>>

Mount(c) ==
    /\ built[c]
    /\ ~mounted[c]
    /\ ~gone[c]
    /\ mounted' = [mounted EXCEPT ![c] = TRUE]
    /\ holds' = [holds EXCEPT ![c] = IF Mutant = "PlainProperty" THEN "plain" ELSE "observed"]
    /\ UNCHANGED <<built, started, gone, listening, stopped, changes, heard, missed>>

Start(c) ==
    /\ built[c]
    /\ ~started[c]
    /\ ~gone[c]
    /\ mounted[c] \/ Mutant = "ListenBeforeMount"
    /\ started' = [started EXCEPT ![c] = TRUE]
    /\ listening' = [listening EXCEPT ![c] = holds[c] # "absent"]
    /\ stopped' = [stopped EXCEPT ![c] = holds[c] = "absent"]
    /\ UNCHANGED <<built, mounted, gone, holds, changes, heard, missed>>

Unload(c) ==
    /\ c = 2
    /\ built[c]
    /\ ~gone[c]
    /\ gone' = [gone EXCEPT ![c] = TRUE]
    /\ listening' = [listening EXCEPT ![c] = FALSE]
    /\ UNCHANGED <<built, mounted, started, holds, stopped, changes, heard, missed>>

Change(c) ==
    /\ built[c]
    /\ ~gone[c]
    /\ changes < MaxChanges
    /\ LET hears == mounted[c] /\ listening[c] /\ holds[c] = "observed"
       IN /\ heard' = [heard EXCEPT ![c] = @ + (IF hears THEN 1 ELSE 0)]
          /\ missed' = [missed EXCEPT ![c] = @ + (IF started[c] /\ ~hears THEN 1 ELSE 0)]
    /\ changes' = changes + 1
    /\ UNCHANGED <<built, mounted, started, gone, holds, listening, stopped>>

Next == \E c \in Contents : Build(c) \/ Mount(c) \/ Start(c) \/ Unload(c) \/ Change(c)

Spec == Init /\ [][Next]_vars

AListenerFindsTheMountedProperty == \A c \in Contents : ~stopped[c]

EveryChangeAfterTheStartIsHeard == \A c \in Contents : missed[c] = 0

ReachEachContentHearsItsChange == ~(\A c \in Contents : heard[c] > 0)
====
