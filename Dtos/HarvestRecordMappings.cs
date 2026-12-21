using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class HarvestRecordMappings
{
    public static HarvestRecordResponse ToResponse(this HarvestRecord harvestRecord) => new(
        harvestRecord.Id,
        harvestRecord.HarvestDate,
        harvestRecord.YieldAmount,
        harvestRecord.Method,
        harvestRecord.BatchId);
}