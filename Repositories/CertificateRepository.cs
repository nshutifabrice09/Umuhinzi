using Microsoft.EntityFrameworkCore;
using Umuhinzi.Data;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Repositories;

public class CertificateRepository(AppDbContext db) : ICertificateRepository
{
    public async Task<Certificate> AddAsync(Certificate certificate, CancellationToken ct = default)
    {
        db.Certificates.Add(certificate);
        await db.SaveChangesAsync(ct);
        return certificate;
    }

    public async Task DeleteAsync(Certificate certificate, CancellationToken ct = default)
    {
        db.Certificates.Remove(certificate);
        await db.SaveChanges(ct);
    }

    public Task<List<Certificate>> GetAllAsync(long? farmId = null, CancellationToken ct = default) =>
        db.Certificates.AsNoTracking()
            .Include(certificate => certificate.Farm)
            .Where(certicate => farmId == null || certicate.FarmId == farmId)
            .OrderBy(Certificate => Certificate.Id)
            .ToListAsync(ct);

    public Task<Certificate?> GetByIdAsync(long id, CancellationToken ct = default) =>
        db.Certificates
            .Include(certificate => certificate.Farm)
            .FirstOrDefaultAsync(certificate => certificate.Id == id, ct);


    public Task UpdateAsync(Certificate certificate, CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
   
}