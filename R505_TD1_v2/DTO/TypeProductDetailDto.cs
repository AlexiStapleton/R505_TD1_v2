namespace R505_TD1_v2.DTO;

public class TypeProductDetailDto
{
    public int IdTypeProduct { get; set; }
    public string? Name { get; set; }
    public int ProductsCount { get; set; }
    public List<ProductDto>? Products { get; set; }
}