using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPickerBindsAMemberThatHoldsNoDate(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F15.M21_X51002_0)]
    public async Task each_picker_is_refused_where_the_view_renders_and_one_over_a_date_renders_its_day()
    {
        var day = await NewWorld();
        await day.Page.GotoAsync(RefusalPages.VisitPickersByDay);
        await Expect(day.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: FusionDatePickerHtml.FusionDatePicker binds 'Day', a member that holds no DateTime or DateTimeOffset, and the picker's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.",
            Exact = true,
        })).ToBeVisibleAsync();

        var time = await NewWorld();
        await time.Page.GotoAsync(RefusalPages.VisitPickersByTime);
        await Expect(time.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: FusionTimePickerHtml.FusionTimePicker binds 'Leaves', a member that holds no DateTime or DateTimeOffset, and the picker's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.",
            Exact = true,
        })).ToBeVisibleAsync();

        var dayAndTime = await NewWorld();
        await dayAndTime.Page.GotoAsync(RefusalPages.VisitPickersByDayAndTime);
        await Expect(dayAndTime.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: FusionDateTimePickerHtml.FusionDateTimePicker binds 'Day', a member that holds no DateTime or DateTimeOffset, and the picker's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.",
            Exact = true,
        })).ToBeVisibleAsync();

        var date = await NewWorld();
        await date.Page.GotoAsync(RefusalPages.VisitPickersByDate);
        await Expect(date.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Visit", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-11-10");
    }
}
