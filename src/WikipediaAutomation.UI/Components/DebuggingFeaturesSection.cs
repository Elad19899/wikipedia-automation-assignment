// Task 1 — UI extraction component.
// Page Object piece that owns the #Debugging_features heading and the
// content that follows it. ExtractPlainTextAsync() runs a single page.evaluate
// that walks DOM siblings from the heading wrapper until the next heading,
// cloning each node and stripping references / edit links before reading
// innerText — keeping the UI side's text scope identical to what the API
// client returns.

using Microsoft.Playwright;

namespace WikipediaAutomation.UI.Components;

public sealed class DebuggingFeaturesSection
{
    private const string AnchorId = "Debugging_features";

    private readonly IPage _page;

    public DebuggingFeaturesSection(IPage page)
    {
        _page = page;
    }

    public ILocator HeadingLocator => _page.Locator($"#{AnchorId}");

    public async Task WaitForVisibleAsync()
    {
        await HeadingLocator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
        });
    }

    public async Task<string> ExtractPlainTextAsync()
    {
        await WaitForVisibleAsync();

        // The heading is wrapped in a <div class="mw-heading"> that is the section anchor's grandparent.
        // We walk siblings of that wrapper, stopping at the next mw-heading wrapper of equal-or-higher
        // hierarchy (h2 / h3). Returns: heading text + paragraph(s) + bullet list, without references.
        var text = await _page.EvaluateAsync<string>(@"(anchorId) => {
            const heading = document.getElementById(anchorId);
            if (!heading) return '';
            const wrapper = heading.closest('.mw-heading') || heading.parentElement;
            if (!wrapper) return '';
            const collected = [heading.textContent.trim()];
            let cursor = wrapper.nextElementSibling;
            while (cursor) {
                if (cursor.classList && cursor.classList.contains('mw-heading')) break;
                if (/^H[1-6]$/i.test(cursor.tagName)) break;
                // skip references / edit links / hidden helper elements
                if (cursor.classList && (
                    cursor.classList.contains('mw-references-wrap') ||
                    cursor.classList.contains('mw-editsection')
                )) {
                    cursor = cursor.nextElementSibling;
                    continue;
                }
                const clone = cursor.cloneNode(true);
                clone.querySelectorAll('sup.reference, .mw-editsection, .mw-references-wrap, style, script')
                    .forEach(n => n.remove());
                const piece = clone.innerText ? clone.innerText.trim() : (clone.textContent || '').trim();
                if (piece) collected.push(piece);
                cursor = cursor.nextElementSibling;
            }
            return collected.join('\n');
        }", AnchorId);

        return text;
    }
}
