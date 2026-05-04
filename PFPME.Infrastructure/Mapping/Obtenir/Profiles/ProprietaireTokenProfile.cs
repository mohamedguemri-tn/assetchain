using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.ProprietaireNavigation, opt => opt.MapFrom(src => src.IdePropritNavigation))
                .ForMember(dest => dest.TokenNavigation, opt => opt.MapFrom(src => src.IdeTokenNavigation))
                .ForMember(dest => dest.FractionTokenNavigation, opt => opt.MapFrom(src => src.IdeFractnTokenNavigation))
                .ForMember(dest => dest.StatutNavigation, opt => opt.MapFrom(src => src.CodStatNavigation));

            CreateMap<ProprietaireTokenModel, PFPmePropritToken>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeProprit, opt => opt.MapFrom(src => src.IdProprietaire))
                .ForMember(dest => dest.IdeToken, opt => opt.MapFrom(src => src.IdToken))
                .ForMember(dest => dest.IdeFractnToken, opt => opt.MapFrom(src => src.IdFractionToken))
                .ForMember(dest => dest.PourctDetenu, opt => opt.MapFrom(src => src.PourcentageDetenu))
                .ForMember(dest => dest.DahAttrib, opt => opt.MapFrom(src => src.DahAttribution))
                .ForMember(dest => dest.Montt, opt => opt.MapFrom(src => src.Montant))
                .ForMember(dest => dest.CodStat, opt => opt.MapFrom(src => src.Statut))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdePropritNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdeTokenNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdeFractnTokenNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CodStatNavigation, opt => opt.Ignore());
        }
    }
}