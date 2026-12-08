using System;
using Umuhinzi.Dtos;
using Umuhinzi.Exceptions;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class AuditReportService(IAuditReportRepository repository, IFarmRepository farms) : IAuditReportService
{
    public async Task<IReadOnlyList<AuditReportResponse>> GetAllAsync(long? farmId = null, CancellationToken ct = default)
    {
        var all = await repository.GetAllAsync(farmId, ct);
        return all.Select(x => x.ToResponse()).ToList();
    }

    public async Task<AuditReportResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(AuditReport), id);
        return entity.ToResponse();
    }

    public async Task<AuditReportResponse> CreateAsync(CreateAuditReportRequest request, CancellationToken ct = default)
    {
        var farm = await farms.GetByIdAsync(request.FarmId, ct)
            ?? throw new BadRequestException($"Farm with id {request.FarmId} does not exist.");

        var entity = new AuditReport();
        Apply(entity, request, farm);

        await repository.AddAsync(entity, ct);
        return entity.ToResponse();
    }

    public async Task<AuditReportResponse> UpdateAsync(long id, UpdateAuditReportRequest request, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(AuditReport), id);

        var farm = await farms.GetByIdAsync(request.FarmId, ct)
            ?? throw new BadRequestException($"Farm with id {request.FarmId} does not exist.");

        Apply(entity, request, farm);

        await repository.UpdateAsync(entity, ct);
        return entity.ToResponse();
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(AuditReport), id);

        await repository.DeleteAsync(entity, ct);
    }

    private static void Apply(AuditReport entity, CreateAuditReportRequest request, Farm farm)
    {
        entity.AuditorName = request.AuditorName;
        entity.AuditDate = request.AuditDate;
        entity.ReportUrl = request.ReportUrl;
        entity.Passed = request.Passed;
        entity.FarmId = farm.Id;
        entity.Farm = farm;
    }

}
