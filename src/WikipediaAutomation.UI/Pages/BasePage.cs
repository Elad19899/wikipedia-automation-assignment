// Shared infrastructure (Tasks 1, 2, 3).
// Common Page Object base: standard navigation helper, accessor for the
// <html> class list (used by the dark-mode assertion), and a screenshot
// helper. Every page object inherits from this so test classes never
// touch IPage directly.

using Microsoft.Playwright;

namespace WikipediaAutomation.UI.Pages;

public abstract class BasePage
{
    protected IPage Page { get; }

    protected BasePage(IPage page)
    {
        Page = page;
    }

    public async Task GoToAsync(string url)
    {
        await Page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
    }

    public async Task<string> GetHtmlClassListAsync()
    {
        var value = await Page.Locator("html").GetAttributeAsync("class");
        return value ?? string.Empty;
    }

    public Task<byte[]> ScreenshotAsync() =>
        Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = false });
}
