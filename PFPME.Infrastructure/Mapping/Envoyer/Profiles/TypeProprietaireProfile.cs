using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class TypeProprietaireProfile : Profile
    {
        public TypeProprietaireProfile()
        {
            CreateMap<PFPmeTypeProprit, TypeProprietaireModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.CodProprit))
                .ForMember(dest => dest.Libelle, opt => opt.MapFrom(src => src.LibProprit))
                .ForMember(dest => dest.PeutGererActif, opt => opt.MapFrom(src => src.PeutGererActif))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesProprit))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.Institution, opt => opt.MapFrom(src => src.Institution))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}