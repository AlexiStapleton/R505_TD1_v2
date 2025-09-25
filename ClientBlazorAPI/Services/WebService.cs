using System.Net.Http.Json;
using ClientBlazorAPI.Models;
namespace ClientBlazorAPI.Services;

public class WebService : IService<Product>
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://localhost:5104/api/")
    };

    public async Task<List<Product>?> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<List<Product>?>("products");
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _client.GetFromJsonAsync<Product?>($"products/{id}");
    }

    public async Task AddAsync(Product entity)
    {
        await _client.PostAsJsonAsync<Product>("products", entity);
    }

    public async Task UpdateAsync(Product updatedEntity)
    {
        await _client.PutAsJsonAsync<Product>($"products/{updatedEntity.IdProduct}", updatedEntity);
    }

    public async Task DeleteAsync(int id)
    {
        await _client.DeleteAsync($"products/{id}");
    }

    public async Task<Product?> GetByNameAsync(string name)
    {
        var response = await _client.GetFromJsonAsync<Product?>($"products/name/{name}");
        return response;
    }
}