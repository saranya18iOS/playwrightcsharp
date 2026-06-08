using AventStack.ExtentReports;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PlaywrightCSharp.Utilities.Reporting;

namespace PlaywrightApiAutomation.Fixtures;

public class ApiFixture
{
    protected IAPIRequestContext Request = null!;

    protected static ExtentReports extent = null!;

    [OneTimeSetUp]
    public void ReportSetup()
    {
        extent = ExtentManager.GetInstance();
    }

    [SetUp]
    public async Task Setup()
    {
        // Create Extent Test
        var test = extent.CreateTest(
            TestContext.CurrentContext.Test.Name);

        // Store thread-safe test instance
        ExtentTestManager.SetTest(test);

        test.Info("Initializing API Request Context");

        var playwright = await Playwright.CreateAsync();

        Request = await playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = "https://jsonplaceholder.typicode.com"
        });

        test.Pass("API Request Context Created");
    }

    [TearDown]
    public async Task TearDown()
    {
        var test = ExtentTestManager.GetTest();

        var status = TestContext.CurrentContext
            .Result
            .Outcome
            .Status;

        switch (status)
        {
            case TestStatus.Passed:
                test.Pass("Test Passed");
                break;

            case TestStatus.Failed:
                test.Fail(
                    TestContext.CurrentContext.Result.Message);

                test.Fail(
                    TestContext.CurrentContext.Result.StackTrace);

                break;

            case TestStatus.Skipped:
                test.Skip("Test Skipped");
                break;
        }

        await Request.DisposeAsync();
    }

    [OneTimeTearDown]
    public void FlushReport()
    {
        extent.Flush();
    }
}