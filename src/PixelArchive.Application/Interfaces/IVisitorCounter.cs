namespace PixelArchive.Application.Interfaces;

public interface IVisitorCounter
{
    /// <summary>Devolve o total de visitantes, somando um antes se a visita for nova. Nulo se o banco não responder.</summary>
    Task<long?> GetTotalAsync(bool isNew, CancellationToken ct = default);
}
