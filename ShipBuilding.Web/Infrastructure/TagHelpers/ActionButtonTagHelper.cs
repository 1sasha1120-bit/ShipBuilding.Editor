using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using static ShipBuilding.Web.Resources.WebTexts;

namespace ShipBuilding.Web.Infrastructure.TagHelpers
{
    public enum ActionButtonKind
    {
        Create,
        Save,
        Edit,
        Details,
        Delete
    }

    /// <summary>
    /// Кнопка дії CRUD: &lt;action-button kind="Edit" route-id="@Model.Id" /&gt;.
    /// Без submit — посилання на дію з назвою kind, з submit="true" — кнопка відправлення форми.
    /// З icon-only="true" — лише іконка в контурному стилі, підпис у title (для рядків таблиць).
    /// </summary>
    [HtmlTargetElement("action-button", TagStructure = TagStructure.WithoutEndTag)]
    public class ActionButtonTagHelper(IUrlHelperFactory urlHelperFactory) : TagHelper
    {
        public ActionButtonKind Kind { get; set; }

        public bool Submit { get; set; }

        [HtmlAttributeName("icon-only")]
        public bool IconOnly { get; set; }

        [HtmlAttributeName("route-id")]
        public int? RouteId { get; set; }

        public string? Controller { get; set; }

        [HtmlAttributeName("class")]
        public string? CssClass { get; set; }

        [ViewContext, HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var (icon, style, caption) = (Kind, Submit) switch
            {
                (ActionButtonKind.Create,  false) => ("bi-plus-lg",  "btn-primary",           CreateCaption),
                (ActionButtonKind.Create,  true)  => ("bi-bookmark", "btn-primary",           CreateCaption),
                (ActionButtonKind.Save,    _)     => ("bi-bookmark", "btn-primary",           SaveCaption),
                (ActionButtonKind.Edit,    _)     => ("bi-pencil",   "btn-primary",           EditCaption),
                (ActionButtonKind.Details, false) => ("bi-search",   "btn-outline-secondary", DetailsCaption),
                (ActionButtonKind.Delete,  false) => ("bi-trash",    "btn-outline-danger",    DeleteCaption),
                (ActionButtonKind.Delete,  true)  => ("bi-trash",    "btn-danger",            ConfirmDeleteCaption),
                _ => throw new ArgumentOutOfRangeException(nameof(Kind), Kind, null)
            };

            if (IconOnly && !style.StartsWith("btn-outline-"))
                style = style.Replace("btn-", "btn-outline-");

            output.TagMode = TagMode.StartTagAndEndTag;
            if (Submit)
            {
                output.TagName = "button";
                output.Attributes.SetAttribute("type", "submit");
            }
            else
            {
                var url = urlHelperFactory.GetUrlHelper(ViewContext);
                output.TagName = "a";
                output.Attributes.SetAttribute("href", url.Action(Kind.ToString(), Controller, new { id = RouteId }));
            }
            output.Attributes.SetAttribute("class", $"btn {style} {CssClass}".Trim());

            var iconTag = new TagBuilder("i");
            iconTag.AddCssClass($"bi {icon}");
            if (IconOnly)
            {
                output.Attributes.SetAttribute("title", caption);
                output.Attributes.SetAttribute("aria-label", caption);
                output.Content.AppendHtml(iconTag);
            }
            else
            {
                output.Content.AppendHtml(iconTag).Append($" {caption}");
            }
        }
    }
}
