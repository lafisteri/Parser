using HtmlAgilityPack;
using Parser.Interfaces;
using Parser.Models;

namespace Parser.Services;

public sealed class ProductPageParser
{
    private readonly IPageLoader _loader;

    public ProductPageParser(IPageLoader loader)
    {
        _loader = loader;
    }

    public async Task<ProductInfo> ParsePageAsync(string url, CancellationToken cancellationToken = default)
    {
        string html = await _loader.LoadHtmlAsync(url, cancellationToken);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var root = doc.DocumentNode;

        return new ProductInfo
        {
            Url = url,
            Title = GetTitle(root),
            Price = GetPrice(root),
            Availability = GetAvailability(root),
            Description = GetDescription(root),
            UPC = GetUpc(root),
            Rating = GetRating(root)
        };
    }

    private static string GetTitle(HtmlNode root)
    {
        return Clean(root.SelectSingleNode("//h1")?.InnerText);
    }

    private static string GetPrice(HtmlNode root)
    {
        return Clean(root.SelectSingleNode("//p[@class='price_color']")?.InnerText);
    }

    private static string GetAvailability(HtmlNode root)
    {
        return Clean(root.SelectSingleNode("//p[contains(@class,'instock')]")?.InnerText);
    }

    private static string GetDescription(HtmlNode root)
    {
        var node = root.SelectSingleNode("//div[@id='product_description']/following-sibling::p");

        var text = Clean(node?.InnerText);

        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text.Length > 200
            ? text.Substring(0, 200) + "..."
            : text;
    }

    private static string GetUpc(HtmlNode root)
    {
        var node = root.SelectSingleNode("//th[text()='UPC']/following-sibling::td");
        return Clean(node?.InnerText);
    }

    private static string GetRating(HtmlNode root)
    {
        var node = root.SelectSingleNode("//p[contains(@class,'star-rating')]");

        var classValue = node?.GetAttributeValue("class", "");

        return classValue?.Replace("star-rating", "").Trim() ?? "";
    }

    private static string Clean(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return HtmlEntity.DeEntitize(value).Trim();
    }
}