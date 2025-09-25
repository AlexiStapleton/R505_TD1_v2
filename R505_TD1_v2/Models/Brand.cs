using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Models;

[Table("brands")]
public class Brand : IHasName
{
    [Key]
    [Column("id_brand")]
    public int IdBrand { get; set; }
    
    [Column("name_brand")]
    public string Name { get; set; } =  null!;
    
    [InverseProperty(nameof(Product.BrandNavigation))]
    public virtual ICollection<Product> Products { get; set; } = null!;
}