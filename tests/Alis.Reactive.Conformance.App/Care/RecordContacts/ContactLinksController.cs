using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ContactLinksController : Controller
{
    private ContactLinkBook Ledger => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(ContactLinkBook.Open);

    [HttpGet(CarePages.ContactLinks)]
    public IActionResult Review() => View("/Care/RecordContacts/ContactLinks.cshtml", new ContactLinks { Rows = Ledger.Read() });

    [HttpPost(CareEndpoints.ContactLinks)]
    [ValidateAntiForgeryToken]
    public IActionResult Save([FromBody] ContactLinks batch)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var verdict = this.Validate<ContactLinks, ContactLinkRules>(batch);
        if (!verdict.IsValid) return verdict.ToErrorResponse();
        return Json(Ledger.Save(batch.Changes));
    }
}

public sealed class ContactLinks
{
    public ContactLink[] Changes { get; set; } = [];

    public IReadOnlyList<ContactLink> Rows { get; init; } = [];
}

public sealed record ContactLink(string Id, string Name, string Address);

public sealed record ContactLinkReceipt(IReadOnlyList<ContactLink> Rows, string Message);

public sealed class ContactLinkRules : ReactiveValidator<ContactLinks>
{
    public ContactLinkRules()
    {
        RuleForEach(batch => batch.Changes).SetValidator(new ContactLinkRowRules());
    }
}

internal sealed class ContactLinkRowRules : ReactiveValidator<ContactLink>
{
    internal ContactLinkRowRules()
    {
        RuleFor(link => link.Address).Url();
    }
}

internal static class ContactLinksActions
{
    internal static readonly AppEvent Save = AppEvent.Declare();
}

internal sealed class ContactLinkBook : IOwnedByAWorld
{
    private readonly Lock _gate = new();
    private ContactLink[] _rows =
    [
        new("L-1", "Resident portal", "https://portal.care.org/residents"),
        new("L-2", "Family newsletter", "https://news.care.org/family"),
    ];

    internal static ContactLinkBook Open() => new();

    public void Take(Seed seed)
    {
    }

    internal IReadOnlyList<ContactLink> Read()
    {
        lock (_gate) return _rows.ToArray();
    }

    internal ContactLinkReceipt Save(IReadOnlyList<ContactLink> changes)
    {
        lock (_gate)
        {
            _rows = _rows.Select(row => changes.FirstOrDefault(change => change.Id == row.Id) ?? row).ToArray();
            return new ContactLinkReceipt(_rows.ToArray(), "Saved " + string.Join("; ", changes.Select(change => change.Name + " · " + change.Address)));
        }
    }
}
