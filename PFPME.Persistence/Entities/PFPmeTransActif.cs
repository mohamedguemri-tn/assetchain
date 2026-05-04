using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeTransActif : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdePmeActif { get; set; }
        public DateTime DahTrans { get; set; }
        public string? NomPartConcr { get; set; }
        public decimal Montt { get; set; }
        public string? DesTrans { get; set; } = string.Empty;
        public string TypeTrans { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeActif IdePmeActifNavigation { get; set; }
        public virtual PFPmeParmtStat TypeTransNavigation { get; set; }
    }
}