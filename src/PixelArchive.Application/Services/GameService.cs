using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;

namespace PixelArchive.Application.Services;

public class GameService(IGameCatalogClient client)
{
    public const int PageSize = 24;
    private const int MaxPage = 200;
    private const int MaxTermLength = 100;

    public async Task<GamePage> SearchAsync(string? term, int page, CancellationToken ct = default)
    {
        term = term?.Trim();
        if (term?.Length > MaxTermLength)
            term = term[..MaxTermLength];
        page = Math.Clamp(page, 1, MaxPage);

        // Pede um a mais para saber se existe próxima página.
        var games = await client.SearchGamesAsync(
            string.IsNullOrEmpty(term) ? null : term, (page - 1) * PageSize, PageSize + 1, ct);

        return new GamePage(games.Take(PageSize).ToList(), page, games.Count > PageSize && page < MaxPage);
    }

    public Task<GameDetails?> GetDetailsAsync(long igdbId, CancellationToken ct = default) =>
        igdbId > 0 ? client.GetGameAsync(igdbId, ct) : Task.FromResult<GameDetails?>(null);
}
