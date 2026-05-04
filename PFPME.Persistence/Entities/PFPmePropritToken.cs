using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmePropritToken : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdeProprit { get; set; }
        public int? IdeToken { get; set; }
        public int? IdeFractnToken { get; set; }
        public decimal PourctDetenu { get; set; }
        public DateTime DahAttrib { get; set; }
        public decimal Montt { get; set; }
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; }
        public virtual required PFPmeProprit IdePropritNavigation { get; set; }
        public virtual PFPmeToken? IdeTokenNavigation { get; set; }
        public virtual PFPmeFractnToken? IdeFractnTokenNavigation { get; set; }
        public virtual PFPmeParmtStat CodStatNavigation { get; set; }
    }
}