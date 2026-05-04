using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.SmartContractNavigation, opt => opt.MapFrom(src => src.IdeSmartContractNavigation));

            CreateMap<StandardTokenModel, PFPmeContractStand>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeSmartContract, opt => opt.MapFrom(src => src.IdSmartContract))
                .ForMember(dest => dest.TokenStandard, opt => opt.MapFrom(src => src.Standard))
                .ForMember(dest => dest.DesStandard, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdeSmartContractNavigation, opt => opt.Ignore());
        }
    }
}