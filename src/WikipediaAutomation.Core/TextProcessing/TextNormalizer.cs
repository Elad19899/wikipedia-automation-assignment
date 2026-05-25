// Task 1 — text normalisation pipeline.
// Applied to both UI and API text before comparison: strips citation
// markers like [1], removes the "[edit]" section links, runs Unicode NFKD
// to fold compatibility characters, lowercases under the invariant culture,
// then collapses whitespace. Tokenize() then splits on non-alphanumeric
// boundaries to feed the unique-word counter.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WikipediaAutomation.Core.TextProcessing;

public static class TextNormalizer
{
    private static readonly Regex CitationBracketsPattern = new(@"\[\s*\d+\s*\]", RegexOptions.Compiled);
    private static readonly Regex EditSuffixPattern = new(@"\[\s*edit\s*\]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex WhitespacePattern = new(@"\s+", RegexOptions.Compiled);

    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var withoutCitations = CitationBracketsPattern.Replace(input, " ");
        var withoutEdit = EditSuffixPattern.Replace(withoutCitations, " ");
        var decomposed = withoutEdit.Normalize(NormalizationForm.FormKD);
        var lowered = decomposed.ToLower(CultureInfo.InvariantCulture);
        var collapsed = WhitespacePattern.Replace(lowered, " ").Trim();
        return collapsed;
    }

    public static IEnumerable<string> Tokenize(string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
            return [];

        var builder = new StringBuilder(normalizedText.Length);
        var tokens = new List<string>();

        foreach (var ch in normalizedText)
        {
            if (char.IsLetterOrDigit(ch))
            {
                builder.Append(ch);
            }
            else if (builder.Length > 0)
            {
                tokens.Add(builder.ToString());
                builder.Clear();
            }
        }

        if (builder.Length > 0)
            tokens.Add(builder.ToString());

        return tokens;
    }
}
