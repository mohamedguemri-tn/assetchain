using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeSecteurActivt : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public string CodSecteur { get; set; }
        public string LibSecteur { get; set; }
        public string? DesSecteur { get; set; } = string.Empty;
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual PFPmeParmtStat CodStatNavigation { get; set; }

        public ICollection<PFPmeProprit>? PFPmeProprits { get; set; } = new List<PFPmeProprit>();
    }
}