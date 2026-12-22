using System.Diagnostics.CodeAnalysis;
using Umuhinzi.Dtos;
using Umuhinzi.Exceptions;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class HarvestRecordSerice(IHarvestRecordRepository harvestRecordRepository, IBatchRepository batchRepository) : IHarvestRecordService
{
    public async Task<HarvestRecordResponse> CreateAsync(CreateHarvestRecordRequest createHarvestRecordRequest, CancellationToken ct = default)
    {
        var batch = await batchRepository.GetByIdAsync(createHarvestRecordRequest.BatchId, ct)
            ?? throw new BadRequestException($"Batch with id {createHarvestRecordRequest.BatchId} does not exist.");

        var harvestRecord = new HarvestRecord();
        Apply(harvestRecord, createHarvestRecordRequest, batch);

        await harvestRecordRepository.AddAsync(harvestRecord, ct);
        return harvestRecord.ToResponse();

    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var harvestRecord = await harvestRecordRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(HarvestRecord), id);

        await harvestRecordRepository.DeleteAsync(harvestRecord, ct);
    }

    public async Task<IReadOnlyList<HarvestRecordResponse>> GetAllAsync(long? batchId, CancellationToken ct = default)
    {
        var all = await harvestRecordRepository.GetAllAsync(batchId, ct);
        return all.Select(harvestRecord => harvestRecord.ToResponse()).ToList();
    }

    public async Task<HarvestRecordResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var harvestRecord = await harvestRecordRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(HarvestRecord), id);
        return harvestRecord.ToResponse();
    }

    public async Task<HarvestRecordResponse> UpdateAsync(long id, UpdateHarvestRecordRequest updateHarvestRecordRequest, CancellationToken ct = default)
    {
        var harvestRecord = await harvestRecordRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(HarvestRecord), id);

        var batch = await batchRepository.GetByIdAsync(updateHarvestRecordRequest.BatchId, ct)
            ?? throw new BadRequestException($"Batch with id {updateHarvestRecordRequest.BatchId} does not exist.");

        Apply(harvestRecord, updateHarvestRecordRequest, batch);

        await harvestRecordRepository.UpdateAsync(harvestRecord, ct);
        return harvestRecord.ToResponse();
    }
    public static void Apply(HarvestRecord harvestRecord, CreateHarvestRecordRequest createHarvestRecordRequest, Batch batch)
    {
        harvestRecord.HarvestDate = createHarvestRecordRequest.HarvestDate;
        harvestRecord.YieldAmount = createHarvestRecordRequest.YieldAmount;
        harvestRecord.Method = createHarvestRecordRequest.Method;
        harvestRecord.BatchId = batch.Id;
        harvestRecord.Batch = batch;
    }
}
