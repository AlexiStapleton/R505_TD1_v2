using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.DTO;

public class ProductDetailDTO : IHasName
{
    public int IdProduct { get; set; }
    public string? Name { get; set; }
    public string? TypeProduct { get; set; }
    public int? IdTypeProduct { get; set; }
    public string? Brand { get; set; }
    public int? IdBrand { get; set; }
    public string? DescriptionProduct { get; set; }
    public string? Namephoto { get; set; }
    public string? Uriphoto { get; set; }
    public int? ReelStock { get; set; }
    //public bool InSupply { get; set; } // EnReappro sur le td
}