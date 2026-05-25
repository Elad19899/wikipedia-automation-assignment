// Shared infrastructure (Tasks 1, 2, 3).
// Reads appsettings.json out of the test assembly's output directory and
// binds the TestSettings section onto a strongly-typed POCO. Centralising
// this here keeps the test fixtures free of configuration plumbing.

using Microsoft.Extensions.Configuration;

namespace WikipediaAutomation.Infrastructure.Configuration;

public static class SettingsLoader
{
    public static TestSettings Load(string? basePath = null)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath ?? AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

        var configuration = builder.Build();
        var settings = new TestSettings();
        configuration.GetSection("TestSettings").Bind(settings);
        return settings;
    }
}
