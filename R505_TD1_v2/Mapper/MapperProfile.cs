using AutoMapper;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Mapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        //Source => Destination
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<Product, ProductDetailDTO>().ReverseMap();
    }
    
}