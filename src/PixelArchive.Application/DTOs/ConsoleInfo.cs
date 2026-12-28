namespace PixelArchive.Application.DTOs;

/// <summary>Console como a fonte externa o descreve, antes das correções do acervo.</summary>
public record ConsoleRecord(
    long IgdbId, string Name, int? Generation, bool IsPortable, string? LogoUrl,
    string? Family, IReadOnlyList<string> Manufacturers, int? ReleaseYear);

public record ConsoleInfo(long IgdbId, string Name, string? Manufacturer, int? ReleaseYear, bool IsPortable, string? LogoUrl);

/// <param name="Number">Nulo para aparelhos sem geração definida.</param>
public record ConsoleGeneration(int? Number, IReadOnlyList<ConsoleInfo> Consoles);
