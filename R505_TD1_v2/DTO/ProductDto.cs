using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.DTO;

public class ProductDto : IHasName
{
    public int IdProduct { get; set; }
    public string? Name { get; set; }
    public string? DescriptionProduct { get; set; }
    public string? NamePhoto { get; set; }
    public string? UriPhoto { get; set; }
    public string? TypeProduct { get; set; }
    public string? Brand { get; set; }
}