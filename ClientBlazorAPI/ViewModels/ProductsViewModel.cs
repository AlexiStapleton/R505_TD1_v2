using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ClientBlazorAPI.ViewModels;

public class ProductsViewModel
{
    private readonly WebService<Product> _webService;
    
    public ProductsViewModel(WebService<Product> webService)
    {
        _webService = webService;
    }
    
    public Product? ProductGet { get; private set; }
    public List<Product>? Products { get; private set; }

    public async Task GetProductsAsync(int id)
    {
        ProductGet = await _webService.GetByIdAsync(id);
    }
    public async Task LoadProductsAsync()
    {
        Products = await _webService.GetAllAsync();
    }
    [Inject] IJSRuntime JS { get; set; } = null!;
    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            await _webService.DeleteAsync(id);

            if (ProductGet?.IdProduct == null)
            {
                ProductGet = null;
            }

            return true;
        }
        catch (Exception ex)
        {
            //ErrorMessage = $"Erreur lors de la suppression : {ex.Message}";
            return false;
        }
    }

}