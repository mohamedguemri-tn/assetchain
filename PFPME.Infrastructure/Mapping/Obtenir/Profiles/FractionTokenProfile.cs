using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
{
    public class FractionTokenProfile : Profile
    {
        public FractionTokenProfile()
        {
            CreateMap<PFPmeFractnToken, FractionTokenModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdToken, opt => opt.MapFrom(src => src.IdeToken))
                .ForMember(dest => dest.NumUnite, opt => opt.MapFrom(src => src.NumUnite))
                .ForMember(dest => dest.ValUnitaire, opt => opt.MapFrom(src => src.ValUnitr))
                .ForMember(dest => dest.AdresseBlockchain, opt => opt.MapFrom(src => src.BlkChnAdres))
                .ForMember(dest => dest.TransactionHash, opt => opt.MapFrom(src => src.TransHash))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesFractn))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ForMember(dest => dest.TokenNavigation, opt => opt.MapFrom(src => src.IdeTokenNavigation))
                .ForMember(dest => dest.StatutNavigation, opt => opt.MapFrom(src => src.CodStatNavigation));

            CreateMap<FractionTokenModel, PFPmeFractnToken>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeToken, opt => opt.MapFrom(src => src.IdToken))
                .ForMember(dest => dest.NumUnite, opt => opt.MapFrom(src => src.NumUnite))
                .ForMember(dest => dest.ValUnitr, opt => opt.MapFrom(src => src.ValUnitaire))
                .ForMember(dest => dest.BlkChnAdres, opt => opt.MapFrom(src => src.AdresseBlockchain))
                .ForMember(dest => dest.TransHash, opt => opt.MapFrom(src => src.TransactionHash))
                .ForMember(dest => dest.DesFractn, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.CodStat, opt => opt.MapFrom(src => src.Statut))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdeTokenNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CodStatNavigation, opt => opt.Ignore());
        }
    }
}