using AutoMapper;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;

namespace PFPME.Infrastructure.Mapping.Obtenir.Profiles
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
                .ForMember(dest => dest.ActifNavigation, opt => opt.MapFrom(src => src.IdePmeActifNavigation))
                .ForMember(dest => dest.TypeTransactionNavigation, opt => opt.MapFrom(src => src.TypeTransNavigation));

            CreateMap<TransactionActifModel, PFPmeTransActif>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IdePmeActif, opt => opt.MapFrom(src => src.IdActif))
                .ForMember(dest => dest.DahTrans, opt => opt.MapFrom(src => src.DahTransaction))
                .ForMember(dest => dest.NomPartConcr, opt => opt.MapFrom(src => src.NomConcerne))
                .ForMember(dest => dest.Montt, opt => opt.MapFrom(src => src.Montant))
                .ForMember(dest => dest.DesTrans, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.TypeTrans, opt => opt.MapFrom(src => src.TypeTransaction))
                .ForMember(dest => dest.DahCretn, opt => opt.MapFrom(src => src.DahCreation))
                .ForMember(dest => dest.UtilsCretn, opt => opt.MapFrom(src => src.UtilsCreation))
                .ForMember(dest => dest.DahModfc, opt => opt.MapFrom(src => src.DahModification))
                .ForMember(dest => dest.UtilsModfc, opt => opt.MapFrom(src => src.UtilsModification))
                .ForMember(dest => dest.IdePmeActifNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.TypeTransNavigation, opt => opt.Ignore());
        }
    }
}