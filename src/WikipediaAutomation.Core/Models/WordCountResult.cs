// Task 1 — domain model.
// Output of UniqueWordCounter. Carries the source label (ui / api), the
// raw token count, the unique count used in the assertion, and the full
// unique-word set used by the Allure diff attachment.

namespace WikipediaAutomation.Core.Models;

public sealed record WordCountResult(
    string Source,
    int TotalWords,
    int UniqueWords,
    IReadOnlyCollection<string> Words);
