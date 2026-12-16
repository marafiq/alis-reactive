using System.Globalization;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SignedNote
{
    public DateTime WrittenAt { get; set; }

    public DateTimeOffset SignedAt { get; set; }

    public DateTime? ReviewedOn { get; set; }

    public static SignedNote ForReview() => new()
    {
        WrittenAt = new DateTime(2026, 11, 18, 14, 35, 8, 123),
        SignedAt = new DateTimeOffset(2026, 11, 18, 9, 15, 8, 123, TimeSpan.FromHours(1)),
    };

    public string Receipt()
    {
        var written = WrittenAt.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var signed = SignedAt.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var reviewed = ReviewedOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "not set";
        return "Written " + written + "; signed " + signed + " UTC; reviewed " + reviewed;
    }
}
