using Microsoft.EntityFrameworkCore;
using Umuhinzi.Data;
using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public class BatchRepository(AppDbContext db) : IBatchRepository
{
    public async Task<Batch> AddAsync(Batch entity, CancellationToken ct = default)
    {
        db.Batches.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task DeleteAsync(Batch entity, CancellationToken ct = default)
    {
        db.Batches.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<Batch>> GetAllAsync(long? farmId = null, CancellationToken ct = default) =>
        db.Batches.AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.Farm)
            .Where(x => farmId == null || x.FarmId == farmId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public Task<Batch?> GetByIdAsync(long id, CancellationToken ct = default) =>
       db.Batches
            .Include(x => x.Product)
            .Include(x => x.Farm)
            .FirstOrDefaultAsync(x => x.Id == id, ct);


    public Task UpdateAsync(Batch entity, CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
