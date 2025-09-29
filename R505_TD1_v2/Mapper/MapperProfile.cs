using AutoMapper;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Mapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        //Source => Destination
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Brand, 
                opt => opt.MapFrom(src => src.BrandNavigation != null ? src.BrandNavigation.Name : null))
            .ForMember(dest => dest.TypeProduct, 
                opt => opt.MapFrom(src => src.TypeProductNavigation != null ? src.TypeProductNavigation.Name : null)).ReverseMap();
        CreateMap<Product, ProductDetailDTO>().ReverseMap();
        CreateMap<Brand, BrandDTO>().ReverseMap();
        CreateMap<Brand, BrandDetailDTO>()
            .ForMember(dest =>
                dest.ProductCount, opt =>
                opt.MapFrom(src =>
                    src.Products!.Count));
        CreateMap<TypeProduct, TypeProductDto>().ReverseMap();
        CreateMap<TypeProduct, TypeProductDetailDto>()
            .ForMember(dest => dest.ProductsCount, 
                opt => opt.MapFrom(src => src.Products.Count))
            .ForMember(dest => dest.Products, 
                opt => opt.MapFrom(src => src.Products));
    }
    
}