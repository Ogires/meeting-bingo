using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MeetingBingo.IntegrationTests;

public sealed class EnvironmentTests(BingoApiFactory factory) : IClassFixture<BingoApiFactory>
{
    [Fact]
    public async Task In_production_health_is_hidden_and_healthz_answers()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = factory.WithWebHostBuilder(b => b.UseEnvironment("Production"));
        using var client = app.CreateClient();

        var response = await client.GetAsync("/health", ct);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);

        var response2 = await client.GetAsync("/healthz", ct);
        Assert.Equal(System.Net.HttpStatusCode.OK, response2.StatusCode);
        Assert.False(response2.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task In_production_strict_transport_security_is_set()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = factory.WithWebHostBuilder(b => b.UseEnvironment("Production"));
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://bingo.test") });

        var response = await client.GetAsync("/healthz", ct);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task In_development_strict_transport_security_is_not_set()
    {
        var ct = TestContext.Current.CancellationToken;

        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://bingo.test") });

        var response = await client.GetAsync("/health", ct);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }
}