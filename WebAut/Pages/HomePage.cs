using Microsoft.Playwright;

namespace PlaywrightCSharp.Pages;

public class HomePage : BasePage
{
    private const string ElementsLink = "h5:has-text('Elements')";
    private const string FormsLink = "h5:has-text('Forms')";

    public HomePage(IPage page) : base(page)
    {
    }

    public async Task NavigateToElementsAsync()
    {
        await ClickAsync(ElementsLink);
        await Page.WaitForLoadStateAsync();
    }

    public async Task NavigateToFormsAsync()
    {
        await ClickAsync(FormsLink);
        await Page.WaitForLoadStateAsync();
    }

    public async Task<bool> IsElementsLinkVisibleAsync()
    {
        return await IsVisibleAsync(ElementsLink);
    }

    public async Task<bool> IsFormsLinkVisibleAsync()
    {
        return await IsVisibleAsync(FormsLink);
    }
}
