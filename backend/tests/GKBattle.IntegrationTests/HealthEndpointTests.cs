using System.Net;
using System.Text.Json;

namespace GKBattle.IntegrationTests;

public sealed class HealthEndpointTests(LocalApiFactory factory)
    : IClassFixture<LocalApiFactory>
{
    [Fact]
    public async Task GetHealthReturnsExpectedJson()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.Equal("GKBattle", body.RootElement.GetProperty("application").GetString());
        Assert.Equal("ok", body.RootElement.GetProperty("status").GetString());
    }
}
