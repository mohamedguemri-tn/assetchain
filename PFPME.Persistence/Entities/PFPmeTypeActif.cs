using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeTypeActif : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public string CodType { get; set; }
        public string LibType { get; set; }
        public string? DesType { get; set; } = string.Empty;
        public string ObjType { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual PFPmeParmtStat ObjTypeNavigation { get; set; }
    }
}