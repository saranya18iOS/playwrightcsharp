using NUnit.Framework;
using PlaywrightApiAutomation.Api.Clients;
using PlaywrightApiAutomation.Api.Models;
using PlaywrightApiAutomation.Fixtures;
using PlaywrightCSharp.Utilities.Reporting;

namespace PlaywrightApiAutomation.Tests;

[TestFixture]
public class UserApiTests : ApiFixture
{
    private UserClient _userClient = null!;

    [SetUp]
    public void SetupClient()
    {
        _userClient = new UserClient(Request);
    }

    [Test]
    public async Task GetUsers_ShouldReturn200()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Sending GET Users Request");

        var response = await _userClient.GetUsersAsync();

        var body = await response.TextAsync();

        test.Info($"Status Code: {response.Status}");
        test.Info($"Response Body: {body}");

        Console.WriteLine($"Status Code: {response.Status}");
        Console.WriteLine(body);

        Assert.That(
            response.Status,
            Is.EqualTo(200),
            $"Get Users API failed. Expected status code 200 but got {response.Status}. Response Body: {body}"
        );

        test.Pass("GET Users API validated successfully");
    }

    [Test]
    public async Task CreateUser_ShouldReturn201()
    {
        var test = ExtentTestManager.GetTest();

        var request = new CreateUserRequest
        {
            Name = "John",
            Job = "QA Engineer"
        };

        test.Info("Sending Create User Request");

        test.Info($"Request Payload: Name={request.Name}, Job={request.Job}");

        var response = await _userClient.CreateUserAsync(request);

        var body = await response.TextAsync();

        test.Info($"URL: {response.Url}");
        test.Info($"Status Code: {response.Status}");
        test.Info($"Response Body: {body}");

        Console.WriteLine($"URL: {response.Url}");
        Console.WriteLine($"Status: {response.Status}");
        Console.WriteLine(body);

        Assert.That(
            response.Status,
            Is.EqualTo(201),
            $"Create User API failed. Expected status code 201 but got {response.Status}. Response Body: {body}"
        );

        test.Pass("Create User API validated successfully");
    }

    [Test]
    public async Task GetUsers_FailureValidation()
    {
        var test = ExtentTestManager.GetTest();

        test.Info("Executing Negative Validation Test");

        var response = await _userClient.GetUsersAsync();

        var body = await response.TextAsync();

        test.Info($"Actual Status Code: {response.Status}");
        test.Info($"Response Body: {body}");

        Console.WriteLine($"Status Code: {response.Status}");
        Console.WriteLine(body);

        Assert.That(
            response.Status,
            Is.EqualTo(400),
            $"Get Users API failed. Expected status code 400 but got {response.Status}. Response Body: {body}"
        );

        test.Pass("Negative validation completed");
    }
}