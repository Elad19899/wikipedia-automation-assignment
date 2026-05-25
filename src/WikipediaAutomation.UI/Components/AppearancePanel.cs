// Task 3 — Appearance panel component.
// Page Object piece that wraps the right-side "Color (beta)" sidebar.
// Opens the panel if collapsed and clicks the Dark radio's label (most
// reliable interaction because the radio input itself can be visually
// hidden). Wikipedia toggles skin-theme-clientpref-night onto the <html>
// element in response, which the test then asserts on.

using Microsoft.Playwright;

namespace WikipediaAutomation.UI.Components;

/// Wraps the right-side "Appearance" sidebar where "Color (beta)" lives.
/// On Vector 2022, Wikipedia applies the chosen color scheme by toggling
/// the class on the <html> element between:
///   skin-theme-clientpref-day    (light)
///   skin-theme-clientpref-night  (dark)
///   skin-theme-clientpref-os     (automatic)
/// The radio inputs use ids of the form: skin-client-pref-skin-theme-value-night.
public sealed class AppearancePanel
{
    private const string DarkModeClass = "skin-theme-clientpref-night";
    private const string DarkRadioId = "skin-client-pref-skin-theme-value-night";

    private readonly IPage _page;

    public AppearancePanel(IPage page)
    {
        _page = page;
    }

    public static string DarkClassName => DarkModeClass;

    public ILocator AppearanceToggle => _page.Locator("#vector-page-titlebar-toggle-appearance, #p-vector-user-menu-appearance");

    public ILocator DarkRadio => _page.Locator($"#{DarkRadioId}");

    public ILocator DarkRadioLabel => _page.Locator($"label[for='{DarkRadioId}']");

    public async Task OpenIfClosedAsync()
    {
        if (await DarkRadio.CountAsync() == 0)
            return;
        if (await DarkRadio.IsVisibleAsync())
            return;

        if (await AppearanceToggle.CountAsync() > 0 && await AppearanceToggle.IsVisibleAsync())
        {
            await AppearanceToggle.ClickAsync();
            await DarkRadio.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Attached,
            });
        }
    }

    public async Task SelectDarkAsync()
    {
        Console.WriteLine("[UI:Appearance] Opening 'Color (beta)' panel (if collapsed)...");
        await OpenIfClosedAsync();

        // The radio input itself can be visually hidden; clicking the label is the most
        // reliable interaction (mirrors how a real user toggles the choice).
        var label = DarkRadioLabel;
        if (await label.CountAsync() > 0)
        {
            Console.WriteLine("[UI:Appearance] Clicking the 'Dark' theme label...");
            await label.ClickAsync();
            Console.WriteLine("[UI:Appearance] 'Dark' theme label CLICKED.");
        }
        else
        {
            Console.WriteLine("[UI:Appearance] Dark label not present — forcing radio check on the Dark input...");
            await DarkRadio.CheckAsync(new LocatorCheckOptions { Force = true });
            Console.WriteLine("[UI:Appearance] Dark radio CHECKED (forced).");
        }
    }
}
