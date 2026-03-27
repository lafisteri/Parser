namespace Parser.Models;

public sealed class ProductInfo
{
    public string Url { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Price { get; init; } = string.Empty;
    public string Availability { get; init; } = string.Empty;
    public string UPC { get; init; } = string.Empty;
    public string Rating { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;

    public override string ToString()
    {
        return
            $"Url: {Url}\n" +
            $"Title: {Title}\n" +
            $"Price: {Price}\n" +
            $"Availability: {Availability}\n" +
            $"UPC: {UPC}\n" +
            $"Rating: {Rating}\n" +
            $"Description: {Description}";
    }
}