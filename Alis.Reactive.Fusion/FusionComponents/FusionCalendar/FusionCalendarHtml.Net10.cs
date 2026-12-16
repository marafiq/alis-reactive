#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Calendars;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionCalendarHtml
{
    private static partial CalendarBuilder CalendarOf<TModel, TValue>(InputField<TModel, TValue> field) => field.Html.EJS().Calendar(field.Id);

    private static partial Rendered<FusionCalendar<TValue>, TModel> RenderedCalendar<TModel, TValue>(InputField<TModel, TValue> field, CalendarBuilder calendar)
        => field.Render<FusionCalendar<TValue>>(calendar.Render());
}
#endif
