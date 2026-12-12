using System;
using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LedgerCredit
{
    public string? Resident { get; set; } = "Ada Brooks";

    public Int128 Cents { get; set; }

    public Int128? Adjustment { get; set; }
}

public sealed class LedgerCreditRules : ReactiveValidator<LedgerCredit>
{
    public LedgerCreditRules() => RuleFor(credit => credit.Resident).NotEmpty().WithMessage("Name the resident.");
}
