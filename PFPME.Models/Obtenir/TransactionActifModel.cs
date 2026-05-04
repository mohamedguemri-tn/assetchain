using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class TransactionActifModel : IAuditableModel
    {
        public int Id { get; set; }

        [DisplayName("Actif")]
        [Required(ErrorMessage = "Le champ « Actif » est obligatoire.")]
        public int IdActif { get; set; }

        [DisplayName("Date de la transaction")]
        [Required(ErrorMessage = "Le champ « Date de la transaction » est obligatoire.")]
        public DateTime DahTransaction { get; set; }

        [DisplayName("Partie concernée")]
        public string? NomConcerne { get; set; }

        [DisplayName("Montant financier")]
        [Required(ErrorMessage = "Le champ « Montant financier » est obligatoire.")]
        public decimal Montant { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Type")]
        [Required(ErrorMessage = "Le champ « Type » est obligatoire.")]
        public required string TypeTransaction { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public string LibTypeTransaction => TypeTransactionNavigation.Libelle;

        public virtual required ActifModel ActifNavigation { get; set; }
        public virtual required StatutModel TypeTransactionNavigation { get; set; }
    }
}