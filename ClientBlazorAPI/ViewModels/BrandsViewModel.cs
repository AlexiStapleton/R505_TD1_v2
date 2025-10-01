using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public class BrandsViewModel
{
    private WebService<Brand> _webService;
    
    public List<Brand>? Brands { get; private set; }
    public Brand? BrandGet { get; private set; }
    
    public BrandsViewModel(WebService<Brand> webService)
    {
        _webService = webService;
    }

    public async Task GetBrandAsync(int id)
    {
        BrandGet = await _webService.GetByIdAsync(id);
    }
    public async Task LoadBrandsAsymc()
    {
        Brands = await _webService.GetAllAsync();
    }
}