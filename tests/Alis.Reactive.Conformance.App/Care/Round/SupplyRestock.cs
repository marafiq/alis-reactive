using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyRestock
{
    public string? Item { get; set; }

    public int Count { get; set; }
}

public sealed class SupplyRestockRules : ReactiveValidator<SupplyRestock>
{
    public SupplyRestockRules() => RuleFor(restock => restock.Item).NotEmpty().WithMessage("Name the item.");
}
