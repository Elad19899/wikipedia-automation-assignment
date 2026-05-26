// Task 1 — API extraction layer.
// Talks to the MediaWiki Parse API: first resolves the heading line into a
// section index, then downloads that section's rendered HTML and strips the
// references / edit-section / sup.reference / style / script nodes so the
// returned plain text matches the scope a reader sees on the rendered page.

using System.Net;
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
        const int maxAttempts = 5;
        for (var attempt = 1; ; attempt++)
        {
            using var response = await _http.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            }

            var isTransient = response.StatusCode == HttpStatusCode.TooManyRequests
                || (int)response.StatusCode >= 500;

            if (!isTransient || attempt >= maxAttempts)
            {
                response.EnsureSuccessStatusCode();
            }

            var wait = ComputeRetryDelay(response, attempt);
            Console.WriteLine(
                $"[API:MediaWiki] {(int)response.StatusCode} {response.StatusCode} — attempt {attempt}/{maxAttempts}, waiting {wait.TotalSeconds:0.0}s before retry");
            await Task.Delay(wait, cancellationToken);
        }
    }

    private static TimeSpan ComputeRetryDelay(HttpResponseMessage response, int attempt)
    {
        var retryAfter = response.Headers.RetryAfter;
        if (retryAfter is not null)
        {
            if (retryAfter.Delta is { } delta && delta > TimeSpan.Zero)
                return delta;
            if (retryAfter.Date is { } date)
            {
                var until = date - DateTimeOffset.UtcNow;
                if (until > TimeSpan.Zero) return until;
            }
        }

        var seconds = Math.Min(30, Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(seconds);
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
