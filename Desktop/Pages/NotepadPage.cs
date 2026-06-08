using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using System.Threading;
using PlaywrightCSharp.Desktop.Helpers;
using Application = FlaUI.Core.Application;

namespace PlaywrightCSharp.Desktop.Pages;

public class NotepadPage
{
    private readonly Application _app;
    private readonly AutomationElement _window;

    public NotepadPage(Application app, AutomationElement window)
    {
        _app = app;
        _window = window;
    }

    public AutomationElement Editor =>
        _window.FindFirstDescendant(cf => cf.ByControlType(ControlType.Document));

    public void TypeText(string text)
    {
        Editor.Focus();
        Keyboard.Type(text);
    }

    public void OpenReplace()
    {
        AppManager.PressCtrlKey(VirtualKeyShort.KEY_H);
        Thread.Sleep(800);
    }

    public void ReplaceText(string find, string replace)
    {
        var findBox = _window.FindFirstDescendant(cf =>
            cf.ByControlType(ControlType.Edit)
              .And(cf.ByName("Find")));

        var replaceBox = _window.FindFirstDescendant(cf =>
            cf.ByControlType(ControlType.Edit)
              .And(cf.ByName("Replace")));

        AppManager.ClearAndType(findBox, find);
        AppManager.ClearAndType(replaceBox, replace);

        var replaceAll = _window.FindFirstDescendant(cf =>
            cf.ByControlType(ControlType.Button)
              .And(cf.ByName("Replace all")));

        replaceAll?.AsButton().Invoke();
        AppManager.Sleep(1000);

        var closeButton = _window.FindFirstDescendant(cf =>
    cf.ByAutomationId("CloseButton"));

        Assert.That(closeButton, Is.Not.Null);

        closeButton.Click();

        Thread.Sleep(500);
    }

    public void Save()
    {
        AppManager.PressCtrlKey(VirtualKeyShort.KEY_S);
        AppManager.Sleep(800);
    }

    public void CloseReplaceIfOpen()
    {
        AppManager.PressCtrlKey(VirtualKeyShort.ESCAPE);
    }
}