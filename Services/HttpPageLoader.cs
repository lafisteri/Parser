using System.Net;
using Parser.Interfaces;

namespace Parser.Services;

public sealed class HttpPageLoader : IPageLoader
{
    private readonly HttpClient _httpClient;

    public HttpPageLoader(TimeSpan timeout, TimeSpan delayBetweenRequests)
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };

        _httpClient = new HttpClient(handler)
        {
            Timeout = timeout
        };

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0"
        );
    }

    public async Task<string> LoadHtmlAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}