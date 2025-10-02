using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Models.Repository;

public abstract class CRUDManager<TEntity> : IDataRepository<TEntity> where TEntity : class, IHasName
{
    protected readonly ProductsdbContext _context;
    private readonly DbSet<TEntity> _dbSet;
    
    protected CRUDManager(ProductsdbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<ActionResult<TEntity?>> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<ActionResult<TEntity?>> GetByStringAsync(string str)
    {
        return  await _dbSet.FirstOrDefaultAsync(e => e.Name.ToLower() == str.ToLower());
    }

    public async Task AddAsync(TEntity entity)
    {
        _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entityToUpdate, TEntity entity)
    {
        _context.Entry(entityToUpdate).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<IEnumerable<TEntity>> Filter(string str)
    {
        throw new NotImplementedException();
    }
}