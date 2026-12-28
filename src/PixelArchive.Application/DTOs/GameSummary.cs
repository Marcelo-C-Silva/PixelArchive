namespace PixelArchive.Application.DTOs;

public record GameSummary(long IgdbId, string Name, int? ReleaseYear, string? CoverUrl, IReadOnlyList<string> Platforms);

public record GamePage(IReadOnlyList<GameSummary> Games, int Page, bool HasNext);
