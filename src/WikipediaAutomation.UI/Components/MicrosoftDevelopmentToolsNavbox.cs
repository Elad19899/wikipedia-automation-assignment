// Task 2 — Microsoft development tools navbox component.
// Page Object piece that locates the footer navbox by its aria-labelledby
// id (the brief places this list under "Debugging features" but on the
// live page it lives in a footer navbox — see README). Collects only the
// leaf <li> entries (navbox-group <th> cells are category labels, not
// technology names) and reports whether each one is wrapped in an <a> tag.

using Microsoft.Playwright;
using WikipediaAutomation.Core.Models;

namespace WikipediaAutomation.UI.Components;

/// Validates the Microsoft development tools navbox at the bottom of the page.
/// On the live page this list is not nested inside the Debugging features section,
/// it lives in a footer navbox keyed by an aria-labelledby div whose id begins with
/// "Microsoft_development_tools". The README documents this deviation from the brief.
public sealed class MicrosoftDevelopmentToolsNavbox
{
    private readonly IPage _page;

    public MicrosoftDevelopmentToolsNavbox(IPage page)
    {
        _page = page;
    }

    public ILocator RootLocator =>
        _page.Locator("div.navbox", new PageLocatorOptions { Has = _page.Locator("div[id^='Microsoft_development_tools']") });

    public async Task ExpandIfCollapsedAsync()
    {
        var collapseToggle = RootLocator.Locator("a.mw-collapsible-toggle, .mw-collapsible-text").First;
        if (await collapseToggle.CountAsync() > 0 && await collapseToggle.IsVisibleAsync())
        {
            var ariaExpanded = await collapseToggle.GetAttributeAsync("aria-expanded");
            if (string.Equals(ariaExpanded, "false", StringComparison.OrdinalIgnoreCase))
                await collapseToggle.ClickAsync();
        }
    }

    public async Task<IReadOnlyList<LinkValidationItem>> GetTechnologyEntriesAsync()
    {
        await RootLocator.WaitForAsync();
        await ExpandIfCollapsedAsync();

        // A "technology name" in this navbox is a leaf entry — a <li> inside a navbox-list cell.
        // navbox-group <th> cells are category labels by design (e.g. "Development environments")
        // and are not technology names; they group the technologies underneath them.
        var items = await _page.EvaluateAsync<LinkValidationItemDto[]>(@"() => {
            const root = document.querySelector(""div.navbox:has(div[id^='Microsoft_development_tools'])"");
            if (!root) return [];
            const results = [];
            root.querySelectorAll('td.navbox-list li').forEach(li => {
                const anchor = li.querySelector('a');
                const text = (li.innerText || li.textContent || '').trim();
                if (!text) return;
                results.push({
                    text,
                    isHyperlink: !!anchor,
                    href: anchor ? (anchor.getAttribute('href') || '') : null
                });
            });
            return results;
        }");

        return items
            .Select(i => new LinkValidationItem(i.Text, i.IsHyperlink, i.Href))
            .ToList();
    }

    private sealed class LinkValidationItemDto
    {
        public string Text { get; set; } = string.Empty;
        public bool IsHyperlink { get; set; }
        public string? Href { get; set; }
    }
}
