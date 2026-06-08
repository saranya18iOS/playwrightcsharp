using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using System.Threading;

namespace PlaywrightCSharp.Desktop.Helpers;

public static class AppManager
{
    public static void ClearAndType(AutomationElement element, string text)
    {
        element.Focus();

        Keyboard.TypeSimultaneously(
            VirtualKeyShort.CONTROL,
            VirtualKeyShort.KEY_A);

        Keyboard.Type(VirtualKeyShort.BACK);

        Thread.Sleep(100);

        Keyboard.Type(text);
    }

    public static void PressCtrlKey(VirtualKeyShort key)
    {
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, key);
    }

    public static void Sleep(int ms) => Thread.Sleep(ms);
}