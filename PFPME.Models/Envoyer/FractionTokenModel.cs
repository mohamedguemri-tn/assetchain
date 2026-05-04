using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class FractionTokenModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Token » est obligatoire.")]
        public int IdToken { get; set; }

        [Required(ErrorMessage = "Le champ « Numéro de fractions » est obligatoire.")]
        public int NumUnite { get; set; }

        [Required(ErrorMessage = "Le champ « Valeur unitaire » est obligatoire.")]
        public decimal ValUnitaire { get; set; }

        [Required(ErrorMessage = "Le champ « Adresse » est obligatoire.")]
        public required string AdresseBlockchain { get; set; }

        public string? TransactionHash { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}