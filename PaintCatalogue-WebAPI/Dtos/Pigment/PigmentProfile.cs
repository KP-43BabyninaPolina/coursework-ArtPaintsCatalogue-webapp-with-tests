using AutoMapper;
using PigmentEntity = PaintCatalogue_WebAPI.DataModel.Entities.Pigment;

namespace PaintCatalogue_WebAPI.Dtos.Pigment;

public class PigmentProfile : Profile
{
    public PigmentProfile()
    {
        CreateMap<PigmentCreateDto, PigmentEntity>();

        CreateMap<PigmentEntity, PigmentOutputDto>();
    }
}