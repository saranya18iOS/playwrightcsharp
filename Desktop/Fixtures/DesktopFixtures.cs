using AventStack.ExtentReports;
using FlaUI.Core;
using FlaUI.UIA3;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Application = FlaUI.Core.Application;
using PlaywrightCSharp.Utilities.Reporting;

namespace PlaywrightCSharp.Desktop.Fixtures;

public class DesktopFixtures
{
    protected Application? _app;

    protected UIA3Automation? _automation;

    protected static ExtentReports extent = null!;

    [OneTimeSetUp]
    public void ReportSetup()
    {
        extent = ExtentManager.GetInstance();
    }

    [SetUp]
    public void SetUp()
    {
        // Create Extent Test
        var test = extent.CreateTest(
            TestContext.CurrentContext.Test.Name);

        // Thread-safe test storage
        ExtentTestManager.SetTest(test);

        test.Info("Initializing Desktop Automation");

        _automation = new UIA3Automation();

        test.Pass("Desktop Automation Initialized");
    }

    [TearDown]
    public void TearDown()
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

                // Capture screenshot on failure
                try
                {
                    string screenshot =
                        ScreenshotHelper.CaptureDesktopScreenshot(
                            TestContext.CurrentContext.Test.Name);

                    test.AddScreenCaptureFromPath(screenshot);
                }
                catch
                {
                    test.Warning("Screenshot capture failed");
                }

                break;

            case TestStatus.Skipped:
                test.Skip("Test Skipped");
                break;
        }

        try
        {
            if (_app != null && !_app.HasExited)
            {
                try
                {
                    _app.Close();
                }
                catch { }

                if (!_app.HasExited)
                    _app.Kill();
            }
        }
        finally
        {
            _automation?.Dispose();
            _app?.Dispose();
        }
    }

    [OneTimeTearDown]
    public void FlushReport()
    {
        extent.Flush();
    }
}