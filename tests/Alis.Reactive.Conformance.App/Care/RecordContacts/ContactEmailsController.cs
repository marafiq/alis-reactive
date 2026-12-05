using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ContactEmailsController : Controller
{
    private ContactEmailBook Ledger => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(ContactEmailBook.Open);

    [HttpGet(CarePages.ContactEmails)]
    public IActionResult Review() => View("/Care/RecordContacts/ContactEmails.cshtml", new ContactEmails { Rows = Ledger.Read() });

    [HttpPost(CareEndpoints.ContactEmails)]
    [ValidateAntiForgeryToken]
    public IActionResult Save([FromBody] ContactEmails batch)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var verdict = this.Validate<ContactEmails, ContactEmailRules>(batch);
        if (!verdict.IsValid) return verdict.ToErrorResponse();
        return Json(Ledger.Save(batch.Changes));
    }
}

public sealed class ContactEmails
{
    public ContactEmail[] Changes { get; set; } = [];

    public IReadOnlyList<ContactEmail> Rows { get; init; } = [];
}

public sealed record ContactEmail(string Id, string Name, string Email);

public sealed record ContactEmailReceipt(IReadOnlyList<ContactEmail> Rows, string Message);

public sealed class ContactEmailRules : ReactiveValidator<ContactEmails>
{
    public ContactEmailRules()
    {
        RuleForEach(batch => batch.Changes).SetValidator(new ContactEmailRowRules());
    }
}

internal sealed class ContactEmailRowRules : ReactiveValidator<ContactEmail>
{
    internal ContactEmailRowRules()
    {
        RuleFor(contact => contact.Email).EmailAddress();
    }
}

internal static class ContactEmailsActions
{
    internal static readonly AppEvent Save = AppEvent.Declare();
}

internal sealed class ContactEmailBook : IOwnedByAWorld
{
    private readonly Lock _gate = new();
    private ContactEmail[] _rows =
    [
        new("C-1", "Rose Hill", "rose@hill.org"),
        new("C-2", "Owen Hill", "owen@hill.org"),
    ];

    internal static ContactEmailBook Open() => new();

    public void Take(Seed seed)
    {
    }

    internal IReadOnlyList<ContactEmail> Read()
    {
        lock (_gate) return _rows.ToArray();
    }

    internal ContactEmailReceipt Save(IReadOnlyList<ContactEmail> changes)
    {
        lock (_gate)
        {
            _rows = _rows.Select(row => changes.FirstOrDefault(change => change.Id == row.Id) ?? row).ToArray();
            return new ContactEmailReceipt(_rows.ToArray(), "Saved " + string.Join("; ", changes.Select(change => change.Name + " · " + change.Email)));
        }
    }
}
