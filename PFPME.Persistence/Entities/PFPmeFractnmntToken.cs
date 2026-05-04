using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeFractnmntToken : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdeToken { get; set; }
        public int NbrUnite { get; set; }
        public decimal ValUnitr { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeToken IdeTokenNavigation { get; set; }
    }
}