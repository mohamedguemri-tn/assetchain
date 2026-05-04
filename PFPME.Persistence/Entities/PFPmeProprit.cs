using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeProprit : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public string NomAbreg { get; set; }
        public string NomCompl { get; set; }
        public string NumFiscal { get; set; }
        public bool? PeutGererToken { get; set; }
        public int IdeTypeProprit { get; set; }
        public int IdeSecteurActivt { get; set; }
        public string? Adres { get; set; }
        public string? Ville { get; set; }
        public string? Pays { get; set; }
        public string? NomContact { get; set; }
        public string? Email { get; set; }
        public string? Site { get; set; }
        public string? Tel { get; set; }
        public DateTime? DatFondn { get; set; }
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string UtilsModfc { get; set; }
        public bool isApproved { get; set; } = false;

        public ICollection<PFPMEJustificatif> Justificatifs { get; set; } = new List<PFPMEJustificatif>();


        public virtual required PFPmeTypeProprit IdeTypePropritNavigation { get; set; }
        public virtual required PFPmeSecteurActivt IdeSecteurActivtNavigation { get; set; }
        public virtual PFPmeParmtStat? CodStatNavigation { get; set; }

        public ICollection<PFPmeActif>? PFPmeActifs { get; set; } = new List<PFPmeActif>();
        public ICollection<PFPmeActif>? PFPmeGarantActifs { get; set; } = new List<PFPmeActif>();

        // Ajout de la collection de Users pour la navigation inverse
        public virtual ICollection<PFPmeUser> Users { get; set; } = new List<PFPmeUser>();

    }
}