#if NET48
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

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
        var html = field.Html;
        var expression = ExpressionHelper.GetExpressionText(field.Member);
        var name = html.ViewData.TemplateInfo.GetFullHtmlFieldName(expression);
        var select = new TagBuilder("select") { InnerHtml = OptionsOf(SelectedIn(html, expression, name, field.ValueJson)) };
        select.MergeAttributes(AttributesUnder(field.Id));
        select.MergeAttribute("name", name, true);
        if (html.ViewData.ModelState.TryGetValue(name, out var state) && state.Errors.Count > 0) select.AddCssClass(HtmlHelper.ValidationInputCssClassName);
        select.MergeAttributes(html.GetUnobtrusiveValidationAttributes(expression, ModelMetadata.FromLambdaExpression(field.Member, html.ViewData)));
        return field.Render<NativeDropDown>(new HtmlString(select.ToString(TagRenderMode.Normal)));
    }

    private static HashSet<string>? SelectedIn(HtmlHelper html, string expression, string name, string valueJson)
    {
        if (html.ViewData.ModelState.TryGetValue(name, out var state) && state.Value?.ConvertTo(typeof(string), null) is string sent) return new(StringComparer.OrdinalIgnoreCase) { sent };
        if (html.ViewData.Eval(expression) is not { } model) return null;
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Convert.ToString(model, CultureInfo.CurrentCulture) };
        if (model is Enum member) selected.Add(member.ToString("d"));
        if (WrittenAs(valueJson) is { } written) selected.Add(written);
        return selected;
    }

    private static string OptionOf(string text, string? value, bool selected, bool disabled)
    {
        var option = new TagBuilder("option");
        option.SetInnerText(text);
        if (value is not null) option.Attributes["value"] = value;
        if (selected) option.Attributes["selected"] = "selected";
        if (disabled) option.Attributes["disabled"] = "disabled";
        return option.ToString(TagRenderMode.Normal);
    }

    private string OptionsOf(HashSet<string>? selected)
    {
        var options = new StringBuilder();
        if (_hasOptionLabel) options.AppendLine(OptionOf(_optionLabel, string.Empty, false, false));
        foreach (var group in _items.GroupBy(item => (object?)item.Group ?? item))
        {
            var heading = group.First().Group;
            var holder = new TagBuilder("optgroup");
            if (heading?.Name is { } label) holder.MergeAttribute("label", label);
            if (heading is { Disabled: true }) holder.MergeAttribute("disabled", "disabled");
            if (heading is not null) options.AppendLine(holder.ToString(TagRenderMode.StartTag));
            foreach (var item in group) options.AppendLine(OptionOf(item.Text, item.Value, selected is null ? item.Selected : selected.Contains(item.Value ?? item.Text), item.Disabled));
            if (heading is not null) options.AppendLine(holder.ToString(TagRenderMode.EndTag));
        }

        return options.ToString();
    }
}
#endif
