using Umuhinzi.Dtos;

namespace Umuhinzi.Services;

public interface IAuditReportService

{
    Task<IReadOnlyList<AuditReportResponse>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<AuditReportResponse> GetByIdAsync(long id, CancellationToken ct = default);
    Task<AuditReportResponse> CreateAsync(CreateAuditReportRequest request, CancellationToken ct = default);
    Task<AuditReportResponse> UpdateAsync(long id, UpdateAuditReportRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}