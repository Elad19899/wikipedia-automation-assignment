// Task 2 — domain model.
// One row of the link-validation report: the entry's visible text, whether
// it was wrapped in an <a> tag, and (when present) the href value. Both
// the Page Object and the test fixture speak in this shape.

namespace WikipediaAutomation.Core.Models;

public sealed record LinkValidationItem(string Text, bool IsHyperlink, string? Href);
