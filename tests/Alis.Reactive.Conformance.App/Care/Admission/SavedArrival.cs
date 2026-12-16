using System.Globalization;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedArrival
{
    public DateTimeOffset ArrivedAt { get; set; }

    public DateTimeOffset? DepartedAt { get; set; }

    public static SavedArrival ForReview() => new()
    {
        ArrivedAt = new DateTimeOffset(2026, 11, 18, 9, 15, 8, 123, TimeSpan.FromHours(1)),
    };

    public string Receipt()
    {
        var departed = DepartedAt is DateTimeOffset departure ? InUtc(departure) : "not set";
        return "Arrived " + InUtc(ArrivedAt) + "; departed " + departed;
    }

    private static string InUtc(DateTimeOffset instant) => instant.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " UTC";
}
