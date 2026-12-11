using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class BatchMappings
{
    public static BatchResponse ToResponse(this Batch x) => new(
        x.Id,
        x.HarvestDate,
        x.OriginCoordinates,
        x.QrCodeUrl,
        x.ProductId,
        x.Product?.Name,
        x.FarmId,
        x.Farm?.Name);
}