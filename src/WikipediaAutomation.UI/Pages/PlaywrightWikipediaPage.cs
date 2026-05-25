// Shared infrastructure (Tasks 1, 2, 3).
// Top-level Page Object for the Playwright (software) article. Composes
// the three component objects each task drives:
//   - DebuggingFeatures        — Task 1 (UI text extraction)
//   - MicrosoftDevelopmentTools — Task 2 (link integrity)
//   - Appearance               — Task 3 (dark-mode toggle)

using Microsoft.Playwright;
using WikipediaAutomation.UI.Components;

namespace WikipediaAutomation.UI.Pages;

public sealed class PlaywrightWikipediaPage : BasePage
{
    public DebuggingFeaturesSection DebuggingFeatures { get; }
    public MicrosoftDevelopmentToolsNavbox MicrosoftDevelopmentTools { get; }
    public AppearancePanel Appearance { get; }

    public PlaywrightWikipediaPage(IPage page) : base(page)
    {
        DebuggingFeatures = new DebuggingFeaturesSection(page);
        MicrosoftDevelopmentTools = new MicrosoftDevelopmentToolsNavbox(page);
        Appearance = new AppearancePanel(page);
    }

    public async Task OpenAsync(string url)
    {
        await GoToAsync(url);
        await DebuggingFeatures.WaitForVisibleAsync();
    }
}
