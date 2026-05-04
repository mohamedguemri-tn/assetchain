using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class FractionnementTokenModel : IAuditableModel
    {
        public int Id { get; set; }

        [DisplayName("Token")]
        [Required(ErrorMessage = "Le champ « Token » est obligatoire.")]
        public int IdToken { get; set; }

        [DisplayName("Nombre de fractions")]
        [Required(ErrorMessage = "Le champ « Nombre de fractions » est obligatoire.")]
        public int NbrUnite { get; set; }

        [DisplayName("Valeur unitaire")]
        [Required(ErrorMessage = "Le champ « Valeur unitaire » est obligatoire.")]
        public decimal ValUnitaire { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public virtual required TokenModel TokenNavigation { get; set; }
    }
}