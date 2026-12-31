using System.Data;
using System.Net.Sockets;
using System.Security.Authentication;
using GKBattle.DataAccess.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace GKBattle.IntegrationTests;

public sealed class SupabaseDevPersistenceTests(ITestOutputHelper output)
{
    private const string ExpectedHost = "aws-0-sa-east-1.pooler.supabase.com";
    private const string ExpectedUsername = "postgres.jnylegqzadbzvuxrtlte";

    [SupabaseDevFact]
    [Trait("Category", "SupabaseDev")]
    public async Task RegisteredContextOpensWithVerifiedTlsAndReturnsOne()
    {
        var stage = "host";

        try
        {
            using var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));

            var services = factory.Services;
            if (!services.GetRequiredService<IHostEnvironment>().IsDevelopment())
            {
                throw new XunitException("Supabase DEV persistence: API test host is not in Development.");
            }

            stage = "configuration";
            var connectionString = services.GetRequiredService<IConfiguration>()
                .GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new XunitException("Supabase DEV persistence: private DefaultConnection is missing.");
            }

            var settings = new NpgsqlConnectionStringBuilder(connectionString);
            var invalidSettings = new List<string>();
            if (!string.Equals(settings.Host, ExpectedHost, StringComparison.OrdinalIgnoreCase)) invalidSettings.Add("Host");
            if (settings.Port != 5432) invalidSettings.Add("Port");
            if (settings.Database != "postgres") invalidSettings.Add("Database");
            if (settings.Username != ExpectedUsername) invalidSettings.Add("Username");
            if (settings.SslMode != SslMode.VerifyFull) invalidSettings.Add("SSL Mode");
            if (string.IsNullOrWhiteSpace(settings.Password)) invalidSettings.Add("Password presence");
            if (settings.TryGetValue("Trust Server Certificate", out var trustValue) && trustValue is true)
            {
                invalidSettings.Add("Trust Server Certificate enabled");
            }

            if (invalidSettings.Count > 0)
            {
                throw new XunitException($"Supabase DEV persistence: review these parameter names privately: {string.Join(", ", invalidSettings)}.");
            }

            if (!string.IsNullOrWhiteSpace(settings.RootCertificate) && !File.Exists(settings.RootCertificate))
            {
                throw new XunitException("Supabase DEV persistence: configured CA certificate is not available.");
            }

            output.WriteLine("Development host started; private DEV destination and VerifyFull configuration validated.");

            stage = "context resolution";
            await using var scope = services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<GKBattleDbContext>();
            if (context.Database.ProviderName != "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                throw new XunitException("Supabase DEV persistence: PostgreSQL provider is not configured.");
            }

            if (!string.Equals(context.Database.GetConnectionString(), connectionString, StringComparison.Ordinal))
            {
                throw new XunitException("Supabase DEV persistence: context is not using the validated DEV configuration.");
            }

            if (context.Model.GetEntityTypes().Any())
            {
                throw new XunitException("Supabase DEV persistence: context unexpectedly contains entities.");
            }

            output.WriteLine("Registered GKBattleDbContext resolved with Npgsql and no functional entities.");

            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var connection = context.Database.GetDbConnection();

            try
            {
                stage = "open";
                await context.Database.OpenConnectionAsync(timeout.Token);
                if (connection.State != ConnectionState.Open)
                {
                    throw new XunitException("Supabase DEV persistence: connection did not reach Open state.");
                }

                output.WriteLine("EF Core connection opened with VerifyFull; transport, TLS identity validation and authentication follow jointly from the successful open.");

                stage = "SELECT 1";
                var values = await context.Database.SqlQueryRaw<int>("SELECT 1").ToListAsync(timeout.Token);
                if (values.Count != 1 || values[0] != 1)
                {
                    throw new XunitException("Supabase DEV persistence: SELECT 1 did not return exactly one value of 1.");
                }

                output.WriteLine("EF Core scalar SELECT 1 returned exactly 1.");

                stage = "close";
                await context.Database.CloseConnectionAsync();
                if (connection.State != ConnectionState.Closed)
                {
                    throw new XunitException("Supabase DEV persistence: connection did not reach Closed state.");
                }

                output.WriteLine("EF Core connection reached Closed state; the service scope and host will be disposed.");
            }
            finally
            {
                if (connection.State != ConnectionState.Closed)
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
        }
        catch (Exception exception) when (exception is not XunitException)
        {
            throw new XunitException($"Supabase DEV persistence: {stage} failed ({Classify(exception)}). No connection details were logged.");
        }
    }

    private static string Classify(Exception exception)
    {
        if (exception is PostgresException postgresException)
        {
            return postgresException.SqlState == "28P01" ? "authentication" : "PostgreSQL response";
        }

        if (HasCause<AuthenticationException>(exception)) return "TLS or certificate validation";
        if (exception is OperationCanceledException) return "timeout";
        if (HasCause<SocketException>(exception) || HasCause<IOException>(exception)) return "network transport";
        return exception is NpgsqlException ? "PostgreSQL connection" : "configuration or execution";
    }

    private static bool HasCause<T>(Exception exception) where T : Exception
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is T) return true;
        }

        return false;
    }
}
