using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffOpenAWardPhoto(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73010.M21_X73010_0)]
    public async Task the_editor_names_the_photo_staff_opened()
    {
        var photo = await NewWorld();
        await photo.Page.GotoAsync(CarePages.WardPhoto);
        await Expect(photo.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Ward photo", Exact = true })).ToBeVisibleAsync();
        var opened = photo.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Opened photo", Exact = true });
        await Expect(opened).ToHaveTextAsync("None");

        await photo.Page.Locator("#ward-photo_dropfileUpload").SetInputFilesAsync(new FilePayload { Name = "ward.png", MimeType = "image/png", Buffer = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAKAAAAB4CAIAAAD6wG44AAABHUlEQVR42u3RgRAAQAgAsHCCCOwRI4kjj293M1jk61Om65QQLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYME/W4YdikXIKYRBAAAAAElFTkSuQmCC") });
        await Expect(opened).ToHaveTextAsync("ward");
    }
}
