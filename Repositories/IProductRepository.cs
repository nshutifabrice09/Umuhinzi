using Umuhinzi.Models;

namespace Umuhinzi.Repositories;

public interface IProductRepository
{
	Task<List<Product>> GetAllAsync(CancellationToken ct = default);
	Task<Product?> GetByIdAsync(long id, CancellationToken ct = default);
	Task<Product> AddAsync(Product product, CancellationToken ct = default);
	Task UpdateAsync(Product product, CancellationToken ct = default);
	Task DeleteAsync(Product product, CancellationToken ct = default);
}