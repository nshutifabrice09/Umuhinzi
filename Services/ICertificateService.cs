using Umuhinzi.Dtos;

namespace Umuhinzi.Services;

public interface ICertificateService
{
    Task<IReadOnlyList<CertificateResponse>> GetAllAsync(long? farmId = null, CancellationToken ct = default);
    Task<CertificateResponse> GetByIdAsync(long id, CancellationToken ct = default);
    Task<CertificateResponse> CreateAsync(CreateCertificateRequest createCertificateRequest, CancellationToken ct = default);
    Task<CertificateResponse> UpdateAsync(long id, UpdateCertificateRequest updateCertificateRequest, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}