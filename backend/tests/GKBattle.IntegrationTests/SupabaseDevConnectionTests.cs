using System.Data;
using System.Net.Sockets;
using System.Security.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace GKBattle.IntegrationTests;

// xUnit v2 determines skips during discovery. The environment flag contains no secret.
[AttributeUsage(AttributeTargets.Method)]
public sealed class SupabaseDevFactAttribute : FactAttribute
{
    public SupabaseDevFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("GKBATTLE_RUN_SUPABASE_DEV") != "1")
        {
            Skip = "Requires explicit GKBATTLE_RUN_SUPABASE_DEV=1.";
        }
    }
}

public sealed class SupabaseDevConnectionTests(ITestOutputHelper output)
{
    private const string ExpectedHost = "aws-0-sa-east-1.pooler.supabase.com";
    private const string ExpectedUsername = "postgres.jnylegqzadbzvuxrtlte";

    [SupabaseDevFact]
    [Trait("Category", "SupabaseDev")]
    public async Task SessionPoolerOpensWithVerifiedTlsAndReturnsOne()
    {
        var stage = "configuration";

        try
        {
            using var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));

            var environment = factory.Services.GetRequiredService<IHostEnvironment>();
            if (!environment.IsDevelopment())
            {
                throw new XunitException("Supabase DEV: API test host is not in Development.");
            }

            var configuration = factory.Services.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new XunitException("Supabase DEV: private DefaultConnection is missing.");
            }

            // Parsing and checks happen before any network access. Never print this object.
            var settings = new NpgsqlConnectionStringBuilder(connectionString);
            var invalidSettings = new List<string>();
            if (!string.Equals(settings.Host, ExpectedHost, StringComparison.OrdinalIgnoreCase)) invalidSettings.Add("Host");
            if (settings.Port != 5432) invalidSettings.Add("Port");
            if (settings.Database != "postgres") invalidSettings.Add("Database");
            if (settings.Username != ExpectedUsername) invalidSettings.Add("Username");
            if (settings.SslMode != SslMode.VerifyFull) invalidSettings.Add("SSL Mode");
            if (string.IsNullOrWhiteSpace(settings.Password)) invalidSettings.Add("Password presence");
            if (settings.TryGetValue("Trust Server Certificate", out var trustValue) &&
                trustValue is true) invalidSettings.Add("Trust Server Certificate enabled");
            if (invalidSettings.Count > 0)
            {
                throw new XunitException($"Supabase DEV: review these connection parameter names privately: {string.Join(", ", invalidSettings)}.");
            }

            if (!string.IsNullOrWhiteSpace(settings.RootCertificate) &&
                !File.Exists(settings.RootCertificate))
            {
                throw new XunitException("Supabase DEV: configured CA certificate is not available.");
            }

            output.WriteLine("Development configuration loaded; expected DEV parameters validated.");

            settings.Timeout = 10;
            settings.CommandTimeout = 10;
            settings.Pooling = false;

            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            await using var connection = new NpgsqlConnection(settings.ConnectionString);

            stage = "open";
            await connection.OpenAsync(timeout.Token);
            output.WriteLine("Connection opened with VerifyFull. TCP, TLS identity validation and authentication follow from the successful open; they were not measured separately.");

            stage = "SELECT 1";
            await using var command = new NpgsqlCommand("SELECT 1;", connection);
            var result = await command.ExecuteScalarAsync(timeout.Token);
            if (!Equals(result, 1))
            {
                throw new XunitException("Supabase DEV: SELECT 1 did not return 1.");
            }

            output.WriteLine("SELECT 1 returned 1.");

            stage = "close";
            await connection.CloseAsync();
            if (connection.State != ConnectionState.Closed)
            {
                throw new XunitException("Supabase DEV: connection did not reach Closed state.");
            }

            output.WriteLine("Connection closed.");
        }
        catch (Exception exception) when (exception is not XunitException)
        {
            throw new XunitException($"Supabase DEV: {stage} failed ({Classify(exception)}). No connection details were logged.");
        }
    }

    private static string Classify(Exception exception)
    {
        if (exception is PostgresException postgresException)
        {
            return postgresException.SqlState == "28P01" ? "authentication" : "PostgreSQL response";
        }

        if (HasCause<AuthenticationException>(exception))
        {
            return "TLS or certificate validation";
        }

        if (exception is OperationCanceledException)
        {
            return "timeout";
        }

        if (HasCause<SocketException>(exception) || HasCause<IOException>(exception))
        {
            return "network transport";
        }

        return exception is NpgsqlException ? "PostgreSQL connection" : "configuration or execution";
    }

    private static bool HasCause<T>(Exception exception) where T : Exception
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is T)
            {
                return true;
            }
        }

        return false;
    }
}
