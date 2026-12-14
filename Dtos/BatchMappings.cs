using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class BatchMappings
{
    public static BatchResponse ToResponse(this Batch product) => new(
        product.Id,
        product.HarvestDate,
        product.OriginCoordinates,
        product.QrCodeUrl,
        product.ProductId,
        product.Product?.Name,
        product.FarmId,
        product.Farm?.Name);
}