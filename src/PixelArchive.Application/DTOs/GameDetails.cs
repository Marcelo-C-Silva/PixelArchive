namespace PixelArchive.Application.DTOs;

public record GameDetails(
    long IgdbId,
    string Name,
    string? Summary,
    ReleaseInfo? Release,
    string? CoverUrl,
    IReadOnlyList<Screenshot> Screenshots,
    IReadOnlyList<string> Developers,
    IReadOnlyList<string> Publishers,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string> Franchises);

/// <param name="IsExact">Falso quando a fonte só conhece o ano ou o mês; nesse caso, só o ano é confiável.</param>
public record ReleaseInfo(DateOnly Date, bool IsExact);

public record Screenshot(string ThumbnailUrl, string FullUrl);
