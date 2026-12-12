using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PrescribedDoseRound
{
    public int Amount { get; set; }
}

public sealed class PrescribedDose
{
    public int Amount { get; set; }
}

public sealed class PrescribedMaximum
{
    internal const int Ruths = 10;
    internal const int Bens = 5;

    public int Units { get; set; }
}

public sealed class PrescribedDoseRules : ReactiveValidator<PrescribedDose>
{
    public PrescribedDoseRules(PrescribedMaximum maximum) => RuleFor(dose => dose.Amount).LessThanOrEqualTo(maximum.Units).WithMessage("Give at most the prescribed dose.");
}
