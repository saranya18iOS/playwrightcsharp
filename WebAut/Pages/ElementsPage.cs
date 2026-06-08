using Microsoft.Playwright;

namespace PlaywrightCSharp.Pages;

public class ElementsPage : BasePage
{
    public ElementsPage(IPage page) : base(page) { }

    // =========================
    // Selectors (centralized)
    // =========================
    private static class Selectors
    {
        // Navigation Links
        public const string TextBox = "a[href='/text-box']";
        public const string CheckBox = "a[href='/checkbox']";
        public const string RadioButton = "a[href='/radio-button']";
        public const string WebTables = "a[href='/webtables']";
        public const string Buttons = "a[href='/buttons']";
        public const string Links = "a[href='/links']";
        public const string DynamicProperties = "a[href='/dynamic-properties']";

        // Common
        public const string Title = "h1";
        public const string SuccessModal = ".modal-content";

        // TextBox Section
        public const string TextBoxFullName = "#userName";
        public const string TextBoxEmail = "#userEmail";
        public const string TextBoxCurrentAddress = "#currentAddress";
        public const string TextBoxPermanentAddress = "#permanentAddress";
        public const string TextBoxSubmit = "#submit";

        // CheckBox Section
        public const string CheckBoxInput = "input[type='checkbox']";

        // Radio Button Section
        public const string RadioButtonInput = "input[type='radio']";

        // Buttons Section
        public const string DoubleClickButton = "#doubleClickBtn";
        public const string DoubleClickMessage = "#doubleClickMessage";
        public const string RightClickButton = "#rightClickBtn";
        public const string RightClickMessage = "#rightClickMessage";
        public const string DynamicClickButton = "button:has-text('Click Me')";
        public const string DynamicClickMessage = "#dynamicClickMessage";

        // Results
        public const string Output = "#output";
        public const string BorderResult = ".border";
    }

    // Aliases for backward compatibility
    private static class OldSelectors
    {
        public const string UserName = "#userName";
        public const string UserEmail = "#userEmail";
        public const string CurrentAddress = "#currentAddress";
        public const string PermanentAddress = "#permanentAddress";
        public const string Submit = "#submit";
        public const string DoubleClickBtn = "#doubleClickBtn";
        public const string RightClickBtn = "#rightClickBtn";
        public const string ClickMeBtn = "button:has-text('Click Me')";
        public const string DoubleClickMsg = "#doubleClickMessage";
        public const string RightClickMsg = "#rightClickMessage";
        public const string DynamicClickMsg = "#dynamicClickMessage";
    }

    // =========================
    // Navigation
    // =========================
    public async Task NavigateToTextBoxAsync() => await ClickAsync(Selectors.TextBox);
    public async Task NavigateToCheckBoxAsync() => await ClickAsync(Selectors.CheckBox);
    public async Task NavigateToRadioButtonAsync() => await ClickAsync(Selectors.RadioButton);
    public async Task NavigateToWebTablesAsync() => await ClickAsync(Selectors.WebTables);
    public async Task NavigateToButtonsAsync() => await ClickAsync(Selectors.Buttons);
    public async Task NavigateToLinksAsync() => await ClickAsync(Selectors.Links);
    public async Task NavigateToDynamicPropertiesAsync() => await ClickAsync(Selectors.DynamicProperties);

    // =========================
    // Text Box
    // =========================
    public async Task FillTextBoxAsync(string name, string email, string currentAddress, string permanentAddress)
    {
        await FillAsync(Selectors.TextBoxFullName, name);
        await FillAsync(Selectors.TextBoxEmail, email);
        await FillAsync(Selectors.TextBoxCurrentAddress, currentAddress);
        await FillAsync(Selectors.TextBoxPermanentAddress, permanentAddress);
    }

    public async Task SubmitTextBoxAsync()
        => await ClickAsync(Selectors.TextBoxSubmit);

    public async Task<string> GetTextBoxResultAsync()
        => await GetTextAsync(Selectors.BorderResult);

    // =========================
    // CheckBox
    // =========================
    public async Task CheckCheckBoxAsync(string value)
        => await Page.Locator($"input[value='{value}']").CheckAsync();

    public async Task<bool> IsCheckBoxCheckedAsync(string value)
        => await Page.Locator($"input[value='{value}']").IsCheckedAsync();

    // Optional helper (better than QuerySelectorAll)
    public async Task<bool> HasCheckBoxesAsync()
        => await Page.Locator(Selectors.CheckBoxInput).CountAsync() > 0;

    // =========================
    // Radio Button
    // =========================
    public async Task SelectRadioButtonAsync(string value)
        => await Page.Locator($"input[value='{value}']").CheckAsync();

    public async Task<string> GetSelectedRadioButtonAsync()
    {
        var selected = Page.Locator(Selectors.RadioButtonInput + ":checked");
        return await selected.GetAttributeAsync("value") ?? string.Empty;
    }

    // =========================
    // Buttons
    // =========================
    public async Task DoubleClickButtonAsync()
        => await Page.DblClickAsync(Selectors.DoubleClickButton);

    public async Task RightClickButtonAsync()
        => await Page.ClickAsync(Selectors.RightClickButton, new() { Button = MouseButton.Right });

    public async Task ClickClickMeButtonAsync()
        => await Page.Locator(Selectors.DynamicClickButton).First.ClickAsync();

    public async Task<bool> IsDoubleClickMessageVisibleAsync()
        => await Page.Locator(Selectors.DoubleClickMessage).IsVisibleAsync();

    public async Task<bool> IsRightClickMessageVisibleAsync()
        => await Page.Locator(Selectors.RightClickMessage).IsVisibleAsync();

    public async Task<string> GetDynamicClickMessageAsync()
        => await GetTextAsync(Selectors.DynamicClickMessage);
}