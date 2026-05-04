using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class StandardTokenModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Contrat » est obligatoire.")]
        public int IdSmartContract { get; set; }

        [Required(ErrorMessage = "Le champ « Standard » est obligatoire.")]
        public required string Standard { get; set; }

        public string? Description { get; set; }
        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}