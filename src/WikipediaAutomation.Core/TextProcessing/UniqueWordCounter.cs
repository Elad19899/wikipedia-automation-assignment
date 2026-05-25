// Task 1 — unique word counting.
// Wraps TextNormalizer + a HashSet so the test calls a single helper for
// both the UI and API sides. The resulting WordCountResult exposes the
// unique-word count used by the equality assertion.

using WikipediaAutomation.Core.Models;

namespace WikipediaAutomation.Core.TextProcessing;

public static class UniqueWordCounter
{
    public static WordCountResult Count(string source, string rawText)
    {
        var normalized = TextNormalizer.Normalize(rawText);
        var tokens = TextNormalizer.Tokenize(normalized).ToList();
        var unique = new HashSet<string>(tokens, StringComparer.Ordinal);
        return new WordCountResult(source, tokens.Count, unique.Count, unique.ToList());
    }
}
