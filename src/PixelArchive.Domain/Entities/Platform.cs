namespace PixelArchive.Domain.Entities;

public class Platform
{
    public int Id { get; set; }

    /// <summary>Identificador original na IGDB, separado da chave interna.</summary>
    public long IgdbId { get; set; }

    public required string Name { get; set; }
    public int? Generation { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? LogoUrl { get; set; }

    public ICollection<Game> Games { get; } = new List<Game>();
}
