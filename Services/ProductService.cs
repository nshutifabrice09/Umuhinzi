using System.ComponentModel;
using Umuhinzi.Dtos;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<ProductResponse> CreateAsync(CreateProductRequest createProductRequest, CancellationToken ct = default)
    {
        var product = new Product
        {
            Name = createProductRequest.Name,
            Category = createProductRequest.Category,
            UnitOfMeasurement = createProductRequest.UnitOfMeasurement
        };
        await productRepository.AddAsync(product, ct);
        return product.ToResponse();
    }

    public Task DeleteAsync(long id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponse> UpdateAsync(long id, UpdateProductRequest updateProductRequest, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}