using System;
using System.Linq.Expressions;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.ValuesAndSources;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class VisitAddressController : Controller
{
    private const string Page = "/Refusals/ValuesAndSources/VisitAddress.cshtml";

    [HttpGet(RefusalPages.VisitAddressByInitial)]
    public IActionResult ByInitial() => View(Page, new VisitAddressRead(VisitAddressMember.Initial));

    [HttpGet(RefusalPages.VisitAddressByVisit)]
    public IActionResult ByVisit() => View(Page, new VisitAddressRead(VisitAddressMember.Visit));

    [HttpGet(RefusalPages.VisitAddressByDay)]
    public IActionResult ByDay() => View(Page, new VisitAddressRead(VisitAddressMember.Day));

    [HttpGet(RefusalPages.VisitAddressByStay)]
    public IActionResult ByStay() => View(Page, new VisitAddressRead(VisitAddressMember.Stays));

    [HttpGet(RefusalPages.VisitAddressByWard)]
    public IActionResult ByWard() => View(Page, new VisitAddressRead(VisitAddressMember.Ward));
}

public enum VisitAddressMember
{
    Initial,
    Visit,
    Day,
    Stays,
    Ward,
}

public sealed record VisitAddressRead(VisitAddressMember Member);

public sealed class VisitAddress
{
    public char Initial { get; set; } = 'Z';

    public Guid? Visit { get; set; }

    public DateOnly Day { get; set; } = new(2026, 11, 10);

    public TimeSpan Stays { get; set; } = TimeSpan.FromMinutes(45);

    public string Ward { get; set; } = "North";
}

public static class VisitAddressReads
{
    public static TypedSource<TValue> Of<TValue>(PageUrl<VisitAddress> address, Expression<Func<VisitAddress, TValue>> member) => address.Read(member);
}
