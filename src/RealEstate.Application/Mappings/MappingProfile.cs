using AutoMapper;
using RealEstate.Application.Dtos;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<OwnerDto, Owner>().ReverseMap();
        CreateMap<PropertyDto, Property>().ReverseMap();
        CreateMap<PropertyImageDto, PropertyImage>().ReverseMap();
        CreateMap<PropertyTraceDto, PropertyTrace>().ReverseMap();
    }
}