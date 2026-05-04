using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.Proprietaires, opt => opt.MapFrom(src => src.PFPmeProprits));

            CreateMap<TypeProprietaireModel, PFPmeTypeProprit>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CodProprit, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.LibProprit, opt => opt.MapFrom(src => src.Libelle))
                .ForMember(dest => dest.PeutGererActif, opt => opt.MapFrom(src => src.PeutGererActif))
                .ForMember(dest => dest.DesProprit, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.Institution, opt => opt.MapFrom(src => src.Institution))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.PFPmeProprits, opt => opt.Ignore());
        }
    }
}