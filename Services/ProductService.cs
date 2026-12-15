using Umuhinzi.Dtos;
using Umuhinzi.Repositories;

namespace Umuhinzi.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    public Task<ProductResponse> CreateAsync(CreateProductRequest createProductRequest, CancellationToken ct = default)
    {
        throw new NotImplementedException();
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