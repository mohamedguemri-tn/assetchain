using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class SecteurActiviteModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Code » est obligatoire.")]
        public required string Code { get; set; }

        [Required(ErrorMessage = "Le champ « Libelle » est obligatoire.")]
        public required string Libelle { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}