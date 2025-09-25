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
    public virtual ICollection<Product> Products { get; set; } = null!;
}