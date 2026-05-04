using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class ParmtBlkChnProfile : Profile
    {
        public ParmtBlkChnProfile()
        {
            CreateMap<PFPmeParmtBlkChn, ParmBlockchainModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ObjetGroup, opt => opt.MapFrom(src => src.ObjGroup))
                .ForMember(dest => dest.Cle, opt => opt.MapFrom(src => src.ParamKey))
                .ForMember(dest => dest.Valeur, opt => opt.MapFrom(src => src.ParamValue))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesParam))
                .ReverseMap();
        }
    }
}