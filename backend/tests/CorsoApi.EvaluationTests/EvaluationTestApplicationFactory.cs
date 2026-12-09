using CorsoApi.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CorsoApi.EvaluationTests;

internal sealed class EvaluationTestApplicationFactory(
    EvaluationTestFixture fixture,
    string databasePath) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["masterHash"] = fixture.MasterHash,
                ["salt"] = fixture.Salt
            });
        });
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IAccountsVault>();
            services.AddSingleton<IAccountsVault>(
                _ => new AccountsVault(databasePath, fixture.MasterHash));
        });
    }
}
