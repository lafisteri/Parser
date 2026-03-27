namespace Parser.Models;

public sealed class CatalogProductCard
{
    public string Url { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Article { get; init; } = string.Empty;
    public string ReviewsCount { get; init; } = string.Empty;
    public string Price { get; init; } = string.Empty;
    public string Availability { get; init; } = string.Empty;

    public override string ToString()
    {
        return
            $"Title: {Title}\n" +
            $"Url: {Url}\n" +
            $"Article: {Article}\n" +
            $"ReviewsCount: {ReviewsCount}\n" +
            $"Price: {Price}\n" +
            $"Availability: {Availability}";
    }
}