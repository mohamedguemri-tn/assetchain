using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class SmartContractProfile : Profile
    {
        public SmartContractProfile()
        {
            CreateMap<PFPmeSmartContract, SmartContractModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdContractOrigin, opt => opt.MapFrom(src => src.IdeContractOrigin))
                .ForMember(dest => dest.AdresseContrat, opt => opt.MapFrom(src => src.ContractAdres))
                .ForMember(dest => dest.BlockchainNetwork, opt => opt.MapFrom(src => src.BlkChnNetwork))
                .ForMember(dest => dest.Endpoint, opt => opt.MapFrom(src => src.Endpoint))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesContract))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();

            CreateMap<PFPmeSmartContract, SmartContractTousModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdContractOrigin, opt => opt.MapFrom(src => src.IdeContractOrigin))
                .ForMember(dest => dest.AdresseContrat, opt => opt.MapFrom(src => src.ContractAdres))
                .ForMember(dest => dest.BlockchainNetwork, opt => opt.MapFrom(src => src.BlkChnNetwork))
                .ForMember(dest => dest.Endpoint, opt => opt.MapFrom(src => src.Endpoint))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesContract))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ForMember(dest => dest.Standards, opt => opt.MapFrom(src => src.PFPmeContractStands))
                .ForMember(dest => dest.Actifs, opt => opt.MapFrom(src => src.PFPmeActifs));

            CreateMap<SmartContractModel, PFPmeSmartContract>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdeContractOrigin, opt => opt.MapFrom(src => src.IdContractOrigin))
                .ForMember(dest => dest.ContractAdres, opt => opt.MapFrom(src => src.AdresseContrat))
                .ForMember(dest => dest.BlkChnNetwork, opt => opt.MapFrom(src => src.BlockchainNetwork))
                .ForMember(dest => dest.Endpoint, opt => opt.MapFrom(src => src.Endpoint))
                .ForMember(dest => dest.DesContract, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.PFPmeContractStands, opt => opt.Ignore())
                .ForMember(dest => dest.PFPmeActifs, opt => opt.Ignore());
        }
    }
}