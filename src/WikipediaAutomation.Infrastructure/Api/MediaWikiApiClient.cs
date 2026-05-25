// Task 1 — API extraction layer.
// Talks to the MediaWiki Parse API: first resolves the heading line into a
// section index, then downloads that section's rendered HTML and strips the
// references / edit-section / sup.reference / style / script nodes so the
// returned plain text matches the scope a reader sees on the rendered page.

using System.Net.Http.Json;
using System.Text.Json;
using HtmlAgilityPack;
using WikipediaAutomation.Core.Abstractions;
using WikipediaAutomation.Core.Models;
using WikipediaAutomation.Infrastructure.Configuration;

namespace WikipediaAutomation.Infrastructure.Api;

public sealed class MediaWikiApiClient : IWikipediaApiClient, IDisposable
{
    private readonly HttpClient _http;
    private readonly TestSettings _settings;
    private readonly bool _ownsHttpClient;

    public MediaWikiApiClient(TestSettings settings, HttpClient? http = null)
    {
        _settings = settings;
        _http = http ?? new HttpClient();
        _ownsHttpClient = http is null;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("WikipediaAutomationTests/1.0 (educational; contact@example.com)");
    }

    public async Task<SectionContent> GetSectionPlainTextAsync(
        string pageTitle,
        string sectionHeading,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[API:MediaWiki] GetSectionPlainText  page='{pageTitle}'  section='{sectionHeading}'");

        var sectionIndex = await ResolveSectionIndexAsync(pageTitle, sectionHeading, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Section '{sectionHeading}' not found on page '{pageTitle}'.");
        Console.WriteLine($"[API:MediaWiki] Resolved section index = '{sectionIndex}' for heading '{sectionHeading}'");

        var html = await FetchSectionHtmlAsync(pageTitle, sectionIndex, cancellationToken);
        Console.WriteLine($"[API:MediaWiki] Received raw HTML length = {html.Length} chars");

        var plain = StripToPlainText(html);
        Console.WriteLine($"[API:MediaWiki] Stripped to plain text. Plain length = {plain.Length} chars");
        return new SectionContent(sectionHeading, plain);
    }

    private async Task<string?> ResolveSectionIndexAsync(
        string pageTitle,
        string heading,
        CancellationToken cancellationToken)
    {
        var url = $"{_settings.ApiEndpoint}?action=parse&page={Uri.EscapeDataString(pageTitle)}&format=json&prop=sections";
        Console.WriteLine($"[API:MediaWiki] GET >>> {url}");
        var response = await GetJsonWithRetryAsync<SectionListResponse>(url, cancellationToken);
        Console.WriteLine($"[API:MediaWiki] GET <<< received sections list ({response?.Parse?.Sections.Count ?? 0} sections)");
        var match = response?.Parse?.Sections
            .FirstOrDefault(s => string.Equals(s.Line, heading, StringComparison.OrdinalIgnoreCase));
        return match?.Index;
    }

    private async Task<string> FetchSectionHtmlAsync(
        string pageTitle,
        string sectionIndex,
        CancellationToken cancellationToken)
    {
        var url = $"{_settings.ApiEndpoint}?action=parse&page={Uri.EscapeDataString(pageTitle)}&format=json&prop=text&section={Uri.EscapeDataString(sectionIndex)}&disableeditsection=1";
        Console.WriteLine($"[API:MediaWiki] GET >>> {url}");
        var response = await GetJsonWithRetryAsync<SectionTextResponse>(url, cancellationToken);
        Console.WriteLine($"[API:MediaWiki] GET <<< received section HTML payload");
        return response?.Parse?.Text?.Content
            ?? throw new InvalidOperationException("Empty section text response.");
    }

    private async Task<T?> GetJsonWithRetryAsync<T>(string url, CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await _http.GetFromJsonAsync<T>(url, JsonOptions, cancellationToken);
            }
            catch (HttpRequestException) when (attempt < maxAttempts)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), cancellationToken);
            }
        }
    }

    private static string StripToPlainText(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var removeSelectors = new[]
        {
            "//div[contains(@class,'mw-references-wrap')]",
            "//ol[contains(@class,'references')]",
            "//sup[contains(@class,'reference')]",
            "//span[contains(@class,'mw-editsection')]",
            "//style",
            "//script",
            "//*[contains(@class,'noprint')]",
        };

        foreach (var xpath in removeSelectors)
        {
            var nodes = doc.DocumentNode.SelectNodes(xpath);
            if (nodes is null) continue;
            foreach (var node in nodes.ToList())
                node.Remove();
        }

        var text = HtmlEntity.DeEntitize(doc.DocumentNode.InnerText);
        return text;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public void Dispose()
    {
        if (_ownsHttpClient)
            _http.Dispose();
    }
}
