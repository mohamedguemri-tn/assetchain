using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class StatutModel : IAuditableModel
    {
        [Required(ErrorMessage = "Le champ « Code » est obligatoire.")]
        [StringLength(5, MinimumLength = 3, ErrorMessage = "Le code doit être entre 3 et 5 caractères alphanumériques")]
        public required string Code { get; set; }

        [Required(ErrorMessage = "Le champ « Objet » est obligatoire.")]
        public required string ObjetGroup { get; set; }

        [Required(ErrorMessage = "Le champ « Libelle » est obligatoire.")]
        public required string Libelle { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Le champ « Ordre d'affichage » est obligatoire.")]
        public int OrdreAffichage { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}