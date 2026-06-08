using Microsoft.Playwright;

namespace PlaywrightCSharp.Pages;

public abstract class BasePage
{
    protected IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    public async Task GotoAsync(string url)
    {
        await Page.GotoAsync(url);
    }

    public async Task<string> GetTitleAsync()
    {
        return await Page.TitleAsync();
    }

    public async Task<string> GetCurrentUrlAsync()
    {
        return Page.Url;
    }

    public async Task ClickAsync(string selector)
    {
        await Page.ClickAsync(selector);
    }

    public async Task FillAsync(string selector, string text)
    {
        await Page.FillAsync(selector, text);
    }

    public async Task<string> GetTextAsync(string selector)
    {
        return await Page.TextContentAsync(selector) ?? string.Empty;
    }

    public async Task<bool> IsVisibleAsync(string selector)
    {
        return await Page.IsVisibleAsync(selector);
    }

    public async Task WaitForNavigationAsync(Func<Task> action)
    {
        await action();
    }

    public async Task DoubleClickAsync(string selector)
    {
        // Using double click through clicking the element
        await Page.ClickAsync(selector, new() { ClickCount = 2 });
    }

    public async Task RightClickAsync(string selector)
    {
        await Page.Locator(selector).ClickAsync(new() { Button = MouseButton.Right });
    }

    public async Task<IFrame?> GetFrameAsync(string frameName)
    {
        var frames = Page.Frames;
        return frames.FirstOrDefault(f => f.Name == frameName);
    }
}
