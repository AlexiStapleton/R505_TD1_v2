namespace R505_TD1_v2.DTO;

public class ProductDetailDTO
{
    public int IdProduct { get; set; }
    public string? NameProduct { get; set; }
    public string? TypeProductNavigation { get; set; }
    public string? BrandNavigation { get; set; }
    public string? DescriptionProduct { get; set; }
    public string? Namephoto { get; set; }
    public string? Uriphoto { get; set; }
    public int? ReelStock { get; set; }
    //public bool InSupply { get; set; } // EnReappro sur le td
}