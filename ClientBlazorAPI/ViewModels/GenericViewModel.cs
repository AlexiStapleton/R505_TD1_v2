using ClientBlazorAPI.Services;

namespace ClientBlazorAPI.ViewModels;

public abstract class GenericViewModel<TEntity>  where TEntity : class
{
    private readonly WebService<TEntity> _webService;
    
    protected GenericViewModel(WebService<TEntity> webService) 
    {
        _webService = webService;
    }
    
    public TEntity? CurrentEntity { get; protected set; }
    public List<TEntity>? Entities { get; protected set; }
    public bool IsLoading { get; protected set; }
    public string? ErrorMessage { get; protected set; }

    public virtual async Task LoadAllAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            Entities = await _webService.GetAllAsync();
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

    public virtual async Task GetByIdAsync(int id)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            CurrentEntity = await _webService.GetByIdAsync(id);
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

    public virtual async Task<bool> CreateAsync(TEntity entity)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            var createdEntity =  await _webService.AddAsync(entity);
            
            // Ajouter à la liste locale si elle existe
            if (Entities != null && createdEntity != null)
            {
                Entities.Add(createdEntity);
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

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            await _webService.UpdateAsync(entity);
            
            // Mettre à jour dans la liste locale si elle existe
            if (Entities != null)
            { 
                Entities[GetEntityId(entity)] = entity;
            }
            
            
            
            // Mettre à jour le produit actuel si c'est celui-ci
            if (GetEntityId(CurrentEntity) == GetEntityId(entity))
            {
                CurrentEntity = entity;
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

    public virtual async Task<bool> DeleteAsync(int id)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            await _webService.DeleteAsync(id);
            
            // Supprimer de la liste locale si elle existe
            if (Entities != null)
            {
                Entities.RemoveAll(p => GetEntityId(p) == id);
            }
            
            // Supprimer le produit actuel si c'est celui-ci
            if (CurrentEntity!= null || GetEntityId(CurrentEntity) == id)
            {
                CurrentEntity = null;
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
    
    protected virtual int GetEntityId(TEntity entity)
    {
        // Utilisation de la réflexion pour trouver une propriété Id
        var idProperty = typeof(TEntity).GetProperty("IdProduct") 
                         ?? typeof(TEntity).GetProperty("IdBrand")
                         ?? typeof(TEntity).GetProperty("IdTypeProduct")
                         ?? typeof(TEntity).GetProperty("Id");
        
        if (idProperty != null)
        {
            var value = idProperty.GetValue(entity);
            return value != null ? (int)value : 0;
        }
        
        throw new InvalidOperationException($"Impossible de trouver la propriété Id pour {typeof(TEntity).Name}");
    }
    
    public virtual void Reset()
    {
        CurrentEntity = null;
        Entities = null;
        ErrorMessage = null;
        IsLoading = false;
    }
}