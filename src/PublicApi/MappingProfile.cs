using AutoMapper;
using NEXStore.ApplicationCore.Entities;
using NEXStore.PublicApi.CatalogBrandEndpoints;
using NEXStore.PublicApi.CatalogItemEndpoints;
using NEXStore.PublicApi.CatalogTypeEndpoints;

namespace NEXStore.PublicApi;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CatalogItem, CatalogItemDto>();
        CreateMap<CatalogType, CatalogTypeDto>()
            .ForMember(dto => dto.Name, options => options.MapFrom(src => src.Type));
        CreateMap<CatalogBrand, CatalogBrandDto>()
            .ForMember(dto => dto.Name, options => options.MapFrom(src => src.Brand));
    }
}
