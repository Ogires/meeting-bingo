using System.Net.Http.Json;

using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace MeetingBingo.IntegrationTests;

public sealed class ErrorTests(BingoApiFactory factory) : IClassFixture<BingoApiFactory>
{

    public class ErrorTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            throw new InvalidOperationException("This is a test exception");
        }
    }

    [Fact]
    public async Task A_500_error_is_returned_when_an_exception_occurs()
    {
        await using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(new ErrorTimeProvider())));
        var ct = TestContext.Current.CancellationToken;
        using var client = app.CreateClient();
        var response = await client.PostAsync("/api/rooms", null, ct);
        Assert.Equal(System.Net.HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Algo ha fallado", problemDetails?.Title);
        var body = await response.Content.ReadAsStringAsync(ct);
        Assert.DoesNotContain("This is a test exception", body);
    }
}