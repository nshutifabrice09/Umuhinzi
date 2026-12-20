using Umuhinzi.Dtos;
using Umuhinzi.Exceptions;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class CertificateService(ICertificateRepository repository, IFarmRepository farms) : ICertificateService
{
    public async Task<IReadOnlyList<CertificateResponse>> GetAllAsync(long? farmId = null, CancellationToken ct = default)
    {
        var all = await repository.GetAllAsync(farmId, ct);
        return all.Select(x => x.ToResponse()).ToList();
    }

    public async Task<CertificateResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Certificate), id);
        return entity.ToResponse();
    }

    public async Task<CertificateResponse> CreateAsync(CreateCertificateRequest createCertificateRequest, CancellationToken ct = default)
    {
        Validate(createCertificateRequest);
        var farm = await farms.GetByIdAsync(createCertificateRequest.FarmId, ct)
            ?? throw new BadRequestException($"Farm with id {createCertificateRequest.FarmId} does not exist.");

        var entity = new Certificate();
        Apply(entity, createCertificateRequest, farm);

        await repository.AddAsync(entity, ct);
        return entity.ToResponse();
    }

    public async Task<CertificateResponse> UpdateAsync(long id, UpdateCertificateRequest createCertificateRequest, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Certificate), id);

        Validate(createCertificateRequest);
        var farm = await farms.GetByIdAsync(createCertificateRequest.FarmId, ct)
            ?? throw new BadRequestException($"Farm with id {createCertificateRequest.FarmId} does not exist.");

        Apply(entity, createCertificateRequest, farm);

        await repository.UpdateAsync(entity, ct);
        return entity.ToResponse();
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Certificate), id);

        await repository.DeleteAsync(entity, ct);
    }

    private static void Validate(CreateCertificateRequest request)
    {
        if (request.ExpiryDate is { } expiry && expiry < request.IssuedDate)
            throw new BadRequestException("ExpiryDate cannot be earlier than IssuedDate.");
    }

    private static void Apply(Certificate entity, CreateCertificateRequest createCertificateRequest, Farm farm)
    {
        entity.Title = createCertificateRequest.Title;
        entity.IssuingOrganization = createCertificateRequest.IssuingOrganization;
        entity.IssuedDate = createCertificateRequest.IssuedDate;
        entity.ExpiryDate = createCertificateRequest.ExpiryDate;
        entity.DocumentUrl = createCertificateRequest.DocumentUrl;
        entity.FarmId = farm.Id;
        entity.Farm = farm;
    }
}
