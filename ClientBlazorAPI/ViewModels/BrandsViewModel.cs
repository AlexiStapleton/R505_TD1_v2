using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public class BrandsViewModel
{
    private WebService<Brand> _webService;
    
    public BrandsViewModel(WebService<Brand> webService)
    {
        _webService = webService;
    }
    
    
    public async Task LoadBrandsAsymc()
    {
        Brands = await _webService.GetAllAsync();
    }
    public List<Brand>? Brands { get; private set; }
}