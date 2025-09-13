using Microsoft.AspNetCore.Mvc;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public class ProductManager(ProductsdbContext context) : IDataRepository<Product>
{
    public Task<ActionResult<IEnumerable<Product>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ActionResult<Product?>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ActionResult<Product?>> GetByStringAsync(string str)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Product entity)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Product entityToUpdate, Product entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Product entity)
    {
        throw new NotImplementedException();
    }
}