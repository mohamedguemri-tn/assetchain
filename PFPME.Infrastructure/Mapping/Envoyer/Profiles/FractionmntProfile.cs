using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class FractionmntProfile : Profile
    {
        public FractionmntProfile()
        {
            CreateMap<PFPmeFractnmntToken, FractionnementTokenModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdToken, opt => opt.MapFrom(src => src.IdeToken))
                .ForMember(dest => dest.NbrUnite, opt => opt.MapFrom(src => src.NbrUnite))
                .ForMember(dest => dest.ValUnitaire, opt => opt.MapFrom(src => src.ValUnitr))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}