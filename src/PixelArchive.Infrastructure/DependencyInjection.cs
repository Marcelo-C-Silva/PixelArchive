using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PixelArchive.Application.Interfaces;
using PixelArchive.Application.Services;
using PixelArchive.Infrastructure.Data;
using PixelArchive.Infrastructure.ExternalServices.IGDB;

namespace PixelArchive.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Factory: no Blazor Server um DbContext por circuito viveria tempo demais.
        services.AddDbContextFactory<PixelArchiveDbContext>(options =>
            options.UseNpgsql(BuildConnectionString(configuration)));

        services.Configure<IgdbOptions>(configuration.GetSection("IGDB"));
        services.AddMemoryCache();
        services.AddSingleton(TimeProvider.System);
        services.AddHttpClient(IgdbClient.HttpClientName, http => http.Timeout = TimeSpan.FromSeconds(10));
        services.AddSingleton<IgdbTokenProvider>();
        services.AddSingleton<IGameCatalogClient, IgdbClient>();
        services.AddScoped<GameService>();
        services.AddScoped<ConsoleService>();

        return services;
    }

    /// <summary>Junta a connection string (versionada) com a senha (User Secrets ou variável de ambiente).</summary>
    public static string BuildConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PixelArchive")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:PixelArchive.");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (configuration["Database:Password"] is { Length: > 0 } password)
            builder.Password = password;

        return builder.ConnectionString;
    }
}
