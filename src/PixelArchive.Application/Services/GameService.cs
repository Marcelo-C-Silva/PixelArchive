using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;

namespace PixelArchive.Application.Services;

public class GameService(IGameCatalogClient client)
{
    public const int PageSize = 24;
    public const int MinYear = 1950;
    private const int MaxPage = 200;
    private const int MaxTermLength = 100;

    public static int MaxYear => DateTime.UtcNow.Year + 5;

    /// <summary>Descarta valores inválidos, que podem vir de uma URL editada à mão.</summary>
    public static GameFilter Normalize(GameFilter filter)
    {
        var term = filter.Term?.Trim();
        if (term?.Length > MaxTermLength)
            term = term[..MaxTermLength];

        return new GameFilter(
            string.IsNullOrEmpty(term) ? null : term,
            filter.Year >= MinYear && filter.Year <= MaxYear ? filter.Year : null,
            filter.PlatformId > 0 ? filter.PlatformId : null);
    }

    public async Task<GamePage> SearchAsync(GameFilter filter, int page, CancellationToken ct = default)
    {
        page = Math.Clamp(page, 1, MaxPage);

        // Pede um a mais para saber se existe próxima página.
        var games = await client.SearchGamesAsync(Normalize(filter), (page - 1) * PageSize, PageSize + 1, ct);

        return new GamePage(games.Take(PageSize).ToList(), page, games.Count > PageSize && page < MaxPage);
    }

    public Task<IReadOnlyList<PlatformOption>> GetPlatformsAsync(CancellationToken ct = default) =>
        client.GetPlatformsAsync(ct);

    public Task<GameDetails?> GetDetailsAsync(long igdbId, CancellationToken ct = default) =>
        igdbId > 0 ? client.GetGameAsync(igdbId, ct) : Task.FromResult<GameDetails?>(null);
}
