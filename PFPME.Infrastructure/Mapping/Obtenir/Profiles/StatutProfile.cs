using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
{
    public class StatutProfile : Profile
    {
        public StatutProfile()
        {
            CreateMap<PFPmeParmtStat, StatutModel>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ObjetGroup, opt => opt.MapFrom(src => src.ObjStat))
                .ForMember(dest => dest.Libelle, opt => opt.MapFrom(src => src.LibStat))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesStat))
                .ForMember(dest => dest.OrdreAffichage, opt => opt.MapFrom(src => src.OrdreAffch))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}