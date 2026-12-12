using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WingTreeController : Controller
{
    [HttpGet(CarePages.WingTree)]
    public IActionResult Open() => View("/Care/BedBoard/WingTree.cshtml", new WingTree([new WingBranch("rose", "Rose wing", [new WardLeaf("rose-1", "Ward R1")]), new WingBranch("lily", "Lily wing", [new WardLeaf("lily-1", "Ward L1")])]));
}

public sealed record WingTree(IReadOnlyList<WingBranch> Wings);

public sealed record WingBranch(string Code, string Name, IReadOnlyList<WardLeaf> Wards);

public sealed record WardLeaf(string Code, string Name);
