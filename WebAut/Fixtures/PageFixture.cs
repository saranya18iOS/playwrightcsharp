using AventStack.ExtentReports;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PlaywrightCSharp.Utilities.Reporting;
using Allure.Net.Commons;

namespace PlaywrightCSharp.Fixtures;

public class PageFixture
{
    private static IPlaywright _playwright = null!;
    private static IBrowser _browser = null!;

    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    protected static ExtentReports extent = null!;

    // =========================
    // GLOBAL SETUP
    // =========================
    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        extent = ExtentManager.GetInstance();

        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            SlowMo = 100
        });
    }

    // =========================
    // TEST SETUP
    // =========================
    [SetUp]
    public async Task Setup()
    {
        var test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
        ExtentTestManager.SetTest(test);

        test.Info("Starting browser context");

        Context = await _browser.NewContextAsync(new()
        {
            IgnoreHTTPSErrors = true,
            RecordVideoDir = "Videos/"
        });

        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        Page = await Context.NewPageAsync();

        test.Pass("Browser context created successfully");
    }

    // =========================
    // TEST TEARDOWN
    // =========================
    [TearDown]
    public async Task TearDown()
    {
        var test = ExtentTestManager.GetTest();

        var status = TestContext.CurrentContext.Result.Outcome.Status;

        if (status == TestStatus.Passed)
        {
            test.Pass("Test Passed");
        }
        else if (status == TestStatus.Failed)
        {
            Directory.CreateDirectory("Screenshots");

            var screenshotPath =
                $"Screenshots/{TestContext.CurrentContext.Test.Name}.png";

            await Page.ScreenshotAsync(new()
            {
                Path = screenshotPath,
                FullPage = true
            });

            test.Fail("Test Failed");
            test.AddScreenCaptureFromPath(screenshotPath);

            AllureApi.AddAttachment("Failure Screenshot", "image/png", screenshotPath);
        }
        else
        {
            test.Skip("Test Skipped");
        }

        Directory.CreateDirectory("Traces");

        var tracePath =
            $"Traces/{TestContext.CurrentContext.Test.Name}.zip";

        await Context.Tracing.StopAsync(new()
        {
            Path = tracePath
        });

        AllureApi.AddAttachment("Trace", "application/zip", tracePath);

        await Context.CloseAsync();
    }

    // =========================
    // GLOBAL TEARDOWN
    // =========================
    [OneTimeTearDown]
    public async Task GlobalTearDown()
    {
        extent.Flush(); // 🔥 IMPORTANT FOR EXTENT REPORT

        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    protected IPage GetPage() => Page;
}