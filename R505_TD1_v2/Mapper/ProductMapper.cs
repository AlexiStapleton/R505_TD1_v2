using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Mapper;

public class ProductMapper : IMapper<Product, ProductDTO>
{
    public Product? FromDTO(ProductDTO productdto)
    {
        return new Product()
        {
            IdProduct = productdto.Id,
            NameProduct = productdto.Name,
            BrandNavigation = new Brand() {NameBrand = productdto.Brand},
            TypeProductNavigation = new TypeProduct() {NameTypeProduct = productdto.Name},
        };
    }

    public ProductDTO FromEntity(Product product)
    {
        return new ProductDTO()
        {
            Id = product.IdProduct,
            Name = product.NameProduct,
            Type = product.TypeProductNavigation.NameTypeProduct,
            Brand = product.BrandNavigation.NameBrand

        };
    }
}