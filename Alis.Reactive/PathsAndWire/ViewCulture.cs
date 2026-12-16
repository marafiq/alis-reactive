using System.Globalization;
using Alis.Reactive.Schema;

namespace Alis.Reactive.PathsAndWire;

internal static partial class ViewCulture
{
    private const string CollationOfTheInvariantCulture = "en";
    private const string MinusOneWithAHyphen = "-1";

    private static readonly NumberText AnInteger = new(group: false, exponent: false);

    internal static Culture Of(CultureInfo culture)
        => new(culture.Name, CollationOf(culture), culture.NumberFormat.NumberDecimalSeparator, culture.NumberFormat.NumberGroupSeparator,
            culture.NumberFormat.NegativeSign, culture.NumberFormat.PositiveSign, TakesAHyphen(culture), AnInteger, AFraction());

    private static string CollationOf(CultureInfo culture) => culture.Name.Length == 0 ? CollationOfTheInvariantCulture : culture.Name;

    private static bool TakesAHyphen(CultureInfo culture) => int.TryParse(MinusOneWithAHyphen, NumberStyles.AllowLeadingSign, culture, out var read) && read == -1;

    private static partial NumberText AFraction();
}
