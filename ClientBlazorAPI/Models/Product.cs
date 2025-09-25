namespace ClientBlazorAPI.Models;

public class Product
{
    public int IdProduct { get; set; }
    public string Name { get; set; } = null!;
    public string DescriptionProduct { get; set; } = null!;
    public string NomPhoto { get; set; } = null!;
    public string UriPhoto { get; set; } = null!;
}