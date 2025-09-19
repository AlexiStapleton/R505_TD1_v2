using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Mapper;

public interface IMapper
{
    public Product? FromDTO(ProductDTO productdto);
    public ProductDTO? FromEntity(Product product);
}