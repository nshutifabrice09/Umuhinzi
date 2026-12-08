using Microsoft.EntityFrameworkCore;
using System;
using Umuhinzi.Data;
using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public class AuditReportRepository(AppDbContext db) : IAuditReportRepository
{
    public Task<List<AuditReport>> GetAllAsync(long? farmId = null, CancellationToken ct = default) =>
        db.AuditReports.AsNoTracking()
            .Include(x => x.Farm)
            .Where(x => farmId == null || x.FarmId == farmId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    public Task<AuditReport?> GetByIdAsync(long id, CancellationToken ct = default) =>
        db.AuditReports
            .Include(x => x.Farm)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<AuditReport> AddAsync(AuditReport entity, CancellationToken ct = default)
    {
        db.AuditReports.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(AuditReport entity, CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public async Task DeleteAsync(AuditReport entity, CancellationToken ct = default)
    {
        db.AuditReports.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}