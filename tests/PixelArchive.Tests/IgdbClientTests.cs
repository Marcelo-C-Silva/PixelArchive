using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PixelArchive.Application.DTOs;
using PixelArchive.Application.Interfaces;
using PixelArchive.Application.Services;
using PixelArchive.Infrastructure.ExternalServices.IGDB;

namespace PixelArchive.Tests;

public class IgdbClientTests
{
    private const string OneGame =
        """[{"id":7,"name":"Chrono Trigger","first_release_date":794880000,"cover":{"image_id":"co1"},"platforms":[{"id":1,"name":"SNES"}]}]""";

    private sealed class FakeApi(params (HttpStatusCode Status, string Body)[] games) : HttpMessageHandler, IHttpClientFactory
    {
        public int TokenCalls, GameCalls;
        public List<string?> Bearers { get; } = [];

        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.RequestUri!.Host == "id.twitch.tv")
                return Reply(HttpStatusCode.OK, $$"""{"access_token":"t{{++TokenCalls}}","expires_in":5000,"token_type":"bearer"}""");

            Bearers.Add(request.Headers.Authorization?.Parameter);
            var (status, body) = games[Math.Min(GameCalls++, games.Length - 1)];
            return Reply(status, body);
        }

        private static Task<HttpResponseMessage> Reply(HttpStatusCode status, string body) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }

    private static IgdbClient Client(FakeApi api, string secret = "segredo")
    {
        var options = Options.Create(new IgdbOptions { ClientId = "id", ClientSecret = secret });
        return new IgdbClient(api, new IgdbTokenProvider(api, options, TimeProvider.System), options,
            new MemoryCache(new MemoryCacheOptions()));
    }

    [Fact]
    public async Task Converte_o_jogo_e_reaproveita_token_e_cache()
    {
        var api = new FakeApi((HttpStatusCode.OK, OneGame));
        using var client = Client(api);

        var game = Assert.Single(await client.SearchGamesAsync(new GameFilter("chrono"), 0, 10));
        await client.SearchGamesAsync(new GameFilter("chrono"), 0, 10);
        await client.SearchGamesAsync(new GameFilter("outro"), 0, 10);

        Assert.Equal(1995, game.ReleaseYear);
        Assert.Equal("https://images.igdb.com/igdb/image/upload/t_cover_big/co1.jpg", game.CoverUrl);
        Assert.Equal("SNES", Assert.Single(game.Platforms));
        Assert.Equal(1, api.TokenCalls);
        Assert.Equal(2, api.GameCalls);
    }

    [Fact]
    public async Task Token_recusado_e_renovado()
    {
        var api = new FakeApi((HttpStatusCode.Unauthorized, ""), (HttpStatusCode.OK, OneGame));
        using var client = Client(api);

        Assert.Single(await client.SearchGamesAsync(new GameFilter("x"), 0, 10));
        Assert.Equal(["t1", "t2"], api.Bearers);
    }

    [Fact]
    public async Task Erro_da_api_e_falta_de_credencial_viram_indisponivel()
    {
        using var broken = Client(new FakeApi((HttpStatusCode.BadRequest, "")));
        await Assert.ThrowsAsync<CatalogUnavailableException>(() => broken.SearchGamesAsync(new GameFilter("x"), 0, 10));

        using var unconfigured = Client(new FakeApi((HttpStatusCode.OK, OneGame)), secret: "");
        await Assert.ThrowsAsync<CatalogUnavailableException>(() => unconfigured.SearchGamesAsync(new GameFilter("x"), 0, 10));
    }

    [Fact]
    public void Termo_nao_consegue_sair_das_aspas()
    {
        var query = IgdbClient.BuildSearchQuery(new GameFilter("a\"; limit 500; \\"), 0, 10);
        Assert.Equal(2, query.Count(c => c == '"'));
        Assert.DoesNotContain('\\', query);
    }

    [Fact]
    public async Task Pagina_invalida_vira_a_primeira()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK, OneGame)));
        var page = await new GameService(client).SearchAsync(new GameFilter("  "), -5);
        Assert.Equal(1, page.Page);
        Assert.False(page.HasNext);
    }

    [Fact]
    public async Task Detalhes_separam_desenvolvedora_de_distribuidora()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK,
            """
            [{"id":7,"name":"Jogo","summary":"Resumo","first_release_date":509328000,
              "release_dates":[{"id":1,"date":509328000,"human":"Feb 21, 1986"}],
              "cover":{"id":1,"image_id":"co1"},"screenshots":[{"id":1,"image_id":"sc1"}],
              "genres":[{"id":1,"name":"Aventura"}],"franchises":[{"id":1,"name":"Série"}],
              "involved_companies":[
                {"id":1,"developer":true,"publisher":false,"company":{"id":1,"name":"Estúdio"}},
                {"id":2,"developer":false,"publisher":true,"company":{"id":2,"name":"Editora"}}]}]
            """)));

        var game = await client.GetGameAsync(7);

        Assert.NotNull(game);
        Assert.Equal(["Estúdio"], game.Developers);
        Assert.Equal(["Editora"], game.Publishers);
        Assert.Equal(["Série"], game.Franchises);
        Assert.EndsWith("/t_1080p/sc1.jpg", Assert.Single(game.Screenshots).FullUrl);
        Assert.Equal(new(new DateOnly(1986, 2, 21), true), game.Release);
        Assert.Empty(game.Platforms);
    }

    [Fact]
    public async Task Generos_aparecem_em_portugues_e_um_desconhecido_mantem_o_nome()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK,
            """[{"id":7,"name":"Jogo","genres":[{"id":2,"name":"Point-and-click"},{"id":99,"name":"Novo gênero"}]}]""")));

        Assert.Equal(["Apontar e clicar", "Novo gênero"], (await client.GetGameAsync(7))!.Genres);
    }

    [Fact]
    public async Task Data_so_com_ano_nao_e_exata()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK,
            """[{"id":7,"name":"Jogo","first_release_date":536371200,"release_dates":[{"id":1,"date":536371200,"human":"1986"}]}]""")));

        Assert.False((await client.GetGameAsync(7))!.Release!.IsExact);
    }

    [Fact]
    public async Task Jogo_inexistente_devolve_nulo()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK, "[]")));
        Assert.Null(await client.GetGameAsync(999));
        Assert.Null(await new GameService(client).GetDetailsAsync(0));
    }

    [Fact]
    public void Filtros_entram_na_consulta_sem_esconder_jogos_sem_avaliacao()
    {
        var query = IgdbClient.BuildSearchQuery(new GameFilter(Year: 1995, PlatformId: 19), 24, 25);

        Assert.Contains("platforms = (19)", query);
        Assert.Contains("first_release_date >= 788918400 & first_release_date < 820454400", query);
        Assert.Contains("sort total_rating_count desc", query);
        Assert.DoesNotContain("total_rating_count != null", query);
        Assert.DoesNotContain("search", query);
    }

    [Fact]
    public void Pesquisa_por_nome_aceita_filtro_mas_nao_ordenacao()
    {
        var query = IgdbClient.BuildSearchQuery(new GameFilter("donkey", PlatformId: 19), 0, 25);

        Assert.StartsWith("search \"donkey\";", query);
        Assert.Contains("platforms = (19)", query);
        Assert.DoesNotContain("sort", query);
    }

    [Theory]
    [InlineData(1200, -3)]
    [InlineData(99999, 0)]
    public void Filtro_invalido_e_ignorado(int year, long platform) =>
        Assert.True(GameService.Normalize(new GameFilter(" ", year, platform)).IsEmpty);

    [Fact]
    public async Task Plataformas_ficam_em_ordem_e_em_cache()
    {
        var api = new FakeApi((HttpStatusCode.OK, """[{"id":2,"name":"SNES"},{"id":3,"name":"iOS"},{"id":1,"name":"Atari 2600"}]"""));
        using var client = Client(api);

        await client.GetPlatformsAsync();
        var platforms = await client.GetPlatformsAsync();

        Assert.Equal(["Atari 2600", "iOS", "SNES"], platforms.Select(p => p.Name));
        Assert.Equal(1, api.GameCalls);
    }

    [Fact]
    public async Task Console_usa_a_primeira_data_entre_as_versoes()
    {
        using var client = Client(new FakeApi((HttpStatusCode.OK,
            """
            [{"id":33,"name":"Game Boy","generation":4,"platform_type":5,"platform_logo":{"id":1,"image_id":"pl7m"},
              "platform_family":{"id":5,"name":"Nintendo"},
              "versions":[{"id":1,"platform_version_release_dates":[{"id":1,"date":837907200}]},
                          {"id":2,"companies":[{"id":1,"manufacturer":true,"company":{"id":1,"name":"70"}}],
                           "platform_version_release_dates":[{"id":2,"date":609120000},{"id":3}]},
                          {"id":3}]},
             {"id":1,"name":"Sem nada","platform_type":1}]
            """)));

        var consoles = await client.GetConsolesAsync();

        Assert.Equal(1989, consoles[0].ReleaseYear);
        Assert.True(consoles[0].IsPortable);
        Assert.EndsWith("/pl7m.png", consoles[0].LogoUrl);
        Assert.Equal("70", Assert.Single(consoles[0].Manufacturers));
        Assert.Null(consoles[1].ReleaseYear);
    }
}
