// Shared infrastructure (Tasks 1, 2, 3).
// Single place that launches a browser. Resolves the channel (chromium /
// firefox / webkit) from TestSettings and honours Headless, Timeout, and
// SlowMo. Test fixtures call this from OneTimeSetUp.

using Microsoft.Playwright;

namespace WikipediaAutomation.Infrastructure.Configuration;

public static class BrowserFactory
{
    public static async Task<IBrowser> LaunchAsync(IPlaywright playwright, TestSettings settings)
    {
        var options = new BrowserTypeLaunchOptions
        {
            Headless = settings.Headless,
            Timeout = settings.DefaultTimeoutMs,
            SlowMo = settings.SlowMoMs,
        };

        return settings.BrowserChannel.ToLowerInvariant() switch
        {
            "firefox" => await playwright.Firefox.LaunchAsync(options),
            "webkit" => await playwright.Webkit.LaunchAsync(options),
            _ => await playwright.Chromium.LaunchAsync(options),
        };
    }
}
