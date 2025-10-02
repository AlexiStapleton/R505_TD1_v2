using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class BrandManager : CRUDManager<Brand>
{

    public BrandManager(ProductsdbContext context) : base(context){}

    public async override Task<ActionResult<Brand?>> GetByIdAsync(int id)
    {
        var entity = await _context.Brands
            .Include(b => b.Products)
            .FirstOrDefaultAsync(b => b.IdBrand == id);
        if (entity == null)
            return new NotFoundResult();
    
        return entity;
    }
    
    
    // public async override Task<IEnumerable<Brand>> Filter(string str)
    // {
    //     var entity = await _context.Brands
    //         .Include(b => b.Products)
    //         .FirstOrDefaultAsync(b => b.IdBrand == id);
    //     if (entity == null)
    //         return new NotFoundResult();
    //
    //     return entity;
    // }
}