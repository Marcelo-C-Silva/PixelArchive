namespace PixelArchive.Application.DTOs;

/// <param name="Year">Ano do primeiro lançamento, em qualquer plataforma.</param>
public record GameFilter(string? Term = null, int? Year = null, long? PlatformId = null)
{
    public bool IsEmpty => Term is null && Year is null && PlatformId is null;
}

public record PlatformOption(long IgdbId, string Name);
