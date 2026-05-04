using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeTypeProprit : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public string CodProprit { get; set; }
        public string LibProprit { get; set; }
        public bool? PeutGererActif { get; set; }
        public string? DesProprit { get; set; } = string.Empty;
        public Boolean? Institution { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;

        public ICollection<PFPmeProprit>? PFPmeProprits { get; set; } = new List<PFPmeProprit>();
    }
}