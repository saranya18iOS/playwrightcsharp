using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace PlaywrightCSharp.Utilities.Reporting
{
    public class ExtentManager
    {
        private static ExtentReports _extent;

        public static ExtentReports GetInstance()
        {
            if (_extent == null)
            {
                string reportDir = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Reports");

                Directory.CreateDirectory(reportDir);

                string reportPath = Path.Combine(
                    reportDir,
                    $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

                var spark = new ExtentSparkReporter(reportPath);

                spark.Config.DocumentTitle = "Automation Report";
                spark.Config.ReportName = "Automation Execution";

                _extent = new ExtentReports();

                _extent.AttachReporter(spark);

                _extent.AddSystemInfo("Machine", Environment.MachineName);
                _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
                _extent.AddSystemInfo(".NET", Environment.Version.ToString());
            }

            return _extent;
        }
    }
}