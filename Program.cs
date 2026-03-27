using Parser.Interfaces;
using Parser.Services;
using HtmlAgilityPack;
using Parser.Models;

namespace Parser;

public static class Program
{
    const string catalogUrl = "https://books.toscrape.com/catalogue/category/books/mystery_3/index.html";
    const string productUrl = "https://books.toscrape.com/catalogue/sharp-objects_997/index.html";
    const string outputPath = "output/products.csv";
    public static async Task Main(string[] args)
    {
        using IPageLoader loader = new HttpPageLoader(
            timeout: TimeSpan.FromSeconds(10),
            delayBetweenRequests: TimeSpan.FromMilliseconds(500)
        );

        try
        {
            //task 1
            /*Console.WriteLine("\n task 1");
            Console.WriteLine($"Loading: {catalogUrl}");
            string html = await loader.LoadHtmlAsync(catalogUrl);
            Console.WriteLine($"HTML length: {html.Length}");*/

            //task 2
            /*Console.WriteLine("\n task 2");
            var parser = new ProductPageParser(loader);
            var product = await parser.ParsePageAsync(productUrl);
            Console.WriteLine(product);*/

            //task 3
            /*Console.WriteLine("\n task 3");
            string html = await loader.LoadHtmlAsync(catalogUrl);
            var document = new HtmlDocument();
            document.LoadHtml(html);

            var parser = new CatalogPageParser();
            List<string> links = parser.ExtractProductLinks(document.DocumentNode);

            Console.WriteLine($"Found links: {links.Count}");
            Console.WriteLine();

            foreach (string link in links.Take(10))
            {
                Console.WriteLine(link);
            }*/

            //task 4
            /*Console.WriteLine("\n task 4");
            var catalogPageParser = new CatalogPageParser();
            var catalogScraper = new CatalogScraper(loader, catalogPageParser);

            List<string> links = await catalogScraper.CollectAllProductLinksAsync(catalogUrl);

            Console.WriteLine();
            Console.WriteLine($"Final total links: {links.Count}");
            Console.WriteLine();

            foreach (string link in links.Take(10))
            {
                Console.WriteLine(link);
            }*/

            //task 6
            Console.WriteLine("\n task 6");
            var catalogPageParser = new CatalogPageParser();
            var catalogScraper = new CatalogScraper(loader, catalogPageParser);
            var productParser = new ProductPageParser(loader);
            var csvExporter = new CsvExporter();

            List<string> productLinks = await catalogScraper.CollectAllProductLinksAsync(catalogUrl);

            Console.WriteLine();
            Console.WriteLine($"Total product links collected: {productLinks.Count}");
            Console.WriteLine();

            var products = new List<ProductInfo>();

            foreach (string productLink in productLinks)
            {
                Console.WriteLine($"Parsing: {productLink}");

                ProductInfo product = await productParser.ParsePageAsync(productLink);
                products.Add(product);
            }

            csvExporter.SaveProducts(products, outputPath);

            Console.WriteLine();
            Console.WriteLine("CSV file created successfully.");
            Console.WriteLine($"Saved to: {outputPath}");
            Console.WriteLine($"Total products saved: {products.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error");
            Console.WriteLine(ex.Message);
        }
    }
}