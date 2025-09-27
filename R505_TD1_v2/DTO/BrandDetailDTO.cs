using R505_TD1_v2.Models;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.DTO;

public class BrandDetailDTO : IHasName
{
    public int IdBrand { get; set; }
    public string? Name { get; set; }
    public int ProductCount { get; set; }
    public List<ProductDto>? Products { get; set; }
}