using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.PmeNavigation, opt => opt.MapFrom(src => src.IdePmeNavigation))
                .ForMember(dest => dest.GarantNavigation, opt => opt.MapFrom(src => src.IdeGarntNavigation))
                .ForMember(dest => dest.TypeNavigation, opt => opt.MapFrom(src => src.IdeTypeActifNavigation))
                .ForMember(dest => dest.StatutNavigation, opt => opt.MapFrom(src => src.CodStatNavigation))
                .ForMember(dest => dest.SmartContractNavigation, opt => opt.MapFrom(src => src.IdeSmartContractNavigation));

            CreateMap<ActifModel, PFPmeActif>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdePme, opt => opt.MapFrom(src => src.IdPme))
                .ForMember(dest => dest.IdeGarnt, opt => opt.MapFrom(src => src.IdGarant))
                .ForMember(dest => dest.IdeTypeActif, opt => opt.MapFrom(src => src.IdType))
                .ForMember(dest => dest.IdeSmartContract, opt => opt.MapFrom(src => src.IdSmartContract))
                .ForMember(dest => dest.NomActif, opt => opt.MapFrom(src => src.Nom))
                .ForMember(dest => dest.DesActif, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DatAcqis, opt => opt.MapFrom(src => src.DatAcquisition))
                .ForMember(dest => dest.NbrUnite, opt => opt.MapFrom(src => src.NbrUnite))
                .ForMember(dest => dest.ValUnitr, opt => opt.MapFrom(src => src.ValUnitaire))
                .ForMember(dest => dest.Locls, opt => opt.MapFrom(src => src.Localisation))
                .ForMember(dest => dest.CodStat, opt => opt.MapFrom(src => src.Statut))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdePmeNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdeGarntNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdeTypeActifNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CodStatNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdeSmartContractNavigation, opt => opt.Ignore());
        }
    }
}