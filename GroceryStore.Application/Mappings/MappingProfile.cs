using AutoMapper;
using GroceryStore.Application.DTOs;
using GroceryStore.Domain.Entities;

namespace GroceryStore.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>().ReverseMap();
        
        CreateMap<Grocery, GroceryDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            
        CreateMap<CreateGroceryDto, Grocery>();
        CreateMap<UpdateGroceryDto, Grocery>();
    }
}
