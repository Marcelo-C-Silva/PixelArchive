namespace PixelArchive.Infrastructure.ExternalServices.IGDB;

/// <summary>Os gêneros da IGDB em português. A lista dela é fixa; um gênero novo aparece com o nome original.</summary>
internal static class GenreNames
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Adventure"] = "Aventura",
        ["Arcade"] = "Arcade",
        ["Card & Board Game"] = "Cartas e tabuleiro",
        ["Fighting"] = "Luta",
        ["Hack and slash/Beat 'em up"] = "Hack and slash / Briga de rua",
        ["Indie"] = "Independente",
        ["MOBA"] = "MOBA",
        ["Music"] = "Música",
        ["Pinball"] = "Pinball",
        ["Platform"] = "Plataforma",
        ["Point-and-click"] = "Apontar e clicar",
        ["Puzzle"] = "Quebra-cabeça",
        ["Quiz/Trivia"] = "Perguntas e respostas",
        ["Racing"] = "Corrida",
        ["Real Time Strategy (RTS)"] = "Estratégia em tempo real (RTS)",
        ["Role-playing (RPG)"] = "RPG",
        ["Shooter"] = "Tiro",
        ["Simulator"] = "Simulação",
        ["Sport"] = "Esporte",
        ["Strategy"] = "Estratégia",
        ["Tactical"] = "Tático",
        ["Turn-based strategy (TBS)"] = "Estratégia por turnos (TBS)",
        ["Visual Novel"] = "Romance visual",
    };

    public static string ToPortuguese(string name) => Names.GetValueOrDefault(name, name);
}
