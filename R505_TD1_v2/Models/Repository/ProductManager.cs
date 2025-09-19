using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class ProductManager(ProductsdbContext context) : IDataRepository<Product>
{
    public async Task<ActionResult<IEnumerable<Product>>> GetAllAsync()
    {
        return await context.Products.ToListAsync();
    }

    public async Task<ActionResult<Product?>> GetByIdAsync(int id)
    {
        return await context.Products.FirstOrDefaultAsync(e => e.IdProduct == id);
    }

    public async Task<ActionResult<Product?>> GetByStringAsync(string name)
    {
        return  await context.Products.FirstOrDefaultAsync(e => e.NameProduct == name);
    }

    public async Task AddAsync(Product entity)
    {
        await context.Products.AddAsync(entity);
        await  context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product entityToUpdate, Product entity)
    {
        context.Products.Attach(entityToUpdate);
        context.Entry(entityToUpdate).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product entity)
    {
        context.Products.Remove(entity);
        await context.SaveChangesAsync();
    }
}