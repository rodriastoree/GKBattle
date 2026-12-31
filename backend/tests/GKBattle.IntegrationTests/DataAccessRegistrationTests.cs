using GKBattle.DataAccess;
using GKBattle.DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GKBattle.IntegrationTests;

public sealed class DataAccessRegistrationTests(LocalApiFactory factory)
    : IClassFixture<LocalApiFactory>
{
    [Fact]
    public void ApiResolvesScopedPostgreSqlContextUsingOnlyTestConfiguration()
    {
        using var firstScope = factory.Services.CreateScope();
        var firstContext = firstScope.ServiceProvider.GetRequiredService<GKBattleDbContext>();
        var sameScopeContext = firstScope.ServiceProvider.GetRequiredService<GKBattleDbContext>();

        Assert.Same(firstContext, sameScopeContext);
        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", firstContext.Database.ProviderName);
        Assert.True(
            string.Equals(LocalApiFactory.TestConnectionString, firstContext.Database.GetConnectionString(), StringComparison.Ordinal),
            "The context did not receive the test-only connection configuration.");

        using var secondScope = factory.Services.CreateScope();
        var secondContext = secondScope.ServiceProvider.GetRequiredService<GKBattleDbContext>();
        Assert.NotSame(firstContext, secondContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingConnectionConfigurationFailsWithSafeMessage(string? value)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = value
            })
            .Build();

        using var host = new HostBuilder()
            .ConfigureAppConfiguration(builder => builder.AddConfiguration(configuration))
            .ConfigureServices((context, services) => services.AddDataAccess(context.Configuration))
            .Build();
        var exception = Assert.Throws<InvalidOperationException>(() => host.Start());

        Assert.Equal("ConnectionStrings:DefaultConnection is required.", exception.Message);
    }

    [Fact]
    public void InvalidConnectionConfigurationFailsWithSafeMessage()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "UnexpectedOption=test"
            })
            .Build();

        using var host = new HostBuilder()
            .ConfigureAppConfiguration(builder => builder.AddConfiguration(configuration))
            .ConfigureServices((context, services) => services.AddDataAccess(context.Configuration))
            .Build();
        var exception = Assert.Throws<InvalidOperationException>(() => host.Start());

        Assert.Equal("ConnectionStrings:DefaultConnection has an invalid format.", exception.Message);
    }
}
