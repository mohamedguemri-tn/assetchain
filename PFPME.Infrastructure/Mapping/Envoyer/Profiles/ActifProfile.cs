using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class ActifProfile : Profile
    {
        public ActifProfile()
        {
            CreateMap<PFPmeActif, ActifModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdPme, opt => opt.MapFrom(src => src.IdePme))
                .ForMember(dest => dest.IdGarant, opt => opt.MapFrom(src => src.IdeGarnt))
                .ForMember(dest => dest.IdType, opt => opt.MapFrom(src => src.IdeTypeActif))
                .ForMember(dest => dest.IdSmartContract, opt => opt.MapFrom(src => src.IdeSmartContract))
                .ForMember(dest => dest.Nom, opt => opt.MapFrom(src => src.NomActif))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesActif))
                .ForMember(dest => dest.DatAcquisition, opt => opt.MapFrom(src => src.DatAcqis))
                .ForMember(dest => dest.NbrUnite, opt => opt.MapFrom(src => src.NbrUnite))
                .ForMember(dest => dest.ValUnitaire, opt => opt.MapFrom(src => src.ValUnitr))
                .ForMember(dest => dest.Localisation, opt => opt.MapFrom(src => src.Locls))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}