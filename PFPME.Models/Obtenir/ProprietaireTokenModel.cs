using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class ProprietaireTokenModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Propriétaire")]
        [Required(ErrorMessage = "Le champ « Propriétaire » est obligatoire.")]
        public int IdProprietaire { get; set; }

        [DisplayName("Token")]
        public int? IdToken { get; set; }

        [DisplayName("Fraction")]
        public int? IdFractionToken { get; set; }

        [DisplayName("% de possession")]
        [Required(ErrorMessage = "Le champ « % de possession » est obligatoire.")]
        public decimal PourcentageDetenu { get; set; }

        [DisplayName("Date attribution")]
        public DateTime DahAttribution { get; set; }

        [DisplayName("Montant")]
        public decimal Montant { get; set; }

        [DisplayName("Statut")]
        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }
        public string LibelleStatut => StatutNavigation.Libelle;

        public virtual required ProprietaireModel ProprietaireNavigation { get; set; }
        public virtual TokenModel? TokenNavigation { get; set; }
        public virtual FractionTokenModel? FractionTokenNavigation { get; set; }
        public virtual required StatutModel StatutNavigation { get; set; }
    }
}