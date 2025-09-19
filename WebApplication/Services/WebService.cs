using System.Net.Http.Json;
using WebApplication.Models;

namespace WebApplication.Services;

public class WebService : IService<Products>
{
    private readonly HttpClient httpClient = new() 
    { 
        BaseAddress = new Uri("http://localhost:5011/api/") 
    };
    
    public async Task AddAsync(Products product);
    {
        await httpClient.PostAsJsonAsync<Products>("produits", product);
    }

    public async Task DeleteAsync(int id)
    {
        await httpClient.DeleteAsync($"produit/{id}");
    }

    public async Task<List<Products>?> GetAllAsync()
    {
        return await httpClient.GetFromJsonAsync<List<Products>?>("produits");
    }

    public async Task<Products?> GetByIdAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<Products?>($"produits/{id}");
    }

    public async Task<Products?> GetByNameAsync(string name)
    {
        var response = await httpClient.PostAsJsonAsync("produits/search", name);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Products>();
    }

    public async Task UpdateAsync(Products updatedEntity)
    {
        await httpClient.PutAsJsonAsync<Products>($"produits/{updatedEntity.IdProduct}", updatedEntity);
    }
}