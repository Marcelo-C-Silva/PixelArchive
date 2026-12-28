namespace PixelArchive.Application.DTOs;

public enum MilestoneKind { Game, Console, Industry }

/// <summary>Um marco da linha do tempo. Aponta para um jogo da IGDB, uma geração de consoles ou nenhum dos dois.</summary>
public sealed record Milestone(
    int Year, MilestoneKind Kind, string Title, string Text, long? GameId = null, int? Generation = null)
{
    public int Decade => Year / 10 * 10;
}
