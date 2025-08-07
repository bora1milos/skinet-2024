using System.Collections.Immutable;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ProductRepository(StoreContext storeContext) : IProductRepository
{
    private readonly StoreContext m_storeContext = storeContext;
    public void AddProduct(Product product)
    {
        m_storeContext.Products.Add(product);
    }

    public void DeleteProduct(Product product)
    {
        m_storeContext.Products.Remove(product);
    }

    public async Task<IReadOnlyList<string>> GetBrandsAsync()
    {
        return await m_storeContext.Products.Select(x => x.Brand).Distinct().ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync(string? brand, string? type, string? sort)
    {
        var query = m_storeContext.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(x => x.Brand == brand);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(x => x.Type == type);


        query = sort switch
        {
            "priceAsc" => query.OrderBy(x => x.Price),
            "priceDesc" => query.OrderByDescending(x => x.Price),
            _ => query.OrderBy(x => x.Name)
        };

        return await query.ToListAsync();
    }

    public async Task<Product?> GetProductsByIdAsync(int id)
    {
        return await m_storeContext.Products.FindAsync(id);
    }

    public async Task<IReadOnlyList<string>> GetTypesAsync()
    {
        return await m_storeContext.Products.Select(x => x.Type).Distinct().ToListAsync();
    }

    public bool ProductExists(int id)
    {
        return m_storeContext.Products.Any(i => i.Id == id);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await m_storeContext.SaveChangesAsync() > 0;
    }

    public void UpdateProduct(Product product)
    {
        m_storeContext.Entry(product).State = EntityState.Modified;
    }
}
