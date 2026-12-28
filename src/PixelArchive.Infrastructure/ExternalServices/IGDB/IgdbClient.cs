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

    public async Task<IReadOnlyList<GameSummary>> SearchGamesAsync(string? term, int offset, int limit, CancellationToken ct = default)
    {
        var query = BuildSearchQuery(term, offset, limit);
        if (cache.TryGetValue(query, out IReadOnlyList<GameSummary>? cached))
            return cached!;

        var games = await QueryAsync<IgdbGame>("games", query, ct);
        IReadOnlyList<GameSummary> result = games.Select(ToSummary).ToList();
        cache.Set(query, result, CacheDuration);
        return result;
    }

    internal static string BuildSearchQuery(string? term, int offset, int limit)
    {
        const string fields = "fields name,first_release_date,cover.image_id,platforms.name;";
        // Aspas e barras encerrariam a string da consulta.
        var safe = term?.Replace("\\", " ").Replace("\"", " ").Trim();

        return string.IsNullOrEmpty(safe)
            ? $"{fields} where cover != null & total_rating_count != null; sort total_rating_count desc; limit {limit}; offset {offset};"
            : $"search \"{safe}\"; {fields} where version_parent = null; limit {limit}; offset {offset};";
    }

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
        game.Cover?.ImageId is { } id ? $"https://images.igdb.com/igdb/image/upload/t_cover_big/{id}.jpg" : null,
        game.Platforms?.Select(p => p.Name).OfType<string>().ToList() ?? []);

    public void Dispose() => _limiter.Dispose();

    private record IgdbGame(long Id, string? Name, long? FirstReleaseDate, IgdbCover? Cover, List<IgdbNamed>? Platforms);
    private record IgdbCover(string? ImageId);
    private record IgdbNamed(string? Name);
}
