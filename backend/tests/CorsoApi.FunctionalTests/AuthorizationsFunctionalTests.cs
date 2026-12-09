using System.Net;
using System.Net.Http.Json;

namespace CorsoApi.FunctionalTests;

[Collection(FunctionalTestCollection.Name)]
public sealed class AuthorizationsFunctionalTests(FunctionalTestFixture fixture)
{
    [Fact(DisplayName = "POST " + TestRoutes.Authorizations + " accepts the correct password and sets a reusable session cookie")]
    public async Task PostAuthorizationOk()
    {
        using var client = await fixture.CreateApplication();

        using var response = await client.PostAsJsonAsync(
            TestRoutes.Authorizations,
            new { fixture.MasterPassword });
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var accountsResponse = await client.GetAsync(TestRoutes.Accounts);
        Assert.Equal(HttpStatusCode.OK, accountsResponse.StatusCode);
    }

    [Fact(DisplayName = "POST " + TestRoutes.Authorizations + " returns 401 for an incorrect password")]
    public async Task PostAuthorizationUnauthorized()
    {
        using var client = await fixture.CreateApplication();

        using var response = await client.PostAsJsonAsync(
            TestRoutes.Authorizations,
            new { MasterPassword = "Incorrect-password-123" });
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
