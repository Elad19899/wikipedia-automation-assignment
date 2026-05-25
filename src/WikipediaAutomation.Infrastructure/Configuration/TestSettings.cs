// Shared infrastructure (Tasks 1, 2, 3).
// Strongly-typed runtime settings bound from appsettings.json. Exposes the
// rendered article URL and the MediaWiki API endpoint as computed
// properties so callers never assemble URLs by hand. SlowMoMs is honoured
// by BrowserFactory for visual debugging.

namespace WikipediaAutomation.Infrastructure.Configuration;

public sealed class TestSettings
{
    public string WikipediaBaseUrl { get; init; } = "https://en.wikipedia.org";
    public string PageTitle { get; init; } = "Playwright_(software)";
    public string TargetSectionHeading { get; init; } = "Debugging features";
    public string NavboxTitle { get; init; } = "Microsoft development tools";
    public bool Headless { get; init; } = true;
    public string BrowserChannel { get; init; } = "chromium";
    public int DefaultTimeoutMs { get; init; } = 30_000;
    public int SlowMoMs { get; init; } = 0;

    public string PageUrl => $"{WikipediaBaseUrl.TrimEnd('/')}/wiki/{PageTitle}";
    public string ApiEndpoint => $"{WikipediaBaseUrl.TrimEnd('/')}/w/api.php";
}
