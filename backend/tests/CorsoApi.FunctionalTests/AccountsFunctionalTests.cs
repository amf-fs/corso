using System.Net;
using System.Net.Http.Json;
using CorsoApi.Features;

namespace CorsoApi.FunctionalTests;

[Collection(FunctionalTestCollection.Name)]
public sealed class AccountsFunctionalTests(FunctionalTestFixture fixture)
{
    private static readonly AccountRequest AlexAccount =
        new("Email", "alex@example.test", "Email-password-123");

    [Fact(DisplayName = "GET " + TestRoutes.Accounts + " returns the saved account for an authorized client")]
    public async Task GetAccountsOk()
    {
        using var client = await fixture.CreateApplication(authenticate: true);
        await PostAccount(client, AlexAccount);

        var accounts = await GetAccounts(client);
        
        AssertAccount(Assert.Single(accounts), AlexAccount);
    }

    [Fact(DisplayName = "GET " + TestRoutes.Accounts + " returns 401 when the client is not authenticated")]
    public async Task GetAccountsUnauthorized()
    {
        using var client = await fixture.CreateApplication();
        using var response = await client.GetAsync(TestRoutes.Accounts);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact(DisplayName = "POST " + TestRoutes.Accounts + " creates and returns the account")]
    public async Task PostAccountOk()
    {
        using var client = await fixture.CreateApplication(authenticate: true);
        
        var account = await PostAccount(client, AlexAccount);
        
        Assert.Equal(1, account.Id);
        AssertAccount(account, AlexAccount);
    }

    [Fact(DisplayName = "POST " + TestRoutes.Accounts + " returns 400 for malformed JSON")]
    public async Task PostAccountBadRequest()
    {
        using var client = await fixture.CreateApplication(authenticate: true);
        using var malformedJson = new StringContent("{", System.Text.Encoding.UTF8, "application/json");
        
        using var response = await client.PostAsync(TestRoutes.Accounts, malformedJson);
        
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact(DisplayName = "PUT " + TestRoutes.AccountById + " updates and returns the changed account")]
    public async Task PutAccountOk()
    {
        using var client = await fixture.CreateApplication(authenticate: true);
        var createdAccount = await PostAccount(client, AlexAccount);
        
        var updatedAccount = new AccountRequest("Updated Email", "new@example.test", "Updated-password-456");
        using var response = await client.PutAsJsonAsync(
            TestRoutes.Account(createdAccount.Id),
            updatedAccount);
        
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        AssertAccount(Assert.Single(await GetAccounts(client)), updatedAccount);
    }

    [Fact(DisplayName = "PUT " + TestRoutes.AccountById + " returns 404 when the account does not exist")]
    public async Task PutAccountNotFound()
    {
        using var client = await fixture.CreateApplication(authenticate: true);
        using var response = await client.PutAsJsonAsync(TestRoutes.Account(999), AlexAccount);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<AccountResponse> PostAccount(HttpClient client, AccountRequest account)
    {
        using var response = await client.PostAsJsonAsync(TestRoutes.Accounts, account);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Assert.IsType<AccountResponse>(
            await response.Content.ReadFromJsonAsync<AccountResponse>());
    }

    private static async Task<List<AccountResponse>> GetAccounts(HttpClient client)
    {
        using var response = await client.GetAsync(TestRoutes.Accounts);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Assert.IsType<List<AccountResponse>>(
            await response.Content.ReadFromJsonAsync<List<AccountResponse>>());
    }

    private static void AssertAccount(AccountResponse actual, AccountRequest expected)
    {
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.Username, actual.Username);
        Assert.Equal(expected.Password, actual.Password);
    }
}
