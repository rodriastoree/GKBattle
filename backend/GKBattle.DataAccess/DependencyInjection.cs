using GKBattle.DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;

namespace GKBattle.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<DataAccessConnectionOptions>()
            .Configure(options =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
                }

                try
                {
                    _ = new NpgsqlConnectionStringBuilder(connectionString);
                }
                catch (ArgumentException)
                {
                    throw new InvalidOperationException("ConnectionStrings:DefaultConnection has an invalid format.");
                }

                options.ConnectionString = connectionString;
            })
            .ValidateOnStart();

        services.AddDbContext<GKBattleDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<IOptions<DataAccessConnectionOptions>>().Value.ConnectionString));

        return services;
    }

    private sealed class DataAccessConnectionOptions
    {
        public string ConnectionString { get; set; } = string.Empty;
    }
}
