namespace ClientBlazorAPI.Models;

public class Product
{
    public int IdProduct { get; set; }
    public string? Name { get; set; }
    public string? TypeProduct { get; set; }
    public int? IdTypeProduct { get; set; }
    public string? Brand { get; set; }
    public int? IdBrand { get; set; }
    public string? DescriptionProduct { get; set; }
    public string? NamePhoto { get; set; }
    public string? UriPhoto { get; set; }
    public int? ReelStock { get; set; }
}