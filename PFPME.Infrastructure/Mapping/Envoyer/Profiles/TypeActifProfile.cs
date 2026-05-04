using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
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
                .ReverseMap();
        }
    }
}