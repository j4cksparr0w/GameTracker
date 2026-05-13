using AutoMapper;
using GameTracker.Business.Dtos;
using GameTracker.Data.Entities;

namespace GameTracker.Business.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Game, GameDto>()
            .ForMember(d => d.GameTypeName, o => o.MapFrom(s => s.GameType.Name));

        CreateMap<Game, GameUpsertDto>();

        CreateMap<GameUpsertDto, Game>()
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<GameType, GameTypeDto>();
    }
}