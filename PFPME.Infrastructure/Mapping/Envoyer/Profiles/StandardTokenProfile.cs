using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class StandardTokenProfile : Profile
    {
        public StandardTokenProfile()
        {
            CreateMap<PFPmeContractStand, StandardTokenModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdSmartContract, opt => opt.MapFrom(src => src.IdeSmartContract))
                .ForMember(dest => dest.Standard, opt => opt.MapFrom(src => src.TokenStandard))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesStandard))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}