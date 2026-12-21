using Umuhinzi.Dtos;

namespace Umuhinzi.Services;

public interface IHarvestRecordService
{
    Task<IReadOnlyList<HarvestRecordResponse>> GetAllAsync(long? batchId == null, CancellationToken ct = default);
    Task<HarvestRecordResponse> GetByIdAsync(long id, CancellationToken ct = default);
    Task<HarvestRecordResponse> CreateAsync(CreateHarvestRecordRequest createHarvestRecordRequest, CancellationToken ct = default);
    Task<HarvestRecordResponse> UpdateAsync(long id, UpdateAuditReportRequest updateAuditReportRequest, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}