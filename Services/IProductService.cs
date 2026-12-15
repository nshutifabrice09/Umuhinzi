using Umuhinzi.Dtos;

namespace Umuhinzi.Services;

public interface IProductService
{

    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ProductResponse> GetByIdAsync(long id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest createProductRequest, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(long id,UpdateProductRequest updateProductRequest, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}