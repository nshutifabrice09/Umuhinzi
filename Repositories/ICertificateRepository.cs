using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public interface ICertificateRepository
{
    Task<List<Certificate>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<Certificate?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Certificate> AddAsync(Certificate certificate, CancellationToken ct = default);
    Task UpdateAsync(Certificate certificate, CancellationToken ct = default);
    Task DeleteAsync(Certificate certificate, CancellationToken ct = default);
}