namespace Umuhinzi.Dtos;

public record HarvestRecordResponse(
    long id,
    DateOnly HarvestDate,
    double YieldAmount,
    string Method,
    long? BatchId
    );