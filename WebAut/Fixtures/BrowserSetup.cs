using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightCSharp.Fixtures;

[SetUpFixture]
public class GlobalBrowserSetup
{
    private static IPlaywright? _playwright;
    public static IBrowser? Browser;

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 100 // Add 100ms delay for better visibility
            });
    }

    [OneTimeTearDown]
    public async Task GlobalTeardown()
    {
        if (Browser != null)
        {
            await Browser.CloseAsync();
        }
        _playwright?.Dispose();
    }
}
