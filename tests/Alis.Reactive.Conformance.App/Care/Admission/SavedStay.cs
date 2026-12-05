using System.Globalization;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedStay
{
    public DateTime AdmittedAt { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public DateTime? DischargedOn { get; set; }

    public static SavedStay ForConfirmation() => new()
    {
        AdmittedAt = new DateTime(2026, 11, 18, 14, 35, 8, 123),
        ChangedAt = new DateTimeOffset(2026, 11, 18, 9, 15, 8, 123, TimeSpan.FromHours(1)),
    };

    public string Receipt()
    {
        var admitted = AdmittedAt.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var changed = ChangedAt.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var discharged = DischargedOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "not set";
        return "Admitted " + admitted + "; changed " + changed + " UTC; discharged " + discharged;
    }
}
