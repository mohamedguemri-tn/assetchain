using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class TransactionActifModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Actif » est obligatoire.")]
        public int IdActif { get; set; }

        [Required(ErrorMessage = "Le champ « Date de la transaction » est obligatoire.")]
        public DateTime DahTransaction { get; set; }

        public string? NomConcerne { get; set; }

        [Required(ErrorMessage = "Le champ « Montant financier » est obligatoire.")]
        public decimal Montant { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Le champ « Type » est obligatoire.")]
        public required string TypeTransaction { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}