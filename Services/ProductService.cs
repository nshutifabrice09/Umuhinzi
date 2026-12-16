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

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var products = await productRepository.GetAllAsync(ct);
        return products.Select(p => p.ToResponse()).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        return product.ToResponse();
    }

    public async Task<ProductResponse> UpdateAsync(long id, UpdateProductRequest updateProductRequest, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        product.Name = updateProductRequest.Name;
        product.Category = updateProductRequest.Category;
        product.UnitOfMeasurement = updateProductRequest.UnitOfMeasurement;

        await productRepository.UpdateAsync(product, ct);
        return product.ToResponse();
    }
}