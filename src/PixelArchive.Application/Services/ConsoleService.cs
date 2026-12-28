using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;

namespace PixelArchive.Application.Services;

public class ConsoleService(IGameCatalogClient client)
{
    // A IGDB raramente informa o fabricante dos consoles mais conhecidos, mas informa a família.
    private static readonly Dictionary<string, string> FamilyManufacturers = new()
    {
        ["PlayStation"] = "Sony",
        ["Xbox"] = "Microsoft",
    };

    // Conteúdo do acervo, por id da IGDB: tem prioridade sobre os dados dela.
    private static readonly Dictionary<long, string> Manufacturers = new()
    {
        [42] = "Nokia",               // N-Gage
        [50] = "The 3DO Company",     // 3DO (fabricado por Panasonic e outras, sob licença)
        [57] = "Bandai",              // WonderSwan
        [67] = "Mattel",              // Intellivision
        [68] = "Coleco",              // ColecoVision
        [70] = "GCE",                 // Vectrex
        [89] = "Milton Bradley",      // Microvision
        [91] = "Bally",               // Bally Astrocade
        [117] = "Philips",            // CD-i
        [127] = "Fairchild",          // Channel F
        [379] = "Tiger Electronics",  // Game.com
        [380] = "Casio",              // Loopy
        [506] = "Amstrad",            // GX4000
    };

    private static readonly Dictionary<long, int> ReleaseYears = new()
    {
        [19] = 1991, // Super Nintendo: a IGDB usa 1990, do Super Famicom, que tem registro próprio
        [60] = 1986, // Atari 7800: 1984 foi só um teste de mercado
        [66] = 1982, // Atari 5200
    };

    public async Task<IReadOnlyList<ConsoleGeneration>> GetGenerationsAsync(CancellationToken ct = default)
    {
        var records = await client.GetConsolesAsync(ct);

        return records
            .GroupBy(r => r.Generation)
            .OrderBy(g => g.Key ?? int.MaxValue)
            .Select(g => new ConsoleGeneration(g.Key, g
                .Select(ToInfo)
                .OrderBy(c => c.ReleaseYear ?? int.MaxValue)
                .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToList()))
            .ToList();
    }

    private static ConsoleInfo ToInfo(ConsoleRecord record) => new(
        record.IgdbId,
        record.Name,
        FindManufacturer(record),
        ReleaseYears.TryGetValue(record.IgdbId, out var year) ? year : record.ReleaseYear,
        record.IsPortable,
        record.LogoUrl);

    private static string? FindManufacturer(ConsoleRecord record)
    {
        if (Manufacturers.TryGetValue(record.IgdbId, out var known))
            return known;
        if (record.Family is { } family)
            return FamilyManufacturers.GetValueOrDefault(family, family);

        // Empresas mescladas na IGDB ficam com um número no lugar do nome.
        return record.Manufacturers.FirstOrDefault(m => !m.All(char.IsAsciiDigit));
    }
}
