# PlanContractGenerator

The tool that writes the plan's contract, `Alis.Reactive.Assets/runtime/Schema/plan.ts` and
`Alis.Reactive.Assets/runtime/Schema/plan.schema.json`, from the core's grammar (`Alis.Reactive/Schema`). It is not
shipped, and it is the one reader of the grammar's internals: a tool reads the built core by reflection, which the
core itself never does.

## The standard

- The contract is what System.Text.Json writes. `PlanContract.cs` reads each node from the type information of the
  options the plan is written with (`Alis.Reactive/Schema/PlanJson.cs`): a union's kinds from its polymorphism, or
  from a kind's own property where the union registers its class with no discriminator, a node's fields from its properties, a closed choice from each of its instances as written. It states no shape of
  its own but the path steps', which `PathSteps.cs` writes as rows and proves by writing one step of each kind, and
  two leaves `ContractUses.cs` writes: an evaluated value, `unknown`, and the browser's headers, lib.dom's `Headers`.
