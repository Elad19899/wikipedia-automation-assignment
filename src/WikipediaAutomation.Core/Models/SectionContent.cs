// Task 1 — domain model.
// Wraps the plain-text body of a Wikipedia section together with its
// heading. Both the API client and (indirectly) the UI Page Object speak
// in this shape so the text-processing layer can be source-agnostic.

namespace WikipediaAutomation.Core.Models;

public sealed record SectionContent(string Title, string RawText)
{
    public static SectionContent Empty(string title) => new(title, string.Empty);
}
