using ClientBlazorAPI.Models;
namespace ClientBlazorAPI.Services;

public interface IService<TEntity>
{
    Task<List<TEntity>?> GetAllAsync();
    Task<TEntity?> GetByIdAsync(int id);
    Task<TEntity> AddAsync(TEntity entity);
    Task UpdateAsync(TEntity updatedEntity);
    Task DeleteAsync(int id);
    Task<TEntity?> GetByNameAsync(string name);
}