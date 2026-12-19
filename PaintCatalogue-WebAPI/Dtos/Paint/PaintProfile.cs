using AutoMapper;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintEntity = PaintCatalogue_WebAPI.DataModel.Entities.Paint;

namespace PaintCatalogue_WebAPI.Dtos.Paint;

public class PaintProfile : Profile
{
    public PaintProfile()
    {
        CreateMap<PaintCreateDto, PaintEntity>()
            .ForMember(dest => dest.PaintIngredients, opt => opt.Ignore());

        CreateMap<PaintIngredient, PaintIngredientOutputDto>()
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Pigment.Code))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Pigment.Name))
            .ForMember(dest => dest.IsNatural, opt => opt.MapFrom(src => src.Pigment.IsNatural));

        CreateMap<PaintEntity, PaintOutputDto>()
            .ForMember(dest => dest.FullTitle, opt => opt.MapFrom(src => 
                $"{src.ColorName} {src.Type} {src.Brand.Name} {src.Volume}ml"))
            .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.PaintIngredients
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.Pigment.Code)));
    }
}