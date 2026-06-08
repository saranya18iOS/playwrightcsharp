using NUnit.Framework;
using FlaUI.Core;
using PlaywrightCSharp.Desktop.Fixtures;
using PlaywrightCSharp.Desktop.Pages;
using PlaywrightCSharp.Utilities.Reporting;
using System.IO;
using System.Threading;
using Application = FlaUI.Core.Application;

namespace PlaywrightCSharp.Desktop.Tests;

public class NotepadTests : DesktopFixtures
{
    [Test]
    public void Notepad_AddContent_And_Save()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Starting Notepad Add Content Test");

        string filePath =
            @"C:\Users\manoharan_s\Desktop\TestFile.txt";

        test.Info($"Using file path: {filePath}");

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "");

            test.Info("Created new text file");
        }

        test.Info("Launching Notepad");

        _app = Application.Launch(
            $"notepad.exe \"{filePath}\"");

        Thread.Sleep(2000);

        var desktop = _automation!.GetDesktop();

        var window = desktop.FindFirstDescendant(cf =>
            cf.ByClassName("Notepad"));

        Assert.That(window, Is.Not.Null);

        test.Pass("Notepad Window Found");

        var notepad = new NotepadPage(_app!, window!);

        test.Info("Typing content into Notepad");

        notepad.TypeText(
            "Hello FlaUI Automation Framework");

        test.Info("Saving file");

        notepad.Save();

        Assert.That(File.Exists(filePath), Is.True);

        test.Pass("File saved successfully");
    }

    [Test]
    public void Notepad_FindReplace_And_Save()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Starting Find & Replace Test");

        string filePath =
            @"C:\Users\manoharan_s\Desktop\TestFile.txt";

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "");

            test.Info("Created new text file");
        }

        _app = Application.Launch(
            $"notepad.exe \"{filePath}\"");

        Thread.Sleep(2000);

        var desktop = _automation!.GetDesktop();

        var window = desktop.FindFirstDescendant(cf =>
            cf.ByClassName("Notepad"));

        Assert.That(window, Is.Not.Null);

        test.Pass("Notepad Window Found");

        var notepad = new NotepadPage(_app!, window!);

        test.Info("Typing initial content");

        notepad.TypeText(
            "Hello FlaUI Automation Framework");

        test.Info("Opening Replace Dialog");

        notepad.OpenReplace();

        test.Info("Replacing text");

        notepad.ReplaceText(
            "Hello",
            "DesktopAutomation");

        test.Info("Closing Replace Dialog");

        notepad.CloseReplaceIfOpen();

        test.Info("Saving File");

        notepad.Save();

        Assert.That(File.Exists(filePath), Is.False, "File should not be saved due to unsaved changes");

        test.Pass("Find & Replace completed successfully");
    }
}