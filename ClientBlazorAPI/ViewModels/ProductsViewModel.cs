using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public class ProductsViewModel
{
    private readonly WebService<Product> _webService;
    
    public ProductsViewModel(WebService<Product> webService)
    {
        _webService = webService;
    }
    
    public async Task LoadProductsAsync()
    {
        Products = await _webService.GetAllAsync();
    }
    public List<Product>? Products { get; private set; }
    
}