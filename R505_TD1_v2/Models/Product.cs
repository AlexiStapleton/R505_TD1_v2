using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Models;

[Table("products")]
public class Product : IHasName
{
    [Key]
    [Column("id_product")]
    public int IdProduct { get; set; }

    [Column("name_product")] 
    public string Name { get; set; } = null!;
    
    [Column("description_product")]
    public string DescriptionProduct { get; set; } = null!;

    [Column("name_photo")] public string NamePhoto { get; set; } = null!;
    
    [Column("uri_photo")] public string UriPhoto { get; set; } = null!;
    
    [Column("id_type_product")]
    public int? IdTypeProduct { get; set; }
    
    [Column("id_brand")]
    public int? IdBrand { get; set; }
    
    [Column("reel_stock")]
    public int ReelStock { get; set; }
    
    [Column("min_stock")]
    public int MinStock { get; set; }
    
    [Column("max_stock")]
    public int MaxStock { get; set; }
    
    [ForeignKey(nameof(IdBrand))]
    [InverseProperty(nameof(Brand.Products))]
    public virtual Brand? BrandNavigation { get; set; }
    
    [ForeignKey(nameof(IdTypeProduct))]
    [InverseProperty(nameof(TypeProduct.Products))]
    public virtual TypeProduct? TypeProductNavigation { get; set; }

    protected bool Equals(Product other)
    {
        return Name == other.Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Product)obj);
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}

