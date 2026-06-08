using AventStack.ExtentReports;

namespace PlaywrightCSharp.Utilities.Reporting
{
    public class ExtentTestManager
    {
        private static ThreadLocal<ExtentTest> _test = new();

        public static ExtentTest GetTest()
        {
            return _test.Value;
        }

        public static void SetTest(ExtentTest test)
        {
            _test.Value = test;
        }
    }
}