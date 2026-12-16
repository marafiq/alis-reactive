using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyInvoice
{
    public string? Supplier { get; set; }

    public long Invoice { get; set; }
}

public sealed class SupplyInvoiceRules : ReactiveValidator<SupplyInvoice>
{
    public SupplyInvoiceRules() => RuleFor(invoice => invoice.Supplier).NotEmpty().WithMessage("Name the supplier.");
}
