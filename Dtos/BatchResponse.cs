namespace Umuhinzi.Dtos;

public record BatchResponse(
    long Id,
    DateOnly HarvestDate,
    string? OriginCoordinates,
    string? QrCodeUrl,
    long? ProductId,
    string? ProductName,
    long? FarmId,
    string? FarmName);