using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeParmtStat : Entite, IAuditableEntity
    {
        public string Id { get; set; }        
        public string ObjStat { get; set; }
        public string LibStat { get; set; }
        public string? DesStat { get; set; } = string.Empty;
        public int OrdreAffch { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
    }
}