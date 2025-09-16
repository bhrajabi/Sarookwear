using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Mvc.Html;


public static class ImageHelper
{
    public static MvcHtmlString ImageFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expression)
    {
        var imgUrl = expression.Compile()(htmlHelper.ViewData.Model);
        return BuildImageTag(imgUrl.ToString(), null);
    }
    public static MvcHtmlString ImageFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expression, string noImagePath, object htmlAttributes)
    {
        if (htmlHelper.ViewData.Model != null)
        {
            var imgUrl = expression.Compile()(htmlHelper.ViewData.Model);

            if (imgUrl == null)
                return BuildImageTag(noImagePath, htmlAttributes);
            else
                return BuildImageTag(imgUrl.ToString(), htmlAttributes);
        }
        else
        {
            return BuildImageTag(noImagePath, htmlAttributes);
        }
    }
    private static MvcHtmlString BuildImageTag(string imgUrl, object htmlAttributes)
    {
        TagBuilder tag = new TagBuilder("img");
        tag.Attributes.Add("src", imgUrl);
        if (htmlAttributes != null)
            tag.MergeAttributes(new RouteValueDictionary(htmlAttributes));

        return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
    }

}