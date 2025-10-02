using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.JSInterop;

namespace ClientBlazorAPI.ViewModels;

public class ProductsViewModel : GenericViewModel<Product>
{
    
    public ProductsViewModel(WebService<Product> webService) : base(webService)
    {
    }
    
    public Product? ProductGet => CurrentEntity;
    public List<Product>? Products => Entities;
    
    public async Task<List<Product>> GetProductsByBrandAsync(int brandId)
    {
        await LoadAllAsync();
        return Products?.Where(p => p.IdBrand == brandId).ToList() ?? new List<Product>();
    }

    // Méthode spécifique : rechercher des produits par type
    public async Task<List<Product>> GetProductsByTypeAsync(int typeId)
    {
        await LoadAllAsync();
        return Products?.Where(p => p.IdTypeProduct == typeId).ToList() ?? new List<Product>();
    }
    /*private readonly WebService<Product> _webService;
    
    public ProductsViewModel(WebService<Product> webService)
    {
        _webService = webService;
    }
    
    public Product? ProductGet { get; private set; }
    public List<Product>? Products { get; private set; }
    public bool IsLoading { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task GetProductsAsync(int id)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            ProductGet = await _webService.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement du produit : {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    public async Task LoadProductsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            Products = await _webService.GetAllAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement des produits : {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            await _webService.DeleteAsync(id);
            
            // Supprimer de la liste locale si elle existe
            if (Products != null)
            {
                Products.RemoveAll(p => p.IdProduct == id);
            }
            
            // Supprimer le produit actuel si c'est celui-ci
            if (ProductGet?.IdProduct == id)
            {
                ProductGet = null;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la suppression : {ex.Message}";
            return false;
        }
        finally
        {
            IsLoading = false;
        }
    }
    public async Task<bool> CreateProductAsync(Product product)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            var createdProduct =  await _webService.AddAsync(product);
            
            // Ajouter à la liste locale si elle existe
            if (Products != null && createdProduct != null)
            {
                Products.Add(createdProduct);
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

    public async Task<bool> UpdateProductAsync(Product product)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            await _webService.UpdateAsync(product);
            
            // Mettre à jour dans la liste locale si elle existe
            if (Products != null)
            {
                var index = Products.FindIndex(p => p.IdProduct == product.IdProduct);
                if (index >= 0)
                {
                    Products[index] = product;
                }
            }
            
            // Mettre à jour le produit actuel si c'est celui-ci
            if (ProductGet?.IdProduct == product.IdProduct)
            {
                ProductGet = product;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la mise à jour : {ex.Message}";
            return false;
        }
        finally
        {
            IsLoading = false;
        }
    }
    */

    
}