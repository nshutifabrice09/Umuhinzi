using System.ComponentModel;
using Umuhinzi.Dtos;
using Umuhinzi.Exceptions;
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

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        await productRepository.DeleteAsync(product, ct);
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