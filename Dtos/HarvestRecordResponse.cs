namespace Umuhinzi.Dtos;

public record HarvestRecordResponse(
    long Id,
    DateOnly HarvestDate,
    double YieldAmount,
    string Method,
    long? BatchId
    );