using Microsoft.Playwright;

namespace PlaywrightCSharp.Pages;

public class FormsPage : BasePage
{
    private static class Selectors
    {
        // Navigation
        public const string PracticeFormLink = "li:has-text('Practice Form')";

        // Form Inputs
        public const string FirstName = "#firstName";
        public const string LastName = "#lastName";
        public const string Email = "#userEmail";
        public const string Gender = "input[value='{0}']";
        public const string MobileNumber = "#userNumber";
        public const string DateOfBirth = "#dateOfBirthInput";
        public const string Subjects = "#subjectsInput";
        public const string Hobby = "input[value='{0}']";
        public const string CurrentAddress = "#currentAddress";
        public const string State = "#state";
        public const string City = "#city";
        public const string Submit = "#submit";

        // Results
        public const string SuccessModal = ".modal-content";
        public const string SuccessText = ".modal-body";
    }

    public FormsPage(IPage page) : base(page)
    {
    }

    public async Task NavigateToPracticeFormAsync()
    {
        await ClickAsync(Selectors.PracticeFormLink);
        await Page.WaitForLoadStateAsync();
    }

    public async Task FillFirstNameAsync(string firstName)
    {
        await FillAsync(Selectors.FirstName, firstName);
    }

    public async Task FillLastNameAsync(string lastName)
    {
        await FillAsync(Selectors.LastName, lastName);
    }

    public async Task FillEmailAsync(string email)
    {
        await FillAsync(Selectors.Email, email);
    }

    public async Task SelectGenderAsync(string gender)
    {
        var genderSelector = string.Format(Selectors.Gender, gender);
        await ClickAsync(genderSelector);
    }

    public async Task FillMobileNumberAsync(string mobileNumber)
    {
        await FillAsync(Selectors.MobileNumber, mobileNumber);
    }

    public async Task FillCurrentAddressAsync(string address)
    {
        await FillAsync(Selectors.CurrentAddress, address);
    }

    public async Task SubmitFormAsync()
    {
        await Page.EvaluateAsync("document.getElementById('submit').scrollIntoView();");
        await ClickAsync(Selectors.Submit);
        await Page.WaitForLoadStateAsync();
    }

    public async Task<bool> IsSuccessModalDisplayedAsync()
    {
        return await IsVisibleAsync(Selectors.SuccessModal);
    }

    public async Task<string> GetSuccessMessageAsync()
    {
        return await GetTextAsync(Selectors.SuccessText);
    }
}