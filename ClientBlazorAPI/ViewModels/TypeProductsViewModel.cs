using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public class TypeProductsViewModel : GenericViewModel<TypeProduct>
{
    public TypeProductsViewModel(WebService<TypeProduct> webService) : base(webService){}
    
    public TypeProduct? TypeProductGet => CurrentEntity;
    public List<TypeProduct>? TypeProducts => Entities;
    /*private WebService<TypeProduct> _webService;
    
    public TypeProductsViewModel(WebService<TypeProduct> webService)
    {
        _webService = webService;
    }
    
    public List<TypeProduct>? TypeProducts { get; private set; }
    public async Task LoadsTypeProductsAsync()
    {
        TypeProducts = await _webService.GetAllAsync();
    }*/
}