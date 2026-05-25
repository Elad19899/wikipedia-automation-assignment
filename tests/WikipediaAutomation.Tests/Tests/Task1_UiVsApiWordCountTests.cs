// Task 1 — UI vs API text comparison.
// Test entry point: drives the Page Object Model to read the Debugging
// features section, fetches the same section through the MediaWiki Parse
// API, then asserts that the unique-word counts on both sides match.

using Allure.NUnit;
using Allure.NUnit.Attributes;
using WikipediaAutomation.Core.TextProcessing;
using WikipediaAutomation.Infrastructure.Api;
using WikipediaAutomation.Tests.Base;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
[AllureNUnit]
[AllureSuite("Task 1 — UI vs API text comparison")]
[AllureFeature("Debugging features section content parity")]
public sealed class Task1_UiVsApiWordCountTests : PlaywrightTestBase
{
    [Test]
    [AllureName("UI and API unique word counts for 'Debugging features' match exactly")]
    [AllureDescription(
        "Extracts the 'Debugging features' section text from the UI (via Page Object Model) and " +
        "from the MediaWiki Parse API, normalizes both strings, tokenizes them, and asserts the " +
        "unique-word counts are equal.")]
    [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
    public async Task Ui_And_Api_Have_Identical_Unique_Word_Counts()
    {
        Console.WriteLine("==================================================================");
        Console.WriteLine("[TASK 1] UI vs API unique-word-count parity for 'Debugging features'");
        Console.WriteLine("==================================================================");

        Console.WriteLine($"[UI] >>> Navigation STARTED  -> {Settings.PageUrl}");
        await WikipediaPage.OpenAsync(Settings.PageUrl);
        Console.WriteLine($"[UI] <<< Navigation COMPLETED -> {Settings.PageUrl}");

        Console.WriteLine($"[UI] Extracting section text for: '{Settings.TargetSectionHeading}'");
        var uiText = await WikipediaPage.DebuggingFeatures.ExtractPlainTextAsync();
        Console.WriteLine($"[UI] Extraction COMPLETED. Raw character count = {uiText.Length}");

        using var api = new MediaWikiApiClient(Settings);
        Console.WriteLine($"[API] >>> Request SENT to MediaWiki parse endpoint for section: '{Settings.TargetSectionHeading}'");
        var apiSection = await api.GetSectionPlainTextAsync(Settings.PageTitle, Settings.TargetSectionHeading);
        Console.WriteLine($"[API] <<< Response RECEIVED. Raw character count = {apiSection.RawText.Length}");

        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine("[STATS] Raw character counts");
        Console.WriteLine($"[STATS]   UI  raw chars : {uiText.Length}");
        Console.WriteLine($"[STATS]   API raw chars : {apiSection.RawText.Length}");
        Console.WriteLine("------------------------------------------------------------------");

        var uiCount = UniqueWordCounter.Count("ui", uiText);
        var apiCount = UniqueWordCounter.Count("api", apiSection.RawText);

        Console.WriteLine("[STATS] Unique word counts");
        Console.WriteLine($"[STATS]   UI  total tokens : {uiCount.TotalWords}   |  unique words : {uiCount.UniqueWords}");
        Console.WriteLine($"[STATS]   API total tokens : {apiCount.TotalWords}   |  unique words : {apiCount.UniqueWords}");
        Console.WriteLine("------------------------------------------------------------------");

        AttachText("ui.raw.txt", uiText);
        AttachText("api.raw.txt", apiSection.RawText);
        AttachText("ui.unique-words.txt", string.Join(Environment.NewLine, uiCount.Words.OrderBy(w => w)));
        AttachText("api.unique-words.txt", string.Join(Environment.NewLine, apiCount.Words.OrderBy(w => w)));

        var symmetricDifference = uiCount.Words.ToHashSet();
        symmetricDifference.SymmetricExceptWith(apiCount.Words);
        if (symmetricDifference.Count > 0)
        {
            Console.WriteLine($"[DIFF] Symmetric difference contains {symmetricDifference.Count} word(s):");
            Console.WriteLine($"[DIFF]   {string.Join(", ", symmetricDifference.OrderBy(w => w))}");
            AttachText("diff.symmetric-difference.txt",
                string.Join(Environment.NewLine, symmetricDifference.OrderBy(w => w)));
        }
        else
        {
            Console.WriteLine("[DIFF] Symmetric difference is EMPTY — UI and API agree on every unique word.");
        }

        Console.WriteLine("------------------------------------------------------------------");
        Console.WriteLine($"[ASSERT] Expecting UI unique words ({uiCount.UniqueWords}) == API unique words ({apiCount.UniqueWords})");

        try
        {
            Assert.That(uiCount.UniqueWords, Is.EqualTo(apiCount.UniqueWords),
                $"UI unique word count ({uiCount.UniqueWords}) did not match API ({apiCount.UniqueWords}). " +
                $"Symmetric difference: {string.Join(", ", symmetricDifference.OrderBy(w => w))}");

            Console.WriteLine("[ASSERT] ✅ SUCCESS — UI and API unique word counts match exactly.");
            Console.WriteLine("==================================================================");
        }
        catch
        {
            Console.WriteLine($"[ASSERT] ❌ FAILURE — UI ({uiCount.UniqueWords}) != API ({apiCount.UniqueWords}).");
            Console.WriteLine("==================================================================");
            throw;
        }
    }
}
