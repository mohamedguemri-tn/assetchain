using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeContractStand : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdeSmartContract { get; set; }
        public string TokenStandard { get; set; }
        public string? DesStandard { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeSmartContract IdeSmartContractNavigation { get; set; }
    }
}