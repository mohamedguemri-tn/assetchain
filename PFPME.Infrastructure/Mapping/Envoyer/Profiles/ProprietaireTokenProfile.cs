using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class ProprietaireTokenProfile : Profile
    {
        public ProprietaireTokenProfile()
        {
            CreateMap<PFPmePropritToken, ProprietaireTokenModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdProprietaire, opt => opt.MapFrom(src => src.IdeProprit))
                .ForMember(dest => dest.IdToken, opt => opt.MapFrom(src => src.IdeToken))
                .ForMember(dest => dest.IdFractionToken, opt => opt.MapFrom(src => src.IdeFractnToken))
                .ForMember(dest => dest.PourcentageDetenu, opt => opt.MapFrom(src => src.PourctDetenu))
                .ForMember(dest => dest.DahAttribution, opt => opt.MapFrom(src => src.DahAttrib))
                .ForMember(dest => dest.Montant, opt => opt.MapFrom(src => src.Montt))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}