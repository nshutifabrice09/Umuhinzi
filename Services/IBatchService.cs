using Umuhinzi.Dtos;

namespace Umuhinzi.Services;

public interface IBatchService
{
    Task<IReadOnlyList<BatchResponse>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<BatchResponse> GetByIdAsync(long id, CancellationToken ct = default);
    Task<BatchResponse> CreateAsync(CreateBatchRequest createRequest, CancellationToken ct = default);
    Task<BatchResponse> UpdateAsync(long id, UpdateBatchRequest updateRequest, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}