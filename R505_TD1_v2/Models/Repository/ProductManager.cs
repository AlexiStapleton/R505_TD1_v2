using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class ProductManager : CRUDManager<Product>
{
    public ProductManager(ProductsdbContext context) : base(context){}

    public async override Task<ActionResult<Product?>> GetByIdAsync(int id)
    {
        var entity = await _context.Products
            .Include(p => p.BrandNavigation)
            .Include(p => p.TypeProductNavigation)
            .FirstOrDefaultAsync(p => p.IdProduct == id);

        if (entity == null) return new NotFoundResult();
        
        return entity;
    }

    public async override Task<IEnumerable<Product>> GetAllAsync()
    {
        var entity = await _context.Products
            .Include(p => p.BrandNavigation)
            .Include(p => p.TypeProductNavigation)
            .ToListAsync();
        
        return entity;
    }
}