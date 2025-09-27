using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.DTO;

public class BrandDTO : IHasName
{
    public int IdBrand { get; set; }
    public string? Name { get; set; }
}
