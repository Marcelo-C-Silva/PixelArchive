namespace PixelArchive.Domain.Entities;

/// <summary>O total de visitantes: uma linha só, sem guardar nada sobre quem visitou.</summary>
public class VisitorCount
{
    public const int SingleId = 1;

    public int Id { get; set; }
    public long Total { get; set; }
}
