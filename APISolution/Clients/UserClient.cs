using Microsoft.Playwright;
using PlaywrightApiAutomation.Api.Models;

namespace PlaywrightApiAutomation.Api.Clients;

public class UserClient
{
    private readonly IAPIRequestContext _request;

    public UserClient(IAPIRequestContext request)
    {
        _request = request;
    }

    public async Task<IAPIResponse> GetUsersAsync()
    {
        return await _request.GetAsync("/users");
    }

    public async Task<IAPIResponse> CreateUserAsync(CreateUserRequest requestBody)
    {
        return await _request.PostAsync(
            "/users",
            new()
            {
                DataObject = requestBody
            });
    }
}