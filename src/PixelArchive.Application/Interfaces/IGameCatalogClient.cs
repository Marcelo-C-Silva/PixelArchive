using PixelArchive.Application.DTOs;

namespace PixelArchive.Application.Interfaces;

public interface IGameCatalogClient
{
    /// <summary>Busca por nome; sem termo, devolve os jogos mais avaliados.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<IReadOnlyList<GameSummary>> SearchGamesAsync(string? term, int offset, int limit, CancellationToken ct = default);

    /// <summary>Devolve nulo se o jogo não existir.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<GameDetails?> GetGameAsync(long igdbId, CancellationToken ct = default);
}

public class CatalogUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
