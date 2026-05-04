using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class FractionTokenModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Token")]
        [Required(ErrorMessage = "Le champ « Token » est obligatoire.")]
        public int IdToken { get; set; }

        [DisplayName("Numéro de fractions")]
        [Required(ErrorMessage = "Le champ « Numéro de fractions » est obligatoire.")]
        public int NumUnite { get; set; }

        [DisplayName("Valeur unitaire")]
        [Required(ErrorMessage = "Le champ « Valeur unitaire » est obligatoire.")]
        public decimal ValUnitaire { get; set; }

        [DisplayName("Adresse")]
        [Required(ErrorMessage = "Le champ « Adresse » est obligatoire.")]
        public required string AdresseBlockchain { get; set; }

        [DisplayName("Hash de la transaction")]
        public string? TransactionHash { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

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

        public virtual required TokenModel TokenNavigation { get; set; }
        public virtual required StatutModel StatutNavigation { get; set; }
    }
}