using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;
using PixelArchive.Application.Services;

namespace PixelArchive.Tests;

public class ConsoleServiceTests
{
    private sealed class FakeCatalog(params ConsoleRecord[] consoles) : IGameCatalogClient
    {
        public Task<IReadOnlyList<ConsoleRecord>> GetConsolesAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ConsoleRecord>>(consoles);

        public Task<IReadOnlyList<GameSummary>> SearchGamesAsync(GameFilter filter, int offset, int limit, CancellationToken ct = default) =>
            throw new NotSupportedException();
        public Task<GameDetails?> GetGameAsync(long igdbId, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<PlatformOption>> GetPlatformsAsync(CancellationToken ct = default) => throw new NotSupportedException();
    }

    private static ConsoleRecord Record(long id, string name, int? generation = 1, int? year = null, string? family = null, params string[] makers) =>
        new(id, name, generation, false, null, family, makers, year);

    [Fact]
    public async Task Agrupa_por_geracao_e_ordena_por_ano_com_indefinidos_no_fim()
    {
        var service = new ConsoleService(new FakeCatalog(
            Record(1001, "Sem geração", generation: null), Record(1002, "Sem ano", 4), Record(1003, "B", 4, 1990),
            Record(1004, "A", 4, 1988), Record(1005, "Antigo", 1, 1972)));

        var generations = await service.GetGenerationsAsync();

        Assert.Equal([1, 4, null], generations.Select(g => g.Number));
        Assert.Equal(["A", "B", "Sem ano"], generations[1].Consoles.Select(c => c.Name));
    }

    [Theory]
    [InlineData(1001, "PlayStation", "Outra", "Sony")]     // a família vale mais que a lista da IGDB
    [InlineData(1001, "Nintendo", "70", "Nintendo")]
    [InlineData(67, null, "Outra", "Mattel")]              // correção do acervo
    [InlineData(1001, null, "Magnavox", "Magnavox")]
    [InlineData(1001, null, "11383", null)]                // número no lugar do nome
    public async Task Fabricante_vem_da_melhor_fonte(long id, string? family, string maker, string? expected)
    {
        var service = new ConsoleService(new FakeCatalog(Record(id, "X", family: family, makers: maker)));

        Assert.Equal(expected, (await service.GetGenerationsAsync())[0].Consoles[0].Manufacturer);
    }

    [Fact]
    public async Task Ano_do_acervo_substitui_o_da_fonte()
    {
        var service = new ConsoleService(new FakeCatalog(Record(66, "Atari 5200", 2, 1984)));

        Assert.Equal(1982, (await service.GetGenerationsAsync())[0].Consoles[0].ReleaseYear);
    }
}
