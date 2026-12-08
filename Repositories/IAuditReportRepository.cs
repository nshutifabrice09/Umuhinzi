using System;
using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public interface IAuditReportRepository
{
    Task<List<AuditReport>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<AuditReport?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<AuditReport> AddAsync(AuditReport entity, CancellationToken ct = default);
    Task UpdateAsync(AuditReport entity, CancellationToken ct = default);
    Task DeleteAsync(AuditReport entity, CancellationToken ct = default);
}