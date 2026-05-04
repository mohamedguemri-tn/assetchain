using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
{
    public class TypeActifProfile : Profile
    {
        public TypeActifProfile()
        {
            CreateMap<PFPmeTypeActif, TypeActifModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.CodType))
                .ForMember(dest => dest.Libelle, opt => opt.MapFrom(src => src.LibType))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesType))
                .ForMember(dest => dest.ObjetGroup, opt => opt.MapFrom(src => src.ObjType))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ForMember(dest => dest.ObjetGroupNavigation, opt => opt.MapFrom(src => src.ObjTypeNavigation));

            CreateMap<TypeActifModel, PFPmeTypeActif>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CodType, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.LibType, opt => opt.MapFrom(src => src.Libelle))
                .ForMember(dest => dest.DesType, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ObjType, opt => opt.MapFrom(src => src.ObjetGroup))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.ObjTypeNavigation, opt => opt.Ignore());
        }
    }
}