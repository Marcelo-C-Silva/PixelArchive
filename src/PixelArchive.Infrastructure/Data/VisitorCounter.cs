using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelArchive.Application.Interfaces;
using PixelArchive.Domain.Entities;

namespace PixelArchive.Infrastructure.Data;

public sealed class VisitorCounter(IDbContextFactory<PixelArchiveDbContext> factory, ILogger<VisitorCounter> logger)
    : IVisitorCounter
{
    private readonly SemaphoreSlim _migrating = new(1, 1);
    private volatile bool _migrated;

    public async Task<long?> GetTotalAsync(bool isNew, CancellationToken ct = default)
    {
        try
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            await CreateTablesAsync(db, ct);
            var row = db.VisitorCounts.Where(v => v.Id == VisitorCount.SingleId);

            // A soma é feita pelo banco: visitas simultâneas não se perdem.
            if (isNew)
                await row.ExecuteUpdateAsync(set => set.SetProperty(v => v.Total, v => v.Total + 1), ct);

            return await row.Select(v => (long?)v.Total).SingleOrDefaultAsync(ct);
        }
        // Sem banco configurado ou no ar, o site funciona sem o contador.
        catch (Exception e) when (e is DbException or InvalidOperationException or TimeoutException)
        {
            logger.LogWarning(e, "Contador de visitantes indisponível");
            return null;
        }
    }

    /// <summary>Cria as tabelas na primeira visita. As que chegam juntas esperam.</summary>
    private async Task CreateTablesAsync(PixelArchiveDbContext db, CancellationToken ct)
    {
        if (_migrated)
            return;

        await _migrating.WaitAsync(ct);
        try
        {
            if (!_migrated)
                await db.Database.MigrateAsync(ct);
            _migrated = true;
        }
        finally
        {
            _migrating.Release();
        }
    }
}
