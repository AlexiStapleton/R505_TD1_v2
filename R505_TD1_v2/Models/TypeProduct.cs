using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace R505_TD1_v2.Models;

[Table("type_product")]
public class TypeProduct
{
    [Key]
    [Column("id_type_product")]
    public int TypeProductId { get; set; }
    
    [Column("name_type_product")]
    public string NameTypeProduct { get; set; } = null!;
    
    [InverseProperty(nameof(Product.TypeProductNavigation))]
    public virtual ICollection<TypeProduct> Products { get; set; } = null!;
}