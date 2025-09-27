using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Models;

[Table("type_product")]
public class TypeProduct  : IHasName
{
    [Key]
    [Column("id_type_product")]
    public int IdTypeProduct { get; set; }
    
    [Column("name_type_product")]
    public string Name { get; set; } = null!;
    
    [InverseProperty(nameof(Product.TypeProductNavigation))]
    public virtual ICollection<Product>? Products { get; set; }

    protected bool Equals(TypeProduct other)
    {
        return Name == other.Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TypeProduct)obj);
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}