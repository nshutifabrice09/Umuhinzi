using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class ProductMappings
{
    public static ProductResponse ToResponse(this Product product) => new(
        product.Id,
        product.Name,
        product.Category,
        product.UnitOfMeasurement);

    internal ProductResponse ToResponse()
    {
        throw new NotImplementedException();
    }
}