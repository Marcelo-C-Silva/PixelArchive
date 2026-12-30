using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;

namespace PixelArchive.Infrastructure.ExternalServices.IGDB;

/// <summary>Singleton: o limitador e o token valem para a aplicação inteira.</summary>
public sealed class IgdbClient(
    IHttpClientFactory httpFactory, IgdbTokenProvider tokens, IOptions<IgdbOptions> options, IMemoryCache cache)
    : IGameCatalogClient, IDisposable
{
    public const string HttpClientName = "igdb";
    internal static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan PlatformsCacheDuration = TimeSpan.FromHours(24);
    private const int MaxAttempts = 3;

    // A IGDB aceita 4 requisições por segundo: uma a cada 250 ms.
    private readonly TokenBucketRateLimiter _limiter = new(new TokenBucketRateLimiterOptions
    {
        TokenLimit = 1,
        TokensPerPeriod = 1,
        ReplenishmentPeriod = TimeSpan.FromMilliseconds(250),
        QueueLimit = 40,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
    });

    public async Task<IReadOnlyList<GameSummary>> SearchGamesAsync(GameFilter filter, int offset, int limit, CancellationToken ct = default)
    {
        var query = BuildSearchQuery(filter, offset, limit);
        if (cache.TryGetValue(query, out IReadOnlyList<GameSummary>? cached))
            return cached!;

        var games = await QueryAsync<IgdbGame>("games", query, ct);
        IReadOnlyList<GameSummary> result = games.Select(ToSummary).ToList();
        cache.Set(query, result, CacheDuration);
        return result;
    }

    public async Task<GameDetails?> GetGameAsync(long igdbId, CancellationToken ct = default)
    {
        var query = $"fields name,summary,first_release_date,release_dates.date,release_dates.human,cover.image_id,"
            + "screenshots.image_id,genres.name,platforms.name,franchises.name,involved_companies.developer,"
            + $"involved_companies.publisher,involved_companies.company.name; where id = {igdbId};";
        if (cache.TryGetValue(query, out GameDetails? cached))
            return cached;

        var game = (await QueryAsync<IgdbGame>("games", query, ct)).FirstOrDefault();
        var result = game is null ? null : ToDetails(game);
        cache.Set(query, result, CacheDuration);
        return result;
    }

    public async Task<IReadOnlyList<PlatformOption>> GetPlatformsAsync(CancellationToken ct = default)
    {
        const string query = "fields name; sort name asc; limit 500;";
        if (cache.TryGetValue("platforms", out IReadOnlyList<PlatformOption>? cached))
            return cached!;

        var platforms = await QueryAsync<IgdbPlatform>("platforms", query, ct);
        IReadOnlyList<PlatformOption> result = platforms
            .Where(p => p.Name is not null)
            .Select(p => new PlatformOption(p.Id, p.Name!))
            .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        cache.Set("platforms", result, PlatformsCacheDuration);
        return result;
    }

    public async Task<IReadOnlyList<ConsoleRecord>> GetConsolesAsync(CancellationToken ct = default)
    {
        const string query = "fields name,generation,platform_type,platform_logo.image_id,platform_family.name,"
            + "versions.companies.manufacturer,versions.companies.company.name,versions.platform_version_release_dates.date; "
            + "where platform_type = (1,5); limit 500;"; // 1 = console de mesa, 5 = portátil
        if (cache.TryGetValue("consoles", out IReadOnlyList<ConsoleRecord>? cached))
            return cached!;

        var platforms = await QueryAsync<IgdbPlatform>("platforms", query, ct);
        IReadOnlyList<ConsoleRecord> result = platforms.Where(p => p.Name is not null).Select(ToConsole).ToList();
        cache.Set("consoles", result, PlatformsCacheDuration);
        return result;
    }

    internal static string BuildSearchQuery(GameFilter filter, int offset, int limit)
    {
        // Aspas e barras encerrariam a string da consulta.
        var term = filter.Term?.Replace("\\", " ").Replace("\"", " ").Trim();
        var hasTerm = !string.IsNullOrEmpty(term);

        List<string> where = ["version_parent = null"];
        if (filter.PlatformId is { } platform)
            where.Add($"platforms = ({platform})");
        if (filter.Year is { } year)
            where.Add($"first_release_date >= {UnixYear(year)} & first_release_date < {UnixYear(year + 1)}");
        // Sem filtro nenhum é a vitrine: só jogos com capa e avaliações.
        if (filter.IsEmpty)
            where.Add("cover != null & total_rating_count != null");

        return (hasTerm ? $"search \"{term}\"; " : "")
            + "fields name,first_release_date,cover.image_id,platforms.name; "
            + $"where {string.Join(" & ", where)}; "
            // A IGDB não aceita ordenar uma pesquisa por nome: ela já vem por relevância.
            + (hasTerm ? "" : "sort total_rating_count desc; ")
            + $"limit {limit}; offset {offset};";
    }

    private static long UnixYear(int year) => new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds();

    private async Task<List<T>> QueryAsync<T>(string endpoint, string query, CancellationToken ct)
    {
        try
        {
            string? rejected = null;
            for (var attempt = 1; ; attempt++)
            {
                var token = await tokens.GetTokenAsync(rejected, ct);
                using var lease = await _limiter.AcquireAsync(1, ct);
                if (!lease.IsAcquired)
                    throw new CatalogUnavailableException("Muitas consultas ao mesmo tempo.");

                using var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.igdb.com/v4/{endpoint}");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Add("Client-ID", options.Value.ClientId);
                request.Content = new StringContent(query);

                using var response = await httpFactory.CreateClient(HttpClientName).SendAsync(request, ct);
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<List<T>>(Json, ct) ?? [];

                var retryable = response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.TooManyRequests
                    || (int)response.StatusCode >= 500;
                if (!retryable || attempt == MaxAttempts)
                    throw new CatalogUnavailableException($"A IGDB respondeu HTTP {(int)response.StatusCode}.");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    rejected = token;
                else
                    await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), ct);
            }
        }
        catch (Exception e) when (e is HttpRequestException or JsonException
            || (e is OperationCanceledException && !ct.IsCancellationRequested))
        {
            throw new CatalogUnavailableException("Não foi possível falar com a IGDB.", e);
        }
    }

    private static GameSummary ToSummary(IgdbGame game) => new(
        game.Id,
        game.Name ?? "Sem título",
        game.FirstReleaseDate is { } date ? DateTimeOffset.FromUnixTimeSeconds(date).Year : null,
        ImageUrl(game.Cover, "cover_big"),
        Names(game.Platforms));

    private static GameDetails ToDetails(IgdbGame game) => new(
        game.Id,
        game.Name ?? "Sem título",
        game.Summary,
        ToRelease(game),
        ImageUrl(game.Cover, "cover_big_2x"),
        game.Screenshots?.Where(s => s.ImageId is not null)
            .Select(s => new Screenshot(ImageUrl(s, "screenshot_med")!, ImageUrl(s, "1080p")!)).ToList() ?? [],
        Companies(game, c => c.Developer),
        Companies(game, c => c.Publisher),
        Names(game.Genres).Select(GenreNames.ToPortuguese).ToList(),
        Names(game.Platforms),
        Names(game.Franchises));

    private static ConsoleRecord ToConsole(IgdbPlatform platform)
    {
        var versions = platform.Versions ?? [];
        var firstRelease = versions.SelectMany(v => v.PlatformVersionReleaseDates ?? []).Min(r => r.Date);

        return new ConsoleRecord(
            platform.Id,
            platform.Name!,
            platform.Generation,
            platform.PlatformType == 5,
            platform.PlatformLogo?.ImageId is { } id ? $"https://images.igdb.com/igdb/image/upload/t_logo_med/{id}.png" : null,
            platform.PlatformFamily?.Name,
            Names(versions.SelectMany(v => v.Companies ?? []).Where(c => c.Manufacturer).Select(c => c.Company).OfType<IgdbNamed>()),
            firstRelease is { } date ? DateTimeOffset.FromUnixTimeSeconds(date).Year : null);
    }

    private static ReleaseInfo? ToRelease(IgdbGame game)
    {
        if (game.FirstReleaseDate is not { } seconds)
            return null;

        // Sem dia conhecido, a IGDB grava 31/12 e descreve a data como "1986". Com dia: "Feb 21, 1986".
        var exact = game.ReleaseDates?.Any(r => r.Date == seconds && r.Human?.Contains(',') == true) == true;
        return new ReleaseInfo(DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime), exact);
    }

    private static List<string> Companies(IgdbGame game, Func<IgdbInvolvedCompany, bool> role) =>
        Names(game.InvolvedCompanies?.Where(role).Select(c => c.Company).OfType<IgdbNamed>());

    private static List<string> Names(IEnumerable<IgdbNamed>? items) =>
        items?.Select(i => i.Name).OfType<string>().Distinct().ToList() ?? [];

    private static string? ImageUrl(IgdbImage? image, string size) =>
        image?.ImageId is { } id ? $"https://images.igdb.com/igdb/image/upload/t_{size}/{id}.jpg" : null;

    public void Dispose() => _limiter.Dispose();

    private record IgdbGame(
        long Id, string? Name, string? Summary, long? FirstReleaseDate, List<IgdbReleaseDate>? ReleaseDates,
        IgdbImage? Cover, List<IgdbImage>? Screenshots, List<IgdbNamed>? Genres, List<IgdbNamed>? Platforms,
        List<IgdbNamed>? Franchises, List<IgdbInvolvedCompany>? InvolvedCompanies);
    private record IgdbReleaseDate(long? Date, string? Human);
    private record IgdbImage(string? ImageId);
    private record IgdbInvolvedCompany(bool Developer, bool Publisher, IgdbNamed? Company);
    private record IgdbPlatform(
        long Id, string? Name, int? Generation, int? PlatformType, IgdbImage? PlatformLogo,
        IgdbNamed? PlatformFamily, List<IgdbPlatformVersion>? Versions);
    private record IgdbPlatformVersion(List<IgdbPlatformCompany>? Companies, List<IgdbReleaseDate>? PlatformVersionReleaseDates);
    private record IgdbPlatformCompany(bool Manufacturer, IgdbNamed? Company);
    private record IgdbNamed(string? Name);
}
