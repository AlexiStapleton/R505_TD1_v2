namespace ClientBlazorAPI.Models;

public class Brand
{
    public int IdBrand { get; set; }
    public string Name{ get; set; } = null!;
    public List<Product>? Products { get; set; }
}