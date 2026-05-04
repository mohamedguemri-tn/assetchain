using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class TypeProprietaireModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Code » est obligatoire.")]
        public required string Code { get; set; }

        [Required(ErrorMessage = "Le champ « Libelle » est obligatoire.")]
        public required string Libelle { get; set; }

        public bool? PeutGererActif { get; set; }
        public string? Description { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public Boolean? Institution { get; set; }

        public string? UtilsModification { get; set; } = string.Empty;
    }
}