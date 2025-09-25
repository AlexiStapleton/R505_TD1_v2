using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.DTO;

public class ProductDTO : IHasName
{
    public int IdProduct { get; set; }
    public string? Name { get; set; }
    public string? TypeProductNavigation { get; set; }
    public string? BrandNavigation { get; set; }
}