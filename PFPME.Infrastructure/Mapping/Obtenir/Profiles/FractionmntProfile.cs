using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.TokenNavigation, opt => opt.MapFrom(src => src.IdeTokenNavigation));

            CreateMap<FractionnementTokenModel, PFPmeFractnmntToken>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeToken, opt => opt.MapFrom(src => src.IdToken))
                .ForMember(dest => dest.NbrUnite, opt => opt.MapFrom(src => src.NbrUnite))
                .ForMember(dest => dest.ValUnitr, opt => opt.MapFrom(src => src.ValUnitaire))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdeTokenNavigation, opt => opt.Ignore());
        }
    }
}