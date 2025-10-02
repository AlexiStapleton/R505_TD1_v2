using System.Net.Http.Json;
using ClientBlazorAPI.Models;
namespace ClientBlazorAPI.Services;

public class WebService<TEntity> : IService<TEntity> where TEntity : class
{
    private readonly HttpClient _client;
    private readonly string _endpoint;
    
    
    public WebService(HttpClient httpclient, string endpoint)
    {
        _client = httpclient;
        _endpoint = endpoint;
    }

    public async Task<List<TEntity>?> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<List<TEntity>?>($"{_endpoint}");
    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _client.GetFromJsonAsync<TEntity?>($"{_endpoint}/{id}");
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        var response = await _client.PostAsJsonAsync($"{_endpoint}", entity);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TEntity>();
    }

    public async Task UpdateAsync(TEntity updatedEntity)
    {
        var idProp = updatedEntity.GetType().GetProperty("Id") ??
                     updatedEntity.GetType().GetProperty($"Id{typeof(TEntity).Name}");
        if (idProp == null) throw new Exception("Id property not found on entity");
        var id = idProp.GetValue(updatedEntity);
        await _client.PutAsJsonAsync($"{_endpoint}/{id}", updatedEntity);
    }

    public async Task DeleteAsync(int id)
    {
        await _client.DeleteAsync($"{_endpoint}/{id}");
    }

    public async Task<TEntity?> GetByNameAsync(string name)
    {
        var response = await _client.GetFromJsonAsync<TEntity?>($"{_endpoint}/name/{name}");
        return response;
    }
}