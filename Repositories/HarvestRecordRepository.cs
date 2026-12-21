using Microsoft.EntityFrameworkCore;
using Umuhinzi.Data;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Repositories;

public class HarvestRecordRepository(AppDbContext db) : IHarvestRecordRepository
{
    public async Task<HarvestRecord> AddAsync(HarvestRecord harvestRecord, CancellationToken ct = default)
    {
        db.HarvestRecords.Add(harvestRecord);
        await db.SaveChangesAsync(ct);
        return harvestRecord;
    }

    public async Task DeleteAsync(HarvestRecord harvestRecord, CancellationToken ct = default)
    {
        db.HarvestRecords.Remove(harvestRecord);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<HarvestRecord>> GetAllAsync(long? batchId = null, CancellationToken ct = default) =>
        db.HarvestRecords.AsNoTracking()
            .Include(x => x.Batch)
            .Where(x => batchId == null || x.BatchId == batchId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public Task<HarvestRecord?> GetByIdAsync(long id, CancellationToken ct = default) =>
        db.HarvestRecords
            .Include(x => x.Batch)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
   

    public Task UpdateAsync(HarvestRecord harvestRecord, CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
        
}