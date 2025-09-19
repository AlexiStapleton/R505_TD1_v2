namespace R505_TD1_v2.DTO;

public class ProductDetailDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public string? Namephoto { get; set; }
    public string? Uriphoto { get; set; }
    public int? Stock { get; set; }
    public bool InSupply { get; set; } // EnReappro sur le td
}