using PixelArchive.Application.DTOs;

namespace PixelArchive.Application.Interfaces;

public interface IGameCatalogClient
{
    /// <summary>Busca por nome, ano e plataforma; sem termo, os mais avaliados vêm primeiro.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<IReadOnlyList<GameSummary>> SearchGamesAsync(GameFilter filter, int offset, int limit, CancellationToken ct = default);

    /// <summary>Devolve nulo se o jogo não existir.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<GameDetails?> GetGameAsync(long igdbId, CancellationToken ct = default);

    /// <summary>Todas as plataformas, em ordem alfabética.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<IReadOnlyList<PlatformOption>> GetPlatformsAsync(CancellationToken ct = default);

    /// <summary>Consoles de mesa e portáteis, sem ordem definida.</summary>
    /// <exception cref="CatalogUnavailableException">A fonte externa falhou ou não está configurada.</exception>
    Task<IReadOnlyList<ConsoleRecord>> GetConsolesAsync(CancellationToken ct = default);
}

public class CatalogUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
