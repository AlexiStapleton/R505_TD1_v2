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
        CreateMap<Brand, BrandDTO>().ReverseMap();
        CreateMap<Brand, BrandDetailDTO>()
            .ForMember(dest => 
                dest.ProductCount, opt => 
                opt.MapFrom(src => 
                    src.Products!.Count)).
            ReverseMap();
    }
    
}