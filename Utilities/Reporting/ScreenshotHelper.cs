using System.Drawing;
using System.Drawing.Imaging;

namespace PlaywrightCSharp.Utilities.Reporting;

public class ScreenshotHelper
{
    public static string CaptureDesktopScreenshot(
        string testName)
    {
        string folder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Screenshots");

        Directory.CreateDirectory(folder);

        string filePath = Path.Combine(
            folder,
            $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        Rectangle bounds =
            System.Windows.Forms.Screen.PrimaryScreen.Bounds;

        using Bitmap bitmap = new(
            bounds.Width,
            bounds.Height);

        using Graphics graphics =
            Graphics.FromImage(bitmap);

        graphics.CopyFromScreen(
            Point.Empty,
            Point.Empty,
            bounds.Size);

        bitmap.Save(
            filePath,
            ImageFormat.Png);

        return filePath;
    }
}