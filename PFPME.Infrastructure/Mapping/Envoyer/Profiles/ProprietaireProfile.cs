using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class ProprietaireProfile : Profile
    {
        public ProprietaireProfile()
        {
            CreateMap<PFPmeProprit, ProprietaireModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.NomAbreger, opt => opt.MapFrom(src => src.NomAbreg))
                .ForMember(dest => dest.NomComplet, opt => opt.MapFrom(src => src.NomCompl))
                .ForMember(dest => dest.NumFiscal, opt => opt.MapFrom(src => src.NumFiscal))
                .ForMember(dest => dest.PeutGererToken, opt => opt.MapFrom(src => src.PeutGererToken))
                .ForMember(dest => dest.IdTypeProprietaire, opt => opt.MapFrom(src => src.IdeTypeProprit))
                .ForMember(dest => dest.IdSecteurActivite, opt => opt.MapFrom(src => src.IdeSecteurActivt))
                .ForMember(dest => dest.Adresse, opt => opt.MapFrom(src => src.Adres))
                .ForMember(dest => dest.Ville, opt => opt.MapFrom(src => src.Ville))
                .ForMember(dest => dest.Pays, opt => opt.MapFrom(src => src.Pays))
                .ForMember(dest => dest.NomContact, opt => opt.MapFrom(src => src.NomContact))
                .ForMember(dest => dest.Courriel, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Tel))
                .ForMember(dest => dest.DatFondation, opt => opt.MapFrom(src => src.DatFondn))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}