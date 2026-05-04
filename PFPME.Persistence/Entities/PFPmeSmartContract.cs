using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeSmartContract : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int? IdeContractOrigin { get; set; }
        public string ContractAdres { get; set; }
        public string BlkChnNetwork { get; set; }
        public string Endpoint { get; set; }
        public string? DesContract { get; set; } = string.Empty;
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;

        /// Navigation property pour le contrat origin
        public PFPmeSmartContract? IdeContractOriginNavigation { get; set; }

        /// Navigation property pour le contrat lié
        public PFPmeSmartContract? IdeContractLieNavigation { get; set; }

        public ICollection<PFPmeContractStand> PFPmeContractStands { get; set; } = new List<PFPmeContractStand>();
        public ICollection<PFPmeActif> PFPmeActifs { get; set; } = new List<PFPmeActif>();
    }
}