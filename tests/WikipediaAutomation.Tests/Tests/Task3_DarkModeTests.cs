// Task 3 — dark mode validation.
// Test entry point: opens the article, drives the Appearance panel Page
// Object to select Dark, then asserts both that the <html> element gains
// the skin-theme-clientpref-night class and that the computed body
// background colour darkens (a behavioural cross-check on top of the
// class-based assertion).

using Allure.NUnit;
using Allure.NUnit.Attributes;
using WikipediaAutomation.Tests.Base;
using WikipediaAutomation.UI.Components;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
[AllureNUnit]
[AllureSuite("Task 3 — Dark mode theme toggle")]
[AllureFeature("Color (beta) appearance preference applies to the DOM")]
public sealed class Task3_DarkModeTests : PlaywrightTestBase
{
    [Test]
    [AllureName("Selecting Dark in the appearance panel adds skin-theme-clientpref-night to <html>")]
    [AllureDescription(
        "Opens the article, expands the 'Color (beta)' appearance panel if needed, selects Dark, " +
        "and asserts the <html> element's class list contains the dark-mode class. Also verifies " +
        "the computed background colour darkens, as a behavioural cross-check.")]
    [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
    public async Task Dark_Mode_Toggle_Applies_To_Dom()
    {
        Console.WriteLine("==================================================================");
        Console.WriteLine("[TASK 3] Dark-mode appearance toggle validation");
        Console.WriteLine("==================================================================");

        Console.WriteLine($"[UI] >>> Navigation STARTED  -> {Settings.PageUrl}");
        await WikipediaPage.OpenAsync(Settings.PageUrl);
        Console.WriteLine($"[UI] <<< Navigation COMPLETED -> {Settings.PageUrl}");

        var classBefore = await WikipediaPage.GetHtmlClassListAsync();
        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine("[STATE] Initial <html> class list (BEFORE dark-mode toggle):");
        Console.WriteLine($"[STATE]   \"{classBefore}\"");
        Console.WriteLine($"[STATE]   contains '{AppearancePanel.DarkClassName}' ? {classBefore.Contains(AppearancePanel.DarkClassName)}");
        AttachText("html.classes.before.txt", classBefore);

        Assert.That(classBefore, Does.Not.Contain(AppearancePanel.DarkClassName),
            "Test pre-condition: page should not start in dark mode.");

        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine("[ACTION] Clicking the 'Dark' theme button in the Color (beta) panel...");
        await WikipediaPage.Appearance.SelectDarkAsync();
        Console.WriteLine("[ACTION] 'Dark' theme button has been clicked.");

        // Wikipedia toggles the class on <html> synchronously after the click, but be defensive.
        Console.WriteLine($"[WAIT] Waiting for <html> to receive class '{AppearancePanel.DarkClassName}' (timeout 5000 ms)...");
        await Page.WaitForFunctionAsync(
            $"() => document.documentElement.classList.contains('{AppearancePanel.DarkClassName}')",
            options: new() { Timeout = 5000 });
        Console.WriteLine("[WAIT] Dark-mode class observed on <html>.");

        var classAfter = await WikipediaPage.GetHtmlClassListAsync();
        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine("[STATE] Updated <html> class list (AFTER dark-mode toggle):");
        Console.WriteLine($"[STATE]   \"{classAfter}\"");
        Console.WriteLine($"[STATE]   contains '{AppearancePanel.DarkClassName}'    ? {classAfter.Contains(AppearancePanel.DarkClassName)}");
        Console.WriteLine($"[STATE]   contains 'skin-theme-clientpref-day' ? {classAfter.Contains("skin-theme-clientpref-day")}");
        AttachText("html.classes.after.txt", classAfter);

        var backgroundColor = await Page.EvaluateAsync<string>(
            "() => getComputedStyle(document.body).backgroundColor");
        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine($"[STYLE] Computed body background-color = {backgroundColor}");
        Console.WriteLine($"[STYLE] Interpreted as dark color? {IsDarkColor(backgroundColor)}");
        AttachText("body.computed-background.txt", backgroundColor);

        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine("[ASSERT] Verifying: <html> has dark class, light class removed, body background is dark.");

        try
        {
            Assert.Multiple(() =>
            {
                Assert.That(classAfter, Does.Contain(AppearancePanel.DarkClassName),
                    "The <html> element did not receive the dark-mode class after toggling.");
                Assert.That(classAfter, Does.Not.Contain("skin-theme-clientpref-day"),
                    "The light-mode class should have been replaced when switching to dark.");
                Assert.That(IsDarkColor(backgroundColor), Is.True,
                    $"Expected the computed body background to be a dark RGB triplet, got: {backgroundColor}");
            });

            Console.WriteLine("[ASSERT] ✅ CONFIRMED — dark mode is successfully active.");
            Console.WriteLine($"[ASSERT]   • <html> class list contains '{AppearancePanel.DarkClassName}'");
            Console.WriteLine("[ASSERT]   • light-mode class 'skin-theme-clientpref-day' is no longer present");
            Console.WriteLine($"[ASSERT]   • computed body background ({backgroundColor}) is a dark color");
            Console.WriteLine("==================================================================");
        }
        catch
        {
            Console.WriteLine("[ASSERT] ❌ FAILURE — dark-mode state did not validate as expected.");
            Console.WriteLine("==================================================================");
            throw;
        }
    }

    private static bool IsDarkColor(string cssColor)
    {
        if (string.IsNullOrWhiteSpace(cssColor)) return false;
        var open = cssColor.IndexOf('(');
        var close = cssColor.IndexOf(')');
        if (open < 0 || close < 0 || close <= open) return false;
        var parts = cssColor[(open + 1)..close].Split(',');
        if (parts.Length < 3) return false;
        if (!int.TryParse(parts[0].Trim(), out var r)) return false;
        if (!int.TryParse(parts[1].Trim(), out var g)) return false;
        if (!int.TryParse(parts[2].Trim(), out var b)) return false;
        // ITU-R BT.601 luma; anything under ~96 is comfortably "dark".
        var luma = 0.299 * r + 0.587 * g + 0.114 * b;
        return luma < 96;
    }
}
