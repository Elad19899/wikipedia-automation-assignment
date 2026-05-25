// Task 2 — Microsoft development tools link integrity.
// Test entry point: opens the article, lets the navbox Page Object collect
// every leaf technology entry, attaches a per-entry summary to the Allure
// report, then asserts that every entry is wrapped in an <a> tag. Failures
// are aggregated so all offenders are reported in one run.

using Allure.NUnit;
using Allure.NUnit.Attributes;
using WikipediaAutomation.Core.Models;
using WikipediaAutomation.Tests.Base;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
[AllureNUnit]
[AllureSuite("Task 2 — Microsoft development tools link integrity")]
[AllureFeature("Every technology name in the navbox is wrapped in an anchor tag")]
public sealed class Task2_LinkValidationTests : PlaywrightTestBase
{
    private IReadOnlyList<LinkValidationItem> _entries = [];

    [SetUp]
    public async Task LoadEntriesAsync()
    {
        Console.WriteLine("==================================================================");
        Console.WriteLine("[TASK 2] Microsoft development tools navbox — link integrity check");
        Console.WriteLine("==================================================================");

        Console.WriteLine($"[UI] >>> Navigation STARTED  -> {Settings.PageUrl}");
        await WikipediaPage.OpenAsync(Settings.PageUrl);
        Console.WriteLine($"[UI] <<< Navigation COMPLETED -> {Settings.PageUrl}");

        Console.WriteLine("[UI] Locating 'Microsoft development tools' navbox and collecting leaf entries...");
        _entries = await WikipediaPage.MicrosoftDevelopmentTools.GetTechnologyEntriesAsync();
        Console.WriteLine($"[UI] Navbox discovery COMPLETED. Total technology elements discovered = {_entries.Count}");

        AttachText("entries.summary.txt", string.Join(Environment.NewLine,
            _entries.Select(e => $"[{(e.IsHyperlink ? "LINK" : "TEXT")}] {e.Text}  ->  {e.Href ?? "(no href)"}")));
    }

    [Test, Order(1)]
    [AllureName("Navbox is discovered and contains at least one entry")]
    [AllureSeverity(Allure.Net.Commons.SeverityLevel.minor)]
    public void Navbox_Is_Discovered_And_Has_Entries()
    {
        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine($"[CHECK] Navbox discovered with {_entries.Count} entries (expecting > 0).");

        try
        {
            Assert.That(_entries.Count, Is.GreaterThan(0),
                "No entries were found inside the 'Microsoft development tools' navbox.");
            Console.WriteLine("[CHECK] ✅ SUCCESS — navbox has at least one entry.");
        }
        catch
        {
            Console.WriteLine("[CHECK] ❌ FAILURE — navbox produced zero entries.");
            throw;
        }
    }

    [Test, Order(2)]
    [AllureName("Every technology entry is wrapped in an <a> tag")]
    [AllureDescription(
        "Iterates all technology names extracted from the Microsoft development tools navbox " +
        "and asserts each one is a hyperlink. All offenders are reported in a single failure " +
        "message rather than stopping at the first one.")]
    [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
    public void All_Entries_Are_Hyperlinks()
    {
        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine($"[VALIDATE] Iterating over {_entries.Count} technology entries...");
        Console.WriteLine("------------------------------------------------------------------");

        var offenders = new List<LinkValidationItem>();
        var idx = 0;
        foreach (var entry in _entries)
        {
            idx++;
            if (entry.IsHyperlink)
            {
                Console.WriteLine($"[VALID]   ({idx,3}/{_entries.Count}) '{entry.Text}' is a valid hyperlink  ->  {entry.Href ?? "(self-link)"}");
            }
            else
            {
                Console.WriteLine($"[INVALID] ({idx,3}/{_entries.Count}) '{entry.Text}' is PLAIN TEXT (no <a> wrapper)");
                offenders.Add(entry);
            }
        }

        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine($"[SUMMARY] Total = {_entries.Count}   Valid links = {_entries.Count - offenders.Count}   Offenders = {offenders.Count}");

        if (offenders.Count > 0)
        {
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine($"[OFFENDERS] The following {offenders.Count} entr{(offenders.Count == 1 ? "y is" : "ies are")} NOT wrapped in an <a> tag:");
            foreach (var bad in offenders)
                Console.WriteLine($"[OFFENDERS]   - \"{bad.Text}\"");
            Console.WriteLine("------------------------------------------------------------------");
        }

        try
        {
            Assert.That(_entries.Count, Is.GreaterThan(0), "Navbox produced zero entries.");
            Assert.That(offenders, Is.Empty,
                "The following technology names are plain text rather than being wrapped in an <a> tag: " +
                string.Join(", ", offenders.Select(e => $"\"{e.Text}\"")));

            Console.WriteLine("[ASSERT] ✅ SUCCESS — every technology entry is wrapped in an <a> tag.");
            Console.WriteLine("==================================================================");
        }
        catch
        {
            Console.WriteLine($"[ASSERT] ❌ FAILURE — {offenders.Count} entr{(offenders.Count == 1 ? "y is" : "ies are")} not hyperlinks.");
            Console.WriteLine("==================================================================");
            throw;
        }
    }
}
