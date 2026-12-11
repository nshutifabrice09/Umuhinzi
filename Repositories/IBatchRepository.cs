using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public interface IBatchRepository
{
    Task<List<Batch>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<Batch?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Batch> AddAsync(Batch entity, CancellationToken ct = default);
    Task UpdateAsync(Batch entity, CancellationToken ct = default);
    Task DeleteAsync(Batch entity, CancellationToken ct = default);
}