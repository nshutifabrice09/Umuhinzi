using Umuhinzi.Dtos;
using Umuhinzi.Exceptions;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class HarvestRecordSerice(IHarvestRecordRepository harvestRecordRepository, IBatchRepository batchRepository) : IHarvestRecordService
{
    public Task<HarvestRecordResponse> CreateAsync(CreateHarvestRecordRequest createHarvestRecordRequest, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(long id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<HarvestRecordResponse>> GetAllAsync(long? batchId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<HarvestRecordResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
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
