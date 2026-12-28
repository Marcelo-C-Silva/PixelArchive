using PixelArchive.Application.DTOs;

namespace PixelArchive.Application.Services;

/// <summary>
/// Curadoria do PixelArchive. Anos e fatos conferidos nos artigos da Wikipédia em inglês em 28/12/2026.
/// O ano é o do primeiro lançamento, em qualquer região.
/// </summary>
public static class Timeline
{
    public static IReadOnlyList<Milestone> Milestones { get; } =
    [
        new(1972, MilestoneKind.Console, "Magnavox Odyssey", "O primeiro console doméstico vendido ao público, a partir de uma ideia que Ralph Baer teve em 1966.", Generation: 1),
        new(1972, MilestoneKind.Game, "Pong", "O tênis de mesa da Atari foi o primeiro videogame de sucesso comercial e ajudou a criar uma indústria.", GameId: 1333),
        new(1977, MilestoneKind.Console, "Atari 2600", "Popularizou os jogos em cartuchos trocáveis, formato que o Fairchild Channel F tinha estreado um ano antes.", Generation: 2),
        new(1978, MilestoneKind.Game, "Space Invaders", "O fenômeno da Taito definiu o modelo dos jogos de tiro e, anos depois, impulsionou as vendas do Atari.", GameId: 3601),
        new(1980, MilestoneKind.Game, "Pac-Man", "Criado por Toru Iwatani na Namco, virou um dos jogos de maior faturamento da história.", GameId: 2750),
        new(1981, MilestoneKind.Game, "Donkey Kong", "A estreia do Mario, no primeiro projeto de Shigeru Miyamoto como designer de um jogo.", GameId: 1086),
        new(1983, MilestoneKind.Industry, "A crise dos videogames", "Nos Estados Unidos, a receita dos jogos domésticos caiu quase 97% até 1985."),
        new(1983, MilestoneKind.Console, "Famicom, o futuro NES", "O console da Nintendo saiu no Japão em 1983. Como NES, chegou aos Estados Unidos em 1985 e ajudou o mercado a se recuperar da crise.", Generation: 3),
        new(1985, MilestoneKind.Game, "Super Mario Bros.", "O primeiro jogo da série Super Mario. A fase 1-1 foi pensada para ensinar a jogar.", GameId: 358),
        new(1986, MilestoneKind.Game, "The Legend of Zelda", "Miyamoto e Takashi Tezuka criaram a aventura junto com Super Mario Bros.", GameId: 1022),
        new(1988, MilestoneKind.Console, "Mega Drive", "O console da Sega saiu no Japão em 1988 e chegou ao Brasil em 1990, pela Tectoy.", Generation: 4),
        new(1989, MilestoneKind.Console, "Game Boy", "O portátil da Nintendo vinha com Tetris na América do Norte e na Europa, e conquistou gente que não costumava jogar.", Generation: 4),
        new(1989, MilestoneKind.Industry, "Master System no Brasil", "A Tectoy trouxe o console da Sega em setembro. Somando todas as versões, vendeu 8 milhões de unidades no país."),
        new(1990, MilestoneKind.Console, "Super Nintendo", "Lançado no Japão como Super Famicom, disputou com o Mega Drive a chamada guerra dos consoles.", Generation: 4),
        new(1991, MilestoneKind.Game, "Street Fighter II", "Sucesso enorme nos fliperamas, é citado como o jogo de luta mais influente já feito.", GameId: 3186),
        new(1991, MilestoneKind.Game, "Sonic the Hedgehog", "A Sega queria um mascote e pediu um jogo em torno dele. Nasceu o ouriço azul.", GameId: 3192),
        new(1993, MilestoneKind.Game, "Doom", "O jogo de tiro em primeira pessoa da id Software é um dos títulos mais influentes de todos os tempos.", GameId: 673),
        new(1994, MilestoneKind.Console, "PlayStation", "Nasceu depois de uma parceria fracassada entre Sony e Nintendo, e marcou a passagem dos cartuchos para o CD.", Generation: 5),
        new(1996, MilestoneKind.Game, "Pokémon Red e Green", "Era preciso trocar monstrinhos com outra pessoa, por cabo, para completar os 151.", GameId: 1561),
        new(1996, MilestoneKind.Game, "Super Mario 64", "O primeiro Super Mario em 3D virou referência de câmera e controle para os jogos de plataforma.", GameId: 1074),
        new(1997, MilestoneKind.Game, "Final Fantasy VII", "Impulsionou as vendas do PlayStation e popularizou os RPGs japoneses pelo mundo.", GameId: 427),
        new(1998, MilestoneKind.Game, "The Legend of Zelda: Ocarina of Time", "Recebeu notas máximas de várias publicações e é o jogo mais bem avaliado do Metacritic.", GameId: 1029),
        new(2000, MilestoneKind.Console, "PlayStation 2", "Com leitor de DVD embutido, vendeu 160 milhões de unidades e segue como o console mais vendido da história.", Generation: 6),
        new(2001, MilestoneKind.Console, "Xbox", "A Microsoft entrou no mercado com Halo como carro-chefe e lançou a Xbox Live no ano seguinte.", Generation: 6),
        new(2004, MilestoneKind.Game, "World of Warcraft", "Chegou a 12 milhões de assinantes em 2010 e virou o MMORPG mais popular de todos os tempos.", GameId: 123),
        new(2006, MilestoneKind.Console, "Wii", "O controle que reconhece movimentos virou fenômeno social em vários países.", Generation: 7),
        new(2011, MilestoneKind.Game, "Minecraft", "Depois de dois anos aberto ao público em testes, ganhou a versão final. É o jogo mais vendido da história.", GameId: 121),
        new(2013, MilestoneKind.Game, "Grand Theft Auto V", "Saiu para PlayStation 3 e Xbox 360 e ganhou versões para as duas gerações seguintes.", GameId: 1020),
        new(2016, MilestoneKind.Industry, "Pokémon Go", "Levou jogadores para a rua e popularizou a realidade aumentada e os jogos baseados em localização."),
        new(2017, MilestoneKind.Console, "Nintendo Switch", "O console da Nintendo passou de 155 milhões de unidades e só perde em vendas para o PlayStation 2.", Generation: 8),
        new(2017, MilestoneKind.Game, "The Legend of Zelda: Breath of the Wild", "Lançado junto com o Switch, foi eleito jogo do ano no The Game Awards.", GameId: 7346),
        new(2020, MilestoneKind.Console, "PlayStation 5", "Chegou às lojas em novembro, um ano e meio depois de ser anunciado.", Generation: 9),
        new(2022, MilestoneKind.Game, "Elden Ring", "O RPG de ação da FromSoftware ganhou em 2024 a expansão Shadow of the Erdtree.", GameId: 119133),
        new(2025, MilestoneKind.Console, "Nintendo Switch 2", "O sucessor do Switch roda a maioria dos jogos do anterior e passou de 23 milhões de unidades em um ano.", Generation: 9),
    ];
}
