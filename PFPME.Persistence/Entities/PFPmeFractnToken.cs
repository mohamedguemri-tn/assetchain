using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeFractnToken : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdeToken { get; set; }
        public int NumUnite { get; set; }
        public decimal ValUnitr { get; set; }
        public string BlkChnAdres { get; set; }
        public string? TransHash { get; set; }
        public string? DesFractn { get; set; }
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeToken IdeTokenNavigation { get; set; }
        public virtual PFPmeParmtStat CodStatNavigation { get; set; }
    }
}