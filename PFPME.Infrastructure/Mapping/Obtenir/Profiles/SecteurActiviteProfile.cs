using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
{
    public class SecteurActiviteProfile : Profile
    {
        public SecteurActiviteProfile()
        {
            CreateMap<PFPmeSecteurActivt, SecteurActiviteModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.CodSecteur))
                .ForMember(dest => dest.Libelle, opt => opt.MapFrom(src => src.LibSecteur))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesSecteur))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ForMember(dest => dest.StatutNavigation, opt => opt.MapFrom(src => src.CodStatNavigation))
                .ForMember(dest => dest.Proprietaires, opt => opt.MapFrom(src => src.PFPmeProprits));

            CreateMap<SecteurActiviteModel, PFPmeSecteurActivt>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CodSecteur, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.LibSecteur, opt => opt.MapFrom(src => src.Libelle))
                .ForMember(dest => dest.DesSecteur, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.CodStat, opt => opt.MapFrom(src => src.Statut))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.CodStatNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.PFPmeProprits, opt => opt.Ignore());
        }
    }
}