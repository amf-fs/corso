using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using CorsoApi.Core;
using CorsoApi.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;

namespace CorsoApi.EvaluationTests;

public sealed class EvaluationTestFixture : IDisposable
{
    private readonly HttpClient _evaluationHttpClient;

    public EvaluationTestFixture()
    {
        MasterPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
        Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        MasterHash = new Argon2Hasher().Create(MasterPassword, Salt);
        WorkDirectory = Directory.CreateTempSubdirectory("CorsoApi.EvaluationTests-").FullName;

        var evaluatorEndpoint = Environment.GetEnvironmentVariable("CORSO_EVALUATOR_ENDPOINT")
            ?? "http://localhost:11434";
        var evaluatorModel = Environment.GetEnvironmentVariable("CORSO_EVALUATOR_MODEL")
            ?? "atla/selene-mini";
        _evaluationHttpClient = new HttpClient
        {
            BaseAddress = new Uri(evaluatorEndpoint),
            Timeout = TimeSpan.FromMinutes(10)
        };
        EvaluationChatConfiguration = new ChatConfiguration(
            new OllamaApiClient(_evaluationHttpClient, evaluatorModel));
    }

    public string WorkDirectory { get; }
    public string MasterPassword { get; }
    public string Salt { get; }
    public string MasterHash { get; }
    public ChatConfiguration EvaluationChatConfiguration { get; }

    internal EvaluationTestApplicationFactory CreateFactory()
    {
        var databasePath = Path.Combine(WorkDirectory, $"{Guid.NewGuid():N}.dat");
        return new EvaluationTestApplicationFactory(this, databasePath);
    }

    internal HttpClient CreateClient(EvaluationTestApplicationFactory factory)
    {
        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });
    }

    internal async Task SeedAccountsAsync(
        EvaluationTestApplicationFactory factory,
        IReadOnlyCollection<Account> accounts)
    {
        var vault = factory.Services.GetRequiredService<IAccountsVault>();
        await vault.UnLockAsync();

        foreach (var account in accounts)
        {
            vault.Add(new Account
            {
                Name = account.Name,
                Username = account.Username,
                Password = account.Password
            });
        }

        await vault.LockAsync();
    }

    public async Task AuthorizeAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(
            TestRoutes.Authorizations,
            new { MasterPassword });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public void Dispose()
    {
        _evaluationHttpClient.Dispose();
        if (Directory.Exists(WorkDirectory))
        {
            Directory.Delete(WorkDirectory, recursive: true);
        }
    }
}
