using Microsoft.EntityFrameworkCore;
using Umuhinzi.Data;
using Umuhinzi.Models;
using Umuhinzi.Repositories;

namespace Umuhinzi.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product;
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
    }
    

    public Task<List<Product>> GetAllAsync(CancellationToken ct = default) =>
        db.Products.AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

    public Task<Product?> GetByIdAsync(long id, CancellationToken ct = default) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);


    public Task UpdateAsync(Product product, CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
    
}