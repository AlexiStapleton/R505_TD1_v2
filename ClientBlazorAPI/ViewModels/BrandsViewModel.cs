using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public class BrandsViewModel : GenericViewModel<Brand>
{
    public BrandsViewModel(WebService<Brand> webService) : base(webService){}
    
    public Brand? BrandGet => CurrentEntity;
    public List<Brand>? Brands => Entities;
    /*private WebService<Brand> _webService;
    
    public List<Brand>? Brands { get; private set; }
    public Brand? BrandGet { get; private set; }
    public bool IsLoading { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    public BrandsViewModel(WebService<Brand> webService)
    {
        _webService = webService;
    }

    public async Task GetBrandAsync(int id)
    {
        BrandGet = await _webService.GetByIdAsync(id);
    }
    public async Task LoadBrandsAsync()
    {
        Brands = await _webService.GetAllAsync();
    }
    
    public async Task<bool> AddBrandAsync(Brand brand)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            var createdProduct =  await _webService.AddAsync(brand);
            
            // Ajouter à la liste locale si elle existe
            if (Brands != null && createdProduct != null)
            {
                Brands.Add(createdProduct);
            }
            
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la création : {ex.Message}";
            return false;
        }
        finally
        {
            IsLoading = false;
        }
    }
    */
    
    
}