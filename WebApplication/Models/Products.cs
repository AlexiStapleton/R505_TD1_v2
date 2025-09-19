namespace WebApplication.Models;

public class Products
{
    public int IdProduct { get; set; }

    public string NameProduct { get; set; } = null!;
    
    public string DescriptionProduct { get; set; } = null!;

    public string NamePhoto { get; set; } = null!;
    
    public string UriPhoto { get; set; } = null!;
    
}