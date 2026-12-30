namespace PixelArchive.Web.Components.Shared;

public sealed record Track(string Title, string Artist, string File, string License, string LicenseUrl, string Source);

// Para trocar as músicas, coloque os arquivos em wwwroot/music e edite esta lista.
// Use só faixas que você possa publicar: os créditos do rodapé saem daqui.
public static class Playlist
{
    private const string Cc0 = "https://creativecommons.org/publicdomain/zero/1.0/";
    private const string CcBy = "https://creativecommons.org/licenses/by/4.0/";
    private const string OpenGameArt = "https://opengameart.org/content/";

    public static readonly Track[] Tracks =
    [
        new("Yesterday's Future", "aoka", "yesterdays-future.mp3", "CC BY 4.0", CcBy, OpenGameArt + "yesterdays-future"),
        new("Black Diamond", "Joth", "black-diamond.mp3", "CC0", Cc0, OpenGameArt + "black-diamond"),
        new("Home Menu", "Lovely_YT", "home-menu.mp3", "CC BY 4.0", CcBy, OpenGameArt + "hi-tech-smile-music-collection"),
        new("Final Hour", "isaiah658", "final-hour.mp3", "CC0", Cc0, OpenGameArt + "final-hour"),
        new("1 Minute DnB", "Of Far Different Nature", "1-minute-dnb.mp3", "CC BY 4.0", CcBy, OpenGameArt + "1-minute-dnb"),
        new("Awake!", "cynicmusic", "awake.mp3", "CC0", Cc0, OpenGameArt + "awake-megawall-10"),
        new("Cyber Streets", "Eric Matyas (Soundimage.org)", "cyber-streets.mp3", "CC BY 4.0", CcBy, OpenGameArt + "cyber-streets"),
        new("Title Screen", "Lovely_YT", "title-screen.mp3", "CC BY 4.0", CcBy, OpenGameArt + "hi-tech-smile-music-collection"),
        new("Surf Riot", "joeBaxterWebb", "surf-riot.mp3", "CC BY 4.0", CcBy, OpenGameArt + "surf-riot"),
    ];
}
