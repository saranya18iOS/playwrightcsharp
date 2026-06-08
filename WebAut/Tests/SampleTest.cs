using NUnit.Framework;
using PlaywrightCSharp.Fixtures;
using PlaywrightCSharp.Pages;
using PlaywrightCSharp.TestData;
using Allure.NUnit.Attributes;
using Allure.Net.Commons;
using PlaywrightCSharp.Utilities.Reporting;

namespace PlaywrightCSharp.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DemoQATests : PageFixture
{
    private HomePage _homePage = null!;
    private ElementsPage _elementsPage = null!;
    private FormsPage _formsPage = null!;

    [SetUp]
    public void SetupPages()
    {
        var page = GetPage();

        _homePage = new HomePage(page);
        _elementsPage = new ElementsPage(page);
        _formsPage = new FormsPage(page);
    }

    [Test]
    public async Task Test01_HomePageTitleAndNavigation()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Navigating to base URL");

        await _homePage.GotoAsync(AppConstants.BaseUrl);

        var title = await _homePage.GetTitleAsync();

        test.Info($"Page title: {title}");

        var isElementsVisible = await _homePage.IsElementsLinkVisibleAsync();
        var isFormsVisible = await _homePage.IsFormsLinkVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo("demosite"));
            Assert.That(isElementsVisible, Is.True);
            Assert.That(isFormsVisible, Is.False);
        });

        test.Pass("Home page validation completed");
    }

    [Test]
    public async Task Test02_TextBoxFormSubmission()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Starting TextBox test");

        await _homePage.GotoAsync(AppConstants.BaseUrl);
        await _homePage.NavigateToElementsAsync();

        await _elementsPage.NavigateToTextBoxAsync();

        await _elementsPage.FillTextBoxAsync(
            TestUsers.JohnDoe.FullName,
            TestUsers.JohnDoe.Email,
            TestUsers.JohnDoe.CurrentAddress,
            TestUsers.JohnDoe.PermanentAddress
        );

        await _elementsPage.SubmitTextBoxAsync();

        var result = await _elementsPage.GetTextBoxResultAsync();

        Assert.That(result, Does.Contain(TestUsers.JohnDoe.FullName));
        Assert.That(result, Does.Contain(TestUsers.JohnDoe.Email));

        test.Pass("TextBox form submitted successfully");
    }

    [Test]
    public async Task Test03_PracticeFormSubmission()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Starting Practice Form test");

        await _homePage.GotoAsync(AppConstants.BaseUrl);
        await _homePage.NavigateToFormsAsync();

        await _formsPage.NavigateToPracticeFormAsync();

        await _formsPage.FillFirstNameAsync(TestUsers.JaneSmith.FirstName);
        await _formsPage.FillLastNameAsync(TestUsers.JaneSmith.LastName);
        await _formsPage.FillEmailAsync(TestUsers.JaneSmith.Email);

        await _formsPage.SelectGenderAsync(TestUsers.JaneSmith.Gender);
        await _formsPage.FillMobileNumberAsync(TestUsers.JaneSmith.Mobile);
        await _formsPage.FillCurrentAddressAsync(TestUsers.JaneSmith.Address);

        await _formsPage.SubmitFormAsync();

        Assert.That(await _formsPage.IsSuccessModalDisplayedAsync(), Is.True);

        test.Pass("Practice form submitted successfully");
    }

    [Test]
    public async Task Test04_NavigateToFormsSection()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Navigating to Forms section");

        await _homePage.GotoAsync(AppConstants.BaseUrl);
        await _homePage.NavigateToFormsAsync();

        await GetPage().WaitForLoadStateAsync();

        var url = await _homePage.GetCurrentUrlAsync();

        Assert.That(url, Does.Contain("/forms"));

        test.Pass("Navigation to Forms successful");
    }
}