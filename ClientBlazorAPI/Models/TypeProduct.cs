namespace ClientBlazorAPI.Models;

public class TypeProduct
{
    public int IdTypeProduct { get; set; }
    public string Name { get; set; } = null!;
    public List<Product>? Products { get; set; }
}