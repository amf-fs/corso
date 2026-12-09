namespace CorsoApi.FunctionalTests;

internal static class TestRoutes
{
    public const string Accounts = "/api/accounts";
    public const string AccountById = Accounts + "/{id}";
    public const string Authorizations = "/api/authorizations";

    public static string Account(int id) => $"{Accounts}/{id}";
}
