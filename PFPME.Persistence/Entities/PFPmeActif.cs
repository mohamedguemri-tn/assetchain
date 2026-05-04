using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeActif : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdePme { get; set; }
        public int IdeGarnt { get; set; }
        public int IdeTypeActif { get; set; }
        public int? IdeSmartContract { get; set; }
        public string NomActif { get; set; }
        public string? DesActif { get; set; } = string.Empty;
        public DateTime? DatAcqis { get; set; }
        public int NbrUnite { get; set; }
        public decimal ValUnitr { get; set; }
        public string? Locls { get; set; } = string.Empty;
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeProprit IdePmeNavigation { get; set; }
        public virtual required PFPmeProprit IdeGarntNavigation { get; set; }
        public virtual required PFPmeTypeActif IdeTypeActifNavigation { get; set; }
        public virtual PFPmeParmtStat CodStatNavigation { get; set; }
        public virtual PFPmeSmartContract? IdeSmartContractNavigation { get; set; }

  
    }
}