using AutoMapper;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Mapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        // Product -> ProductDto
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.TypeProduct, 
                opt => opt.MapFrom(src => src.TypeProductNavigation != null ? src.TypeProductNavigation.Name : null))
            .ForMember(dest => dest.Brand, 
                opt => opt.MapFrom(src => src.BrandNavigation != null ? src.BrandNavigation.Name : null)).ReverseMap();

        // Product -> ProductDetailDTO
        CreateMap<Product, ProductDetailDTO>()
            .ForMember(dest => dest.TypeProduct, 
                opt => opt.MapFrom(src => src.TypeProductNavigation != null ? src.TypeProductNavigation.Name : null))
            .ForMember(dest => dest.Brand, 
                opt => opt.MapFrom(src => src.BrandNavigation != null ? src.BrandNavigation.Name : null))
            .ForMember(dest => dest.Namephoto, 
                opt => opt.MapFrom(src => src.NamePhoto))
            .ForMember(dest => dest.Uriphoto, 
                opt => opt.MapFrom(src => src.UriPhoto)).ReverseMap();

        // ProductDetailDTO -> Product
        CreateMap<ProductDetailDTO, Product>()
            .ForMember(dest => dest.NamePhoto, 
                opt => opt.MapFrom(src => src.Namephoto))
            .ForMember(dest => dest.UriPhoto, 
                opt => opt.MapFrom(src => src.Uriphoto))
            .ForMember(dest => dest.ReelStock, 
                opt => opt.MapFrom(src => src.ReelStock ?? 0))
            .ForMember(dest => dest.BrandNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.TypeProductNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.MinStock, opt => opt.Ignore())
            .ForMember(dest => dest.MaxStock, opt => opt.Ignore());

        // ProductDto -> Product (si besoin)
        CreateMap<ProductDto, Product>()
            .ForMember(dest => dest.BrandNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.TypeProductNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.MinStock, opt => opt.Ignore())
            .ForMember(dest => dest.MaxStock, opt => opt.Ignore())
            .ForMember(dest => dest.ReelStock, opt => opt.Ignore())
            .ForMember(dest => dest.IdTypeProduct, opt => opt.Ignore())
            .ForMember(dest => dest.IdBrand, opt => opt.Ignore());
        
        
        CreateMap<Brand, BrandDTO>().ReverseMap();
        CreateMap<Brand, BrandDetailDTO>()
            .ForMember(dest => dest.ProductCount,
                opt => opt.MapFrom(src => src.Products.Count))
            .ForMember(dest => dest.Products,
                opt => opt.MapFrom(src => src.Products)).ReverseMap();
        CreateMap<TypeProduct, TypeProductDto>().ReverseMap();
        CreateMap<TypeProduct, TypeProductDetailDto>()
            .ForMember(dest => dest.ProductsCount, 
                opt => opt.MapFrom(src => src.Products.Count))
            .ForMember(dest => dest.Products, 
                opt => opt.MapFrom(src => src.Products)).ReverseMap();
    }
    
}