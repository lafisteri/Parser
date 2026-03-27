namespace Parser.Interfaces;

public interface IPageLoader : IDisposable
{
    Task<string> LoadHtmlAsync(string url, CancellationToken cancellationToken = default);
}
