namespace PixelArchive.Domain.Entities;

public class Game
{
    public int Id { get; set; }

    /// <summary>Identificador original na IGDB, separado da chave interna.</summary>
    public long IgdbId { get; set; }

    public required string Name { get; set; }
    public string? Summary { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? CoverUrl { get; set; }

    public ICollection<Platform> Platforms { get; } = new List<Platform>();
}
