// Task 1 — API client abstraction.
// Defines the contract the test depends on for fetching a section's plain
// text. Keeping the abstraction in Core lets the domain layer remain free
// of HttpClient / HTML parsing concerns and allows the API client to be
// substituted (for example by a fake in unit tests).

using WikipediaAutomation.Core.Models;

namespace WikipediaAutomation.Core.Abstractions;

public interface IWikipediaApiClient
{
    Task<SectionContent> GetSectionPlainTextAsync(
        string pageTitle,
        string sectionHeading,
        CancellationToken cancellationToken = default);
}
