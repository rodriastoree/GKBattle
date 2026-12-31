using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace GKBattle.IntegrationTests;

public sealed class LocalApiFactory : WebApplicationFactory<Program>
{
    private readonly string _environment;

    public LocalApiFactory() : this("Development") { }

    private LocalApiFactory(string environment) => _environment = environment;

    public static LocalApiFactory ForEnvironment(string environment) => new(environment);

    public const string TestConnectionString =
        "Host=postgresql.invalid;Database=gkbattle_test;Username=test;SSL Mode=VerifyFull";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.Sources.Clear();
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = TestConnectionString
            });
        });
    }
}
