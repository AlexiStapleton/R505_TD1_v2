using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class BrandManager : CRUDManager<Brand>
{
    private readonly ProductsdbContext _context;
    
    public BrandManager(ProductsdbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<ActionResult<Brand?>> GetByIdWithProductsAsync(int id)
    {
        var entity = await _context.Brands
            .Include(b => b.Products)
            .FirstOrDefaultAsync(b => b.IdBrand == id);
        if (entity == null)
            return new NotFoundResult();

        return entity;
    }
}