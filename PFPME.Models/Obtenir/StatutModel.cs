using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class StatutModel : IAuditableModel, IAuthorizableModel
    {
        [DisplayName("Code")]
        [Required(ErrorMessage = "Le champ « Code » est obligatoire.")]
        [StringLength(5, MinimumLength = 3, ErrorMessage = "Le code doit être entre 3 et 5 caractères alphanumériques")]
        public required string Code { get; set; }

        [DisplayName("Objet de regroupement")]
        [Required(ErrorMessage = "Le champ « Objet » est obligatoire.")]
        public required string ObjetGroup { get; set; }

        [DisplayName("Libelle")]
        [Required(ErrorMessage = "Le champ « Libelle » est obligatoire.")]
        public required string Libelle { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Ordre d'affichage")]
        [Required(ErrorMessage = "Le champ « Ordre d'affichage » est obligatoire.")]
        public int OrdreAffichage { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }
    }
}