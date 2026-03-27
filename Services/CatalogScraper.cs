using HtmlAgilityPack;
using Parser.Interfaces;

namespace Parser.Services;

public sealed class CatalogScraper
{
    private readonly IPageLoader _loader;
    private readonly CatalogPageParser _catalogPageParser;

    public CatalogScraper(IPageLoader loader, CatalogPageParser catalogPageParser)
    {
        _loader = loader;
        _catalogPageParser = catalogPageParser;
    }

    public async Task<List<string>> CollectAllProductLinksAsync(
        string startUrl,
        CancellationToken cancellationToken = default)
    {
        var allLinks = new HashSet<string>();
        string currentPageUrl = startUrl;
        int pageNumber = 1;

        while (!string.IsNullOrWhiteSpace(currentPageUrl))
        {
            string html = await _loader.LoadHtmlAsync(currentPageUrl, cancellationToken);

            var document = new HtmlDocument();
            document.LoadHtml(html);

            List<string> pageLinks = _catalogPageParser.ExtractProductLinks(
                document.DocumentNode,
                currentPageUrl
            );

            int beforeCount = allLinks.Count;

            foreach (string link in pageLinks)
            {
                allLinks.Add(link);
            }

            int addedCount = allLinks.Count - beforeCount;

            Console.WriteLine(
                $"Page {pageNumber}: found {pageLinks.Count} links, added {addedCount}, total {allLinks.Count}"
            );

            if (addedCount == 0)
            {
                Console.WriteLine("No new links found. Stopping pagination.");
                break;
            }

            currentPageUrl = _catalogPageParser.GetNextPageUrl(document.DocumentNode, currentPageUrl);
            pageNumber++;
        }

        return allLinks.ToList();
    }
}