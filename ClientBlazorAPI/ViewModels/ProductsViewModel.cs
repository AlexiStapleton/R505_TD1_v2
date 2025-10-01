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
    
}