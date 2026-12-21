using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public interface IHarvestRecordRepository
{
    Task<List<HarvestRecord>> GetAllAsync(long? batchId = null, CancellationToken ct = default);
    Task<HarvestRecord?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<HarvestRecord> AddAsync(HarvestRecord harvestRecord, CancellationToken ct = default);
    Task UpdateAsync(HarvestRecord harvestRecord, CancellationToken ct = default);
    Task DeleteAsync(HarvestRecord harvestRecord, CancellationToken ct = default);
}