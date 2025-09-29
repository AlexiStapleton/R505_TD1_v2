using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class TypeProductManager : CRUDManager<TypeProduct>
{
    private readonly ProductsdbContext _context;
    
    public TypeProductManager(ProductsdbContext context) : base(context)
    {
        _context = context;
    }
    
    public async Task<ActionResult<TypeProduct?>> GetByIdWithProductsAsync(int id)
    {
        var entity = await _context.TypeProducts
            .Include(t => t.Products)
            .FirstOrDefaultAsync(t => t.IdTypeProduct == id);

        if (entity == null)
            return new NotFoundResult();

        return entity;
    }

}