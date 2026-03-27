using HtmlAgilityPack;

namespace Parser.Services;

public sealed class CatalogPageParser
{
    public List<string> ExtractProductLinks(HtmlNode root, string currentPageUrl)
    {
        var links = new List<string>();

        var linkNodes = root.SelectNodes("//article[contains(@class, 'product_pod')]//h3/a");

        if (linkNodes == null)
        {
            return links;
        }

        foreach (var linkNode in linkNodes)
        {
            string? href = linkNode.GetAttributeValue("href", null);

            if (string.IsNullOrWhiteSpace(href))
            {
                continue;
            }

            string normalizedHref = href.Replace("../../../", "catalogue/");
            string absoluteUrl = new Uri(new Uri("https://books.toscrape.com/"), normalizedHref).ToString();

            links.Add(absoluteUrl);
        }

        return links.Distinct().ToList();
    }

    public string GetNextPageUrl(HtmlNode root, string currentPageUrl)
    {
        var nextNode = root.SelectSingleNode("//li[@class='next']/a");

        if (nextNode == null)
        {
            return string.Empty;
        }

        string? href = nextNode.GetAttributeValue("href", null);

        if (string.IsNullOrWhiteSpace(href))
        {
            return string.Empty;
        }

        return new Uri(new Uri(currentPageUrl), href).ToString();
    }
}