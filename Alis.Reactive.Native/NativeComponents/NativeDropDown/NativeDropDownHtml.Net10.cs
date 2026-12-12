#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Alis.Reactive.Native.NativeComponents;

public sealed partial class NativeDropDownBuilder
{
    private IEnumerable<SelectListItem> _items = [];

    /// <summary>Sets the drop-down's options.</summary>
    /// <param name="items">The options, MVC's own.</param>
    /// <returns>The builder.</returns>
    public NativeDropDownBuilder Items(IEnumerable<SelectListItem> items)
    {
        _items = items ?? throw new ArgumentNullException(nameof(items));
        return this;
    }

    internal partial Rendered<NativeDropDown, TModel> MvcDropDown<TModel, TValue>(InputField<TModel, TValue> field)
    {
        var context = field.Html.ViewContext;
        var member = context.HttpContext.RequestServices.GetRequiredService<ModelExpressionProvider>().CreateModelExpression(field.Html.ViewData, field.Member);
        var generator = context.HttpContext.RequestServices.GetRequiredService<IHtmlGenerator>();
        var selected = generator.GetCurrentValues(context, member.ModelExplorer, member.Name, allowMultiple: false);
        var sent = context.ViewData.ModelState.TryGetValue(context.ViewData.TemplateInfo.GetFullHtmlFieldName(member.Name), out var entry) && entry is { RawValue: not null };
        if (!sent && WrittenAs(field.ValueJson) is { } written) selected = new HashSet<string>(selected ?? [], StringComparer.OrdinalIgnoreCase) { written };
        return field.Render<NativeDropDown>(generator.GenerateSelect(context, member.ModelExplorer, _hasOptionLabel ? _optionLabel : null, member.Name, _items, selected, allowMultiple: false, AttributesUnder(field.Id)));
    }
}
#endif
