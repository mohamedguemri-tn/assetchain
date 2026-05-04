using AutoMapper;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Envoyer.Profiles
{
    public class TransactActifProfile : Profile
    {
        public TransactActifProfile()
        {
            CreateMap<PFPmeTransActif, TransactionActifModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdActif, opt => opt.MapFrom(src => src.IdePmeActif))
                .ForMember(dest => dest.DahTransaction, opt => opt.MapFrom(src => src.DahTrans))
                .ForMember(dest => dest.NomConcerne, opt => opt.MapFrom(src => src.NomPartConcr))
                .ForMember(dest => dest.Montant, opt => opt.MapFrom(src => src.Montt))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DesTrans))
                .ForMember(dest => dest.TypeTransaction, opt => opt.MapFrom(src => src.TypeTrans))
                .ForMember(dest => dest.DahCreation, opt => opt.MapFrom(src => src.DahCretn))
                .ForMember(dest => dest.UtilsCreation, opt => opt.MapFrom(src => src.UtilsCretn))
                .ForMember(dest => dest.DahModification, opt => opt.MapFrom(src => src.DahModfc))
                .ForMember(dest => dest.UtilsModification, opt => opt.MapFrom(src => src.UtilsModfc))
                .ReverseMap();
        }
    }
}