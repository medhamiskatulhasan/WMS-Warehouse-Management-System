using AbcWmsApi.DTOs;
using AbcWmsApi.Model;
using AutoMapper;

namespace AbcWmsApi.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<WarehouseItem, WarehouseItemDto>().ReverseMap();
    }
}
