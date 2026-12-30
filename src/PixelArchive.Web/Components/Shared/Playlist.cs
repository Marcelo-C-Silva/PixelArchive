namespace PixelArchive.Web.Components.Shared;

public sealed record Track(string Title, string Artist, string File, string License, string LicenseUrl, string Source, string? ArtistSite = null);

// Para trocar as músicas, coloque os arquivos em wwwroot/music e edite esta lista.
// Use só faixas que você possa publicar: os créditos do rodapé saem daqui.
public static class Playlist
{
    private const string Cc0 = "https://creativecommons.org/publicdomain/zero/1.0/";
    private const string CcBy = "https://creativecommons.org/licenses/by/4.0/";
    private const string CcBy3 = "https://creativecommons.org/licenses/by/3.0/";
    private const string OpenGameArt = "https://opengameart.org/content/";

    public static readonly Track[] Tracks =
    [
        new("Yesterday's Future", "aoka", "yesterdays-future.mp3", "CC BY 4.0", CcBy, OpenGameArt + "yesterdays-future"),
        new("Murder on the Metrorail", "joeBaxterWebb", "metrorail.mp3", "CC BY 4.0", CcBy, OpenGameArt + "murder-on-the-metrorail"),
        new("Black Diamond", "Joth", "black-diamond.mp3", "CC0", Cc0, OpenGameArt + "black-diamond"),
        new("Pondering the Cosmos", "Ruskerdax", "pondering-the-cosmos.mp3", "CC0", Cc0, OpenGameArt + "pondering-the-cosmos"),
        new("Final Hour", "isaiah658", "final-hour.mp3", "CC0", Cc0, OpenGameArt + "final-hour"),
        new("Haze", "symphony", "haze.mp3", "CC BY 4.0", CcBy, OpenGameArt + "haze"),
        new("Cyber Streets", "Eric Matyas (Soundimage.org)", "cyber-streets.mp3", "CC BY 4.0", CcBy, OpenGameArt + "cyber-streets"),
        new("Loop", "symphony", "loop.mp3", "CC0", Cc0, OpenGameArt + "loop"),
        new("Null Function", "congusbongus", "null-function.mp3", "CC BY 4.0", CcBy, OpenGameArt + "null-function"),
        new("Echelon", "p0ss", "echelon.mp3", "CC BY 3.0", CcBy3, OpenGameArt + "echelon-music-futuristic"),
        new("Hyper Ultra-Racing", "cynicmusic", "hyper-ultra-racing.mp3", "CC0", Cc0, OpenGameArt + "hyper-ultra-racing"),
        new("Cryogenic Paranoia", "Majestic Mastermind", "cryogenic-paranoia.mp3", "CC BY 3.0", CcBy3, OpenGameArt + "cryogenic-paranoia", "www.OfficialMajesticMastermind.com"),
        new("Nebula", "p0ss", "nebula.mp3", "CC BY 3.0", CcBy3, OpenGameArt + "nebula-music-futuristic"),
        new("Drifting", "symphony", "drifting.mp3", "CC0", Cc0, OpenGameArt + "drifting"),
        new("DELTA", "tomcat", "delta.mp3", "CC BY 4.0", CcBy, OpenGameArt + "delta"),
        new("Digital Evening", "bluszcz", "digital-evening.mp3", "CC BY 3.0", CcBy3, OpenGameArt + "digital-evening"),
        new("Thrust Sequence", "Matthew Pablo", "thrust-sequence.mp3", "CC BY 3.0", CcBy3, OpenGameArt + "thrust-sequence"),
        new("Dark Alleys, Dark Times", "section31", "dark-alleys.mp3", "CC0", Cc0, OpenGameArt + "dark-alleys-dark-times"),
        new("Melancholic Void", "Gena Sealov", "melancholic-void.mp3", "CC0", Cc0, OpenGameArt + "melancholic-void"),
    ];
}
