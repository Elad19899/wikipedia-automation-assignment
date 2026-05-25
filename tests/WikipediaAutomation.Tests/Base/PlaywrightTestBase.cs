// Shared infrastructure (Tasks 1, 2, 3).
// NUnit lifecycle base for every test fixture: loads settings, launches
// Chromium once per fixture, hands each test a fresh browser context +
// page wrapped in PlaywrightWikipediaPage, and attaches a full-page
// failure screenshot to the Allure report on any failed test.

using Allure.Net.Commons;
using Microsoft.Playwright;
using WikipediaAutomation.Infrastructure.Configuration;
using WikipediaAutomation.UI.Pages;

namespace WikipediaAutomation.Tests.Base;

public abstract class PlaywrightTestBase
{
    protected TestSettings Settings { get; private set; } = null!;
    protected IPlaywright Playwright { get; private set; } = null!;
    protected IBrowser Browser { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    protected PlaywrightWikipediaPage WikipediaPage { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUpAsync()
    {
        Settings = SettingsLoader.Load();
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await BrowserFactory.LaunchAsync(Playwright, Settings);
    }

    [SetUp]
    public async Task SetUpAsync()
    {
        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1440, Height = 900 },
        });
        Page = await Context.NewPageAsync();
        Page.SetDefaultTimeout(Settings.DefaultTimeoutMs);
        WikipediaPage = new PlaywrightWikipediaPage(Page);
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            try
            {
                var screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                AllureApi.AddAttachment("failure-screenshot", "image/png", screenshot, "png");
            }
            catch
            {
                // best-effort — never let attachment failures hide the real test error
            }
        }

        await Context.CloseAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDownAsync()
    {
        await Browser.CloseAsync();
        Playwright.Dispose();
    }

    protected static void AttachText(string name, string content) =>
        AllureApi.AddAttachment(name, "text/plain", System.Text.Encoding.UTF8.GetBytes(content), "txt");
}
