using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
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
                .ReverseMap();
        }
    }
}