using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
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
                .ReverseMap();
        }
    }
}