using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using CorsoApi.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CorsoApi.FunctionalTests;

[CollectionDefinition("Functional tests")]
public sealed class FunctionalTestCollection : ICollectionFixture<FunctionalTestFixture>
{
    public const string Name = "Functional tests";
}

public sealed class FunctionalTestFixture : IDisposable
{
    private readonly List<FunctionalTestApplicationFactory> factories = [];

    public string WorkDirectory { get; }
    public string MasterPassword { get; }
    public string Salt { get; }
    public string MasterHash { get; }

    public FunctionalTestFixture()
    {
        MasterPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
        Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        MasterHash = new Argon2Hasher().Create(MasterPassword, Salt);
        WorkDirectory = Directory.CreateTempSubdirectory("CorsoApi.FunctionalTests-").FullName;
    }

    public async Task<HttpClient> CreateApplication(bool authenticate = false)
    {
        var databasePath = Path.Combine(WorkDirectory, $"{Guid.NewGuid():N}.dat");
        var factory = new FunctionalTestApplicationFactory(this, databasePath);
        factories.Add(factory);
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        if (authenticate)
        {
            using var response = await client.PostAsJsonAsync(
                TestRoutes.Authorizations,
                new { MasterPassword });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        return client;
    }

    public void Dispose()
    {
        foreach (var factory in factories)
        {
            factory.Dispose();
        }

        if (Directory.Exists(WorkDirectory))
        {
            Directory.Delete(WorkDirectory, recursive: true);
        }
    }
}
