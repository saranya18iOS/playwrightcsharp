namespace PlaywrightCSharp.Utilities;

public static class Logger
{
    public static void Info(string message)
    {
        Console.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
    }

    public static void Step(string stepNumber, string stepDescription)
    {
        Console.WriteLine($"[STEP {stepNumber}] {stepDescription}");
    }

    public static void Success(string message)
    {
        Console.WriteLine($"[SUCCESS] ✓ {message}");
    }

    public static void Error(string message)
    {
        Console.WriteLine($"[ERROR] ✗ {message}");
    }

    public static void Warning(string message)
    {
        Console.WriteLine($"[WARNING] ⚠ {message}");
    }

    public static void TestStart(string testName)
    {
        Console.WriteLine($"\n{'='*60}");
        Console.WriteLine($"TEST: {testName}");
        Console.WriteLine($"{'='*60}");
    }

    public static void TestEnd(string testName, bool passed)
    {
        var status = passed ? "PASSED ✓" : "FAILED ✗";
        Console.WriteLine($"TEST RESULT: {status}");
        Console.WriteLine($"{'='*60}\n");
    }
}
