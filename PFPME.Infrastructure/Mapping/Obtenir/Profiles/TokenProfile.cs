using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
{
    public class TokenProfile : Profile
    {
        public TokenProfile()
        {
            CreateMap<PFPmeToken, TokenModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdSmartContract, opt => opt.MapFrom(src => src.IdeSmartContract))
                .ForMember(dest => dest.ValPourctActif, opt => opt.MapFrom(src => src.ValPourctActif))
                .ForMember(dest => dest.ValToken, opt => opt.MapFrom(src => src.ValToken))
                .ForMember(dest => dest.UriToken, opt => opt.MapFrom(src => src.TokenUri))
                .ForMember(dest => dest.AdresseBlockchain, opt => opt.MapFrom(src => src.BlkChnAdres))
                .ForMember(dest => dest.Statut, opt => opt.MapFrom(src => src.CodStat))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ForMember(dest => dest.SmartContractNavigation, opt => opt.MapFrom(src => src.IdeSmartContractNavigation))
                .ForMember(dest => dest.StatutNavigation, opt => opt.MapFrom(src => src.CodStatNavigation))
                .ForMember(dest => dest.Fractions, opt => opt.MapFrom(src => src.PFPmeFractnTokens));

            CreateMap<TokenModel, PFPmeToken>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeSmartContract, opt => opt.MapFrom(src => src.IdSmartContract))
                .ForMember(dest => dest.ValPourctActif, opt => opt.MapFrom(src => src.ValPourctActif))
                .ForMember(dest => dest.ValToken, opt => opt.MapFrom(src => src.ValToken))
                .ForMember(dest => dest.TokenUri, opt => opt.MapFrom(src => src.UriToken))
                .ForMember(dest => dest.BlkChnAdres, opt => opt.MapFrom(src => src.AdresseBlockchain))
                .ForMember(dest => dest.CodStat, opt => opt.MapFrom(src => src.Statut))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdeSmartContractNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CodStatNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.PFPmeFractnTokens, opt => opt.Ignore());
        }
    }
}