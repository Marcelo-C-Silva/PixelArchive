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
        services.AddSingleton<IVisitorCounter, VisitorCounter>();
        services.AddScoped<GameService>();
        services.AddScoped<ConsoleService>();

        return services;
    }

    /// <summary>
    /// Junta a connection string (versionada) com a senha (User Secrets ou variável de ambiente).
    /// Sem connection string, usa o endereço em DATABASE_URL, que hospedagens como a Vercel criam junto com o banco.
    /// </summary>
    public static string BuildConnectionString(IConfiguration configuration)
    {
        if (configuration.GetConnectionString("PixelArchive") is not { Length: > 0 } connectionString)
            return configuration["DATABASE_URL"] is { Length: > 0 } url
                ? FromUrl(url)
                : throw new InvalidOperationException("Configure ConnectionStrings:PixelArchive ou DATABASE_URL.");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (configuration["Database:Password"] is { Length: > 0 } password)
            builder.Password = password;

        return builder.ConnectionString;
    }

    /// <summary>O Npgsql não aceita o formato postgresql://usuario:senha@servidor/banco?sslmode=require.</summary>
    private static string FromUrl(string url)
    {
        // A mensagem não mostra o endereço, porque ele contém a senha.
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("postgres" or "postgresql"))
            throw new InvalidOperationException("DATABASE_URL não é um endereço do PostgreSQL.");

        var user = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(user[0]),
            Password = user.Length > 1 ? Uri.UnescapeDataString(user[1]) : null,
        };
        if (uri.Query.Contains("sslmode=require", StringComparison.OrdinalIgnoreCase))
            builder.SslMode = SslMode.Require;

        return builder.ConnectionString;
    }
}
